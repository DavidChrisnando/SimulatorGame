using System;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Recordings that replace the sounds calculated by SoundMaker. Drag a clip into the list and choose what it is for.
    /// What isn't in the list keeps its calculated sound. Write the source of every recording in docs/ASSETS.md.
    /// </summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Sound Set")]
    public sealed class SoundSet : ScriptableObject
    {
        [Serializable]
        public struct Recording
        {
            public SoundKind kind;
            public AudioClip clip;
        }

        [SerializeField] private Recording[] recordings = new Recording[0];

        /// <summary>The recording for this sound, or null if it is calculated.</summary>
        public AudioClip Find(SoundKind kind)
        {
            foreach (Recording recording in recordings) if (recording.kind == kind && recording.clip != null) return recording.clip;
            return null;
        }
    }
}
