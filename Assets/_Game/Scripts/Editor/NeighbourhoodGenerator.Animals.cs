using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>The animals around the hotel, and what passes along the street. Nothing here is solid or has a shadow of its own.</summary>
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildLivingThings(SceneBuilder b, HotelDirector director)
        {
            Material material = LifeMaterial("Living Things");
            if (material == null) return;
            Transform life = b.Group("Animals and traffic");
            LivingModel(b, "Animals", life, LivingShape.Load("Animals around the hotel and the path", AnimalShapes.All), material);

            var traffic = SceneBuilder.Need<TrafficLife>(ObjectOf(life));
            b.Connect(traffic, "director", director);
            // In the order of Ride.
            b.Connect(traffic, "vehicles",
                LivingModel(b, "Passing motorbike", life, LivingShape.Load("Passing motorbike", TrafficShapes.Motorbike), material),
                LivingModel(b, "Passing scooter", life, LivingShape.Load("Passing scooter", TrafficShapes.Scooter), material),
                LivingModel(b, "Passing car", life, LivingShape.Load("Passing car", TrafficShapes.Car), material),
                LivingModel(b, "Passing becak", life, LivingShape.Load("Passing becak", TrafficShapes.Becak), material),
                LivingModel(b, "Passing food cart", life, LivingShape.Load("Passing food cart", TrafficShapes.FoodCart), material));
            b.Connect(traffic, "deliveries", Of(b.Find("Delivery motorbike")), Of(b.Find("Delivery truck")), Of(b.Find("Delivery car")));

            var animals = SceneBuilder.Need<AnimalLife>(ObjectOf(life));
            b.Connect(animals, "director", director);
            b.Connect(animals, "traffic", traffic);
        }

        /// <summary>One mesh that the shader moves. Vehicles wait at the east end of the street until it is their turn.</summary>
        private static Transform LivingModel(SceneBuilder b, string id, Transform parent, Mesh mesh, Material material)
        {
            var place = id == "Animals" ? Vector3.zero : new Vector3(30f, 0f, -1.8f);
            GameObject item = b.Model(id, parent, place, mesh, new[] { material }, false);
            if (item == null) return null;
            item.GetComponent<MeshRenderer>().receiveShadows = false;
            return item.transform;
        }
    }
}
