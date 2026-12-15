using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpringBoneToVRM
{
    public enum ColliderShape { Sphere, Capsule, Plane }

    // Spring bone setup stored by bone name, so it can be re-applied to a skeleton that is rebuilt and loses its components.
    // Parameters are already in VRM units.
    [CreateAssetMenu(menuName = "Spring Bones/Spring Bone Setup")]
    public class SpringBoneSetupAsset : ScriptableObject
    {
        [Serializable]
        public class Joint
        {
            public string bone;
            public float stiffness = 1f;
            [Range(0, 1)] public float drag = 0.4f;
            public float gravityPower;
            public Vector3 gravityDir = Vector3.down;
            public float radius = 0.02f;
        }

        [Serializable]
        public class Chain
        {
            public string name;
            public List<Joint> joints = new List<Joint>();
            // Tail after the last joint: an existing child bone name, or empty to create one at tailLocalPosition.
            public string tailBone;
            public Vector3 tailLocalPosition;
            public List<int> colliders = new List<int>();
            // Colliders by bone name, found in this or any other setup applied together with it.
            public List<string> colliderBones = new List<string>();

            public IEnumerable<string> ColliderBoneNames(SpringBoneSetupAsset owner)
            {
                foreach (int i in colliders)
                    if (i >= 0 && i < owner.colliders.Count) yield return owner.colliders[i].bone;
                if (colliderBones != null)
                    foreach (string b in colliderBones) yield return b;
            }
        }

        [Serializable]
        public class Collider
        {
            public string bone;
            public ColliderShape shape;
            public float radius = 0.05f;
            public float height;              // capsule along local +Y
            public Vector3 normal = Vector3.forward;
        }

        public List<Chain> chains = new List<Chain>();
        public List<Collider> colliders = new List<Collider>();
    }
}
