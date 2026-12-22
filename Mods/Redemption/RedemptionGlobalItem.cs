using System;
using System.Collections.Generic;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Quest;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PreHM.Ammo;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Summon;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public partial class RedemptionGlobalItem : GlobalItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage && TRuConfig.Instance.RedemptionLocalization && ModInstances.Redemption != null;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        ModifyDamageTypes(item, tooltips);

        if (item.ModItem is MoonflareArrow or LunarShot or MoonflareStaff)
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "text", line => line.Text = Language.GetTextValue("Mods.Redemption.Items.MoonflareFragment.NoMoon"));

        if (!string.IsNullOrEmpty(item.BestiaryNotes) && item.ModItem?.Mod == ModInstances.Redemption)
        {
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "BestiaryNotes", line => line.Text = line.Text switch
            {
                "Drops when decapitated" => "Выпадает при обезглавливании",
                "Appears as an NPC" => "Появляется в виде НИПа",
                "Dropped while on fire" => "Выпадает, если враг горит",
                "Dropped when spawned naturally in the caverns" => "Выпадает, если Череполицый землекоп появился в пещерах без призыва",
                "Dropped while the boss is empowered" => "Выпадает, пока босс усилен",
                "Dropped from enemies at the beach after any mech boss is defeated" => "Выпадает из врагов на пляже после победы над любым механическим боссом",
                "Dropped while outside the Soulless Caverns" => "Выпадает за пределами Бездушных пещер",
                "Dropped while inside the Soulless Caverns" => "Выпадает в Бездушных пещерах",
                "Dropped while you don't have the item" => "Выпадает, пока у вас нет этого предмета",
                "Dropped after leaving the Soulless Prison" => "Выпадает после выхода из Бездушной тюрьмы",
                "Dropped while the Fowl Emperor is alive" => "Выпадает, пока жив Кудашный император",
                "Dropped before the Golden Gateway was activated" => "Выпадает до активации золотых врат",
                "Dropped after fighting the boss for 5 minutes" => "Выпадает, если бой с боссом длился не менее 5 минут",
                "Droprate increased based on how many other Ooze Blobs it has absorbed" => "Чем больше других слизистых сгустков поглотил этот сгусток, тем выше шанс выпадения",
                _ => line.Text
            });
        }

        if (item.ModItem is LastLight)
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "HealChargeLine", line => line.Text = line.Text.Replace("Spiritual Charge: ", "Духовная энергия: "));

        if (item.ModItem is SongOfTheAbyss)
        {
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "HoldShift", line => line.Text = Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"));
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "Lore", line => line.Text = "«Эту лиру создали ещё до прихода Бездушных, но их присутствие изменило её.\nГоворят, её звуки привлекали огромного озёрного зверя, пожиравшего и людей, и рыб.\nМало кто решался играть на ней из страха призвать это чудовище»");
        }

        if (item.ModItem is BaseCruxCard)
        {
            if (item.prefix > 0)
            {
                string name = item.Name;
                ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "ItemName", line => line.Text = item.HoverName.Replace(name, char.ToLower(name[0]) + name[1..], StringComparison.OrdinalIgnoreCase));
            }

            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "MaxLife", line => line.Text = line.Text.Replace(" base health", " ед. базового здоровья"));
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "Defense", line => line.Text = line.Text.Replace(" defense", " ед. защиты"));
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "Damage", line =>
            {
                if (line.Text.EndsWith(" урона") && !line.Text.EndsWith(Lang.tip[55].Value))
                    line.Text = line.Text.Replace(" урона", Lang.tip[55].Value);
            });
        }

        if (item.ModItem is BookOfBonuses)
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Redemption" && x.Name == "BonusesLine", line =>
            {
                line.Text = line.Text
                    .Replace("Undiscovered", "Не открыто")
                    .Replace(":Школы ", ":Школа ");
            });

        if (item.shopSpecialCurrency == RedeCurrency.AntiqueDorulCurrency || item.shopSpecialCurrency == RedeCurrency.RuneChipCurrency)
        {
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "SpecialPrice", line =>
            {
                bool doruls = item.shopSpecialCurrency == RedeCurrency.AntiqueDorulCurrency;
                string currency = Language.GetTextValue(doruls ? "Mods.Redemption.Currencies.AntiqueDorulCurrency" : "Mods.Redemption.Currencies.RuneChipCurrency");
                int end = line.Text.IndexOf(" " + currency, StringComparison.Ordinal);
                if (end <= 0 || !int.TryParse(line.Text[(line.Text.LastIndexOf(' ', end - 1) + 1)..end], out int price))
                    return;

                string forms = doruls ? "{^0:античный дорул;античных дорула;античных дорулов}" : "{^0:рунная фишка;рунные фишки;рунных фишек}";
                line.Text = line.Text.Replace(currency, LocalizedText.ApplyPluralization(forms, price));
            });
        }
    }
}
