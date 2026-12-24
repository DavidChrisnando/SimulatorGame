using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    // The part of the rules about the storage, the suppliers and the laundry.
    public sealed partial class HotelGame
    {
        /// <summary>The machine is done. Gives the number of clean sheets.</summary>
        public event Action<int> LaundryDone;

        /// <summary>Sari filled the machine before she went home.</summary>
        public event Action CleanerWashed;

        /// <summary>Boxes stand at the gate. Gives the supplier who brought them.</summary>
        public event Action<int> SuppliesDelivered;

        public Laundry Laundry { get; }
        public bool HasBigStorage { get; private set; }

        /// <summary>False during the first stays, when cleaning needs nothing.</summary>
        public bool UsesStock => stays.Count >= values.StaysBeforeStock;

        /// <summary>True during the stay after which cleaning needs sheets and soap for the first time.</summary>
        public bool HasJustStartedStock => stays.Count == values.StaysBeforeStock;

        /// <summary>Sheets come back from the laundry, so all of them count and not only the clean ones.</summary>
        public int SheetsOwned => Stock.AmountOf(StockItem.Sheet) + sheetsInHands + Laundry.Dirty + Laundry.InMachine;

        private int Owned(StockItem item) => item == StockItem.Sheet ? SheetsOwned : Stock.AmountOf(item);

        /// <summary>True if sheets or soap are nearly gone and no more is on the way.</summary>
        public bool IsStockLow =>
            UsesStock && (Owned(StockItem.Sheet) + Stock.OnTheWay(StockItem.Sheet) <= 1 || Owned(StockItem.Soap) + Stock.OnTheWay(StockItem.Soap) <= 1);

        /// <summary>Enough for every room once more, or not. Sheets that are in the wash don't count, because nobody can use them now.</summary>
        public SupplyLevel LevelOf(StockItem item)
        {
            int amount = Stock.AmountOf(item);
            return amount == 0 ? SupplyLevel.Empty : amount <= Math.Max(FewSupplies, BuiltRooms) ? SupplyLevel.Low : SupplyLevel.Enough;
        }

        private const int FewSupplies = 2;

        /// <summary>
        /// What the player should order now, the emptiest first. Sheets in the wash still belong to the hotel, and nothing
        /// is named that is already on the way or that orders itself.
        /// </summary>
        public List<StockItem> ItemsToOrder()
        {
            var items = new List<StockItem>();
            if (!UsesStock || OrdersAutomatically) return items;
            foreach (StockItem item in Enum.GetValues(typeof(StockItem)))
            {
                if (item == StockItem.Food && !HasBreakfastDisplay || item == StockItem.Drink && !HasCanopy) continue;
                int enough = item == StockItem.Sheet ? BuiltRooms : FewSupplies;
                if (Owned(item) <= enough && Stock.OnTheWay(item) == 0) items.Add(item);
            }
            items.Sort((one, other) => Owned(one) != Owned(other) ? Owned(one).CompareTo(Owned(other)) : one.CompareTo(other));
            return items;
        }

        /// <summary>How many the hotel has of this, also in the wash.</summary>
        public int AmountOwned(StockItem item) => Owned(item);

        /// <summary>The most of each item that fits in the storage.</summary>
        public int StorageSpace => HasBigStorage ? values.BigStorage : values.SmallStorage;

        public int BigStorageSpace => values.BigStorage;

        public bool HasSpaceFor(StockItem item, int supplier)
        {
            return Owned(item) + Stock.OnTheWay(item) + Stock.Suppliers[supplier].SizeOf(item) <= StorageSpace;
        }

        public long StorageCost => values.StorageCost;
        public bool CanBuyStorage => UsesStock && !HasBigStorage && Wallet.Balance >= values.StorageCost;

        /// <summary>More space for everything, and a larger machine.</summary>
        public bool BuyStorage()
        {
            if (!CanBuyStorage || !Wallet.TrySpend(values.StorageCost, TransactionKind.Storage)) return false;
            HasBigStorage = true;
            return Done();
        }

        public bool CanOrder(StockItem item, int supplier)
        {
            return UsesStock && supplier >= 0 && supplier < Stock.Suppliers.Count
                && Stock.Suppliers[supplier].Sells(item) && HasSpaceFor(item, supplier)
                && Wallet.Balance >= Stock.OrderCost(item, supplier);
        }

        /// <summary>Pays for one order now. It arrives later.</summary>
        public bool OrderSupplies(StockItem item, int supplier)
        {
            if (!CanOrder(item, supplier)) return false;
            if (!Wallet.TrySpend(Stock.OrderCost(item, supplier), TransactionKind.Supplies)) return false;
            Stock.Add(item, supplier, Clock.Minute);
            return Done();
        }

        // Being a regular customer of one supplier

        public bool OffersRegular => UsesStock && Level >= LevelGoal.RegularLevel;

        /// <summary>The first day on which the player may choose another supplier.</summary>
        public int RegularUntil => Stock.Regular < 0 ? Clock.Day : Stock.RegularSince + values.DaysAsRegular;

        public bool CanBecomeRegular(int supplier)
        {
            return OffersRegular && supplier >= 0 && supplier < Stock.Suppliers.Count && Stock.Suppliers[supplier].RewardsRegulars && supplier != Stock.Regular && Clock.Day >= RegularUntil;
        }

        /// <summary>It costs nothing, but there can be only one, and it lasts a week. Orders on the way don't change.</summary>
        public bool BecomeRegular(int supplier)
        {
            if (!CanBecomeRegular(supplier)) return false;
            Stock.BecomeRegular(supplier, Clock.Day);
            return Done();
        }

        private void ReceiveSupplies()
        {
            var delivered = Stock.Deliver(Clock.Minute);
            // Boxes that nobody fetches come in by themselves after a while, so nothing gets stuck.
            if (delivered.Count > 0 && values.MinutesToFetchBoxes > 0)
            {
                Done();
                SuppliesDelivered?.Invoke(delivered[0].supplier);
            }
            PutAway(Stock.TakeIn(Clock.Minute, values.MinutesToFetchBoxes));
        }

        /// <summary>The owner carries the boxes from the gate into the storage.</summary>
        public bool FetchBoxes()
        {
            if (!Stock.HasBoxesAtGate) return false;
            PutAway(Stock.TakeIn(Clock.Minute, 0));
            return true;
        }

        private void PutAway(List<SupplyOrder> boxes)
        {
            foreach (SupplyOrder order in boxes)
            {
                SuppliesArrived?.Invoke(order);
                Done();
            }
        }

        // The laundry

        private Job WashingJob => jobs.Find(job => job.kind == JobKind.Laundry);

        /// <summary>The most sheets in one load.</summary>
        public int MachineSize => HasBigStorage ? values.SheetsPerWash * 2 : values.SheetsPerWash;

        /// <summary>One load takes one soap, at the start.</summary>
        public bool HasSoapToWash => Stock.AmountOf(StockItem.Soap) > 0 || (WashingJob?.hasSet ?? false);
        public bool CanWash => Laundry.Dirty > 0 && !Laundry.IsRunning && HasSoapToWash;

        /// <summary>True when washing is the best thing to do: there is no clean sheet left, or the player never did it.</summary>
        public bool ShouldWash => CanWash && (Stock.AmountOf(StockItem.Sheet) == 0 || (Laundry.LoadsWashed == 0 && Laundry.Dirty >= 2));

        public double WashingProgress => WashingJob?.done ?? 0;
        public double WashingSecondsLeft => (1.0 - WashingProgress) * WashingSeconds;
        private double WashingSeconds => SecondsAtLevel(JobKind.Laundry, SkillLevel(Worker.Owner, Skill.Laundry));

        /// <summary>The owner starts or continues to load the machine.</summary>
        public bool StartWashing()
        {
            if (!CanWash || IsOwnerWashing) return false;
            TakeWashingJob();
            return Done();
        }

        /// <summary>At the last level the player may skip the sorting.</summary>
        public bool CanSortQuickly => SkillLevel(Worker.Owner, Skill.Laundry) >= LastSkillLevel;

        /// <summary>Loads the machine with the mini-game. The result is the same as loading it normally.</summary>
        public bool LoadMachineNow()
        {
            if (!CanWash) return false;
            Job job = TakeWashingJob();
            job.Work(1, 0);
            FinishWashing(job);
            return true;
        }

        private Job TakeWashingJob()
        {
            Job job = StartAwayFromRooms(JobKind.Laundry);
            if (!job.hasSet) job.hasSet = Stock.UseUpTo(StockItem.Soap, 1) == 1;
            return job;
        }

        private void FinishWashing(Job job)
        {
            jobs.Remove(job);
            Laundry.Start(MachineSize, Clock.Minute);
            Learn(job);
            Done();
        }

        /// <summary>Sari does this at the end of her day, if the player didn't start it already.</summary>
        private bool WashForTheNight()
        {
            if (WashingJob != null || !CanWash) return false;
            Stock.UseUpTo(StockItem.Soap, 1);
            Laundry.Start(MachineSize, Clock.Minute);
            return true;
        }

        private void EmptyTheMachine()
        {
            int clean = Laundry.TakeOut(Clock.Minute);
            if (clean == 0) return;
            Stock.Put(StockItem.Sheet, clean);
            LaundryDone?.Invoke(clean);
            Done();
        }
    }
}
