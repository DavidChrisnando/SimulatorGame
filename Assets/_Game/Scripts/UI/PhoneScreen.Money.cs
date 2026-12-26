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
        /// <summary>One row for each item, with what there is and what is coming. A tap opens the ways to have it delivered.</summary>
        private void AddStock()
        {
            if (!game.UsesStock)
            {
                rows.Add(new Row { Words = texts.Get("stock.locked") });
                return;
            }
            if (orderedItem.HasValue)
            {
                AddDeliveries(orderedItem.Value);
                return;
            }
            var offers = new List<Row>();
            foreach (StockItem item in Enum.GetValues(typeof(StockItem)))
            {
                if (item == StockItem.Food && !game.HasBreakfastDisplay || item == StockItem.Drink && !game.HasCanopy) continue;
                offers.Add(new Row
                {
                    Words = AmountInWords(item) + "\n" + ComingInWords(item),
                    Value = texts.Get("stock.order"),
                    Tapped = () => OpenItem(item)
                });
            }
            if (!game.HasBigStorage)
            {
                offers.Add(Offer(offers.Count, texts.Get("storage.bigger", game.BigStorageSpace, 2 * game.MachineSize), game.StorageCost, game.CanBuyStorage, () => game.BuyStorage()));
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
                offers.Insert(Math.Min(offers.Count, rowButtons.Length - 1), new Row
                {
                    Words = texts.Get("auto.title") + "\n" + texts.Get("auto.about"),
                    Value = texts.Get(game.OrdersAutomatically ? "auto.on" : "auto.off"),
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
            rows.AddRange(offers.Skip(firstRow).Take(rowButtons.Length));
        }

        private Row SpeedUpRow()
        {
            return new Row { Words = texts.Get("ad.speed_up", game.AdSpeedUpsLeft), Value = texts.Get("ad.watch"), Tapped = () => ads.Show(SpeedUp) };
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
            rows.Add(new Row { Words = AmountInWords(item) + "\n" + ComingInWords(item) });
            Stock stock = game.Stock;
            foreach (int supplier in Enumerable.Range(0, stock.Suppliers.Count).Where(i => stock.Suppliers[i].Sells(item)).OrderBy(i => stock.DueAt(i, game.Clock.Minute)))
            {
                string words = texts.Get("delivery.offer", texts.Get("delivery." + (supplier + 1)), stock.Suppliers[supplier].SizeOf(item), When(stock.DueAt(supplier, game.Clock.Minute)));
                Row row = Offer(supplier, words, stock.OrderCost(item, supplier), game.CanOrder(item, supplier), () => game.OrderSupplies(item, supplier));
                if (!game.HasSpaceFor(item, supplier)) row.Value = texts.Get("stock.full");
                rows.Add(row);
            }
            if (game.CanSpeedUp) rows.Add(SpeedUpRow());
        }

        private string AmountInWords(StockItem item) => texts.Get("stock.item." + ((int)item + 1)) + ": " + texts.Get("stock.have", game.Stock.AmountOf(item));

        private string ComingInWords(StockItem item)
        {
            Stock stock = game.Stock;
            if (stock.Orders.Any(order => order.item == item && order.IsAtGate)) return texts.Get("stock.at_gate");
            SupplyOrder next = stock.Orders.Where(order => order.item == item && order.IsUnderway).OrderBy(order => order.dueAt).FirstOrDefault();
            return next == null ? texts.Get("stock.nothing_coming") : texts.Get("stock.coming", stock.OnTheWay(item), When(next.dueAt));
        }

        /// <summary>A moment today or tomorrow, such as "besok 10.00".</summary>
        private string When(long minute) => texts.Get(GameClock.DayOf(minute) == game.Clock.Day ? "stock.today" : "stock.tomorrow", GameClock.FormatTime(minute));

        private Row RegularOffer(int supplier)
        {
            const int afterOtherOffers = 100;
            int position = afterOtherOffers + supplier;
            SupplierValues seller = game.Stock.Suppliers[supplier];
            bool chosen = chosenOrder == position;
            string value = game.Stock.Regular == supplier ? texts.Get("regular.now")
                : !game.CanBecomeRegular(supplier) ? texts.Get("regular.later", game.RegularUntil)
                : texts.Get(chosen ? "regular.confirm" : "regular.choose");
            return new Row
            {
                Words = texts.Get("regular", texts.Get("supplier." + (supplier + 1))) + "\n"
                    + texts.Get("regular." + (supplier + 1), seller.regularDeliveryMinutes, Rupiah.Format(seller.regularPortionCost), seller.regularDiscountPercent),
                Value = value,
                Tapped = !game.CanBecomeRegular(supplier) ? (Action)null : () =>
                {
                    if (chosen) game.BecomeRegular(supplier);
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Stock, chosen ? 0 : firstRow);
                }
            };
        }

        private Row Offer(int position, string words, long cost, bool canBuy, Action buy)
        {
            bool chosen = chosenOrder == position;
            return new Row
            {
                Words = words,
                Value = chosen ? texts.Get("stock.confirm", Rupiah.Format(cost)) : Rupiah.Format(cost),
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
                rows.Add(new Row { Words = texts.Get("bank.locked", LevelGoal.BankLevel) });
                return;
            }
            rows.Add(new Row { Words = texts.Get("bank.savings", Rupiah.Format(game.MostSavings)), Value = Rupiah.Format(game.Savings) });
            rows.Add(new Row { Words = texts.Get("bank.interest", game.InterestPercent), Value = "+" + Rupiah.Format(game.NextInterest) });
            rows.Add(BankRow("bank.deposit", "-" + Rupiah.Format(game.SavingsStep), game.CanDeposit, () => game.Deposit()));
            rows.Add(BankRow("bank.withdraw", "+" + Rupiah.Format(Math.Min(game.SavingsStep, game.Savings)), game.CanWithdraw, () => game.Withdraw(false)));
            rows.Add(BankRow("bank.withdraw_all", "+" + Rupiah.Format(game.Savings), game.CanWithdraw, () => game.Withdraw(true)));
        }

        private Row BankRow(string words, string value, bool canTap, Action move)
        {
            return new Row
            {
                Words = texts.Get(words),
                Value = value,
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
            foreach (InvestmentAdvice advice in game.CompareInvestments())
            {
                string id = advice.Investment == Investment.Mattress ? "invest.mattress"
                    : advice.Investment == Investment.Breakfast ? "invest.breakfast"
                    : advice.Investment == Investment.Canopy ? "invest.canopy" : "invest.room";
                bool needsSite = advice.Investment == Investment.NextRoom && !game.HasSiteOf(game.Rooms[advice.RoomNumber - 1]);
                string withSite = needsSite && RoomPlan.Of(advice.RoomNumber).Floor > 0 ? "invest.room_floor" : "invest.room_land";
                string name = advice.IsOwned ? texts.Get(id + ".owned", advice.RoomNumber) : texts.Get(needsSite ? withSite : id, Rupiah.Format(advice.Cost), advice.RoomNumber);
                rows.Add(new Row
                {
                    Words = name + "\n" + texts.Get(id + ".why", Rupiah.Format(advice.GainEach), advice.Count),
                    Value = "+" + Rupiah.Format(advice.Gain)
                });
            }
            rows.Add(new Row
            {
                Words = game.IsEventNear
                    ? texts.Get("event.note", texts.EventName(game.NextEventNumber), texts.DayName(game.NextEventDay), game.NextEventDay)
                    : texts.Get("invest.note", InvestmentAdvice.Days)
            });
        }

        private void AddHistory()
        {
            // The finance page is the first row, once there is something to add up.
            int extra = game.Stays.Count > 0 ? 1 : 0;
            IReadOnlyList<Transaction> all = game.Wallet.Transactions;
            rowCount = all.Count + extra;
            int end = Math.Min(rowCount, firstRow + rowButtons.Length);
            for (int i = firstRow; i < end; i++)
            {
                if (i < extra)
                {
                    rows.Add(new Row
                    {
                        Words = texts.Get("finance.open"),
                        Value = Signed(game.LastDays(DaysInWeek).Profit),
                        Tapped = () => ShowRows(PhonePage.Finance, 0)
                    });
                    continue;
                }
                Transaction item = all[rowCount - 1 - i];
                Stay stay = StayOf(item.stayNumber);
                // A guest who was moved belongs to the new room, just as on the receipt.
                string what = texts.Get(NameOf(item.kind), stay == null ? item.roomNumber : stay.roomNumber);
                rows.Add(new Row
                {
                    Words = (stay == null ? what : what + ", " + texts.GuestName(stay.guestNumber)) + "\n" + texts.DayAndTime(item.minute),
                    Value = Signed(item.amount),
                    Tapped = stay == null ? (Action)null : () => ShowReceipt(stay)
                });
            }
        }

        /// <summary>First the week in five rows, and on the next page what is behind them.</summary>
        private void AddFinance()
        {
            DaySummary week = game.LastDays(DaysInWeek);
            int taxDay = game.NextTaxDay;
            var all = new List<Row>
            {
                new Row { Words = texts.Get("finance.profit"), Value = Signed(week.Profit) },
                new Row { Words = texts.Get("finance.income"), Value = Signed(week.Income) },
                new Row { Words = game.DailyWages > 0 ? texts.Get("finance.wages", Rupiah.Format(game.DailyWages)) : texts.Get("finance.no_wages"), Value = Signed(-week.WageCost) },
                new Row { Words = texts.Get("finance.other"), Value = Signed(-week.OtherCosts) },
                taxDay == 0 ? new Row { Words = texts.Get("finance.no_tax") }
                    : new Row { Words = texts.Get("finance.tax", texts.DayName(taxDay), taxDay), Value = Signed(-game.ExpectedTax) },
                new Row { Words = texts.Get("finance.food"), Value = Signed(-week.FoodCost) },
                new Row { Words = texts.Get("finance.supplies"), Value = Signed(-week.SupplyCost) },
                new Row { Words = texts.Get("finance.repairs"), Value = Signed(-week.RepairCost) },
                new Row { Words = texts.Get("finance.tax_paid"), Value = Signed(-week.TaxCost) },
                new Row { Words = texts.Get("finance.purchases"), Value = Signed(-week.Purchases) }
            };
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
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
            foreach (Button button in rowButtons) button.gameObject.SetActive(false);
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
