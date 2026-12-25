using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>The apps on the owner's phone. Saved games store these as numbers, so add new ones only at the end.</summary>
    public enum PhoneApp { Money, Reviews, Missed, Advice, Level, Team, Prices, Stock, Bank }

    // The part of the rules about the phone. A new owner starts with two apps, and each other one comes when it has something to show.
    public sealed partial class HotelGame
    {
        private const int StaysBeforeAdvice = 3;

        private readonly List<PhoneApp> apps = new List<PhoneApp>();
        private readonly List<PhoneApp> unseenApps = new List<PhoneApp>();

        /// <summary>An app appears on the phone. It never goes away again.</summary>
        public event Action<PhoneApp> AppAdded;

        /// <summary>The apps on the phone, in the order in which they came.</summary>
        public IReadOnlyList<PhoneApp> Apps => apps;

        /// <summary>True until the player opens this app for the first time.</summary>
        public bool IsNewApp(PhoneApp app) => unseenApps.Contains(app);

        public bool HasNewApp => unseenApps.Count > 0;

        public void SeeApp(PhoneApp app)
        {
            if (unseenApps.Remove(app)) Done();
        }

        private bool HasUseFor(PhoneApp app)
        {
            switch (app)
            {
                case PhoneApp.Reviews: return stays.Any(stay => stay.stars > 0);
                case PhoneApp.Missed: return missed.Count > 0;
                case PhoneApp.Advice: return stays.Count >= StaysBeforeAdvice;
                case PhoneApp.Team: return HasTeam || skills[(int)Worker.Owner].xp.Any(xp => xp > 0);
                case PhoneApp.Prices: return HadPayingGuest;
                case PhoneApp.Stock: return UsesStock;
                case PhoneApp.Bank: return HasBank;
                default: return true;
            }
        }

        private void AddApps()
        {
            foreach (PhoneApp app in Enum.GetValues(typeof(PhoneApp)))
            {
                if (apps.Contains(app) || !HasUseFor(app)) continue;
                apps.Add(app);
                unseenApps.Add(app);
                AppAdded?.Invoke(app);
            }
        }

        /// <summary>Nothing disappears from an older save: it had every app, and only the shop and the bank could still be closed.</summary>
        private void StartApps(SaveData save)
        {
            bool isOlder = save != null && (save.apps == null || save.apps.Count == 0);
            if (save != null && !isOlder)
            {
                apps.AddRange(save.apps.Where(app => Enum.IsDefined(typeof(PhoneApp), app)).Distinct());
                if (save.unseenApps != null) unseenApps.AddRange(save.unseenApps.Where(apps.Contains).Distinct());
                return;
            }
            foreach (PhoneApp app in Enum.GetValues(typeof(PhoneApp)))
            {
                if (HasUseFor(app) || isOlder && app != PhoneApp.Stock && app != PhoneApp.Bank) apps.Add(app);
            }
        }

        private void SaveApps(SaveData save)
        {
            save.apps.AddRange(apps);
            save.unseenApps.AddRange(unseenApps);
        }
    }
}
