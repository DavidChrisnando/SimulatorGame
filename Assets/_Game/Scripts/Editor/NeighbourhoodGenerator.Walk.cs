using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Everybody with a model of their own walks, stands and breathes. The simple shapes only slide.
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildWalk(SceneBuilder b, GameObject owner)
        {
            foreach (GameObject top in owner.scene.GetRootGameObjects())
            {
                foreach (MeshFilter model in top.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (model.sharedMesh == null || !model.sharedMesh.name.StartsWith("Character_") || !model.TryGetComponent(out MeshRenderer _)) continue;
                    var motion = SceneBuilder.Need<WalkMotion>(model.gameObject);
                    if (model.transform.parent == owner.transform) b.Connect(motion, "hands", TransformOf("Owner hands"));
                }
            }
        }
    }
}
