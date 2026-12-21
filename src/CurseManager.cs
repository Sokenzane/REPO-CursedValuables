using System;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace CursedValuables
{
    /// <summary>
    /// Picks the cursed valuables and runs their curses. The host (or the single player) owns every rule;
    /// all effects go through the game's own networked methods (value RPC, Break, mass override, enemy
    /// investigate, chat TTS), so they work for clients without the mod. Clients with the mod only
    /// receive the list of cursed valuables, for the aura and the "held" hint.
    /// </summary>
    internal sealed class CurseManager : MonoBehaviour, IOnEventCallback
    {
        public static CurseManager Instance { get; private set; }

        /// <summary>A cursed valuable as every machine sees it (host: own list; client: resolved snapshot).</summary>
        internal readonly struct ViewItem
        {
            public readonly ValuableObject Obj;
            public readonly CurseType Curse;
            public ViewItem(ValuableObject obj, CurseType curse) { Obj = obj; Curse = curse; }
        }

        private sealed class Cursed
        {
            public ValuableObject Obj;
            public PhysGrabObject Grab;
            public PhysGrabObjectImpactDetector Impact;
            public int ViewId;
            public CurseType Curse;
            public float BaseValue;
            public float CursedValue;
            public bool WasHeld;
            public float Timer;
            public float AnchorFactor = 1f;
            public float FragileOwed;
        }

        // ---------- host state ----------
        private RoundDirector _sessionRound;
        private float _sessionSeenAt;
        private bool _sessionStarted;
        private int _levelId;
        private readonly Dictionary<int, Cursed> _cursed = new Dictionary<int, Cursed>();
        private float _broadcastTimer;
        private bool _dirty;

        // ---------- client state ----------
        private Net.Snapshot _remote;
        private float _resolveTimer;

        // ---------- shared view ----------
        private readonly List<ViewItem> _view = new List<ViewItem>();
        public IReadOnlyList<ViewItem> View => _view;

        private readonly Dictionary<int, CurseAura> _auras = new Dictionary<int, CurseAura>();

        private bool _callbacksRegistered;
        private float _lastErrorTime = -10f;

        private void Awake()
        {
            Instance = this;
        }

        // Registered lazily: touching PhotonNetwork during plugin load would initialise Photon before the game does.
        private void EnsureCallbacks()
        {
            if (_callbacksRegistered || GameManager.instance == null) return;
            PhotonNetwork.AddCallbackTarget(this);
            _callbacksRegistered = true;
        }

        private void OnDestroy()
        {
            if (_callbacksRegistered) PhotonNetwork.RemoveCallbackTarget(this);
        }

        internal static bool IsHost()
        {
            return GameManager.instance != null && SemiFunc.IsMasterClientOrSingleplayer();
        }

        internal static bool InLevel()
        {
            return RunManager.instance != null
                && GameManager.instance != null
                && SemiFunc.RunIsLevel()
                && LevelGenerator.Instance != null
                && LevelGenerator.Instance.Generated
                && RoundDirector.instance != null
                && GameDirector.instance != null
                && ValuableDirector.instance != null;
        }

        // =====================================================================
        //  Main loop
        // =====================================================================

        private void Update()
        {
            try
            {
                EnsureCallbacks();
                if (IsHost())
                {
                    _remote = null;
                    HostUpdate();
                }
                else
                {
                    if (_sessionRound != null) ResetSession(false);
                    ClientUpdate();
                }
                UpdateAuras();
            }
            catch (Exception e)
            {
                if (Time.unscaledTime - _lastErrorTime > 1f)
                {
                    _lastErrorTime = Time.unscaledTime;
                    Plugin.Log.LogError($"Update failed: {e}");
                }
            }
        }

        // =====================================================================
        //  Host
        // =====================================================================

        private void HostUpdate()
        {
            if (!ModConfig.Enabled.Value || !InLevel())
            {
                if (_sessionRound != null || _cursed.Count > 0) ResetSession(ModConfig.Enabled.Value == false && InLevel());
                return;
            }

            if (_sessionRound != RoundDirector.instance)
            {
                ResetSession(false);
                _sessionRound = RoundDirector.instance;
                _sessionSeenAt = Time.time;
            }

            if (!_sessionStarted)
            {
                float waited = Time.time - _sessionSeenAt;
                // Let every valuable run its Start() and get its price before we touch it.
                if (waited < 2.5f) return;
                if (!ReadyToStart() && waited < 20f) return;
                _sessionStarted = true;
                _levelId = UnityEngine.Random.Range(1, int.MaxValue);
                RollCurses();
                return;
            }

            Tick(Time.deltaTime);

            _broadcastTimer -= Time.deltaTime;
            if (_dirty || _broadcastTimer <= 0f) Publish();
        }

        private static bool ReadyToStart()
        {
            foreach (var v in ValuableDirector.instance.valuableList)
                if (v != null && v.gameObject.activeInHierarchy && !v.dollarValueSet) return false;
            return true;
        }

        /// <param name="restoreValues">Give back the normal price (used when the host turns the mod off mid-level).</param>
        private void ResetSession(bool restoreValues)
        {
            if (restoreValues)
                foreach (var c in _cursed.Values.ToList()) Uncurse(c);
            _sessionRound = null;
            _sessionStarted = false;
            _cursed.Clear();
            _view.Clear();
            _dirty = true;
            if (IsHost()) Publish();
        }

        private static bool Eligible(ValuableObject v)
        {
            if (v == null || !v.gameObject.activeInHierarchy || !v.dollarValueSet) return false;
            if (v.physGrabObject == null) return false;
            if (v.GetComponent<EnemyValuable>() != null) return false;   // monster orbs
            if (v.GetComponent<SurplusValuable>() != null) return false; // surplus bags dropped by the game
            if (v.dollarValueOriginal < 1f) return false;
            if (RoundDirector.instance.dollarHaulList.Contains(v.gameObject)) return false; // already in the extraction zone
            return true;
        }

        private static List<CurseType> CursesFor(ValuableObject v)
        {
            var list = new List<CurseType>();
            if (ModConfig.BeaconEnabled.Value) list.Add(CurseType.Beacon);
            if (ModConfig.AnchorEnabled.Value) list.Add(CurseType.Anchor);
            if (ModConfig.WhisperEnabled.Value) list.Add(CurseType.Whisper);
            var impact = v.GetComponent<PhysGrabObjectImpactDetector>();
            if (ModConfig.FragileEnabled.Value && impact != null && !impact.isIndestructible && !impact.destroyDisable)
                list.Add(CurseType.Fragile);
            return list;
        }

        private void RollCurses()
        {
            var pool = ValuableDirector.instance.valuableList.Where(Eligible).Where(v => CursesFor(v).Count > 0).ToList();

            int count = 0;
            float chance = ModConfig.CursedChancePercent.Value / 100f;
            foreach (var _ in pool) if (UnityEngine.Random.value < chance) count++;
            int max = Mathf.Min(ModConfig.MaxPerLevel.Value, pool.Count);
            count = Mathf.Clamp(count, Mathf.Min(ModConfig.MinPerLevel.Value, max), max);

            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            foreach (var v in pool.Take(count))
            {
                var options = CursesFor(v);
                Curse(v, options[UnityEngine.Random.Range(0, options.Count)]);
            }

            Plugin.Log.LogInfo($"New level: {_cursed.Count} cursed valuable(s) out of {pool.Count}: " +
                               string.Join(", ", _cursed.Values.Select(c => $"{CleanName(c.Obj.name)} ({c.Curse}, ${c.BaseValue:0} -> ${c.CursedValue:0})")));
            _dirty = true;
            Publish();
        }

        private Cursed Curse(ValuableObject v, CurseType curse)
        {
            int key = v.GetInstanceID();
            if (_cursed.TryGetValue(key, out var existing))
            {
                existing.Curse = curse;
                ResetEffects(existing);
                _dirty = true;
                return existing;
            }

            float lo = Mathf.Min(ModConfig.ValueMultiplierMin.Value, ModConfig.ValueMultiplierMax.Value);
            float hi = Mathf.Max(ModConfig.ValueMultiplierMin.Value, ModConfig.ValueMultiplierMax.Value);
            float baseValue = v.dollarValueOriginal;
            float cursedValue = Mathf.Max(100f, Mathf.Round(baseValue * UnityEngine.Random.Range(lo, hi) / 100f) * 100f);
            // Keep any damage already taken, in proportion.
            float health = v.dollarValueOriginal > 0f ? Mathf.Clamp01(v.dollarValueCurrent / v.dollarValueOriginal) : 1f;
            SetValue(v, cursedValue, cursedValue * health);

            var pv = v.GetComponent<PhotonView>();
            var c = new Cursed
            {
                Obj = v,
                Grab = v.physGrabObject,
                Impact = v.GetComponent<PhysGrabObjectImpactDetector>(),
                ViewId = pv != null ? pv.ViewID : 0,
                Curse = curse,
                BaseValue = baseValue,
                CursedValue = cursedValue,
            };
            _cursed[key] = c;
            _dirty = true;
            return c;
        }

        private void Uncurse(Cursed c)
        {
            if (c.Obj != null)
            {
                float health = c.Obj.dollarValueOriginal > 0f ? Mathf.Clamp01(c.Obj.dollarValueCurrent / c.Obj.dollarValueOriginal) : 1f;
                SetValue(c.Obj, c.BaseValue, c.BaseValue * health);
                ResetEffects(c);
            }
            _cursed.Remove(c.Obj != null ? c.Obj.GetInstanceID() : _cursed.FirstOrDefault(kv => kv.Value == c).Key);
            _dirty = true;
        }

        private static void ResetEffects(Cursed c)
        {
            c.WasHeld = false;
            c.Timer = 0f;
            c.FragileOwed = 0f;
            if (c.AnchorFactor > 1f && c.Grab != null) c.Grab.ResetMass();
            c.AnchorFactor = 1f;
        }

        /// <summary>
        /// Sets the price through the game's own RPC so every client (modded or not) agrees.
        /// The RPC sets the full price; a damaged valuable is then brought back down with a quiet value change.
        /// </summary>
        private static void SetValue(ValuableObject v, float full, float current)
        {
            if (SemiFunc.IsMultiplayer())
                v.photonView.RPC("DollarValueSetRPC", RpcTarget.All, full);
            else
                v.DollarValueSetRPC(full);

            float lost = full - current;
            if (lost >= 1f)
            {
                // Same path as a hit: synced by the game. Never forced, never below the break threshold.
                var impact = v.GetComponent<PhysGrabObjectImpactDetector>();
                if (impact != null && current > full * 0.16f)
                    impact.Break(lost, Center(v.physGrabObject, v.transform), impact.breakLevelLight);
            }
        }

        // ---------------------------------------------------------------------

        private void Tick(float dt)
        {
            List<int> gone = null;
            foreach (var kv in _cursed)
            {
                var c = kv.Value;
                if (c.Obj == null || c.Grab == null)
                {
                    (gone ??= new List<int>()).Add(kv.Key);
                    continue;
                }

                PlayerAvatar holder = Holder(c.Grab);
                bool held = holder != null;
                bool pickedUp = held && !c.WasHeld;
                c.WasHeld = held;

                switch (c.Curse)
                {
                    case CurseType.Beacon: TickBeacon(c, held, pickedUp, dt); break;
                    case CurseType.Anchor: TickAnchor(c, held, dt); break;
                    case CurseType.Whisper: TickWhisper(c, holder, pickedUp, dt); break;
                    case CurseType.Fragile: TickFragile(c, held, dt); break;
                }
            }

            if (gone != null)
            {
                foreach (int id in gone) _cursed.Remove(id);
                _dirty = true;
            }
        }

        private static PlayerAvatar Holder(PhysGrabObject grab)
        {
            foreach (var g in grab.playerGrabbing)
                if (g != null && g.playerAvatar != null) return g.playerAvatar;
            return null;
        }

        private static Vector3 Center(PhysGrabObject grab, Transform fallback)
        {
            if (grab != null && grab.centerPoint != Vector3.zero) return grab.centerPoint;
            return fallback != null ? fallback.position : Vector3.zero;
        }

        private static void Investigate(Vector3 pos, float radius)
        {
            if (radius <= 0f || EnemyDirector.instance == null) return;
            EnemyDirector.instance.SetInvestigate(pos, radius);
        }

        private static void TickBeacon(Cursed c, bool held, bool pickedUp, float dt)
        {
            if (!held) return;
            if (pickedUp) c.Timer = 1f; // first call one second after pick-up
            c.Timer -= dt;
            if (c.Timer > 0f) return;
            c.Timer = ModConfig.BeaconInterval.Value;
            Investigate(Center(c.Grab, c.Obj.transform), ModConfig.BeaconRadius.Value);
        }

        private static void TickAnchor(Cursed c, bool held, float dt)
        {
            float max = Mathf.Max(1f, ModConfig.AnchorMaxMultiplier.Value);
            if (held) c.AnchorFactor = Mathf.Min(max, c.AnchorFactor + ModConfig.AnchorGrowthPerSecond.Value * dt);
            else c.AnchorFactor = Mathf.Max(1f, c.AnchorFactor - 0.5f * dt);

            if (c.AnchorFactor <= 1.001f) return;
            float baseMass = c.Grab.massOriginal > 0f ? c.Grab.massOriginal : c.Grab.rb != null ? c.Grab.rb.mass : 1f;
            // Short override renewed every frame: when the curse stops, the game restores the normal mass itself.
            c.Grab.OverrideMass(baseMass * c.AnchorFactor, 0.25f);
        }

        private static void TickWhisper(Cursed c, PlayerAvatar holder, bool pickedUp, float dt)
        {
            if (holder == null) return;
            if (pickedUp) c.Timer = UnityEngine.Random.Range(3f, 6f);
            c.Timer -= dt;
            if (c.Timer > 0f) return;
            float lo = Mathf.Min(ModConfig.WhisperIntervalMin.Value, ModConfig.WhisperIntervalMax.Value);
            float hi = Mathf.Max(ModConfig.WhisperIntervalMin.Value, ModConfig.WhisperIntervalMax.Value);
            c.Timer = UnityEngine.Random.Range(lo, hi);
            Whisper(holder, Center(c.Grab, c.Obj.transform));
        }

        internal static void Whisper(PlayerAvatar holder, Vector3 at)
        {
            var lines = CurseTexts.WhisperLines;
            string line = lines[UnityEngine.Random.Range(0, lines.Length)];
            string speech = Lang.SpeechLocale;
            try
            {
                if (SemiFunc.IsMultiplayer())
                {
                    // The game accepts this chat RPC from the master client for any player.
                    holder.photonView.RPC("ChatMessageSendRPC", RpcTarget.All, line, true, speech);
                }
                else if (holder.voiceChat != null && holder.voiceChat.ttsVoice != null)
                {
                    holder.ChatMessageSpeak(line, true, speech);
                }
                else
                {
                    SemiFunc.UIFocusText($"\"{line}\"", new Color(0.75f, 0.45f, 1f), Color.white, 3f);
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Whisper failed: {e.Message}");
            }
            Investigate(at, ModConfig.WhisperNoiseRadius.Value);
        }

        private static void TickFragile(Cursed c, bool held, float dt)
        {
            if (!held || c.Impact == null) { c.FragileOwed = 0f; c.Timer = 0f; return; }

            c.FragileOwed += c.Obj.dollarValueOriginal * ModConfig.FragileLossPercentPerSecond.Value / 100f * dt;
            c.Timer += dt;
            if (c.Timer < 1.5f) return; // grouped in small cracks so the value pop-ups stay readable
            c.Timer = 0f;

            float floor = c.Obj.dollarValueOriginal * Mathf.Max(16, ModConfig.FragileFloorPercent.Value) / 100f;
            float loss = Mathf.Min(Mathf.Floor(c.FragileOwed), c.Obj.dollarValueCurrent - floor);
            c.FragileOwed = 0f;
            if (loss < 1f) return;
            c.Impact.Break(loss, Center(c.Grab, c.Obj.transform), c.Impact.breakLevelLight);
        }

        // ---------------------------------------------------------------------

        private void Publish()
        {
            _dirty = false;
            _broadcastTimer = 3f;

            _view.Clear();
            var snap = new Net.Snapshot { LevelId = _levelId };
            foreach (var c in _cursed.Values)
            {
                if (c.Obj == null) continue;
                _view.Add(new ViewItem(c.Obj, c.Curse));
                if (c.ViewId != 0) snap.Items.Add((c.ViewId, c.Curse));
            }
            Net.Send(snap);
        }

        // =====================================================================
        //  Client
        // =====================================================================

        public void OnEvent(EventData photonEvent)
        {
            if (photonEvent == null || photonEvent.Code != Net.EventCode) return;
            try
            {
                if (IsHost()) return;
                if (Net.TryRead(photonEvent, out var s))
                {
                    _remote = s;
                    _resolveTimer = 0f;
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"Curse update failed: {e}");
            }
        }

        private void ClientUpdate()
        {
            if (!InLevel())
            {
                _remote = null;
                _view.Clear();
                return;
            }
            if (_remote == null) { _view.Clear(); return; }

            _resolveTimer -= Time.deltaTime;
            if (_resolveTimer > 0f) return;
            _resolveTimer = 1f;

            _view.Clear();
            foreach (var (viewId, curse) in _remote.Items)
            {
                var pv = PhotonView.Find(viewId);
                var v = pv != null ? pv.GetComponent<ValuableObject>() : null;
                if (v != null) _view.Add(new ViewItem(v, curse));
            }
        }

        // =====================================================================
        //  Presentation (every machine with the mod)
        // =====================================================================

        private void UpdateAuras()
        {
            bool show = ModConfig.AuraEnabled.Value && InLevel();
            var keep = new HashSet<int>();
            if (show)
            {
                foreach (var item in _view)
                {
                    if (item.Obj == null) continue;
                    int id = item.Obj.GetInstanceID();
                    keep.Add(id);
                    if (!_auras.TryGetValue(id, out var aura) || aura == null)
                        _auras[id] = CurseAura.Create(item.Obj);
                }
            }

            if (_auras.Count == keep.Count) return;
            foreach (var id in _auras.Keys.ToList())
            {
                if (keep.Contains(id)) continue;
                if (_auras[id] != null) Destroy(_auras[id].gameObject);
                _auras.Remove(id);
            }
        }

        /// <summary>The curse of the valuable the local player is holding, if any.</summary>
        internal bool TryGetHeldCurse(out CurseType curse)
        {
            curse = default;
            var grabber = PhysGrabber.instance;
            if (grabber == null || !grabber.grabbed || grabber.grabbedPhysGrabObject == null) return false;
            var held = grabber.grabbedPhysGrabObject.gameObject;
            foreach (var item in _view)
            {
                if (item.Obj != null && item.Obj.gameObject == held)
                {
                    curse = item.Curse;
                    return true;
                }
            }
            return false;
        }

        internal static string CleanName(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string n = raw.Replace("(Clone)", "").Trim();
            if (n.StartsWith("Valuable ", StringComparison.OrdinalIgnoreCase)) n = n.Substring(9).Trim();
            return n;
        }

        // =====================================================================
        //  Public API backing (see CursedApi)
        // =====================================================================

        internal int ApiCursedCount()
        {
            if (!IsHost() || !InLevel() || !_sessionStarted) return -1;
            int n = 0;
            foreach (var c in _cursed.Values) if (c.Obj != null) n++;
            return n;
        }

        /// <summary>API: curse this valuable with a random fitting curse (host, during a level). False if it can't be.</summary>
        internal bool ApiCurse(ValuableObject v)
        {
            if (v == null || !IsHost() || !_sessionStarted || !ModConfig.Enabled.Value) return false;
            if (_cursed.ContainsKey(v.GetInstanceID())) return true;
            if (v.GetComponent<EnemyValuable>() != null || v.dollarValueOriginal < 1f) return false;
            var options = CursesFor(v);
            if (options.Count == 0) return false;
            var c = Curse(v, options[UnityEngine.Random.Range(0, options.Count)]);
            Plugin.Log.LogInfo($"Cursed by another mod: {CleanName(v.name)} ({c.Curse}, ${c.BaseValue:0} -> ${c.CursedValue:0}).");
            Publish();
            return true;
        }

        internal bool ApiIsCursed(ValuableObject v) => _sessionStarted && _cursed.ContainsKey(v.GetInstanceID());

        // =====================================================================
        //  Dev menu hooks (host only)
        // =====================================================================

        internal bool DevCanAct => IsHost() && InLevel() && _sessionStarted;

        private static ValuableObject HeldByHost()
        {
            var g = PhysGrabber.instance;
            if (g == null || !g.grabbed || g.grabbedPhysGrabObject == null) return null;
            return g.grabbedPhysGrabObject.GetComponent<ValuableObject>();
        }

        internal string DevCurseHeld(CurseType curse)
        {
            var v = HeldByHost();
            if (v == null) return Lang.T("Hold a valuable first.", "Prends d'abord un objet de valeur.");
            if (v.GetComponent<EnemyValuable>() != null) return Lang.T("Monster orbs cannot be cursed.", "Les orbes de monstre ne peuvent pas être maudits.");
            if (curse == CurseType.Fragile && !CursesFor(v).Contains(CurseType.Fragile))
                return Lang.T("This valuable cannot break, so it cannot be Fragile.", "Cet objet est incassable, il ne peut pas être Fragile.");
            bool already = _cursed.ContainsKey(v.GetInstanceID());
            var c = Curse(v, curse);
            Publish();
            string cn = CurseTexts.Title(curse);
            return already ? Lang.T($"{CleanName(v.name)} is now {cn}.", $"{CleanName(v.name)} est maintenant {cn}.") : Lang.T($"Cursed {CleanName(v.name)}: {cn}, ${c.BaseValue:0} -> ${c.CursedValue:0}.", $"{CleanName(v.name)} maudit : {cn}, ${c.BaseValue:0} -> ${c.CursedValue:0}.");
        }

        internal string DevUncurseHeld()
        {
            var v = HeldByHost();
            if (v == null) return Lang.T("Hold a valuable first.", "Prends d'abord un objet de valeur.");
            if (!_cursed.TryGetValue(v.GetInstanceID(), out var c)) return Lang.T("This valuable is not cursed.", "Cet objet n'est pas maudit.");
            Uncurse(c);
            Publish();
            return Lang.T($"Curse lifted, back to ${c.BaseValue:0}.", $"Malédiction levée, retour à ${c.BaseValue:0}.");
        }

        internal string DevReroll()
        {
            foreach (var c in _cursed.Values.ToList()) Uncurse(c);
            _cursed.Clear();
            RollCurses();
            return Lang.T($"Rolled again: {_cursed.Count} cursed valuable(s).", $"Nouveau tirage : {_cursed.Count} objet(s) maudit(s).");
        }

        internal string DevWhisperNow()
        {
            var me = SemiFunc.PlayerAvatarLocal();
            if (me == null) return Lang.T("No local player.", "Pas de joueur local.");
            Whisper(me, me.transform.position);
            return Lang.T("Whispered.", "Murmure envoyé.");
        }

        internal IEnumerable<string> DevDebugLines()
        {
            var cam = Camera.main;
            foreach (var c in _cursed.Values.OrderBy(c => c.Obj == null || cam == null ? 0f : Vector3.Distance(cam.transform.position, c.Obj.transform.position)))
            {
                if (c.Obj == null) continue;
                int meters = cam != null ? Mathf.RoundToInt(Vector3.Distance(cam.transform.position, c.Obj.transform.position)) : 0;
                string state = c.WasHeld ? Lang.T("HELD", "TENU") : "";
                if (c.Curse == CurseType.Anchor && c.AnchorFactor > 1.01f) state += Lang.T($" x{c.AnchorFactor:0.0} weight", $" poids x{c.AnchorFactor:0.0}");
                yield return $"{CleanName(c.Obj.name)}  [{CurseTexts.Title(c.Curse)}]  ${c.Obj.dollarValueCurrent:0}/{c.Obj.dollarValueOriginal:0} ({Lang.T("was", "avant")} ${c.BaseValue:0})  {meters} m  {state}";
            }
        }
    }
}
