using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;

namespace HotelJuragan.UI
{
    // The pages about the hotel itself: the level and stars, the team, decoration, rooms, prices and furniture.
    public sealed partial class PhoneScreen
    {
        private string NameOf(LevelGoal goal) => texts.Get("level.goal." + goal.Kind.ToString().ToLowerInvariant());

        private static string CountOf(LevelGoal goal) => Math.Min(goal.Done, goal.Needed) + "/" + goal.Needed;

        /// <summary>The levels and the checklist for a star, each on its own page. What still has something to do comes first.</summary>
        private void AddLevel()
        {
            List<Row> levels = LevelRows();
            List<Row> star = StarRows();
            var all = game.Level < LevelGoal.LastLevel ? levels.Concat(star) : star.Concat(levels);
            rowCount = levels.Count + star.Count;
            // The best news of the game isn't left on the second page.
            if (game.CanAskForStar) all = new[] { star[star.Count - 1] }.Concat(all.Where(row => row != star[star.Count - 1]));
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        private List<Row> LevelRows()
        {
            int next = game.Level + 1;
            var list = new List<Row> { new Row { Words = texts.Get("level.now", game.Level, texts.Get("level.name." + game.Level)) } };
            if (next > LevelGoal.LastLevel)
            {
                // What the player has achieved so far, because there is no next goal to show.
                foreach (LevelGoal goal in game.GoalsFor(game.Level)) list.Add(new Row { Words = NameOf(goal), Value = goal.Done.ToString() });
                list.Add(WithLocked(texts.Get("level.all_done")));
                if (game.Stars > 0) list.Add(new Row { Words = texts.Get("star.have", game.Stars) });
                return list;
            }
            list.Add(new Row { Words = texts.Get("level.next", next, texts.Get("level.name." + next)) });
            foreach (LevelGoal goal in game.GoalsFor(next)) list.Add(new Row { Words = NameOf(goal), Value = CountOf(goal) });
            list.Add(WithLocked(texts.Get("level.reward", texts.Get("level.reward." + next))));
            return list;
        }

        /// <summary>A row that also leads to everything that is still locked.</summary>
        private Row WithLocked(string words)
        {
            int locked = game.LockedThings().Count;
            return locked == 0 ? new Row { Words = words }
                : new Row { Words = words, Value = texts.Get("locked.count", locked), Tapped = () => ShowRows(PhonePage.Locked, 0) };
        }

        /// <summary>What opens later, with what is still needed for it.</summary>
        private void AddLocked()
        {
            IReadOnlyList<LockedThing> all = game.LockedThings();
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length).Select(LockedRow));
        }

        private Row LockedRow(LockedThing thing) => new Row
        {
            Words = texts.Get("locked." + ((int)thing.Kind + 1)),
            Value = texts.Get("locked.need." + ((int)thing.Need + 1), thing.Has, thing.Needed)
        };

        /// <summary>Empty before Kamar 2, and while the next star is still far away.</summary>
        private List<Row> StarRows()
        {
            var list = new List<Row>();
            if (game.Stars >= 2)
            {
                list.Add(new Row
                {
                    Words = texts.Get(game.DoOfficesSendGuests ? "star.offices_come" : "star.offices_wait"),
                    Value = texts.Get("star.rating", GameTexts.OneDecimal(game.Rating), GameTexts.OneDecimal(game.RatingForOffices))
                });
            }
            if (!game.IsStarAvailable) return list;
            foreach (StarGoal goal in game.StarGoals())
            {
                string count = goal.Need != StarNeed.Rating ? goal.Done + "/" + goal.Needed
                    : texts.Get("star.rating", goal.Done > 0 ? GameTexts.OneDecimal(goal.Done) : "-", GameTexts.OneDecimal(goal.Needed));
                list.Add(new Row { Words = texts.Get("star.goal." + ((int)goal.Need + 1)), Value = count });
            }
            bool ready = game.CanAskForStar;
            list.Add(new Row
            {
                Words = texts.Get("star.ask", game.Stars + 1, Rupiah.Format(game.StarPriceExtra), texts.Get("star.reward." + (game.Stars + 1))),
                Value = texts.Get(ready ? "star.ready" : "star.not_yet"),
                Tapped = !ready ? (Action)null : () =>
                {
                    Close(); // So the player sees the news.
                    game.AskForStar();
                }
            });
            return list;
        }

