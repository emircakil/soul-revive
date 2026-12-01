using System;
using System.Drawing;
#if PORTABLE
using Bitmap = SoulsRevive.Cross.PixelBitmap;
using Graphics = SoulsRevive.Cross.PixelGraphics;
#endif
namespace SoulsRevive
{
    /// <summary>What the desktop mascot is doing.</summary>
    public enum MascotPose { Reading, Drinking, Sleeping, Paused, Alert }

    static partial class PixelArt
    {
        /// <summary>Mascot sprite size in art pixels; the shells draw it at 3x.</summary>
        public const int MascotWidth = 44, MascotHeight = 40;
        /// <summary>Frames between page turns while reading (8 frames per second).</summary>
        public const int PageTurnFrames = 64;

        public static MascotPose MascotPoseFor(TimerEngine engine)
        {
            var p = engine.P;
            if (p.Chill) return MascotPose.Drinking;
            if (p.InBreak) return MascotPose.Sleeping;
            if (engine.Due) return MascotPose.Alert;
            if (p.Paused) return MascotPose.Paused;
            return MascotPose.Reading;
        }

        /// <summary>
        /// The knight as a small desktop mascot on a transparent background: sitting on a log and
        /// reading while you work, asleep during breaks, sipping a mug in chill mode and waving
        /// when a break is due.
        /// </summary>
        public static Bitmap Mascot(MascotPose pose, int frame)
        {
            var image = new Bitmap(MascotWidth, MascotHeight);
            using (var g = Graphics.FromImage(image))
            {
                g.Clear(Color.Transparent);
#if !PORTABLE
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
#endif
                int breath = pose == MascotPose.Sleeping ? (frame / 16) % 2 : (frame / 12) % 2;
                // Log seat.
                R(g, "#2B1C16", 5, 33, 34, 6); R(g, "#6B4229", 6, 34, 32, 4); R(g, "#96613A", 6, 34, 32, 2);
                R(g, "#C28A50", 35, 34, 3, 4); R(g, "#8B5A36", 36, 35, 1, 2);
                using (new ArmorInk(true))
                {
                    DrawMascotCape(g, breath);
                    DrawMascotLegs(g);
                    DrawMascotBody(g, breath);
                }
                switch (pose)
                {
                    case MascotPose.Reading: DrawMascotReading(g, frame, breath); break;
                    case MascotPose.Drinking: DrawMascotDrinking(g, frame, breath); break;
                    case MascotPose.Sleeping: DrawMascotSleeping(g, frame, breath); break;
                    case MascotPose.Paused: DrawMascotPaused(g, breath); break;
                    default: DrawMascotAlert(g, frame, breath); break;
                }
            }
            return image;
        }

        static void DrawMascotCape(Graphics g, int breath)
        {
            Poly(g, "#5F2A2D", 12, 15 + breath, 32, 15 + breath, 35, 34, 9, 34);
            Poly(g, "#8E3B37", 13, 16 + breath, 18, 16 + breath, 14, 33, 10, 33);
        }

        static void DrawMascotLegs(Graphics g)
        {
            R(g, "#22272E", 11, 27, 22, 7);
            R(g, "#58626E", 12, 28, 9, 5); R(g, "#485360", 23, 28, 9, 5);
            R(g, "#A1ABB2", 13, 28, 4, 2); R(g, "#8A97A0", 26, 28, 4, 2);
            R(g, "#22272E", 12, 32, 7, 4); R(g, "#22272E", 25, 32, 7, 4);
            R(g, "#4C5763", 13, 32, 5, 3); R(g, "#4C5763", 26, 32, 5, 3);
            R(g, "#2E3540", 10, 35, 9, 3); R(g, "#2E3540", 25, 35, 9, 3);
            R(g, "#7F8A93", 11, 35, 7, 1); R(g, "#7F8A93", 26, 35, 7, 1);
        }

        static void DrawMascotBody(Graphics g, int y)
        {
            R(g, "#22272E", 13, 14 + y, 18, 14);
            R(g, "#6F7983", 14, 15 + y, 16, 12);
            R(g, "#9BA6AE", 15, 16 + y, 5, 6); R(g, "#545E69", 25, 16 + y, 4, 10);
            R(g, "#2B2A27", 14, 24 + y, 16, 2); R(g, "#C49A57", 21, 24 + y, 3, 2);
            R(g, "#22272E", 10, 14 + y, 6, 6); R(g, "#22272E", 28, 14 + y, 6, 6);
            R(g, "#A1ABB2", 11, 15 + y, 4, 4); R(g, "#8A97A0", 29, 15 + y, 4, 4);
        }

