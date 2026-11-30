using Dalamud.Bindings.ImGui;
using System.Numerics;

namespace PunishLib.ImGuiMethods
{
    /// <summary>
    /// The Nocturne Works color palette, for use by plugins built on
    /// this fork of PunishLib. The values mirror the Nocturne theme
    /// used by the Nocturne Works fork of MirageUI.
    /// </summary>
    public static class NocturneTheme
    {
        private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);

        /// <summary>Window background. #05060F</summary>
        public static readonly Vector4 WindowBg = Rgb(0x05, 0x06, 0x0F);

        /// <summary>Title bar background. #0A0C1A</summary>
        public static readonly Vector4 TitleBg = Rgb(0x0A, 0x0C, 0x1A);

        /// <summary>Frame background. #12141F</summary>
        public static readonly Vector4 FrameBg = Rgb(0x12, 0x14, 0x1F);

        /// <summary>Accent color. #22D3EE</summary>
        public static readonly Vector4 Accent = Rgb(0x22, 0xD3, 0xEE);

        /// <summary>Pink highlight color. #FF7AD9</summary>
        public static readonly Vector4 Pink = Rgb(0xFF, 0x7A, 0xD9);

        /// <summary>Secondary text color. #9AA7BD</summary>
        public static readonly Vector4 TextSecondary = Rgb(0x9A, 0xA7, 0xBD);

        /// <summary>
        /// Applies the Nocturne palette to the current ImGui style in
        /// one call. Call this while setting up a window, before
        /// drawing it.
        /// </summary>
        public static void Apply()
        {
            var colors = ImGui.GetStyle().Colors;
            colors[(int)ImGuiCol.WindowBg] = WindowBg;
            colors[(int)ImGuiCol.TitleBg] = TitleBg;
            colors[(int)ImGuiCol.TitleBgActive] = TitleBg;
            colors[(int)ImGuiCol.FrameBg] = FrameBg;
            colors[(int)ImGuiCol.FrameBgHovered] = Accent;
            colors[(int)ImGuiCol.Header] = Accent;
            colors[(int)ImGuiCol.CheckMark] = Accent;
            colors[(int)ImGuiCol.Separator] = Pink;
            colors[(int)ImGuiCol.TextDisabled] = TextSecondary;
        }
    }
}
