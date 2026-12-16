using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;

namespace CursedValuables
{
    /// <summary>
    /// Host → clients sync of which valuables are cursed, through a Photon custom event.
    /// Only needed for the aura and the "held" hint: every gameplay effect runs on the host and goes
    /// through the game's own networking, so clients without the mod play normally.
    /// </summary>
    internal static class Net
    {
        // 158 is free in every profile checked (REPOLib allocates from 3 upward; Taxman Contracts uses 156;
        // other mods seen use 171, 177, 190, 202). The payload is also tagged to ignore any collision.
        public const byte EventCode = 158;
        private const string Magic = "CRV";
        private const int ProtocolVersion = 1;

        public sealed class Snapshot
        {
            public int LevelId;
            public readonly List<(int viewId, CurseType curse)> Items = new List<(int, CurseType)>();
        }

        public static void Send(Snapshot s)
        {
            if (!SemiFunc.IsMultiplayer() || !PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient) return;
            if (PhotonNetwork.CurrentRoom == null || PhotonNetwork.CurrentRoom.PlayerCount <= 1) return;

            int n = s.Items.Count;
            var ids = new int[n];
            var curses = new int[n];
            for (int i = 0; i < n; i++)
            {
                ids[i] = s.Items[i].viewId;
                curses[i] = (int)s.Items[i].curse;
            }

            object[] payload = { Magic, ProtocolVersion, s.LevelId, ids, curses };
            PhotonNetwork.RaiseEvent(EventCode, payload,
                new RaiseEventOptions { Receivers = ReceiverGroup.Others },
                SendOptions.SendReliable);
        }

        public static bool TryRead(EventData ev, out Snapshot s)
        {
            s = null;
            if (ev == null || ev.Code != EventCode) return false;
            if (!(ev.CustomData is object[] p) || p.Length < 5) return false;
            if (!(p[0] is string magic) || magic != Magic) return false;
            if (!(p[1] is int version) || version != ProtocolVersion) return false;

            var master = PhotonNetwork.MasterClient;
            if (master == null || ev.Sender != master.ActorNumber) return false;

            try
            {
                var ids = (int[])p[3];
                var curses = (int[])p[4];
                if (ids.Length != curses.Length) return false;
                s = new Snapshot { LevelId = (int)p[2] };
                for (int i = 0; i < ids.Length; i++)
                {
                    if (!Enum.IsDefined(typeof(CurseType), curses[i])) continue;
                    s.Items.Add((ids[i], (CurseType)curses[i]));
                }
                return true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Ignored a malformed curse update: {e.Message}");
                s = null;
                return false;
            }
        }
    }
}
