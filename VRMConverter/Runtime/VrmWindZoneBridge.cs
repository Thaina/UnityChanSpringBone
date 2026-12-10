#if WIND_MODULE_PRESENT
using UnityEngine;

namespace SpringBoneToVRM
{
    // Feeds Unity WindZones into VRM spring bones as external force; one per scene. windMain is in VRM force units
    // (a WindVolume strength S at 60 fps is windMain = S / 120). The gust shape follows WindVolume: the force direction
    // wobbles around the wind by up to windTurbulence, spinning at windPulseFrequency and travelling across the zone.
    [AddComponentMenu("Spring Bones/VRM Wind Zone Bridge")]
    public class VrmWindZoneBridge : MonoBehaviour
    {
        [Tooltip("Distance between gust peaks across the wind, in meters (WindVolume.peakDistance).")]
        public float gustWavelength = 0.2f;

        const float SearchInterval = 1f;
        const float PI2 = Mathf.PI * 2f;

        WindZone[] zones = new WindZone[0];
        float searchedAt = float.NegativeInfinity;
        float time;
#if UNIVRM_PRESENT
        VRM.VRMSpringBone[] springs = new VRM.VRMSpringBone[0];
#endif
#if VRM10_PRESENT
        UniVRM10.Vrm10Instance[] instances = new UniVRM10.Vrm10Instance[0];
#endif

        void Update()
        {
            time += Time.deltaTime;
            float now = Time.realtimeSinceStartup;
            if (now - searchedAt > SearchInterval || now < searchedAt)
            {
                searchedAt = now;
                zones = FindObjectsByType<WindZone>();
#if UNIVRM_PRESENT
                springs = FindObjectsByType<VRM.VRMSpringBone>();
#endif
#if VRM10_PRESENT
                instances = FindObjectsByType<UniVRM10.Vrm10Instance>();
#endif
            }

#if UNIVRM_PRESENT
            foreach (var spring in springs)
                if (spring != null) spring.ExternalForce = Sample(Position(spring));
#endif
#if VRM10_PRESENT
            // Vrm10Instance creates its runtime on first access, which only works in play mode with a VRM10Object.
            if (Application.isPlaying)
                foreach (var vrm in instances)
                    if (vrm != null && vrm.isActiveAndEnabled && vrm.Vrm != null)
                        vrm.Runtime.SpringBone.SetModelLevel(vrm.transform,
                            new UniGLTF.SpringBoneJobs.Blittables.BlittableModelLevel(Sample(vrm.transform.position)));
#endif
        }

        void OnDisable()
        {
#if UNIVRM_PRESENT
            foreach (var spring in springs)
                if (spring != null) spring.ExternalForce = Vector3.zero;
#endif
        }

#if UNIVRM_PRESENT
        static Vector3 Position(VRM.VRMSpringBone spring)
        {
            foreach (Transform root in spring.RootBones)
                if (root != null) return root.position;
            return spring.transform.position;
        }
#endif

        public Vector3 Sample(Vector3 position)
        {
            Vector3 force = Vector3.zero;
            float k = PI2 / Mathf.Max(gustWavelength, 1e-4f);
            foreach (WindZone zone in zones)
            {
                if (zone == null || !zone.gameObject.activeInHierarchy) continue;
                Transform t = zone.transform;
                float phase = PI2 * zone.windPulseFrequency * time;
                float main = zone.windMain * (1f + zone.windPulseMagnitude * Mathf.Sin(phase));
                Vector3 dir = t.forward;
                if (zone.mode == WindZoneMode.Spherical)
                {
                    Vector3 away = position - t.position;
                    float d = away.magnitude;
                    if (d >= zone.radius || d < 1e-4f) continue;
                    dir = away / d;
                    main *= 1f - d / zone.radius;
                }
                Vector3 local = t.InverseTransformPoint(position);
                float wave = Mathf.Sin(phase + Mathf.Sin(k * local.x) + Mathf.Cos(k * local.z));
                Vector3 offset = zone.windTurbulence * (Mathf.Cos(phase) * t.right + Mathf.Sin(phase) * t.up);
                force += main * (dir + wave * offset).normalized;
            }
            return force;
        }
    }
}
#endif
