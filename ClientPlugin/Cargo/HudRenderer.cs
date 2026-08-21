using System.Text;
using Sandbox.Graphics;
using VRage;
using VRage.Utils;
using VRageMath;

namespace ClientPlugin.Cargo;

public static class HudRenderer
{
    private const string Font = "White";

    public static void Draw(CargoSummary summary, Config cfg)
    {
        if (summary == null) return;

        var textColor = cfg.TextColor;
        var hasAnyData = !summary.IsEmpty;
        var allCategoriesHidden = !cfg.ShowOre && !cfg.ShowIngot && !cfg.ShowComponent && !cfg.ShowAmmo
                                  && !cfg.ShowMass && !cfg.ShowVolume;

        var sb = new StringBuilder(64);
        var pos = new Vector2(cfg.AnchorX, cfg.AnchorY);
        var lineHeight = MyGuiManager.GetFontHeight(Font, cfg.TextScale) * 1.05f;

        if (!string.IsNullOrEmpty(summary.GridName))
        {
            sb.Clear();
            sb.Append("Cargo: ").Append(summary.GridName);
            DrawLine(sb, pos, cfg.TextScale, textColor);
            pos.Y += lineHeight;
        }

        if (allCategoriesHidden)
        {
            sb.Clear();
            sb.Append("  (all categories hidden - open settings)");
            var dimColor = new Color(textColor.R / 2, textColor.G / 2, textColor.B / 2, textColor.A);
            DrawLine(sb, pos, cfg.TextScale * 0.85f, dimColor);
            return;
        }

        if (cfg.ShowMass)
        {
            sb.Clear();
            sb.Append("Mass: ").Append(FormatScaled((double)summary.TotalMass)).Append(" kg");
            DrawLine(sb, pos, cfg.TextScale, textColor);
            pos.Y += lineHeight;
        }

        if (cfg.ShowVolume)
        {
            sb.Clear();
            sb.Append("Volume: ").Append(FormatScaled((double)summary.TotalVolume)).Append(" L");
            DrawLine(sb, pos, cfg.TextScale, textColor);
            pos.Y += lineHeight;
        }

        if (cfg.ShowOre) pos = DrawCategory(pos, "Ore", summary.Ores, cfg, lineHeight, textColor);
        if (cfg.ShowIngot) pos = DrawCategory(pos, "Ingot", summary.Ingots, cfg, lineHeight, textColor);
        if (cfg.ShowComponent) pos = DrawCategory(pos, "Components", summary.Components, cfg, lineHeight, textColor);
        if (cfg.ShowAmmo) pos = DrawCategory(pos, "Ammo", summary.Ammo, cfg, lineHeight, textColor);

        if (!hasAnyData)
        {
            sb.Clear();
            sb.Append("  (empty cargo)");
            var dimColor = new Color(textColor.R / 2, textColor.G / 2, textColor.B / 2, textColor.A);
            DrawLine(sb, pos, cfg.TextScale * 0.85f, dimColor);
        }
    }

    private static Vector2 DrawCategory(
        Vector2 pos, string label, System.Collections.Generic.List<CargoLine> lines,
        Config cfg, float lineHeight, Color textColor)
    {
        var sb = new StringBuilder(64);
        if (lines.Count == 0)
        {
            sb.Append(label).Append(": -");
            DrawLine(sb, pos, cfg.TextScale, textColor);
            return new Vector2(pos.X, pos.Y + lineHeight);
        }

        sb.Append(label);
        DrawLine(sb, pos, cfg.TextScale, textColor);
        pos.Y += lineHeight;

        int top = System.Math.Min(lines.Count, cfg.TopPerCategory);
        for (int i = 0; i < top; i++)
        {
            sb.Clear();
            sb.Append("  ").Append(lines[i].Name).Append(": ").Append(FormatScaled((double)lines[i].RawAmount));
            DrawLine(sb, pos, cfg.TextScale, textColor);
            pos.Y += lineHeight;
        }
        if (lines.Count > top)
        {
            sb.Clear();
            sb.Append("  + ").Append(lines.Count - top).Append(" more");
            DrawLine(sb, pos, cfg.TextScale * 0.9f, textColor);
            pos.Y += lineHeight;
        }
        return pos;
    }

    private static void DrawLine(StringBuilder text, Vector2 pos, float scale, Color color)
    {
        MyGuiManager.DrawString(
            Font,
            text.ToString(),
            pos,
            scale,
            new Color?(color),
            MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_TOP,
            useFullClientArea: false,
            maxTextWidth: float.PositiveInfinity,
            ignoreBounds: false);
    }

    private static string FormatScaled(double v)
    {
        if (double.IsNaN(v)) return "?";
        if (v < 0) return "-" + FormatScaled(-v);
        if (v < 1000) return ((long)System.Math.Round(v)).ToString();

        if (v < 1_000_000)
        {
            double k = v / 1000.0;
            if (k >= 999.95) return "1M";
            return k.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "k";
        }

        if (v < 1_000_000_000)
        {
            double m = v / 1_000_000.0;
            if (m >= 999.95) return "1G";
            return m.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "M";
        }

        double g = v / 1_000_000_000.0;
        return g.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "G";
    }
}
