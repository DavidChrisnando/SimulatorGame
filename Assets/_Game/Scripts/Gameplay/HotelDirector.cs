using System;
using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Owns the game rules and runs everything that takes time, such as building.</summary>
    [DefaultExecutionOrder(-50)] // Game must exist before other scripts look for it.
    public sealed class HotelDirector : MonoBehaviour
    {
        [SerializeField] private EconomyConfig economy;
        [SerializeField] private TextAsset texts;

        public HotelGame Game { get; private set; }
        public GameTexts Texts { get; private set; }

        /// <summary>The player wants to talk to Pak RT. The screen shows the conversation.</summary>
        public event Action TalkToPakRtRequested;

        private void Awake()
        {
            Game = new HotelGame(economy.ToValues(), new System.Random().NextDouble);
            Texts = new GameTexts(texts.text);
        }

        public void TalkToPakRt() => TalkToPakRtRequested?.Invoke();

        public void Build(Room room)
        {
            if (Game.StartBuilding(room)) StartCoroutine(FinishBuildingLater(room));
        }

        private IEnumerator FinishBuildingLater(Room room)
        {
            yield return new WaitForSeconds(economy.buildSeconds);
            Game.FinishBuilding(room);
        }
    }
}
