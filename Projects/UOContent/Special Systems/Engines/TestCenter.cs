using System;
using CommunityToolkit.HighPerformance;
using Server.Commands;
using Server.Factions;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;
using Server.Text;

namespace Server.Misc
{
    public static class TestCenter
    {
        public static bool Enabled { get; private set; }

        public static void Configure()
        {
            Enabled = ServerConfiguration.GetOrUpdateSetting("testCenter.enable", false);
        }

        public static void Initialize()
        {
            // Register our speech handler
            if (Enabled)
            {
                EventSink.Speech += EventSink_Speech;
            }
        }

        private static void EventSink_Speech(SpeechEventArgs args)
        {
            if (args.Handled)
            {
                return;
            }

            if (args.Speech.InsensitiveStartsWith("set"))
            {
                var from = args.Mobile;

                var tokenizer = args.Speech.Tokenize(' ');
                if (!tokenizer.MoveNext())
                {
                    return;
                }

                var name = tokenizer.MoveNext() ? tokenizer.Current : null;
                var valueStr = tokenizer.MoveNext() ? tokenizer.Current : null;
                if (valueStr == ReadOnlySpan<char>.Empty)
                {
                    return;
                }

                try
                {
                    var value = double.Parse(valueStr);

                    if (name.InsensitiveEquals("str"))
                    {
                        ChangeStrength(from, (int)value);
                    }
                    else if (name.InsensitiveEquals("dex"))
                    {
                        ChangeDexterity(from, (int)value);
                    }
                    else if (name.InsensitiveEquals("int"))
                    {
                        ChangeIntelligence(from, (int)value);
                    }
                    else
                    {
                        ChangeSkill(from, name.ToString(), value);
                    }
                }
                catch
                {
                    // ignored
                }
            }
            else if (args.Speech.InsensitiveEquals("help"))
            {
                args.Mobile.SendGump(new TCHelpGump());
                args.Handled = true;
            }
        }

        private static void ChangeStrength(Mobile from, int value)
        {
            if (value is < 10 or > 125)
            {
                from.SendLocalizedMessage(1005628); // Stats range between 10 and 125.
            }
            else
            {
                if (value + from.RawDex + from.RawInt > from.StatCap)
                {
                    from.SendLocalizedMessage(
                        1005629
                    ); // You can not exceed the stat cap.  Try setting another stat lower first.
                }
                else
                {
                    from.RawStr = value;
                    from.SendLocalizedMessage(1005630); // Your stats have been adjusted.
                }
            }
        }

        private static void ChangeDexterity(Mobile from, int value)
        {
            if (value is < 10 or > 125)
            {
                from.SendLocalizedMessage(1005628); // Stats range between 10 and 125.
            }
            else
            {
                if (from.RawStr + value + from.RawInt > from.StatCap)
                {
                    from.SendLocalizedMessage(
                        1005629
                    ); // You can not exceed the stat cap.  Try setting another stat lower first.
                }
                else
                {
                    from.RawDex = value;
                    from.SendLocalizedMessage(1005630); // Your stats have been adjusted.
                }
            }
        }

        private static void ChangeIntelligence(Mobile from, int value)
        {
            if (value is < 10 or > 125)
            {
                from.SendLocalizedMessage(1005628); // Stats range between 10 and 125.
            }
            else
            {
                if (from.RawStr + from.RawDex + value > from.StatCap)
                {
                    from.SendLocalizedMessage(
                        1005629
                    ); // You can not exceed the stat cap.  Try setting another stat lower first.
                }
                else
                {
                    from.RawInt = value;
                    from.SendLocalizedMessage(1005630); // Your stats have been adjusted.
                }
            }
        }

