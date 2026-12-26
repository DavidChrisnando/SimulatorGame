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
