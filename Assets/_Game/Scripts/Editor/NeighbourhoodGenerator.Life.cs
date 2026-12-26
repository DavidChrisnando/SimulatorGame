using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.EditorTools
{
    /// <summary>Small things that move by themselves: fireflies, petals, butterflies, sparrows, and steam over two pots.</summary>
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildSmallLife(SceneBuilder b, HotelDirector director)
        {
            Transform life = b.Group("Small life");
            var view = SceneBuilder.Need<SmallLife>(ObjectOf(life));
            b.Connect(view, "director", director);
            LifeModel(b, view, "fireflies", "Fireflies", life, Vector3.zero, LifeShapes.Load("Firefly dots", LifeShapes.Fireflies), "Fireflies");
            LifeModel(b, view, "daytime", "Petals, butterflies and sparrows", life, Vector3.zero, LifeShapes.Load("Daytime life", LifeShapes.Daytime), "Small Life");

            Mesh puffs = LifeShapes.Load("Steam puffs", LifeShapes.Steam);
            // Inside the first level of the food stall, so it is only there together with the pot.
            Transform cart = Of(b.Find("Restaurant level 1"));
            if (cart != null) LifeModel(b, view, "cartSteam", "Restaurant steam", cart, new Vector3(-0.95f, 1.27f, -0.4f), puffs, "Steam");

            // Bu Sri had no pot yet.
            Transform warung = Of(b.Find("Warung Bu Sri"));
            if (warung == null) return;
            GameObject pot = b.Shape("Warung pot", warung, PrimitiveType.Cylinder, new Vector3(0.95f, 1.13f, -1.6f), new Vector3(0.42f, 0.13f, 0.42f), Colour("Metal", 0.55f, 0.57f, 0.6f), false);
            if (pot != null) LifeModel(b, view, "warungSteam", "Warung steam", warung, new Vector3(0.95f, 1.26f, -1.65f), puffs, "Steam");
        }

        /// <summary>One mesh that its shader moves. Without a collider or a shadow.</summary>
        private static void LifeModel(SceneBuilder b, SmallLife view, string field, string id, Transform parent, Vector3 position, Mesh mesh, string shader)
        {
            Material material = LifeMaterial(shader);
            if (material == null) return;
            GameObject item = b.Model(id, parent, position, mesh, new[] { material }, false);
            if (item == null) return;
            item.GetComponent<MeshRenderer>().receiveShadows = false;
            b.Connect(view, field, item.GetComponent<MeshRenderer>());
        }

        /// <summary>Made once, next to its shader. Colours and strength that were changed on the material stay.</summary>
        private static Material LifeMaterial(string name)
        {
            string path = $"{LightFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            var shader = AssetDatabase.LoadAssetAtPath<Shader>($"{LightFolder}/{name.Replace(" ", "")}.shader");
            if (shader == null)
            {
                Debug.LogWarning($"The shader for {name} is missing in {LightFolder}, so it isn't shown.");
                return null;
            }
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