        private static void ChangeSkill(Mobile from, string name, double value)
        {
            if (!Enum.TryParse(name, true, out SkillName index) || (int)index > 48)
            {
                from.SendLocalizedMessage(1005631); // You have specified an invalid skill to set.
                return;
            }

            var skill = from.Skills[index];

            if (skill != null)
            {
                if (value < 0 || value > skill.Cap)
                {
                    from.SendMessage($"Your skill in {skill.Info.Name} is capped at {skill.Cap:F1}.");
                }
                else
                {
                    var newFixedPoint = (int)(value * 10.0);
                    var oldFixedPoint = skill.BaseFixedPoint;

                    if (skill.Owner.Total - oldFixedPoint + newFixedPoint > skill.Owner.Cap)
                    {
                        from.SendMessage("You can not exceed the skill cap.  Try setting another skill lower first.");
                    }
                    else
                    {
                        skill.BaseFixedPoint = newFixedPoint;
                    }
                }
            }
            else
            {
                from.SendLocalizedMessage(1005631); // You have specified an invalid skill to set.
            }
        }

        private static Item MakeNewbie(Item item)
        {
            item.LootType = LootType.Newbied;
            return item;
        }

        private static void PlaceItemIn(Container parent, int x, int y, Item item)
        {
            parent.AddItem(item);
            item.Location = new Point3D(x, y, 0);
        }

        private static Item MakePotionKeg(PotionEffect type, int hue)
        {
            var keg = new PotionKeg
            {
                Held = 100,
                Type = type,
                Hue = hue
            };

            return MakeNewbie(keg);
        }

        public static void FillBankbox(Mobile m)
        {
            var bank = m.BankBox;

            bank.DropItem(new BankCheck(1000000));

            // Full spellbook
            var book = new Spellbook { Content = ulong.MaxValue };

            bank.DropItem(book);

            var bag = new Bag();

            for (var i = 0; i < 5; ++i)
            {
                bag.DropItem(new Moonstone(MoonstoneType.Felucca));
            }

            // Felucca moonstones
            bank.DropItem(bag);

            bag = new Bag();

            for (var i = 0; i < 5; ++i)
            {
                bag.DropItem(new Moonstone(MoonstoneType.Trammel));
            }

            // Trammel moonstones
            bank.DropItem(bag);

            // Treasure maps
            bank.DropItem(new TreasureMap(1, Map.Trammel));
            bank.DropItem(new TreasureMap(2, Map.Trammel));
            bank.DropItem(new TreasureMap(3, Map.Trammel));
            bank.DropItem(new TreasureMap(4, Map.Trammel));
            bank.DropItem(new TreasureMap(5, Map.Trammel));

            // Bag containing 50 of each reagent
            bank.DropItem(new BagOfReagents());

            // Craft tools
            bank.DropItem(MakeNewbie(new Scissors()));
            bank.DropItem(MakeNewbie(new SewingKit(1000)));
            bank.DropItem(MakeNewbie(new SmithHammer(1000)));
            bank.DropItem(MakeNewbie(new FletcherTools(1000)));
            bank.DropItem(MakeNewbie(new DovetailSaw(1000)));
            bank.DropItem(MakeNewbie(new MortarPestle(1000)));
            bank.DropItem(MakeNewbie(new ScribesPen(1000)));
            bank.DropItem(MakeNewbie(new TinkerTools(1000)));

            // A few dye tubs
            bank.DropItem(new Dyes());
            bank.DropItem(new DyeTub());
            bank.DropItem(new DyeTub());
            bank.DropItem(new BlackDyeTub());
            bank.DropItem(new DyeTub { DyedHue = 0x485, Redyable = false });

            // Some food
            bank.DropItem(MakeNewbie(new Apple(1000)));

            // Resources
            bank.DropItem(MakeNewbie(new Feather(1000)));
            bank.DropItem(MakeNewbie(new BoltOfCloth(1000)));
            bank.DropItem(MakeNewbie(new BlankScroll(1000)));
            bank.DropItem(MakeNewbie(new Hides(1000)));
            bank.DropItem(MakeNewbie(new Bandage(1000)));
            bank.DropItem(MakeNewbie(new Bottle(1000)));
            bank.DropItem(MakeNewbie(new Log(1000)));

            bank.DropItem(MakeNewbie(new IronIngot(5000)));
            bank.DropItem(MakeNewbie(new DullCopperIngot(5000)));
            bank.DropItem(MakeNewbie(new ShadowIronIngot(5000)));
            bank.DropItem(MakeNewbie(new CopperIngot(5000)));
            bank.DropItem(MakeNewbie(new BronzeIngot(5000)));
            bank.DropItem(MakeNewbie(new GoldIngot(5000)));
            bank.DropItem(MakeNewbie(new AgapiteIngot(5000)));
            bank.DropItem(MakeNewbie(new VeriteIngot(5000)));
            bank.DropItem(MakeNewbie(new ValoriteIngot(5000)));

            // Reagents
            bank.DropItem(MakeNewbie(new BlackPearl(1000)));
            bank.DropItem(MakeNewbie(new Bloodmoss(1000)));
            bank.DropItem(MakeNewbie(new Garlic(1000)));
            bank.DropItem(MakeNewbie(new Ginseng(1000)));
            bank.DropItem(MakeNewbie(new MandrakeRoot(1000)));
            bank.DropItem(MakeNewbie(new Nightshade(1000)));
            bank.DropItem(MakeNewbie(new SulfurousAsh(1000)));
            bank.DropItem(MakeNewbie(new SpidersSilk(1000)));

            // Some extra starting gold
            bank.DropItem(MakeNewbie(new Gold(9000)));

            // 5 blank recall runes
            for (var i = 0; i < 5; ++i)
            {
                bank.DropItem(MakeNewbie(new RecallRune()));
            }

        }

