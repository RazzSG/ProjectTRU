using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using InfernumMode.Content.Achievements;
using InfernumMode.Content.UI;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using MonoMod.Utils;
using ReLogic.Graphics;

namespace CalamityRuTranslate.Mods.InfernumMode.MonoMod;

public class DrawSelfPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Infernum != null && TRuConfig.Instance.InfernumModeLocalization && TranslationHelper.IsRussianLanguage;
    
    public override MethodInfo ModifiedMethod => typeof(InfernumUIAchievementListItem).FindMethod("DrawSelf");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        int descriptionIndex = -1;
        cursor.GotoNext(
            i => i.MatchCallvirt<DynamicSpriteFont>(nameof(DynamicSpriteFont.CreateWrappedText)),
            i => i.MatchStloc(out descriptionIndex));

        cursor.GotoNext(MoveType.After,
            i => i.MatchLdloc(descriptionIndex),
            i => i.MatchLdloc(out _),
            i => i.MatchLdloc(out int colorIndex) && il.Body.Variables[colorIndex].VariableType.Is(typeof(Color)));
        cursor.EmitDelegate((Color _) => new Color(119, 119, 119));

        // Увеличиваем длину для переноса текста на новую строку
        TranslationHelper.ModifyIL(il, 20f, -30f);
    };
}

public class AchievementPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Infernum != null && TRuConfig.Instance.InfernumModeLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodBase ModifiedMethod => typeof(InfernumUIAchievementListItem).FindConstructor(typeof(Achievement), typeof(bool));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, 66f, 72f);
        TranslationHelper.ModifyIL(il, "InfernumMode/Content/Achievements/Textures/InfernumAchievement_InnerPanelBottom_Large", "CalamityRuTranslate/Assets/Sprites/Infernum/InfernumAchievement_InnerPanelBottom_Large");
    };
}