        /// <summary>Everyone who works here. Before there is anyone to hire, the app only shows what the owner can do.</summary>
        private void AddTeam()
        {
            foreach (Worker worker in Enum.GetValues(typeof(Worker)))
            {
                string line = worker == Worker.Owner ? "team.owner" : !game.Cleaner.IsHired ? "team.sari_free" : "team.sari." + SariDoes;
                rows.Add(new Row
                {
                    Words = texts.Get("worker." + ((int)worker + 1)) + "\n" + texts.Get(line, Rupiah.Format(game.CleanerWage)),
                    Value = texts.Get("team.skills"),
                    Person = worker == Worker.Owner ? Portraits.Of(game.OwnerLook) : Portrait.Sari,
                    Tapped = () =>
                    {
                        shownWorker = worker;
                        ShowRows(PhonePage.Skills, 0);
                    }
                });
            }
            foreach (HelperRole role in Enum.GetValues(typeof(HelperRole)))
            {
                if (game.HasHelper(role)) rows.Add(HelperRow(role));
            }
        }

        // 1: only the rooms, 2: also the yard, 3: also the towels.
        private int SariDoes
        {
            get
            {
                int level = game.SkillLevel(Worker.Sari, Skill.Cleaning);
                return level >= HotelGame.LevelForTowels ? 3 : level >= HotelGame.LevelForSweeping ? 2 : 1;
            }
        }

