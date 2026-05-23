using UnityEngine;

namespace EmpiresRTS.UI
{
    public enum GameIcon
    {
        Worker,
        AgeUp,
        Build,
        IdleCycle,
        House,
        Barracks,
        Mill,
        LumberCamp,
        MiningCamp,
        ArcheryRange,
        Stable,
        Food,
        Wood,
        Stone,
        Gold,
        Fish,
        Wall,
        Tower,
        Castle,
        Move,
        Close
    }

  /// <summary>
  /// Harici asset olmadan runtime ikon uretir (mobil menu icin).
  /// </summary>
    public static class ProceduralIconAtlas
    {
        private static readonly System.Collections.Generic.Dictionary<GameIcon, Texture2D> cache =
            new System.Collections.Generic.Dictionary<GameIcon, Texture2D>();

        public static Texture2D Get(GameIcon icon)
        {
            if (cache.TryGetValue(icon, out var tex) && tex != null)
                return tex;

            tex = CreateIcon(icon);
            cache[icon] = tex;
            return tex;
        }

        private static Texture2D CreateIcon(GameIcon icon)
        {
            const int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            for (int i = 0; i < px.Length; i++)
                px[i] = Color.clear;

            switch (icon)
            {
                case GameIcon.Worker: DrawWorker(px, s); break;
                case GameIcon.AgeUp: DrawAgeUp(px, s); break;
                case GameIcon.Build: DrawBuild(px, s); break;
                case GameIcon.IdleCycle: DrawIdleCycle(px, s); break;
                case GameIcon.House: DrawHouse(px, s); break;
                case GameIcon.Barracks: DrawBarracks(px, s); break;
                case GameIcon.Mill: DrawMill(px, s); break;
                case GameIcon.LumberCamp: DrawLumber(px, s); break;
                case GameIcon.MiningCamp: DrawMining(px, s); break;
                case GameIcon.ArcheryRange: DrawArchery(px, s); break;
                case GameIcon.Stable: DrawStable(px, s); break;
                case GameIcon.Food: DrawBerry(px, s); break;
                case GameIcon.Wood: DrawLog(px, s); break;
                case GameIcon.Stone: DrawStone(px, s); break;
                case GameIcon.Gold: DrawGold(px, s); break;
                case GameIcon.Fish: DrawFish(px, s); break;
                case GameIcon.Wall: DrawWall(px, s); break;
                case GameIcon.Tower: DrawTower(px, s); break;
                case GameIcon.Castle: DrawCastleIcon(px, s); break;
                case GameIcon.Move: DrawMove(px, s); break;
                case GameIcon.Close: DrawClose(px, s); break;
            }

            tex.SetPixels(px);
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            return tex;
        }

        private static void FillCircle(Color[] px, int s, int cx, int cy, int r, Color c)
        {
            for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
            {
                if (x < 0 || y < 0 || x >= s || y >= s) continue;
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    px[y * s + x] = Blend(px[y * s + x], c);
            }
        }

        private static void FillRect(Color[] px, int s, int x0, int y0, int w, int h, Color c)
        {
            for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
            {
                if (x < 0 || y < 0 || x >= s || y >= s) continue;
                px[y * s + x] = Blend(px[y * s + x], c);
            }
        }

        private static Color Blend(Color bg, Color fg)
        {
            float a = fg.a;
            return new Color(
                bg.r * (1 - a) + fg.r * a,
                bg.g * (1 - a) + fg.g * a,
                bg.b * (1 - a) + fg.b * a,
                Mathf.Max(bg.a, fg.a));
        }

        private static void DrawWorker(Color[] px, int s)
        {
            FillCircle(px, s, 32, 18, 10, new Color(0.9f, 0.75f, 0.55f, 1f));
            FillRect(px, s, 22, 28, 20, 26, new Color(0.3f, 0.5f, 0.85f, 1f));
            FillRect(px, s, 38, 30, 6, 22, new Color(0.5f, 0.35f, 0.15f, 1f));
        }

        private static void DrawAgeUp(Color[] px, int s)
        {
            FillRect(px, s, 28, 10, 8, 40, new Color(0.85f, 0.7f, 0.2f, 1f));
            FillCircle(px, s, 32, 14, 12, new Color(0.95f, 0.85f, 0.3f, 1f));
            for (int i = 0; i < 5; i++)
                FillRect(px, s, 10 + i * 10, 48 - i * 2, 8, 4, new Color(0.4f, 0.8f, 0.4f, 1f));
        }