        /// <param name="glow">Visor glow: 0 off (asleep), 1 normal, 2 looking down.</param>
        static void DrawMascotHead(Graphics g, int dx, int dy, int glow)
        {
            using (new ArmorInk(true))
            {
                R(g, "#22272E", 15 + dx, 3 + dy, 14, 12);
                R(g, "#8F9AA3", 16 + dx, 4 + dy, 12, 10);
                R(g, "#BAC4C7", 17 + dx, 5 + dy, 3, 6);
                R(g, "#1B2026", 17 + dx, 8 + dy, 10, 2);
                R(g, "#1B2026", 19 + dx, 11 + dy, 1, 1); R(g, "#1B2026", 21 + dx, 11 + dy, 1, 1); R(g, "#1B2026", 23 + dx, 11 + dy, 1, 1);
            }
            R(g, "#C49A57", 21 + dx, 1 + dy, 2, 3);
            if (glow > 0) { int eye = glow == 2 ? 9 : 8; R(g, "#E6B36D", 19 + dx, eye + dy, 2, 1); R(g, "#E6B36D", 24 + dx, eye + dy, 2, 1); }
        }

        static void DrawMascotArm(Graphics g, int x, int top, int length)
        {
            using (new ArmorInk(true)) { R(g, "#22272E", x, top, 4, length); R(g, "#7C8892", x + 1, top, 2, length - 1); }
        }
        static void DrawMascotHand(Graphics g, int x, int y)
        {
            using (new ArmorInk(true)) { R(g, "#22272E", x, y, 5, 5); R(g, "#869B9F", x + 1, y + 1, 3, 3); }
        }
        static void DrawClosedBook(Graphics g, int x, int y)
        {
            R(g, "#3B2418", x, y, 18, 5); R(g, "#7A3A22", x + 1, y + 1, 16, 3); R(g, "#E9DDC0", x + 1, y + 3, 16, 1); R(g, "#C49A57", x + 8, y + 1, 2, 3);
        }

        static void DrawMascotReading(Graphics g, int frame, int y)
        {
            DrawMascotHead(g, 0, y + 1, 2);
            DrawMascotArm(g, 10, 19 + y, 7); DrawMascotArm(g, 30, 19 + y, 7);
            // Open book on the lap.
            R(g, "#3B2418", 11, 20 + y, 22, 8);
            R(g, "#E9DDC0", 12, 21 + y, 9, 6); R(g, "#F3E9CF", 23, 21 + y, 9, 6); R(g, "#8B5A36", 21, 20 + y, 2, 8);
            foreach (int line in new[] { 22, 24 })
            { R(g, "#B2A27F", 13, line + y, line == 22 ? 7 : 6, 1); R(g, "#B2A27F", 24, line + y, line == 22 ? 7 : 5, 1); }
            // Every few seconds a page lifts, stands up and settles on the left.
            int turn = frame % PageTurnFrames;
            if (turn == 0) R(g, "#FFF7E0", 23, 20 + y, 9, 6);
            else if (turn == 1) R(g, "#FFF7E0", 22, 19 + y, 6, 7);
            else if (turn == 2) R(g, "#FFF7E0", 21, 17 + y, 2, 9);
            else if (turn == 3) R(g, "#FFF7E0", 16, 19 + y, 6, 7);
            else if (turn == 4) R(g, "#FFF7E0", 12, 20 + y, 9, 6);
            DrawMascotHand(g, 9, 24 + y); DrawMascotHand(g, 30, 24 + y);
        }

        static void DrawMascotPaused(Graphics g, int y)
        {
            DrawMascotHead(g, 0, y, 1);
            DrawClosedBook(g, 13, 23 + y);
            DrawMascotArm(g, 10, 19 + y, 6); DrawMascotArm(g, 30, 19 + y, 6);
            DrawMascotHand(g, 10, 23 + y); DrawMascotHand(g, 29, 23 + y);
        }

