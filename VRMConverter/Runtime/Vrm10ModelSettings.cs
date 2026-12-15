#if VRM10_PRESENT
using UnityEngine;

namespace SpringBoneToVRM
{
    // Model-level VRM 1.0 spring bone settings. The runtime forgets them whenever it is recreated (a Vrm10Instance
    // rebuild, or UMA rebuilding the skeleton), so they are pushed every frame before Vrm10Instance processes.
    // Other scripts (e.g. a wind source) set externalForce here instead of calling SetModelLevel themselves.
    [AddComponentMenu("Spring Bones/VRM 1.0 Model Settings")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UniVRM10.Vrm10Instance))]
    public class Vrm10ModelSettings : MonoBehaviour
    {
        [Tooltip("Scale stiffness, gravity, drag and radii with the bones' scale, so a scaled model swings the same.")]
        public bool supportsScalingAtRuntime = true;
        public bool stopSpringBoneWriteback;
        [System.NonSerialized] public Vector3 externalForce;

        UniVRM10.Vrm10Instance instance;

        void LateUpdate()
        {
            if (instance == null) instance = GetComponent<UniVRM10.Vrm10Instance>();
            // Accessing Runtime creates it, which needs a VRM10Object.
            if (!Application.isPlaying || instance == null || !instance.isActiveAndEnabled || instance.Vrm == null) return;
            instance.Runtime.SpringBone.SetModelLevel(instance.transform,
                new UniGLTF.SpringBoneJobs.Blittables.BlittableModelLevel(externalForce, stopSpringBoneWriteback, supportsScalingAtRuntime));
        }
    }
}
#endif