        public class TCHelpGump : Gump
        {
            public TCHelpGump() : base(40, 40)
            {
                AddPage(0);
                AddBackground(0, 0, 160, 120, 5054);

                AddButton(10, 10, 0xFB7, 0xFB9, 1);
                AddLabel(45, 10, 0x34, "ModernUO");

                AddButton(10, 35, 0xFB7, 0xFB9, 2);
                AddLabel(45, 35, 0x34, "List of skills");

                AddButton(10, 60, 0xFB7, 0xFB9, 3);
                AddLabel(45, 60, 0x34, "Command list");

                AddButton(10, 85, 0xFB1, 0xFB3, 0);
                AddLabel(45, 85, 0x34, "Close");
            }

            public override void OnResponse(NetState sender, in RelayInfo info)
            {
                switch (info.ButtonID)
                {
                    case 1:
                        {
                            sender.LaunchBrowser("https://www.modernuo.com");
                            break;
                        }
                    case 2: // List of skills
                        {
                            var strings = Enum.GetNames(typeof(SkillName));

                            Array.Sort(strings);

                            using var sb = ValueStringBuilder.Create(256);

                            if (strings.Length > 0)
                            {
                                sb.Append(strings[0]);
                            }

                            for (var i = 1; i < strings.Length; ++i)
                            {
                                var v = strings[i];

                                if (sb.Length + 1 + v.Length >= 256)
                                {
                                    sender.SendMessage(
                                        Serial.MinusOne,
                                        -1,
                                        MessageType.Label,
                                        0x35,
                                        3,
                                        true,
                                        null,
                                        "System",
                                        sb.ToString()
                                    );

                                    sb.Reset();
                                    sb.Append(v);
                                }
                                else
                                {
                                    sb.Append(' ');
                                    sb.Append(v);
                                }
                            }

                            if (sb.Length > 0)
                            {
                                sender.SendMessage(
                                    Serial.MinusOne,
                                    -1,
                                    MessageType.Label,
                                    0x35,
                                    3,
                                    true,
                                    null,
                                    "System",
                                    sb.ToString()
                                );
                            }

                            break;
                        }
                    case 3: // Command list
                        {
                            sender.Mobile.SendAsciiMessage(0x482, $"The command prefix is \"{CommandSystem.Prefix}\"");
                            CommandHandlers.Help_OnCommand(new CommandEventArgs(sender.Mobile, "help", "", Array.Empty<string>()));

                            break;
                        }
                }
            }
        }
    }
}