        static void DrawMascotSleeping(Graphics g, int frame, int y)
        {
            // Head drooped to one side, visor dark, book closed on the lap.
            DrawMascotHead(g, 1, y + 3, 0);
            DrawClosedBook(g, 13, 23 + y);
            DrawMascotArm(g, 10, 19 + y, 6); DrawMascotArm(g, 30, 19 + y, 6);
            DrawMascotHand(g, 10, 23 + y); DrawMascotHand(g, 29, 23 + y);
            for (int k = 0; k < 2; k++)
            {
                int rise = (frame / 3 + k * 10) % 20;
                int size = rise < 8 ? 4 : 5, x = 31 + rise / 3, top = 12 - rise / 2;
                // A dark drop shadow keeps the light Z readable on any wallpaper.
                DrawZ(g, "#22272E", x + 1, top + 1, size);
                DrawZ(g, rise < 14 ? "#E7EBDD" : "#9AA3AE", x, top, size);
            }
        }

        static void DrawZ(Graphics g, string ink, int x, int top, int size)
        {
            R(g, ink, x, top, size, 1);
            for (int d = 1; d < size - 1; d++) R(g, ink, x + size - 1 - d, top + d, 1, 1);
            R(g, ink, x, top + size - 1, size, 1);
        }

        static void DrawMascotDrinking(Graphics g, int frame, int y)
        {
            // A slow sip every four seconds, then a little tune.
            int cycle = frame % 32;
            int lift = cycle < 18 ? 0 : cycle < 20 ? 1 : cycle < 28 ? 2 : cycle < 30 ? 1 : 0;
            DrawMascotHead(g, 0, y - (lift == 2 ? 1 : 0), 1);
            DrawMascotArm(g, 10, 19 + y, 8); DrawMascotHand(g, 10, 26 + y);
            int mugX = lift == 0 ? 31 : lift == 1 ? 29 : 26, mugY = (lift == 0 ? 19 : lift == 1 ? 13 : 7) + y;
            DrawMascotArm(g, 30, 19 + y, Math.Max(3, mugY + 6 - (19 + y)));
            R(g, "#2B1C16", mugX, mugY, 8, 10); R(g, "#7A4A2A", mugX + 1, mugY + 2, 6, 7);
            R(g, "#C49A57", mugX + 1, mugY + 4, 6, 1); R(g, "#C49A57", mugX + 1, mugY + 7, 6, 1);
            R(g, "#F3E9CF", mugX + 1, mugY, 6, 2); R(g, "#F3E9CF", mugX + 2, mugY + 2, 1, 1);
            R(g, "#2B1C16", mugX + 7, mugY + 3, 3, 5); R(g, "#7A4A2A", mugX + 8, mugY + 4, 1, 3);
            DrawMascotHand(g, mugX + 1, mugY + 5);
            if (cycle < 16)
            {
                int top = 14 - cycle / 2, x = 37 + (cycle / 4) % 2;
                foreach (var (ink, o) in new[] { ("#22272E", 1), ("#E9B86B", 0) })
                {
                    R(g, ink, x + 2 + o, top + o, 1, 5); R(g, ink, x + o, top + 4 + o, 3, 2);
                    R(g, ink, x + 3 + o, top + o, 2, 1); R(g, ink, x + 4 + o, top + 1 + o, 1, 1);
                }
            }
        }

        static void DrawMascotAlert(Graphics g, int frame, int y)
        {
            DrawMascotHead(g, 0, y, 1);
            DrawClosedBook(g, 13, 23 + y);
            DrawMascotArm(g, 10, 19 + y, 6); DrawMascotHand(g, 10, 23 + y);
            // Waving arm and a speech bubble with a pulsing "!".
            int wave = (frame / 3) % 2 * 2;
            DrawMascotArm(g, 30, 7 + y, 10); DrawMascotHand(g, 29 + wave, 3 + y);
            R(g, "#22272E", 34, 0, 10, 11); R(g, "#F3E9CF", 35, 1, 8, 9); R(g, "#F3E9CF", 34, 11, 2, 2);
            string mark = (frame / 4) % 2 == 0 ? "#B03A2E" : "#E2673F";
            R(g, mark, 38, 2, 2, 5); R(g, mark, 38, 8, 2, 1);
        }
    }
}
