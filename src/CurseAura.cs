using UnityEngine;

namespace CursedValuables
{
    /// <summary>A faint, flickering purple light that follows a cursed valuable. Purely local and visual.</summary>
    internal sealed class CurseAura : MonoBehaviour
    {
        /// <summary>Dev menu: make every aura bright and visible from afar.</summary>
        internal static bool DebugBright;

        private Light _light;
        private Transform _follow;
        private PhysGrabObject _grab;
        private float _phase;

        public static CurseAura Create(ValuableObject target)
        {
            // Not parented to the valuable: the light must never touch its physics or colliders.
            var go = new GameObject("CursedValuables.Aura");
            var aura = go.AddComponent<CurseAura>();
            aura._follow = target.transform;
            aura._grab = target.physGrabObject;
            aura._phase = Random.Range(0f, 10f);
            aura._light = go.AddComponent<Light>();
            aura._light.type = LightType.Point;
            aura._light.color = new Color(0.62f, 0.18f, 1f);
            aura._light.shadows = LightShadows.None;
            aura._light.renderMode = LightRenderMode.ForcePixel;
            aura._light.enabled = false;
            aura.LateUpdate();
            return aura;
        }

        private void LateUpdate()
        {
            if (_follow == null)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 center = _follow.position;
            if (_grab != null && _grab.centerPoint != Vector3.zero) center = _grab.centerPoint;
            transform.position = center + Vector3.up * 0.25f;

            var cam = Camera.main;
            float dist = cam != null ? Vector3.Distance(cam.transform.position, center) : 999f;
            float maxDist = DebugBright ? 200f : ModConfig.AuraVisibleDistance.Value;
            _light.enabled = dist <= maxDist;
            if (!_light.enabled) return;

            // Fades in as you get closer, with an uneasy flicker.
            float near = Mathf.Clamp01(1f - dist / Mathf.Max(0.1f, maxDist));
            float t = Time.time + _phase;
            float flicker = 0.75f + 0.25f * Mathf.Sin(t * 2.3f) + 0.12f * Mathf.Sin(t * 11.7f);
            _light.range = DebugBright ? 4f : 1.6f;
            _light.intensity = (DebugBright ? 6f : ModConfig.AuraIntensity.Value * (0.35f + 0.65f * near)) * flicker;
        }
    }
}
