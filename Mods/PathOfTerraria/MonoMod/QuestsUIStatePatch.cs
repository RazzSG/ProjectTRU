using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PathOfTerraria.Common.Systems.Questing;
using PathOfTerraria.Common.UI.Quests;
using PathOfTerraria.Common.UI.Utilities;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.PathOfTerraria.MonoMod;

public class QuestsUIStatePatch : OnPatcher
{
    private static float _textRight;
    private static int _extraHeight;

    public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(UISelectableQuestStep).FindMethod("DrawSelf");

    public override Delegate Delegate => (Action<UISelectableQuestStep, SpriteBatch> orig, UISelectableQuestStep self, SpriteBatch spriteBatch) =>
    {
        CalculatedStyle bounds = self.GetDimensions();
        float right = bounds.X + bounds.Width;

        foreach (UIElement child in self.Children)
            right = Math.Min(right, child.GetDimensions().X);

        _textRight = right - 6f;
        try
        {
            orig(self, spriteBatch);
            self.Height.Pixels += _extraHeight;
        }
        finally
        {
            _textRight = 0f;
            _extraHeight = 0;
        }

        if (self.Height.Pixels != bounds.Height && self.Parent?.Parent is UIList list)
            list.Recalculate();
    };

    private class DrawQuestStepTextPatch : OnPatcher
    {
        private const float TextScale = 0.85f;
        private const int LineHeight = 22;

        public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

        public override MethodInfo ModifiedMethod => typeof(QuestStep).FindMethod("DrawString");

        public override Delegate Delegate => DrawString;

        private void DrawString(Action<string, Vector2, Color, QuestStep.StepCompletion> orig, string text, Vector2 position, Color color, QuestStep.StepCompletion completion)
        {
            position.Y += _extraHeight;
            float width = _textRight - position.X;
            if (_textRight == 0f || FontAssets.ItemStack.Value.MeasureString(text).X * TextScale <= width)
            {
                orig(text, position, color, completion);
                return;
            }
            
            string[] lines = UISimpleWrappableText.WrapText(FontAssets.ItemStack.Value, text, width, TextScale).Split('\n');
            foreach (string line in lines)
            {
                orig(line.TrimEnd(), position, color, completion);
                position.Y += LineHeight;
            }

            _extraHeight += (lines.Length - 1) * LineHeight;
        }
    }
}