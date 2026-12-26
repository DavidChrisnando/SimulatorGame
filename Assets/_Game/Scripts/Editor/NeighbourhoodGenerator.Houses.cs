using HotelJuragan.Gameplay;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The models of the neighbours' houses, the food cart, the roof at the reception and the vehicles. The boxes that stop people stay
    /// where they were, but invisible, and the other old shapes go away.
    /// </summary>
    public static partial class NeighbourhoodGenerator
    {
        private static void HouseLooks(SceneBuilder b, Transform house)
        {
            if (StandingModel(b, "House model", house, SolidShape.Load("House", HouseShapes.House), FarShadow) == null) return;
            HideShapes(b, "House walls", "House roof", "House roof top");
            RetireAll(b, "House door", "House window");
        }

        private static void WarungLooks(SceneBuilder b, Transform warung)
        {
            if (StandingModel(b, "Warung model", warung, SolidShape.Load("Warung", HouseShapes.Warung), FarShadow) == null) return;
            HideShapes(b, "Warung walls", "Warung roof", "Warung counter");
        }

        /// <summary>The roof is apart from the cart, because it can hide together with its board.</summary>
        private static void CartLooks(SceneBuilder b, Transform cart, Transform roof)
        {
            if (StandingModel(b, "Restaurant cart model", cart, SolidShape.Load("Food cart", HouseShapes.Cart), NearShadow) != null)
            {
                HideShapes(b, "Restaurant counter");
                RetireAll(b, "Restaurant counter top", "Restaurant pot", "Restaurant post west", "Restaurant post east");
                for (int i = 1; i <= 4; i++) RetireAll(b, "Restaurant plate " + i, "Restaurant food " + i);
            }
            if (StandingModel(b, "Restaurant roof model", roof, SolidShape.Load("Food cart roof", HouseShapes.CartRoof), NearShadow) == null) return;
            for (int i = 1; i <= 6; i++) b.Retire("Restaurant roof stripe " + i);
        }

        /// <summary>Keeps the rain off the receptionist. The camera hides it while the owner is behind it.</summary>
        private static void ReceptionRoof(SceneBuilder b, Transform reception)
        {
            Transform roof = b.Group("Reception roof", reception);
            if (roof == null) return;
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(roof));
            SolidModel(b, "Reception roof model", roof, SolidShape.Load("Reception roof", HouseShapes.ReceptionRoof));
            // Only so that the camera notices it. It is high above everybody.
            Solid(b, "Reception roof cover", roof, new Vector3(0f, 2.7f, 0.81f), new Vector3(2.5f, 0.06f, 0.98f), new Vector3(11.5f, 0f, 0f));
        }

        private static readonly (string name, Tone body, Tone dark)[] VehicleColours =
        {
            ("red", Tone.Red, Tone.RedDark), ("white", Tone.White, Tone.Red), ("blue", Tone.Teal, Tone.TealDark)
        };

        private static void ParkedCar(SceneBuilder b, Transform car, string id, int colour)
        {
            (string name, Tone body, Tone dark) = VehicleColours[colour];
            if (StandingModel(b, id + " model", car, SolidShape.Load("Car " + name, () => VehicleShapes.Car(body, dark, body)), NearShadow) != null) RetireVehicle(b, id);
        }

        private static void ParkedMotorbike(SceneBuilder b, Transform bike, string id, int colour)
        {
            (string name, Tone body, Tone dark) = VehicleColours[colour];
            if (StandingModel(b, id + " model", bike, SolidShape.Load("Motorbike " + name, () => VehicleShapes.Motorbike(body, dark, false)), NearShadow) != null) RetireMotorbike(b, id);
        }

        private static void DeliveryTruck(SceneBuilder b, Transform truck)
        {
            if (SolidModel(b, "Delivery truck model", truck, SolidShape.Load("Truck", VehicleShapes.Truck)) != null) RetireVehicle(b, "Delivery truck");
        }

        private static void DeliveryCar(SceneBuilder b, Transform car)
        {
            if (SolidModel(b, "Delivery car model", car, SolidShape.Load("Car delivery", () => VehicleShapes.Car(Tone.White, Tone.Orange, Tone.Orange))) != null) RetireVehicle(b, "Delivery car");
        }

        private static void DeliveryMotorbike(SceneBuilder b, Transform bike)
        {
            if (SolidModel(b, "Delivery motorbike model", bike, SolidShape.Load("Motorbike delivery", () => VehicleShapes.Motorbike(Tone.Red, Tone.RedDark, true))) != null) RetireMotorbike(b, "Delivery motorbike");
        }

        private static void RetireVehicle(SceneBuilder b, string id)
        {
            RetireAll(b, id + " load", id + " cab", id + " window", id + " side windows");
            for (int i = 1; i <= 4; i++) b.Retire($"{id} wheel {i}");
        }

        private static void RetireMotorbike(SceneBuilder b, string id)
        {
            RetireAll(b, id + " front wheel", id + " back wheel", id + " body", id + " handlebar", id + " box");
        }

        private static void RetireAll(SceneBuilder b, params string[] ids)
        {
            foreach (string id in ids) b.Retire(id);
        }

        /// <summary>A model in the middle of this part of the scene, or null if someone deleted either of them.</summary>
        private static GameObject SolidModel(SceneBuilder b, string id, Transform parent, Mesh mesh)
        {
            return parent == null ? null : b.Model(id, parent, Vector3.zero, mesh, new[] { HouseColours() });
        }

        /// <summary>The picture with all colours. The soft marks also let roofs and cars look wet in the rain.</summary>
        private static Material HouseColours()
        {
            Material material = PictureColours("House colours", SolidShape.LoadColours());
            if (material.HasProperty("_SurfaceMap") && material.GetTexture("_SurfaceMap") == null) // UseCozyLight adds the marks after this.
            {
                material.SetVector("_SurfaceAmount", new Vector4(0.06f, 0f, 0.07f, 0f));
                material.SetFloat("_SurfaceWaves", 0.03f);
            }
            return material;
        }
    }
}
