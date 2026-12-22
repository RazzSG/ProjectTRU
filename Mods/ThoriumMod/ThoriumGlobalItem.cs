using System.Collections.Generic;
using System.Globalization;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.Bronze;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Sandstone;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.TransformItems;
using ThoriumMod.Items.ZRemoved;
using ThoriumMod.Utilities;

namespace CalamityRuTranslate.Mods.ThoriumMod;

public class ThoriumGlobalItem : GlobalItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Thorium != null && TRuConfig.Instance.ThoriumModLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        ItemHelper.TranslateTooltip(tooltips, "SetBonus", tooltip =>
        {
            Player player = Main.player[Main.myPlayer];
            string setBonusKey = Language.GetTextValue("LegacyTooltip.48");

            if (player.armor[0].type == ModContent.ItemType<FlightMask>() &&
                player.armor[1].type == ModContent.ItemType<FlightMail>() &&
                player.armor[2].type == ModContent.ItemType<FlightBoots>())
            {
                tooltip.Text = $"{setBonusKey} Позволяет кратковременно летать";
            }
            
            if (player.armor[0].type == ModContent.ItemType<LichCowl>() &&
                player.armor[1].type == ModContent.ItemType<LichCarapace>() &&
                player.armor[2].type == ModContent.ItemType<LichTalon>())
            {
                tooltip.Text = $"{setBonusKey} Из убитого врага можно извлечь фрагмент души\nКоснувшись фрагмента души, вы значительно увеличиваете скорость передвижения и метания на короткое время";
            }
            
            if (player.armor[0].type == ModContent.ItemType<TideTurnersGaze>() &&
                player.armor[1].type == ModContent.ItemType<TideTurnerBreastplate>() &&
                player.armor[2].type == ModContent.ItemType<TideTurnerGreaves>())
            {
                tooltip.Text = $"{setBonusKey} При нанесении метательного урона с 20% шансом вокруг вас выпускаются акватические самонаводящиеся кинжалы";
            }
            
            if (player.armor[0].type == ModContent.ItemType<BronzeHelmet>() &&
                player.armor[1].type == ModContent.ItemType<BronzeBreastplate>() &&
                player.armor[2].type == ModContent.ItemType<BronzeGreaves>())
            {
                tooltip.Text = $"{setBonusKey} Метательный урон с 20% шансом высвобождает пронзающий удар молнии";
            }
            
            if (player.armor[0].type == ModContent.ItemType<HallowedGuise>() &&
                player.armor[1].type is 551 or 4900 &&
                player.armor[2].type is 552 or 4901)
            {
                tooltip.Text = $"{setBonusKey} После удара по врагу вы становитесь неуязвимым; увеличивает максимальное число очков техники на 2";
            }
            
            if (player.armor[0].type == ModContent.ItemType<SandStoneHelmet>() &&
                player.armor[1].type == ModContent.ItemType<SandStoneMail>() &&
                player.armor[2].type == ModContent.ItemType<SandStoneGreaves>())
            {
                tooltip.Text = $"{setBonusKey} Пустынные ветра дают песчаный двойной прыжок";
            }
            
            if (player.armor[0].type == ModContent.ItemType<FungusHat>() &&
                player.armor[1].type == ModContent.ItemType<FungusGuard>() &&
                player.armor[2].type == ModContent.ItemType<FungusLeggings>())
            {
                tooltip.Text = $"{setBonusKey} Увеличивает урон по заражённым мицелием врагам на 10%\nПри нанесении урона врагам, заражённым мицелием, метательная скорость атаки временно увеличивается на 10%";
            }
            
            if (player.armor[0].type == ModContent.ItemType<PlagueDoctorsMask>() &&
                player.armor[1].type == ModContent.ItemType<PlagueDoctorsGarb>() &&
                player.armor[2].type == ModContent.ItemType<PlagueDoctorsLeggings>())
            {
                tooltip.Text = $"{setBonusKey} Чумной газ рассеивается в воздухе вдвое медленнее, а чумные реактивы наносят на 20% больше урона";
            }
            
            if (player.armor[0].type == ModContent.ItemType<ShadeMasterMask>() &&
                player.armor[1].type == ModContent.ItemType<ShadeMasterGarb>() &&
                player.armor[2].type == ModContent.ItemType<ShadeMasterTreads>())
            {
                tooltip.Text = $"{setBonusKey} До 50% полученного урона распределяется равномерно в течение 10 секунд";
            }
            
            if (player.armor[0].type == ModContent.ItemType<WhiteDwarfMask>() &&
                player.armor[1].type == ModContent.ItemType<WhiteDwarfGuard>() &&
                player.armor[2].type == ModContent.ItemType<WhiteDwarfGreaves>())
            {
                tooltip.Text = $"{setBonusKey} Критические удары высвобождают из космоса изумрудные вспышки\nИзумрудные вспышки наносят урон, равный 0,1% от максимального здоровья цели";
            }
        });

        if (item.type == ModContent.ItemType<SoulLink>())
        {
            const string key = "Mods.ThoriumMod.Items.SoulLink";

            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "TransformationTag2", line => line.Text = Language.GetTextValue($"{key}.EarlyTesting"));
            
            TooltipLine leftClick = tooltips.Find(l => l?.Mod == "ThoriumMod" && l.Name == "transformationText2");
            string rightClickKey = $"{key}.Default";
            if (leftClick != null)
            {
                string form = MountLoader.GetMount(Main.LocalPlayer.mount.Type)?.Name;
                string leftClickKey = $"{key}.{form}.LeftClick";
                rightClickKey = $"{key}.{form}.RightClick";

                if (Language.Exists(leftClickKey))
                    leftClick.Text = Language.GetTextValue(leftClickKey);
            }

            if (Language.Exists(rightClickKey))
                ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "transformationText", line => line.Text = Language.GetTextValue(rightClickKey));

            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "transformationText3", line => line.Text = Language.GetTextValue($"{key}.Damage", line.Text.Split(' ')[0]));
        }
        
        if (item.type == ModContent.ItemType<VoidPlanter>())
        {
            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "Healing", line =>
            {
                line.Text = line.Text
                    .Replace("Heals player life equal to ", "Восстанавливает здоровье игрока в размере ")
                    .Replace(" of the last damage they took", " от последнего полученного им урона")
                    .Replace("(Max)", "(максимум)");
            });
        }
        
        if (item.type == ModContent.ItemType<DarkGate>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                string duration = parts[^2];
                if (double.TryParse(duration.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double seconds))
                {
                    string secondsSuffix = seconds >= 5 ? "секунд" : "секунды";
                    tooltip.Text = $"Игроки могут использовать врата не чаще одного раза в {duration} {secondsSuffix}";
                }
                
                if (tooltip.Text == $"Heals ally and player life by {parts[6]}")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<DreamMegaphone>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                int duration = DreamMegaphone.BuffTimeBase + DreamMegaphone.BuffTimeBonus * Main.LocalPlayer.GetThoriumPlayer().healBonus;
                string seconds = LocalizedText.ApplyPluralization("{^0:секунду;секунды;секунд}", duration);
                tooltip.Text = $"На [c/5aff5a:{duration}] {seconds} увеличивает ваш урон и урон всех ближайших союзников на {DreamMegaphone.BuffDamageBonus}%";
            });
        }
        
        if (item.ModItem is HolyHammer or SmitingHammer)
        {
            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "HealerAmount", line =>
            {
                if (line.Text.StartsWith("Right click to heal all nearby allies"))
                {
                    line.Text = line.Text
                        .Replace("Right click to heal all nearby allies equal to your bonus healing", "Нажмите ПКМ, чтобы исцелить всех ближайших союзников на величину, равную вашему бонусному исцелению")
                        .Replace("Right click to heal all nearby allies equal to the weapon's holy charges", "Нажмите ПКМ, чтобы исцелить всех ближайших союзников на величину, равную числу зарядов святости оружия")
                        .Replace("Right click to heal all nearby allies by ", "Нажмите ПКМ, чтобы исцелить всех ближайших союзников на ")
                        .Replace(" life", " ед. здоровья")
                        .Replace("(Max)", "(максимум)")
                        .Replace(" at twice the mana cost", " при двойном расходе маны");
                }
            });
        }
        
        if (item.type == ModContent.ItemType<LadyLight>())
        {
            ItemHelper.TranslateTooltip(tooltips, "CritChance", tooltip =>
            {
                tooltip.Text = "5% шанс критического удара";
            });
        }
        
        if (item.type == ModContent.ItemType<BloomingWand>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Лечит союзника на {tooltip.Text.Split(' ')[1]} ед. здоровья в течение 5 секунд";
            });
        }
        
        if (item.type == ModContent.ItemType<GraniteIonStaff>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Оберегает союзника, давая ему от {tooltip.Text.Split(' ')[4]} до 50 единиц жизненного щита";
            });
        }
        
        if (item.type == ModContent.ItemType<LargePopcorn>())
        {
            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "HealerAmount", line =>
            {
                line.Text = line.Text
                    .Replace("Heals ally and player life by 1", "Лечит союзника и игрока на 1 ед. здоровья")
                    .Replace("Throws out ", "Бросает съедобные зёрна попкорна (")
                    .Replace(" eatable popcorn kernels", " шт.)")
                    .Replace("Up to ", "Одновременно можно разбросать до ")
                    .Replace(" kernels may be out at once", " зёрен попкорна")
                    .Replace("Popcorn does not apply on heal effects, but briefly grants life recovery", "Попкорн не активирует эффекты, срабатывающие при исцелении, но ненадолго ускоряет восстановление здоровья");
            });
        }
        
        if (item.type == ModContent.ItemType<Recuperate>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Удерживайте фолиант, преобразовывая {tooltip.Text.Split(' ')[4]} ед. маны в {tooltip.Text.Split(' ')[7]} ед. здоровья каждую секунду";
            });
        }
        
        if (item.type == ModContent.ItemType<Renew>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Мгновенно восстанавливает {tooltip.Text.Split(' ')[2]} ед. здоровья";
            });
        }
        
        if (item.type == ModContent.ItemType<RodofAesculapius>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Каждую секунду восстанавливает здоровье союзника на {tooltip.Text.Split(' ')[4]} ед.";
            });
        }
        
        if (item.type == ModContent.ItemType<SnackLantern>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"После взрыва лечит всех ближайших союзников на {tooltip.Text.Split(' ')[8]} ед. здоровья";
            });
        }
        
        if (item.type == ModContent.ItemType<WarForger>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                tooltip.Text = $"Оберегает союзника и игрока, давая им от {tooltip.Text.Split(' ')[6]} до 25 единиц жизненного щита";
            });
        }
        
        if (item.ModItem is BoneGrip or MagnetoGrip or PaddedGrip)
        {
            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "DisplayAmount", line =>
            {
                int count = Main.LocalPlayer.GetThoriumPlayer().accGripDuplicates;
                string color = (new Color(250, 210, 45) * (Main.mouseTextColor / 255f)).Hex3();
                line.Text = Language.GetTextValue("Mods.ThoriumMod.Common.Tooltips.GripDuplicates", count, color);
            });
        }
        
        if (item.ModItem is ThoriumItem thoriumItem)
        {
            if (thoriumItem.radiantLifeCost > 0)
            {
                ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "Terraria" && l.Name == "UseMana", line =>
                {
                    line.Text = line.Text
                        .Replace(" & ", " и ")
                        .Replace(" life", " ед. здоровья");
                });
            }

            if (thoriumItem.healType == HealType.LifeSteal)
            {
                ItemHelper.TranslateTooltip(tooltips, l => l.Name == "HealerAmount", tooltip =>
                {
                    string[] parts = tooltip.Text.Split(' ');
                    if (tooltip.Text == $"Steals {parts[1]} life")
                    {
                        tooltip.Text = $"Крадёт {parts[1]} ед. здоровья";
                    }
                });
            }

            if (thoriumItem.healType == HealType.Ally)
            {
                ItemHelper.TranslateTooltip(tooltips, l => l.Name == "HealerAmount", tooltip =>
                {
                    string[] parts = tooltip.Text.Split(' ');
                    if (tooltip.Text == $"Heals ally life by {parts[4]}")
                    {
                        tooltip.Text = $"Лечит союзника на {parts[4]} ед. здоровья";
                    }
                });
            }
            
            if (thoriumItem.healType == HealType.AllyAndPlayer)
            {
                ItemHelper.TranslateTooltip(tooltips, l => l.Name == "HealerAmount", tooltip =>
                {
                    string[] parts = tooltip.Text.Split(' ');
                    if (tooltip.Text == $"Heals ally and player life by {parts[6]}")
                    {
                        tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья";
                    }
                });
            }
        }
        
        if (item.type == ModContent.ItemType<ValhallasDescent>() || item.type == ModContent.ItemType<DivineLotus>() ||
            item.type == ModContent.ItemType<HolyStaff>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                if (tooltip.Text == $"Heals ally and player life by {parts[6]}")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<HeavenlyCloudScepter>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                if (tooltip.Text == $"Heals ally and player life by {parts[6]}")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья";
                }
                
                if (tooltip.Text == "Heals ally and player life equal to your bonus healing")
                {
                    tooltip.Text = "Лечит союзника и игрока на величину, равную вашему бонусному исцелению";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<LifeDisperser>() || item.type == ModContent.ItemType<HereticBreaker>() ||
            item.type == ModContent.ItemType<IridescentStaff>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                if (tooltip.Text == "Heals ally life equal to your bonus healing")
                {
                    tooltip.Text = "Лечит союзника на величину, равную вашему бонусному исцелению";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<LifePulseStaff>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                if (tooltip.Text == "Heals ally and player life equal to your bonus healing (5 Max)")
                {
                    tooltip.Text = "Лечит союзника и игрока на величину, равную вашему бонусному исцелению (максимум 5 единиц)";
                }
                
                if (tooltip.Text == $"Heals ally and player life by {parts[6]} (5 Max)")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья (максимум 5 единиц)";
                }
                
                if (tooltip.Text == $"Heals ally and player life by {parts[6]} (Max)")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья (максимум)";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<LilCherubsWand>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                if (tooltip.Text == "Heals ally life equal to your bonus healing (5 Max)")
                {
                    tooltip.Text = "Лечит союзника на величину, равную вашему бонусному исцелению (максимум 5 единиц)";
                }
                
                if (tooltip.Text == $"Heals ally life by {parts[4]} (5 Max)")
                {
                    tooltip.Text = $"Лечит союзника на {parts[4]} ед. здоровья (максимум 5 единиц)";
                }
                
                if (tooltip.Text == $"Heals ally life by {parts[4]} (Max)")
                {
                    tooltip.Text = $"Лечит союзника на {parts[4]} ед. здоровья (максимум)";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<RottenCod>() || item.type == ModContent.ItemType<SacredBludgeon>() ||
            item.type == ModContent.ItemType<TemplarJudgment>() || item.type == ModContent.ItemType<TheEffuser>() ||
            item.type == ModContent.ItemType<TheStalker>())
        {
            ItemHelper.TranslateTooltip(tooltips, "HealerAmount", tooltip =>
            {
                string[] parts = tooltip.Text.Split(' ');
                if (tooltip.Text == "Heals ally and player life equal to your bonus healing (4 Max)")
                {
                    tooltip.Text = "Лечит союзника и игрока на величину, равную вашему бонусному исцелению (максимум 4 единицы)";
                }
                
                if (tooltip.Text == $"Heals ally and player life by {parts[6]} (4 Max)")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья (максимум 4 единицы)";
                }
                
                if (tooltip.Text == $"Heals ally and player life by {parts[6]} (Max)")
                {
                    tooltip.Text = $"Лечит союзника и игрока на {parts[6]} ед. здоровья (максимум)";
                }
            });
        }
        
        if (item.type == ModContent.ItemType<StonePurple>())
        {
            ItemHelper.TranslateTooltip(tooltips, "Damage", tooltip =>
            {
                tooltip.Text = "1% от здоровья цели в виде чистого урона";
            });
        }
        
        ItemHelper.TranslateTooltip(tooltips, l => l.FullName == "ThoriumMod/AccessoryDamage", line =>
        {
            line.Text = line.Text
                .Replace("% basic damage", "% базового урона")
                .Replace("basic damage", "ед. базового урона");
        });
        
        ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name is "RealityTag" or "TransformationTag" or "ThrowerTag" or "HealerTag", line =>
        {
            line.Text = Language.GetTextValue($"Mods.ThoriumMod.Common.Tooltips.{line.Name}");
        });

        if (item.ModItem is ScytheItem scythe)
        {
            ItemHelper.TranslateTooltip(tooltips, l => l.Mod == "ThoriumMod" && l.Name == "ScytheSoulCharge", line =>
            {
                line.Text = Language.GetTextValue("Mods.ThoriumMod.Common.Tooltips.ScytheSoulCharge", scythe.scytheSoulCharge);
            });
        }
        
        ItemHelper.TranslateTooltip(tooltips, l => l.FullName == "ThoriumMod/ThrowerAmount", line =>
        {
            line.Text = line.Text
                .Replace("Hold right click to store up to", "Удерживайте ПКМ, чтобы накопить до")
                .Replace("needles", "игл");
        });
    }
}