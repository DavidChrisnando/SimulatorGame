using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.EditorTools
{
    /// <summary>The animals around the hotel, and what passes along the street. Only the vehicles are solid. Nothing has a shadow of its own.</summary>
    public static partial class NeighbourhoodGenerator
    {
        private const int IgnoreRaycast = 2; // The layer that Unity made for this. The camera then doesn't notice vehicles.

        private static void BuildLivingThings(SceneBuilder b, HotelDirector director)
        {
            Material material = LifeMaterial("Living Things");
            if (material == null) return;
            Transform life = b.Group("Animals and traffic");
            LivingModel(b, "Animals", life, LivingShape.Load("Animals around the hotel", AnimalShapes.All), material);

            var traffic = SceneBuilder.Need<TrafficLife>(ObjectOf(life));
            b.Connect(traffic, "director", director);
            // In the order of Ride.
            var vehicles = new[]
            {
                LivingModel(b, "Passing motorbike", life, LivingShape.Load("Passing motorbike", TrafficShapes.Motorbike), material),
                LivingModel(b, "Passing scooter", life, LivingShape.Load("Passing scooter", TrafficShapes.Scooter), material),
                LivingModel(b, "Passing car", life, LivingShape.Load("Passing car", TrafficShapes.Car), material),
                LivingModel(b, "Passing becak", life, LivingShape.Load("Passing becak", TrafficShapes.Becak), material),
                LivingModel(b, "Passing food cart", life, LivingShape.Load("Passing food cart", TrafficShapes.FoodCart), material)
            };
            b.Connect(traffic, "vehicles", vehicles);
            for (int i = 0; i < vehicles.Length; i++) MakeSolid(b, vehicles[i], TrafficLife.SizeOf((Ride)i));
            b.Connect(traffic, "others", Of(b.Find("Sari")));
            b.Connect(traffic, "deliveries", Of(b.Find("Delivery motorbike")), Of(b.Find("Delivery truck")), Of(b.Find("Delivery car")));

            var animals = SceneBuilder.Need<AnimalLife>(ObjectOf(life));
            b.Connect(animals, "director", director);
            b.Connect(animals, "traffic", traffic);
        }

        /// <summary>
        /// An invisible box that keeps the owner out of a vehicle. It starts a little under the ground, so there is no edge to step on.
        /// The Rigidbody tells the physics that it moves.
        /// </summary>
        /// <param name="parks">Guests then walk around it while it stands. DeliveryView switches that on.</param>
        private static void MakeSolid(SceneBuilder b, Transform vehicle, Vector3 size, bool parks = false)
        {
            if (vehicle == null) return;
            if (!vehicle.TryGetComponent(out Rigidbody _))
            {
                var body = SceneBuilder.Need<Rigidbody>(vehicle.gameObject);
                body.isKinematic = true;
                body.useGravity = false;
            }
            string id = vehicle.name + " solid";
            Solid(b, id, vehicle, new Vector3(0f, size.y * 0.5f - 0.1f, 0f), size);
            GameObject box = b.Find(id);
            if (box != null) box.layer = IgnoreRaycast;
            if (!parks || vehicle.TryGetComponent(out NavMeshObstacle _)) return;
            var obstacle = SceneBuilder.Need<NavMeshObstacle>(vehicle.gameObject);
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.center = new Vector3(0f, size.y * 0.5f, 0f);
            obstacle.size = size;
            obstacle.carving = false; // A hole in the walkable area for three seconds would send everyone on a detour.
            obstacle.enabled = false;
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