        private static void DrawBuild(Color[] px, int s)
        {
            FillRect(px, s, 14, 36, 36, 8, new Color(0.55f, 0.55f, 0.6f, 1f));
            FillRect(px, s, 30, 12, 8, 28, new Color(0.7f, 0.45f, 0.2f, 1f));
            FillRect(px, s, 10, 8, 14, 8, new Color(0.75f, 0.75f, 0.8f, 1f));
        }

        private static void DrawIdleCycle(Color[] px, int s)
        {
            FillCircle(px, s, 22, 24, 8, new Color(0.85f, 0.7f, 0.5f, 1f));
            FillCircle(px, s, 42, 24, 8, new Color(0.85f, 0.7f, 0.5f, 0.5f));
            FillRect(px, s, 30, 38, 12, 4, new Color(0.9f, 0.9f, 0.95f, 1f));
            FillRect(px, s, 44, 36, 4, 8, new Color(0.9f, 0.9f, 0.95f, 1f));
        }

        private static void DrawHouse(Color[] px, int s)
        {
            FillRect(px, s, 16, 28, 32, 22, new Color(0.75f, 0.55f, 0.35f, 1f));
            for (int i = 0; i < 16; i++)
                FillRect(px, s, 16 + i, 28 - i, 2, 4 + i, new Color(0.6f, 0.2f, 0.15f, 1f));
        }

        private static void DrawBarracks(Color[] px, int s)
        {
            FillRect(px, s, 12, 24, 40, 24, new Color(0.45f, 0.42f, 0.4f, 1f));
            FillRect(px, s, 12, 20, 40, 6, new Color(0.35f, 0.15f, 0.1f, 1f));
            FillRect(px, s, 28, 32, 8, 16, new Color(0.2f, 0.15f, 0.12f, 1f));
        }

        private static void DrawMill(Color[] px, int s)
        {
            FillRect(px, s, 20, 30, 24, 20, new Color(0.7f, 0.65f, 0.55f, 1f));
            FillCircle(px, s, 32, 22, 14, new Color(0.85f, 0.82f, 0.75f, 1f));
            for (int a = 0; a < 4; a++)
            {
                int dx = a % 2 == 0 ? 0 : (a < 2 ? -1 : 1);
                FillRect(px, s, 30 + dx * 14, 10 + (a / 2) * 24, 4, 16, new Color(0.5f, 0.45f, 0.4f, 1f));
            }
        }

        private static void DrawLumber(Color[] px, int s)
        {
            FillRect(px, s, 26, 38, 12, 14, new Color(0.45f, 0.28f, 0.12f, 1f));
            FillCircle(px, s, 32, 22, 14, new Color(0.15f, 0.55f, 0.15f, 1f));
        }

        private static void DrawMining(Color[] px, int s)
        {
            FillRect(px, s, 14, 36, 36, 12, new Color(0.5f, 0.48f, 0.52f, 1f));
            FillRect(px, s, 22, 24, 20, 14, new Color(0.55f, 0.52f, 0.56f, 1f));
            FillRect(px, s, 26, 14, 12, 12, new Color(0.9f, 0.78f, 0.15f, 1f));
        }

        private static void DrawArchery(Color[] px, int s)
        {
            FillRect(px, s, 14, 28, 36, 20, new Color(0.35f, 0.5f, 0.35f, 1f));
            FillRect(px, s, 44, 16, 4, 36, new Color(0.55f, 0.35f, 0.15f, 1f));
            FillCircle(px, s, 40, 20, 6, new Color(0.9f, 0.85f, 0.7f, 1f));
        }

        private static void DrawStable(Color[] px, int s)
        {
            FillRect(px, s, 10, 30, 44, 18, new Color(0.55f, 0.4f, 0.25f, 1f));
            FillCircle(px, s, 32, 22, 10, new Color(0.45f, 0.3f, 0.15f, 1f));
        }

        private static void DrawBerry(Color[] px, int s)
        {
            FillCircle(px, s, 32, 32, 18, new Color(0.2f, 0.65f, 0.15f, 1f));
            FillCircle(px, s, 24, 28, 4, new Color(0.85f, 0.15f, 0.2f, 1f));
            FillCircle(px, s, 38, 26, 4, new Color(0.85f, 0.15f, 0.2f, 1f));
            FillCircle(px, s, 32, 38, 4, new Color(0.85f, 0.15f, 0.2f, 1f));
        }

