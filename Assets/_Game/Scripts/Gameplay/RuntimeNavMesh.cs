using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Works out where guests can walk each time the game starts. Because of this,
    /// moving a wall or a bed never needs a separate "bake" step in the Editor.
    /// </summary>
    [DefaultExecutionOrder(-100)] // The walkable area must exist before any guest appears.
    public sealed class RuntimeNavMesh : MonoBehaviour
    {
        [SerializeField] private Vector3 areaSize = new Vector3(40f, 10f, 40f);
        [SerializeField] private float guestRadius = 0.3f;
        [SerializeField] private float guestHeight = 1.8f;
        [Tooltip("Things that move, or that guests can pass through, such as doors and people.")]
        [SerializeField] private Transform[] ignored;

        private NavMeshDataInstance instance;

        private void Awake()
        {
            var markups = new List<NavMeshBuildMarkup>();
            foreach (Transform item in ignored)
            {
                if (item != null) markups.Add(new NavMeshBuildMarkup { root = item, ignoreFromBuild = true });
            }

            var area = new Bounds(transform.position, areaSize);
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(area, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByIndex(0);
            settings.agentRadius = guestRadius;
            settings.agentHeight = guestHeight; // Unity's default of 2 m is too tall for our doorways.
            settings.agentClimb = 0.3f; // Lower than a bed, so guests walk around furniture.
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, area, Vector3.zero, Quaternion.identity);
            instance = NavMesh.AddNavMeshData(data);
        }

        private void OnDestroy()
        {
            instance.Remove();
        }
    }
}
