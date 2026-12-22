using CalamityRuTranslate.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityRuTranslate.Mods.CalamityMod.Content.Tiles;

public class YharonPhase2MusicBox : ModTile
{
    private Asset<Texture2D> _glowTexture;

    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Calamity != null;
    }
    
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileObsidianKill[Type] = true;
        TileID.Sets.DisableSmartCursor[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.newTile.Origin = new Point16(0, 1);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.DrawYOffset = 2;
        TileObjectData.newTile.StyleLineSkip = 2;
        TileObjectData.addTile(Type);
        AddMapEntry(new Color(191, 142, 111), Language.GetText("ItemName.MusicBox"));

        _glowTexture = ModContent.Request<Texture2D>(Texture + "_Glow");
    }

    public override void MouseOver(int i, int j)
    {
        Player localPlayer = Main.LocalPlayer;
        localPlayer.noThrow = 2;
        localPlayer.cursorItemIconEnabled = true;
        localPlayer.cursorItemIconID = ModContent.ItemType<Items.YharonPhase2MusicBox>();
    }

    public override bool CreateDust(int i, int j, ref int type)
    {
        return false;
    }

    public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
    {
        return true;
    }
    
    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        drawData.glowTexture = _glowTexture.Value;
        drawData.glowSourceRect = new Rectangle(drawData.tileFrameX, drawData.tileFrameY, drawData.tileWidth, drawData.tileHeight);
        drawData.glowColor = Color.White;
    }

    public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
    {
        if (!visible || tileFrameX != 36 || tileFrameY % 36 != 0 || (int)Main.timeForVisualEffects % 7 != 0 || !Main.rand.NextBool(3))
            return;

        int musicNote = Main.rand.Next(570, 573);
        Vector2 spawnPosition = new Vector2(i * 16 + 8, j * 16 - 8);
        Vector2 noteMovement = new Vector2(Main.WindForVisuals * 2f, -0.5f);
        noteMovement.X *= Main.rand.NextFloat(0.5f, 1.5f);
        noteMovement.Y *= Main.rand.NextFloat(0.5f, 1.5f);
        switch (musicNote)
        {
            case 572:
                spawnPosition.X -= 8f;
                break;
            case 571:
                spawnPosition.X -= 4f;
                break;
        }

        Gore.NewGore(new EntitySource_TileUpdate(i, j), spawnPosition, noteMovement, musicNote, 0.8f);
    }
}