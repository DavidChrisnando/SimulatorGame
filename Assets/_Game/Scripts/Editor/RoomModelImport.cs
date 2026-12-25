using UnityEditor;

namespace HotelJuragan.EditorTools
{
    /// <summary>Lets the game read the fixed parts of a room, so JoinedParts can join them with the walls.</summary>
    public sealed class RoomModelImport : AssetPostprocessor
    {
        private void OnPreprocessModel()
        {
            if (assetPath.StartsWith("Assets/_Game/Art/Rooms/Room_")) ((ModelImporter)assetImporter).isReadable = true;
        }
    }
}
