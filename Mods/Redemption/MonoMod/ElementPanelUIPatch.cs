using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Redemption.UI;
using ReLogic.Graphics;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class ElementPanelUIPatch : ILPatcher
{
    private const float TextScale = 0.875f;

    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    
    public override MethodInfo ModifiedMethod => typeof(ElementPanelUI).FindMethod(nameof(ElementPanelUI.Draw));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, 267, 241);
        TranslationHelper.ModifyIL(il, 90f, 138f);
        TranslationHelper.ModifyIL(il, 90f, 138f, 2);
        TranslationHelper.ModifyIL(il, "\n -", "\n ");
        TranslationHelper.ModifyIL(il, "\n -", "\n ", 2);
        
        ILCursor cursor = new(il);
        for (int i = 0; i < 3; i++)
        {
            cursor.GotoNext(instruction => instruction.MatchCall(typeof(ChatManager), nameof(ChatManager.DrawColorCodedStringWithShadow)), instruction => instruction.MatchPop());
            cursor.RemoveRange(2);
            cursor.EmitDelegate(DrawLabels);
        }
    };

    private static void DrawLabels(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, float maxWidth, float spread)
    {
        if (font == FontAssets.DeathText.Value)
        {
            position += font.MeasureString(text) * scale * ((1f - TextScale) / 2f);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, text, position, color, rotation, origin, scale * TextScale, maxWidth, spread);
            return;
        }

        float lineHeight = font.LineSpacing * scale.Y;
        position.Y += lineHeight * (1f - TextScale) / 2f;
        foreach (string line in text.Replace("Школы ", "Школа ").Split('\n'))
        {
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, line, position, color, rotation, origin, scale * TextScale, maxWidth, spread);
            position.Y += lineHeight;
        }
    }
}