        /// <summary>Hires Sari or ends her work at any hour, also while she is at home. The first tap asks.</summary>
        private Row SariRow()
        {
            const int position = 0;
            bool isHired = game.Cleaner.IsHired;
            bool chosen = chosenOrder == position;
            return new Row
            {
                Words = texts.Get(isHired ? "team.sari_works" : "sari.offer", Rupiah.Format(game.CleanerWage)),
                Value = texts.Get(chosen ? "team.sure" : isHired ? "team.end" : "team.hire"),
                Person = Portrait.Sari,
                Tapped = !isHired && !game.CanHireCleaner ? (Action)null : () =>
                {
                    if (chosen && isHired) game.DismissCleaner();
                    else if (chosen) game.HireCleaner();
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Skills, 0);
                }
            };
        }

        /// <summary>The first tap asks, and the second one hires or ends the work.</summary>
        private Row HelperRow(HelperRole role)
        {
            int position = (int)role;
            string number = (position + 1).ToString();
            bool isHired = game.IsHired(role);
            bool canTap = isHired || game.CanHire(role);
            bool chosen = chosenOrder == position;
            string value = !canTap ? texts.Get("team.rooms_needed", game.RoomsNeededFor(role))
                : texts.Get(chosen ? "team.sure" : isHired ? "team.end" : "team.hire");
            return new Row
            {
                Words = texts.Get("helper.name." + number) + "\n" + (isHired && game.IsPaidToday(role)
                    ? texts.Get("helper.today." + number, game.DoneToday(role))
                    : texts.Get("helper.offer." + number, Rupiah.Format(game.WageOf(role)))),
                Value = value,
                Person = role != HelperRole.Receptionist ? Portrait.PakJoko : game.HasUniforms ? Portrait.DimasInUniform : Portrait.Dimas,
                Tapped = !canTap ? (Action)null : () =>
                {
                    if (chosen && isHired) game.Dismiss(role);
                    else if (chosen) game.Hire(role);
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Skills, 0);
                }
            };
        }

        private void AddSkills()
        {
            if (!shownWorker.HasValue)
            {
                AddTeam();
                return;
            }
            Worker worker = shownWorker.Value;
            if (worker == Worker.Sari) rows.Add(SariRow());
            foreach (Skill skill in Enum.GetValues(typeof(Skill)))
            {
                string name = texts.Get("skill." + ((int)skill + 1));
                int level = game.SkillLevel(worker, skill);
                // Sari only cleans.
                JobKind? job = worker == Worker.Owner || skill == Skill.Cleaning ? HotelGame.UsualJob(skill) : null;
                rows.Add(new Row
                {
                    Words = texts.Get("skill.row", name, level) + "\n" + (job.HasValue ? SkillInShort(worker, skill, job.Value, level) : texts.Get("skill.not_used")),
                    Value = job.HasValue ? texts.Get("skill.seconds", game.SecondsAtLevel(job.Value, level)) : ""
                });
            }
            // Before there is a team, the player sees who can come. With Sari, what she can still learn.
            rows.AddRange(game.LockedThings()
                .Where(thing => worker == Worker.Sari ? thing.Need == LockedNeed.SariSkill : thing.Kind == LockedKind.Sari)
                .Take(rowButtons.Length - rows.Count).Select(LockedRow));
        }

        private string SkillInShort(Worker worker, Skill skill, JobKind job, int level)
        {
            if (level >= game.LastSkillLevel) return texts.Get("skill.highest");
            return texts.Get("skill.progress", game.XpOf(worker, skill), game.XpForLevel(level + 1),
                game.SecondsAtLevel(job, level + 1));
        }

        /// <summary>The places for decoration. A tap opens the looks for that place.</summary>
        private void AddDecor()
        {
            if (shownDecor != null)
            {
                AddStyles(shownDecor);
                return;
            }
            rowCount = game.Decor.Count;
            foreach (DecorValues decor in game.Decor.Skip(firstRow).Take(rowButtons.Length))
            {
                int style = game.StyleOf(decor.slot);
                bool isKnown = game.IsDecorKnown(decor);
                rows.Add(new Row
                {
                    Words = DecorInWords(decor),
                    Value = !isKnown ? texts.Get("decor.star_needed", decor.starsNeeded) : style > 0 ? StyleName(decor, style) : DecorPrice(decor.cost),
                    Tapped = !isKnown ? (Action)null : () =>
                    {
                        shownDecor = decor;
                        chosenOrder = -1;
                        ShowRows(PhonePage.Decor, 0);
                    }
                });
            }
        }

        /// <summary>The looks for one place. The first tap asks, and the second one pays. What is free needs only one tap, and can be taken away.</summary>
        private void AddStyles(DecorValues decor)
        {
            rows.Add(new Row { Words = DecorInWords(decor) });
            bool isFree = decor.cost == 0;
            for (int i = 1; i <= decor.styles && rows.Count < rowButtons.Length; i++)
            {
                int style = i; // Each row needs its own copy of the number.
                if (style <= decor.oldStyles && game.StyleOf(decor.slot) != style) continue;
                bool chosen = chosenOrder == style;
                string price = DecorPrice(game.DecorCost(decor.slot));
                rows.Add(new Row
                {
                    Words = StyleName(decor, style),
                    Value = game.StyleOf(decor.slot) == style ? texts.Get("decor.placed") : chosen ? texts.Get("decor.sure", price) : price,
                    Tapped = !game.CanDecorate(decor.slot, style) ? (Action)null : () =>
                    {
                        chosenOrder = chosen ? -1 : style;
                        if (chosen || isFree) game.Decorate(decor.slot, style);
                        if (isFree) chosenOrder = -1;
                        ShowRows(PhonePage.Decor, 0);
                    }
                });
            }
            if (!game.IsStyleForSale(decor.slot, 0) || rows.Count >= rowButtons.Length) return;
            rows.Add(new Row
            {
                Words = texts.Get("decor.none"),
                Tapped = () =>
                {
                    game.Decorate(decor.slot, 0);
                    ShowRows(PhonePage.Decor, 0);
                }
            });
        }

        private string DecorInWords(DecorValues decor)
        {
            string number = ((int)decor.slot + 1).ToString();
            return texts.Get("decor.place." + number) + "\n" + texts.Get("decor.why." + number, Rupiah.Format(decor.priceExtra), decor.drinkers, decor.patienceMinutes);
        }

        private string DecorPrice(long cost) => cost == 0 ? texts.Get("furniture.free") : Rupiah.Format(cost);

        private string StyleName(DecorValues decor, int style) => texts.Get("decor.style." + ((int)decor.slot + 1) + "." + style);

        /// <summary>The price of each room and the hotel's name. A tap on a room opens the buttons that change its price.</summary>
        private void AddPrices()
        {
            if (pricedRoom != null)
            {
                AddPriceButtons(pricedRoom);
                return;
            }
            var all = new List<Row>();
            foreach (Room room in game.Rooms.Where(room => room.IsBuilt))
            {
                all.Add(new Row
                {
                    Words = texts.Get("rooms.row", room.Number, StateOf(room)) + "\n" + FeelingAbout(room),
                    Value = Rupiah.Format(game.RoomPrice(room)),
                    Tapped = !game.CanSetPrices ? (Action)null : () =>
                    {
                        pricedRoom = room;
                        ShowRows(PhonePage.Prices, 0);
                    }
                });
            }
            all.Add(new Row
            {
                Words = texts.Get("price.hotel_name"),
                Tapped = () =>
                {
                    Close();
                    nameScreen.Open();
                }
            });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        /// <summary>What the player would see when walking past the door.</summary>
        private string StateOf(Room room)
        {
            if (game.IsFanBroken(room)) return texts.Get(game.CanRepairFan(room) ? "rooms.broken" : "rooms.repairing", texts.Cooling(room));
            switch (room.State)
            {
                case RoomState.Occupied:
                    Stay stay = game.GuestIn(room)?.Stay;
                    return stay == null ? texts.Get("rooms.taken") : texts.Get("rooms.until", texts.GuestName(stay.guestNumber), Until(stay.checkOutAt));
                case RoomState.Reserved: return texts.Get("rooms.taken");
                case RoomState.Dirty: return texts.Get(game.Cleaner.RoomNumber == room.Number ? "rooms.sari" : game.CanTidySheet(room) ? "rooms.sheet" : "rooms.dirty");
                case RoomState.Building: return texts.Get("rooms.building");
                default: return texts.Get(game.IsKeptForBooking(room) ? "rooms.booked" : "rooms.ready");
            }
        }

        private string Until(long minute)
        {
            int days = GameClock.DayOf(minute) - game.Clock.Day;
            return days <= 1 ? When(minute) : texts.Get("rooms.day", texts.DayName(GameClock.DayOf(minute)), GameClock.FormatTime(minute));
        }

        private string FeelingAbout(Room room) => texts.Get(game.CanSetPrices ? "price.feeling." + ((int)game.FeelingAbout(room) + 1) : "price.locked");

        private void AddPriceButtons(Room room)
        {
            var all = new List<Row>();
            all.Add(new Row { Words = texts.Get("price.room", room.Number, Rupiah.Format(game.UsualPrice(room))) + "\n" + FeelingAbout(room), Value = Rupiah.Format(game.RoomPrice(room)) });
            string step = Rupiah.Format(game.PriceStep);
            all.Add(PriceRow("price.up", "+" + step, game.CanChangePrice(room, 1), () => game.ChangePrice(room, 1)));
            all.Add(PriceRow("price.down", "-" + step, game.CanChangePrice(room, -1), () => game.ChangePrice(room, -1)));
            all.Add(PriceRow("price.reset", Rupiah.Format(game.UsualPrice(room)), room.PriceChange != 0, () => game.UseUsualPrice(room)));
            all.Add(new Row { Words = texts.Get("furniture.open"), Value = FurnitureCount(room), Tapped = () => ShowPlace(-1) });
            // What the room needs now can be arranged from here, without walking to the door.
            if (game.CanRepairFan(room))
            {
                all.Add(PriceRow("rooms.call", "-" + Rupiah.Format(game.TechnicianCost(room)), game.CanCallTechnician(room), () => game.CallTechnician(room)));
            }
            else if (room.State == RoomState.Dirty && game.Cleaner.IsHired && game.CanChooseCleanersOrder)
            {
                bool isFirst = game.Cleaner.FirstRoom == room.Number;
                all.Add(PriceRow("rooms.sari_first", isFirst ? texts.Get("rooms.chosen") : "", !isFirst, () => game.PutRoomFirst(room.Number)));
            }
            all.Add(new Row { Words = texts.Get("price.lengths", Rupiah.Format(game.PriceForStay(game.RoomPrice(room), StayLength.Rest)), Rupiah.Format(game.PriceForStay(game.RoomPrice(room), StayLength.TwoNights))) });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        // Furniture

        private void ShowPlace(int place)
        {
            furniturePlace = place;
            chosenOrder = -1;
            ShowRows(PhonePage.Furniture, 0);
        }

        private string FurnitureCount(Room room) =>
            Enumerable.Range(0, HotelGame.FurniturePlaces).Count(place => room.FurnitureAt(place) != FurnitureKind.None) + "/" + HotelGame.FurniturePlaces;

        private string FurnitureName(FurnitureKind kind) => texts.Get("furniture." + (int)kind);

        /// <summary>The marked places of one room, or everything that can stand in one of them.</summary>
        private void AddFurniture()
        {
            Room room = pricedRoom;
            var all = new List<Row>();
            if (furniturePlace < 0)
            {
                bool canMove = game.CanMoveFurniture(room);
                all.Add(new Row { Words = texts.Get(canMove ? "furniture.room" : "furniture.room_taken", room.Number) });
                for (int i = 0; i < HotelGame.FurniturePlaces; i++)
                {
                    int place = i; // Each row needs its own copy of the number.
                    all.Add(new Row
                    {
                        Words = texts.Get("furniture.place." + (place + 1)),
                        Value = FurnitureName(room.FurnitureAt(place)),
                        Tapped = !canMove ? (Action)null : () => ShowPlace(place)
                    });
                }
            }
            else
            {
                foreach (FurnitureValues item in game.Furniture) all.Add(FurnitureRow(room, item));
                if (room.FurnitureAt(furniturePlace) != FurnitureKind.None)
                {
                    all.Insert(0, new Row { Words = texts.Get("furniture.clear", FurnitureName(room.FurnitureAt(furniturePlace))), Value = texts.Get("furniture.free"), Tapped = () => Put(room, FurnitureKind.None) });
                }
            }
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        /// <summary>Buying asks first. Moving is free, so it happens at once.</summary>
        private Row FurnitureRow(Room room, FurnitureValues item)
        {
            FurnitureKind kind = item.kind;
            int other = Enumerable.Range(0, HotelGame.FurniturePlaces).FirstOrDefault(place => room.FurnitureAt(place) == kind);
            bool isInRoom = room.HasFurniture(kind);
            bool isHere = isInRoom && other == furniturePlace;
            bool isStored = game.StoredFurniture(kind) > 0;
            bool isKnown = isInRoom || isStored || game.Stars >= item.starsNeeded;
            bool chosen = chosenOrder == (int)kind;
            string price = Rupiah.Format(item.cost);
            Action tapped = null;
            if (isInRoom && !isHere) tapped = () =>
            {
                game.SwapFurniture(room, furniturePlace, other);
                ShowPlace(-1);
            };
            else if (!isInRoom && isStored) tapped = () => Put(room, kind);
            else if (game.CanPutFurniture(room, furniturePlace, kind)) tapped = () =>
            {
                if (chosen)
                {
                    Put(room, kind);
                    return;
                }
                chosenOrder = (int)kind;
                ShowRows(PhonePage.Furniture, firstRow);
            };
            return new Row
            {
                Words = FurnitureName(kind) + "\n" + texts.Get("furniture.why", Rupiah.Format(item.priceExtra)),
                Value = isHere ? texts.Get("decor.placed") : isInRoom ? texts.Get("furniture.move") : isStored ? texts.Get("furniture.stored", game.StoredFurniture(kind))
                    : !isKnown ? texts.Get("decor.star_needed", item.starsNeeded) : chosen ? texts.Get("decor.sure", price) : price,
                Tapped = tapped
            };
        }

        private void Put(Room room, FurnitureKind kind)
        {
            game.PutFurniture(room, furniturePlace, kind);
            ShowPlace(-1);
        }

        private Row PriceRow(string id, string value, bool canTap, Action change)
        {
            return new Row
            {
                Words = texts.Get(id),
                Value = value,
                Tapped = !canTap ? (Action)null : () =>
                {
                    change();
                    ShowRows(PhonePage.Prices, 0);
                }
            };
        }
    }
}
