using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    // The pages about money and supplies: ordering, the bank, advice, the history and receipts.
    public sealed partial class PhoneScreen
    {
        // One picture for each value of the list that is named, in the same order.
        private static readonly PhonePicture[] StockPictures = { PhonePicture.Sheet, PhonePicture.Soap, PhonePicture.Paper, PhonePicture.Food, PhonePicture.Drink }; // StockItem
        private static readonly PhonePicture[] DeliveryPictures = { PhonePicture.Courier, PhonePicture.Truck, PhonePicture.Express }; // The suppliers

        /// <summary>One row for each item, with what there is and what is coming. A tap opens the ways to have it delivered.</summary>
        private void AddStock()
        {
            if (!game.UsesStock)
            {
                rows.Add(new PhoneRow { Words = texts.Get("stock.locked"), Picture = PhonePicture.Storage });
                return;
            }
            if (orderedItem.HasValue)
            {
                AddDeliveries(orderedItem.Value);
                return;
            }
            var offers = new List<PhoneRow>();
            foreach (StockItem item in Enum.GetValues(typeof(StockItem)))
            {
                if (item == StockItem.Food && !game.HasBreakfastDisplay || item == StockItem.Drink && !game.HasCanopy) continue;
                PhoneRow row = StockRow(item);
                row.Value = texts.Get("stock.order");
                row.Tapped = () => OpenItem(item);
                offers.Add(row);
            }
            if (!game.HasBigStorage)
            {
                offers.Add(Offer(offers.Count, PhonePicture.Storage, texts.Get("storage.bigger", game.BigStorageSpace, 2 * game.MachineSize), game.StorageCost, game.CanBuyStorage, () => game.BuyStorage()));
            }
            if (game.OffersRegular)
            {
                // On top until the player has chosen, and out of the way afterwards.
                var regulars = Enumerable.Range(0, game.Stock.Suppliers.Count).Where(i => game.Stock.Suppliers[i].RewardsRegulars).Select(RegularOffer);
                offers.InsertRange(game.Stock.Regular < 0 ? 0 : offers.Count, regulars);
            }
            if (game.CanOrderAutomatically)
            {
                // The last row of the first page, so nobody has to look for it.
                offers.Insert(Math.Min(offers.Count, rowViews.Length - 1), new PhoneRow
                {
                    Words = texts.Get("auto.title") + "\n" + texts.Get("auto.about"),
                    Value = texts.Get(game.OrdersAutomatically ? "auto.on" : "auto.off"),
                    Picture = PhonePicture.Auto,
                    Tone = game.OrdersAutomatically ? PhoneTone.Good : PhoneTone.Plain,
                    Tapped = () =>
                    {
                        game.SetAutoOrder(!game.OrdersAutomatically);
                        ShowRows(PhonePage.Stock, firstRow);
                    }
                });
            }
            if (game.CanSpeedUp)
            {
                offers.Add(SpeedUpRow()); // At the end, so it never moves the other rows.
            }
            rowCount = offers.Count;
            rows.AddRange(offers.Skip(firstRow).Take(rowViews.Length));
        }

        private PhoneRow SpeedUpRow()
        {
            return new PhoneRow { Words = texts.Get("ad.speed_up", game.AdSpeedUpsLeft), Value = texts.Get("ad.watch"), Picture = PhonePicture.Ad, Tapped = () => ads.Show(SpeedUp) };
        }

        private void SpeedUp()
        {
            game.SpeedUp();
            chosenOrder = -1;
            ShowRows(PhonePage.Stock, 0);
        }

        private void OpenItem(StockItem item)
        {
            orderedItem = item;
            chosenOrder = -1;
            ShowRows(PhonePage.Stock, 0);
        }

        /// <summary>The fastest way first, which is also the dearest. The first tap chooses, and the second one pays.</summary>
        private void AddDeliveries(StockItem item)
        {
            rows.Add(StockRow(item));
            Stock stock = game.Stock;
            foreach (int supplier in Enumerable.Range(0, stock.Suppliers.Count).Where(i => stock.Suppliers[i].Sells(item)).OrderBy(i => stock.DueAt(i, game.Clock.Minute)))
            {
                string words = texts.Get("delivery.offer", texts.Get("delivery." + (supplier + 1)), stock.Suppliers[supplier].SizeOf(item), When(stock.DueAt(supplier, game.Clock.Minute)));
                PhoneRow row = Offer(supplier, DeliveryPictures[supplier], words, stock.OrderCost(item, supplier), game.CanOrder(item, supplier), () => game.OrderSupplies(item, supplier));
                if (!game.HasSpaceFor(item, supplier))
                {
                    row.Value = texts.Get("stock.full");
                    row.Tone = PhoneTone.Locked;
                }
                rows.Add(row);
            }
            if (game.CanSpeedUp) rows.Add(SpeedUpRow());
        }

        /// <summary>One item with its picture. The bar shows how full its shelf is, and the colour warns before it is gone.</summary>
        private PhoneRow StockRow(StockItem item)
        {
            string coming = ComingInWords(item);
            SupplyLevel level = game.LevelOf(item);
            return new PhoneRow
            {
                Words = texts.Get("stock.item." + ((int)item + 1)) + "\n" + texts.Get("stock.have", game.Stock.AmountOf(item)) + (coming == "" ? "" : "\n" + coming),
                Picture = StockPictures[(int)item],
                Tone = level == SupplyLevel.Empty ? PhoneTone.Bad : level == SupplyLevel.Low ? PhoneTone.Warn : PhoneTone.Plain,
                Meter = PartOf(game.Stock.AmountOf(item), game.StorageSpace)
            };
        }

        /// <summary>Empty while nothing is ordered.</summary>
        private string ComingInWords(StockItem item)
        {
            Stock stock = game.Stock;
            if (stock.Orders.Any(order => order.item == item && order.IsAtGate)) return texts.Get("stock.at_gate");
            SupplyOrder next = stock.Orders.Where(order => order.item == item && order.IsUnderway).OrderBy(order => order.dueAt).FirstOrDefault();
            return next == null ? "" : texts.Get("stock.coming", stock.OnTheWay(item), When(next.dueAt));
        }

        /// <summary>A moment today or tomorrow, such as "besok 10.00".</summary>
        private string When(long minute) => texts.Get(GameClock.DayOf(minute) == game.Clock.Day ? "stock.today" : "stock.tomorrow", GameClock.FormatTime(minute));

        private PhoneRow RegularOffer(int supplier)
        {
            const int afterOtherOffers = 100;
            int position = afterOtherOffers + supplier;
            SupplierValues seller = game.Stock.Suppliers[supplier];
            bool chosen = chosenOrder == position;
            string value = game.Stock.Regular == supplier ? texts.Get("regular.now")
                : !game.CanBecomeRegular(supplier) ? texts.Get("regular.later", game.RegularUntil)
                : texts.Get(chosen ? "regular.confirm" : "regular.choose");
            return new PhoneRow
            {
                Words = texts.Get("regular", texts.Get("supplier." + (supplier + 1))) + "\n"
                    + texts.Get("regular." + (supplier + 1), seller.regularDeliveryMinutes, Rupiah.Format(seller.regularPortionCost), seller.regularDiscountPercent),
                Value = value,
                Picture = PhonePicture.Supplier,
                Tone = game.Stock.Regular == supplier ? PhoneTone.Good : !game.CanBecomeRegular(supplier) ? PhoneTone.Locked : chosen ? PhoneTone.Ask : PhoneTone.Plain,
                Tapped = !game.CanBecomeRegular(supplier) ? (Action)null : () =>
                {
                    if (chosen) game.BecomeRegular(supplier);
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Stock, chosen ? 0 : firstRow);
                }
            };
        }

        private PhoneRow Offer(int position, PhonePicture picture, string words, long cost, bool canBuy, Action buy)
        {
            bool chosen = chosenOrder == position;
            return new PhoneRow
            {
                Words = words,
                Value = chosen ? texts.Get("stock.confirm", Rupiah.Format(cost)) : Rupiah.Format(cost),
                Picture = picture,
                Tone = chosen ? PhoneTone.Ask : PhoneTone.Plain,
                Tapped = !canBuy ? (Action)null : () =>
                {
                    if (chosen) buy();
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Stock, firstRow);
                }
            };
        }

        private void AddBank()
        {
            if (!game.HasBank)
            {
                rows.Add(new PhoneRow { Words = texts.Get("bank.locked", LevelGoal.BankLevel), Picture = PhonePicture.Savings, Tone = PhoneTone.Locked });
                return;
            }
            rows.Add(new PhoneRow { Words = texts.Get("bank.savings", Rupiah.Format(game.MostSavings)), Value = Rupiah.Format(game.Savings), Picture = PhonePicture.Savings, Tone = PhoneTone.Good, Meter = PartOf(game.Savings, game.MostSavings) });
            rows.Add(new PhoneRow { Words = texts.Get("bank.interest", game.InterestPercent), Value = "+" + Rupiah.Format(game.NextInterest), Picture = PhonePicture.Interest });
            rows.Add(BankRow("bank.deposit", PhonePicture.MoneyOut, "-" + Rupiah.Format(game.SavingsStep), game.CanDeposit, () => game.Deposit()));
            rows.Add(BankRow("bank.withdraw", PhonePicture.MoneyIn, "+" + Rupiah.Format(Math.Min(game.SavingsStep, game.Savings)), game.CanWithdraw, () => game.Withdraw(false)));
            rows.Add(BankRow("bank.withdraw_all", PhonePicture.MoneyIn, "+" + Rupiah.Format(game.Savings), game.CanWithdraw, () => game.Withdraw(true)));
        }

        private PhoneRow BankRow(string words, PhonePicture picture, string value, bool canTap, Action move)
        {
            return new PhoneRow
            {
                Words = texts.Get(words),
                Value = value,
                Picture = picture,
                Tone = canTap ? PhoneTone.Plain : PhoneTone.Locked,
                Tapped = !canTap ? (Action)null : () =>
                {
                    move();
                    ShowRows(PhonePage.Bank, 0);
                }
            };
        }

        /// <summary>Compares the first investments, using the guests of the last seven days.</summary>
        private void AddInvestments()
        {
            List<InvestmentAdvice> all = game.CompareInvestments().ToList();
            long best = all.Where(advice => !advice.IsOwned).Select(advice => advice.Gain).DefaultIfEmpty(0).Max();
            foreach (InvestmentAdvice advice in all)
            {
                string id = advice.Investment == Investment.Mattress ? "invest.mattress"
                    : advice.Investment == Investment.Breakfast ? "invest.breakfast"
                    : advice.Investment == Investment.Canopy ? "invest.canopy" : "invest.room";
                bool needsSite = advice.Investment == Investment.NextRoom && !game.HasSiteOf(game.Rooms[advice.RoomNumber - 1]);
                string withSite = needsSite && RoomPlan.Of(advice.RoomNumber).Floor > 0 ? "invest.room_floor" : "invest.room_land";
                string name = advice.IsOwned ? texts.Get(id + ".owned", advice.RoomNumber) : texts.Get(needsSite ? withSite : id, Rupiah.Format(advice.Cost), advice.RoomNumber);
                rows.Add(new PhoneRow
                {
                    Words = name + "\n" + texts.Get(id + ".why", Rupiah.Format(advice.GainEach), advice.Count),
                    Value = "+" + Rupiah.Format(advice.Gain),
                    Picture = advice.Investment == Investment.Mattress ? PhonePicture.Mattress : advice.Investment == Investment.Breakfast ? PhonePicture.BreakfastCase
                        : advice.Investment == Investment.Canopy ? PhonePicture.Canopy : PhonePicture.RoomBuilding,
                    Tone = !advice.IsOwned && best > 0 && advice.Gain == best ? PhoneTone.Good : PhoneTone.Plain // Green is what would bring most.
                });
            }
            rows.Add(new PhoneRow
            {
                Words = game.IsEventNear
                    ? texts.Get("event.note", texts.EventName(game.NextEventNumber), texts.DayName(game.NextEventDay), game.NextEventDay)
                    : texts.Get("invest.note", InvestmentAdvice.Days),
                Picture = game.IsEventNear ? PhonePicture.Calendar : PhonePicture.Chart,
                Tone = game.IsEventNear ? PhoneTone.Warn : PhoneTone.Plain
            });
        }

        private void AddHistory()
        {
            // The finance page is the first row, once there is something to add up.
            int extra = game.Stays.Count > 0 ? 1 : 0;
            IReadOnlyList<Transaction> all = game.Wallet.Transactions;
            rowCount = all.Count + extra;
            int end = Math.Min(rowCount, firstRow + rowViews.Length);
            for (int i = firstRow; i < end; i++)
            {
                if (i < extra)
                {
                    rows.Add(new PhoneRow
                    {
                        Words = texts.Get("finance.open"),
                        Value = Signed(game.LastDays(DaysInWeek).Profit),
                        Picture = PhonePicture.Chart,
                        Tapped = () => ShowRows(PhonePage.Finance, 0)
                    });
                    continue;
                }
                Transaction item = all[rowCount - 1 - i];
                Stay stay = StayOf(item.stayNumber);
                // A guest who was moved belongs to the new room, just as on the receipt.
                string what = texts.Get(NameOf(item.kind), stay == null ? item.roomNumber : stay.roomNumber);
                rows.Add(new PhoneRow
                {
                    Words = (stay == null ? what : what + ", " + texts.GuestName(stay.guestNumber)) + "\n" + texts.DayAndTime(item.minute),
                    Value = Signed(item.amount),
                    Picture = PictureOf(item),
                    Tapped = stay == null ? (Action)null : () => ShowReceipt(stay)
                });
            }
        }

        /// <summary>First the week in five rows, and on the next page what is behind them.</summary>
        private void AddFinance()
        {
            DaySummary week = game.LastDays(DaysInWeek);
            int taxDay = game.NextTaxDay;
            var all = new List<PhoneRow>
            {
                new PhoneRow { Words = texts.Get("finance.profit"), Value = Signed(week.Profit), Picture = PhonePicture.Chart, Tone = week.Profit < 0 ? PhoneTone.Bad : PhoneTone.Good },
                new PhoneRow { Words = texts.Get("finance.income"), Value = Signed(week.Income), Picture = PhonePicture.MoneyIn },
                new PhoneRow { Words = game.DailyWages > 0 ? texts.Get("finance.wages", Rupiah.Format(game.DailyWages)) : texts.Get("finance.no_wages"), Value = Signed(-week.WageCost), Picture = PhonePicture.Wage },
                new PhoneRow { Words = texts.Get("finance.other"), Value = Signed(-week.OtherCosts), Picture = PhonePicture.MoneyOut },
                taxDay == 0 ? new PhoneRow { Words = texts.Get("finance.no_tax"), Picture = PhonePicture.Tax }
                    : new PhoneRow { Words = texts.Get("finance.tax", texts.DayName(taxDay), taxDay), Value = Signed(-game.ExpectedTax), Picture = PhonePicture.Tax },
                new PhoneRow { Words = texts.Get("finance.food"), Value = Signed(-week.FoodCost), Picture = PhonePicture.Food },
                new PhoneRow { Words = texts.Get("finance.supplies"), Value = Signed(-week.SupplyCost), Picture = PhonePicture.Storage },
                new PhoneRow { Words = texts.Get("finance.repairs"), Value = Signed(-week.RepairCost), Picture = PhonePicture.Wrench },
                new PhoneRow { Words = texts.Get("finance.tax_paid"), Value = Signed(-week.TaxCost), Picture = PhonePicture.Tax },
                new PhoneRow { Words = texts.Get("finance.purchases"), Value = Signed(-week.Purchases), Picture = PhonePicture.RoomBuilding }
            };
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowViews.Length));
        }

        private static PhonePicture PictureOf(Transaction item)
        {
            switch (item.kind)
            {
                case TransactionKind.Land:
                case TransactionKind.WestLand:
                case TransactionKind.OldInstalment: return PhonePicture.Land;
                case TransactionKind.Upstairs: return PhonePicture.Upstairs;
                case TransactionKind.BuildRoom: return PhonePicture.RoomBuilding;
                case TransactionKind.Mattress: return PhonePicture.Mattress;
                case TransactionKind.Bed: return PhonePicture.SpringBed;
                case TransactionKind.Fan: return PhonePicture.Fan;
                case TransactionKind.Ac: return PhonePicture.Ac;
                case TransactionKind.Bathroom: return PhonePicture.Bathroom;
                case TransactionKind.RoomPayment: return PhonePicture.Guests;
                case TransactionKind.Tip:
                case TransactionKind.FamilyHelp: return PhonePicture.Gift;
                case TransactionKind.BreakfastDisplay: return PhonePicture.BreakfastCase;
                case TransactionKind.BreakfastSales:
                case TransactionKind.BreakfastFood: return PhonePicture.Food;
                case TransactionKind.Canopy: return PhonePicture.Canopy;
                case TransactionKind.DrinkSales:
                case TransactionKind.DrinkCost: return PhonePicture.Drink;
                case TransactionKind.Supplies: return PhonePicture.Truck;
                case TransactionKind.Storage: return PhonePicture.Storage;
                case TransactionKind.BankDeposit:
                case TransactionKind.BankWithdrawal: return PhonePicture.Savings;
                case TransactionKind.BankInterest: return PhonePicture.Interest;
                case TransactionKind.Tax: return PhonePicture.Tax;
                case TransactionKind.AdBonus: return PhonePicture.Ad;
                case TransactionKind.Technician: return PhonePicture.Wrench;
                case TransactionKind.Wage:
                case TransactionKind.ReceptionistWage:
                case TransactionKind.TechnicianWage: return PhonePicture.Wage;
                case TransactionKind.Utilities: return PhonePicture.Lights;
                case TransactionKind.Refund: return PhonePicture.Unhappy;
                case TransactionKind.Decoration: return PhonePicture.Paint;
                case TransactionKind.Furniture: return PhonePicture.Wardrobe;
                case TransactionKind.Restaurant: return PhonePicture.Restaurant;
                case TransactionKind.MealSales:
                case TransactionKind.MealCost: return PhonePicture.Cooking;
                default: return item.amount < 0 ? PhonePicture.MoneyOut : PhonePicture.MoneyIn;
            }
        }

        private static string NameOf(TransactionKind kind)
        {
            switch (kind)
            {
                case TransactionKind.OpeningBalance: return "history.opening";
                case TransactionKind.Land: return "history.land";
                case TransactionKind.WestLand: return "history.more_land";
                case TransactionKind.Upstairs: return "history.upstairs";
                case TransactionKind.OldInstalment: return "history.instalment";
                case TransactionKind.BuildRoom: return "history.build";
                case TransactionKind.Mattress: return "history.mattress";
                case TransactionKind.RoomPayment: return "history.room";
                case TransactionKind.Tip: return "history.tip";
                case TransactionKind.BreakfastDisplay: return "history.breakfast_display";
                case TransactionKind.BreakfastSales: return "history.breakfast_sales";
                case TransactionKind.BreakfastFood: return "history.breakfast_food";
                case TransactionKind.Canopy: return "history.canopy";
                case TransactionKind.DrinkSales: return "history.drink_sales";
                case TransactionKind.DrinkCost: return "history.drink_cost";
                case TransactionKind.Supplies: return "history.supplies";
                case TransactionKind.Storage: return "history.storage";
                case TransactionKind.BankDeposit: return "history.bank_deposit";
                case TransactionKind.BankWithdrawal: return "history.bank_withdrawal";
                case TransactionKind.Tax: return "history.tax";
                case TransactionKind.AdBonus: return "history.ad_bonus";
                case TransactionKind.BankInterest: return "history.bank_interest";
                case TransactionKind.Fan: return "history.fan";
                case TransactionKind.Bathroom: return "history.bathroom";
                case TransactionKind.Bed: return "history.bed";
                case TransactionKind.Ac: return "history.ac";
                case TransactionKind.WarungJob: return "history.warung_job";
                case TransactionKind.Technician: return "history.technician";
                case TransactionKind.Wage: return "history.wage";
                case TransactionKind.ReceptionistWage: return "history.wage_receptionist";
                case TransactionKind.Utilities: return "history.utilities";
                case TransactionKind.Refund: return "history.refund";
                case TransactionKind.Decoration: return "history.decoration";
                case TransactionKind.Furniture: return "history.furniture";
                case TransactionKind.Restaurant: return "history.restaurant";
                case TransactionKind.MealSales: return "history.meal_sales";
                case TransactionKind.MealCost: return "history.meal_cost";
                case TransactionKind.TechnicianWage: return "history.wage_technician";
                case TransactionKind.FamilyHelp: return "history.family_help";
                case TransactionKind.TestMoney: return "history.test";
                default: return "history.other";
            }
        }

        private void ShowReceipt(Stay stay)
        {
            pageBeforeReceipt = page;
            page = PhonePage.Receipt;
            ShowPanel();
            appIcon.Show(PhonePage.History);
            title.text = texts.Get("receipt.title", stay.ReceiptNumber);
            foreach (PhoneRowView row in rowViews) row.Hide();
            map.gameObject.SetActive(false);
            newerButton.gameObject.SetActive(false);
            olderButton.gameObject.SetActive(false);

            var words = new List<string>();
            var amounts = new List<string>();
            void Line(string id, string value)
            {
                words.Add(texts.Get(id));
                amounts.Add(value);
            }

            Line("receipt.guest", texts.GuestName(stay.guestNumber));
            Line("receipt.room", stay.roomNumber.ToString());
            Line("receipt.in", texts.DayAndTime(stay.arrivedAt));
            Line("receipt.out", stay.HasLeft ? texts.DayAndTime(stay.leftAt) : texts.Get("receipt.still_here"));
            Line("receipt.length." + ((int)stay.length + 1), Rupiah.Format(stay.roomPrice));
            if (stay.priceChange < 0) Line("receipt.discount", Rupiah.Format(stay.priceChange));
            if (stay.priceChange > 0) Line("receipt.extra", Rupiah.Format(stay.priceChange));
            Line("receipt.total", Rupiah.Format(stay.Total));
            if (stay.tip > 0) Line("receipt.tip", Rupiah.Format(stay.tip));
            Line("receipt.due", Rupiah.Format(0));
            Line("receipt.paid", texts.DayAndTime(stay.paidAt));
            receiptWords.text = string.Join("\n", words);
            receiptValues.text = string.Join("\n", amounts);
        }

        private Stay StayOf(int number) => number == 0 ? null : game.Stays.FirstOrDefault(stay => stay.number == number);

        private static string Signed(long amount) => (amount > 0 ? "+" : "") + Rupiah.Format(amount);
    }
}