        private static void DrawLog(Color[] px, int s)
        {
            FillRect(px, s, 12, 26, 40, 14, new Color(0.45f, 0.28f, 0.12f, 1f));
            FillCircle(px, s, 14, 33, 7, new Color(0.6f, 0.45f, 0.25f, 1f));
            FillCircle(px, s, 50, 33, 7, new Color(0.55f, 0.4f, 0.22f, 1f));
        }

        private static void DrawStone(Color[] px, int s)
        {
            FillCircle(px, s, 28, 34, 12, new Color(0.55f, 0.57f, 0.6f, 1f));
            FillCircle(px, s, 40, 30, 10, new Color(0.48f, 0.5f, 0.53f, 1f));
        }

        private static void DrawGold(Color[] px, int s)
        {
            FillRect(px, s, 18, 34, 28, 12, new Color(0.45f, 0.38f, 0.3f, 1f));
            FillRect(px, s, 22, 22, 20, 14, new Color(0.92f, 0.78f, 0.15f, 1f));
        }

        private static void DrawFish(Color[] px, int s)
        {
            FillCircle(px, s, 34, 32, 14, new Color(0.2f, 0.55f, 0.85f, 1f));
            FillCircle(px, s, 18, 32, 6, new Color(0.25f, 0.6f, 0.9f, 1f));
            FillCircle(px, s, 40, 28, 3, Color.white);
        }

        private static void DrawWall(Color[] px, int s)
        {
            for (int i = 0; i < 4; i++)
                FillRect(px, s, 12 + i * 10, 20 + (i % 2) * 6, 8, 28, new Color(0.55f, 0.54f, 0.56f, 1f));
        }

        private static void DrawTower(Color[] px, int s)
        {
            FillRect(px, s, 22, 18, 20, 34, new Color(0.5f, 0.52f, 0.55f, 1f));
            FillCircle(px, s, 32, 16, 10, new Color(0.45f, 0.48f, 0.52f, 1f));
            FillRect(px, s, 28, 36, 8, 10, new Color(0.15f, 0.12f, 0.1f, 1f));
        }

        private static void DrawCastleIcon(Color[] px, int s)
        {
            FillRect(px, s, 14, 24, 36, 26, new Color(0.52f, 0.5f, 0.54f, 1f));
            FillRect(px, s, 12, 38, 10, 12, new Color(0.48f, 0.46f, 0.5f, 1f));
            FillRect(px, s, 42, 38, 10, 12, new Color(0.48f, 0.46f, 0.5f, 1f));
            FillRect(px, s, 28, 40, 8, 10, new Color(0.2f, 0.15f, 0.12f, 1f));
        }

        private static void DrawMove(Color[] px, int s)
        {
            FillRect(px, s, 28, 10, 8, 28, new Color(0.9f, 0.9f, 0.95f, 1f));
            FillRect(px, s, 16, 28, 32, 8, new Color(0.9f, 0.9f, 0.95f, 1f));
            FillRect(px, s, 16, 40, 8, 8, new Color(0.9f, 0.9f, 0.95f, 1f));
            FillRect(px, s, 40, 40, 8, 8, new Color(0.9f, 0.9f, 0.95f, 1f));
        }

        private static void DrawClose(Color[] px, int s)
        {
            FillCircle(px, s, 32, 32, 22, new Color(0.7f, 0.2f, 0.2f, 0.9f));
            for (int i = -12; i <= 12; i++)
            {
                FillRect(px, s, 32 + i - 1, 32 + i - 1, 3, 3, Color.white);
                FillRect(px, s, 32 + i - 1, 32 - i - 1, 3, 3, Color.white);
            }
        }

        public static GameIcon IconForBuilding(Data.BuildingType type)
        {
            switch (type)
            {
                case Data.BuildingType.House: return GameIcon.House;
                case Data.BuildingType.Barracks: return GameIcon.Barracks;
                case Data.BuildingType.Mill: return GameIcon.Mill;
                case Data.BuildingType.LumberCamp: return GameIcon.LumberCamp;
                case Data.BuildingType.MiningCamp: return GameIcon.MiningCamp;
                case Data.BuildingType.ArcheryRange: return GameIcon.ArcheryRange;
                case Data.BuildingType.Stable: return GameIcon.Stable;
                case Data.BuildingType.Wall: return GameIcon.Wall;
                case Data.BuildingType.WatchTower: return GameIcon.Tower;
                case Data.BuildingType.Castle: return GameIcon.Castle;
                default: return GameIcon.Build;
            }
        }
    }
}
