using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Works out where guests can walk when the game starts and after something is built.
    /// Because of this, moving a wall or a bed never needs a separate "bake" step in the Editor.
    /// </summary>
    [DefaultExecutionOrder(-100)] // The walkable area must exist before any guest appears.
    public sealed class RuntimeNavMesh : MonoBehaviour
    {
        [SerializeField] private Vector3 areaSize = new Vector3(42f, 10f, 40f);
        [SerializeField] private float guestRadius = 0.3f;
        [SerializeField] private float guestHeight = 1.8f;
        [Tooltip("Things that move, such as the owner. Guests walk as if they are not there.")]
        [SerializeField] private Transform[] ignored;

        private NavMeshData data;
        private NavMeshDataInstance instance;

        private Bounds Area => new Bounds(transform.position, areaSize);

        private void Awake()
        {
            data = NavMeshBuilder.BuildNavMeshData(Settings(), Obstacles(), Area, Vector3.zero, Quaternion.identity);
            instance = NavMesh.AddNavMeshData(data);
        }

        private void OnDestroy()
        {
            instance.Remove();
        }

        /// <summary>Call this after something solid appears or disappears. Guests keep walking meanwhile.</summary>
        public void Refresh()
        {
            NavMeshBuilder.UpdateNavMeshData(data, Settings(), Obstacles(), Area);
        }

        private NavMeshBuildSettings Settings()
        {
            NavMeshBuildSettings settings = NavMesh.GetSettingsByIndex(0);
            settings.agentRadius = guestRadius;
            settings.agentHeight = guestHeight; // Unity's default of 2 m is too tall for our doorways.
            settings.agentClimb = 0.3f; // Lower than a bed, so guests walk around furniture.
            return settings;
        }

        private List<NavMeshBuildSource> Obstacles()
        {
            var markups = new List<NavMeshBuildMarkup>();
            foreach (Transform item in ignored)
            {
                if (item != null) markups.Add(new NavMeshBuildMarkup { root = item, ignoreFromBuild = true });
            }
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(Area, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);
            // The bathroom is closed for the owner while a guest is in it, and that guest has to come out again.
            sources.RemoveAll(source => source.component != null && source.component.name == BathroomFixtures.ClosedDoorName);
            return sources;
        }
    }
}
