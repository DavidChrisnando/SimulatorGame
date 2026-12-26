using System.Linq;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // David, 26 December: less modern and advanced early in the game. What stands here before the first star, on the places of the usual things.
    public static partial class NeighbourhoodGenerator
    {
        /// <summary>After the reception, the sign and the storage are there. Those stay as they are, and EarlyLooks chooses what is seen.</summary>
        private static void BuildEarlyLooks(SceneBuilder b, Transform plot, HotelDirector director)
        {
            // The poles go around the wooden posts, and the board is the one that the player chose. So nothing has to hide here.
            Early(b, plot, director, "Early sign", EarlyModel(b, "Early sign", "Business sign", EarlyShapes.Sign));
            Early(b, plot, director, "Early reception", EarlyModel(b, "Early reception", "Reception", EarlyShapes.Table), "Reception table");
            // Inside the group of the usual roof, so the camera hides both in the same way.
            Early(b, plot, director, "Early roof", EarlyModel(b, "Early roof", "Reception roof", EarlyShapes.PalmRoof), "Reception roof model");

            BuildEarlyStreet(b, plot, director);

            GameObject wash = EarlyModel(b, "Early wash", "Storage", EarlyShapes.Wash);
            EarlyLooks look = Early(b, plot, director, "Early wash", wash, "Washing machine", "Washing machine ring", "Washing machine cloth 1", "Washing machine cloth 2");
            Transform storage = Of(b.Find("Storage"));
            if (wash == null || storage == null) return;
            GameObject suds = b.Ensure("Early wash suds", storage,
                () =>
                {
                    var place = new GameObject();
                    var spin = new SerializedObject(place.AddComponent<Spin>());
                    spin.FindProperty("degreesPerSecond").floatValue = 110f; // By hand, so much slower than a machine.
                    spin.ApplyModifiedPropertiesWithoutUndo();
                    return place;
                },
                item =>
                {
                    item.transform.localPosition = new Vector3(0.3f, 0.25f, -0.12f);
                    item.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // Its Z points up, and Spin turns around that.
                });
            if (suds == null) return;
            b.Model("Early wash suds model", suds.transform, Vector3.zero, SolidShape.Load("Early suds", EarlyShapes.Suds), new[] { HouseColours() }, false);
            b.Connect(look, "early", wash, suds);
            b.Connect(look, "washing", suds.GetComponent<Spin>());
        }

        /// <summary>The owner's own things, the lamps of the street and what stands beside the hotel. After all of those are there.</summary>
        private static void BuildEarlyThings(SceneBuilder b, HotelDirector director)
        {
            Transform plot = Of(b.Find("Plot"));
            Early(b, plot, director, "Early house", EarlyModel(b, "Early house", "Pak RT house", EarlyShapes.House), "House model");

            // These go around the usual things, so one switch is enough for all of them.
            GameObject poles = b.Model("Early poles model", Of(b.Find("Kampung")), Vector3.zero, SolidShape.Load("Early poles", EarlyShapes.PolesAndLamps), new[] { HouseColours() }, false);
            Object[] models = new[]
            {
                EarlyModel(b, "Early warung", "Warung Bu Sri", EarlyShapes.WarungThings), EarlyModel(b, "Early rack", "Storage", EarlyShapes.Rack),
                EarlyModel(b, "Early spout", "Yard tap", EarlyShapes.Spout), EarlyModel(b, "Early cleaning", "Sari corner", EarlyShapes.Cleaning), poles
            }.Where(model => model != null).ToArray<Object>();
            if (models.Length == 0) return;
            var look = SceneBuilder.Need<EarlyLooks>(ObjectOf(b.Group("Early things look", plot)));
            b.Connect(look, "director", director);
            b.Connect(look, "early", models);
        }

        /// <summary>A road of earth with the rest of some old tar, which the village repairs for the first star. It hides the asphalt under it.</summary>
        private static void BuildEarlyStreet(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material colours = PictureColours("Street colours", StreetShapes.LoadColours());
            GameObject road = b.Model("Early street model", Of(b.Find("Street")), Vector3.zero, StreetShapes.Load("Early street", StreetShapes.EarlyGround), new[] { colours }, false);
            Early(b, plot, director, "Early street", road, "Asphalt", "Street ground model");
        }

        /// <summary>The old vehicles have the same places, sizes and colliders. The becak and the food cart are old enough.</summary>
        private static void BuildEarlyVehicles(SceneBuilder b, HotelDirector director)
        {
            void Old(string id, Mesh mesh)
            {
                GameObject vehicle = b.Find(id);
                if (vehicle == null) return;
                var look = SceneBuilder.Need<EarlyMesh>(vehicle);
                b.Connect(look, "director", director);
                b.Connect(look, "early", mesh);
            }
            Old("Passing motorbike", LivingShape.Load("Early passing motorbike", TrafficShapes.OldMotorbike));
            Old("Passing scooter", LivingShape.Load("Early passing bicycle", TrafficShapes.LoadedBicycle));
            Old("Passing car", LivingShape.Load("Early passing oplet", TrafficShapes.Oplet));
            Old("Delivery motorbike model", SolidShape.Load("Early motorbike delivery", () => VehicleShapes.OldMotorbike(true)));
            Old("Delivery truck model", SolidShape.Load("Early truck", VehicleShapes.OldTruck));
            Old("Delivery car model", SolidShape.Load("Early pickup", VehicleShapes.OldPickup));
        }

        /// <summary>Null if someone deleted the model or its place.</summary>
        private static GameObject EarlyModel(SceneBuilder b, string name, string place, System.Func<SolidShape> make) =>
            SolidModel(b, name + " model", Of(b.Find(place)), SolidShape.Load(name, make));

        /// <summary>The switch is on its own object, because the places themselves are off before Kamar 1 is built.</summary>
        private static EarlyLooks Early(SceneBuilder b, Transform plot, HotelDirector director, string name, GameObject model, params string[] usual)
        {
            if (model == null) return null;
            var look = SceneBuilder.Need<EarlyLooks>(ObjectOf(b.Group(name + " look", plot)));
            b.Connect(look, "director", director);
            b.Connect(look, "early", model);
            Object[] later = usual.Select(b.Find).Where(item => item != null).Select(item => (Object)item.GetComponent<Renderer>()).Where(item => item != null).ToArray();
            if (later.Length > 0) b.Connect(look, "later", later);
            return look;
        }
    }
}
