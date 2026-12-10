using System;

namespace Game1
{
    public static class ZeusSlotBg
    {
        private const int NUM_TIERS = 5;
        private const int NUM_FRAMES = 8;
        private static readonly Image[][] frames = new Image[NUM_TIERS + 1][];
        private static readonly bool[] loaded = new bool[NUM_TIERS + 1];

        private static void EnsureLoaded(int tier)
        {
            if (tier < 1 || tier > NUM_TIERS || loaded[tier]) return;
            loaded[tier] = true;
            frames[tier] = new Image[NUM_FRAMES];
            for (int f = 0; f < NUM_FRAMES; f++)
            {
                frames[tier][f] = GameCanvas.loadImage("/SlotBg/slot_" + tier + "_f" + f + ".png");
            }
        }

        public static int GetTier(Item item)
        {
            if (item == null || item.template == null) return 0;
            int id = item.template.id;
            int type = item.template.type;
            string name = (item.template.name != null) ? item.template.name.ToLower() : "";

            int upg = 0;
            int stars = 0;
            bool isSkh = false;
            if (item.itemOption != null)
            {
                for (int i = 0; i < item.itemOption.Length; i++)
                {
                    ItemOption opt = item.itemOption[i];
                    if (opt == null || opt.optionTemplate == null) continue;
                    int oid = opt.optionTemplate.id;
                    if (oid == 72 && opt.param > upg) upg = opt.param;
                    else if (oid == 107 && opt.param > stars) stars = opt.param;
                    else if (oid >= 127 && oid <= 144) isSkh = true;
                }
            }

            // Tier 5: Hong Mong Ngu Sac (Chi Ton)
            if ((id >= 2200 && id <= 2209) || (id >= 2103 && id <= 2107) || type == 44 || type == 43 || type == 45
                || name.Contains("hồn cốt") || name.Contains("hon cot")
                || name.Contains("thần khí") || name.Contains("than khi")
                || name.Contains("chí tôn") || name.Contains("hồng mông") || name.Contains("vô cực")
                || upg >= 8 || stars >= 10)
                return 5;

            // Tier 4: Hoang Kim Than Vuong (Than Cap)
            if (name.Contains("thần vương") || name.Contains("than vuong")
                || name.Contains("hoàng kim") || name.Contains("long đế") || name.Contains("thần long")
                || name.Contains("thiên sứ") || name.Contains("phá thiên") || name.Contains("vĩnh hằng")
                || upg >= 6 || stars >= 8)
                return 4;

            // Tier 3: Xich Diem Than Hoa (Truyen Thuyet)
            if (name.Contains("samurai") || name.Contains("hủy diệt") || name.Contains("huy diet")
                || name.Contains("tiến hóa") || name.Contains("giáp thần") || name.Contains("giáp luyện tập")
                || type == 21 || type == 11 || type == 32
                || upg >= 4 || stars >= 6)
                return 3;

            // Tier 2: Tu Kim (Su Thi)
            if (isSkh || type == 5 || type == 6
                || name.Contains("thần linh") || name.Contains("porata") || name.Contains("bông tai")
                || name.Contains("sách") || name.Contains("danh hiệu")
                || upg >= 2 || stars >= 4)
                return 2;

            // Tier 1: Lam Ngoc (Hiem)
            if ((id >= 14 && id <= 20) || id == 457
                || name.Contains("hồn hoàn") || name.Contains("ngọc rồng") || name.Contains("thỏi vàng")
                || name.Contains("rương") || name.Contains("sao pha lê") || name.Contains("đá ngũ sắc")
                || upg >= 1 || stars >= 1)
                return 1;

            return 0;
        }

        public static void DrawSlotBg(mGraphics g, Item item, int x, int y, int w, int h)
        {
            int tier = GetTier(item);
            if (tier <= 0) return;
            EnsureLoaded(tier);
            Image[] arr = frames[tier];
            if (arr == null) return;
            int f = (int)((mSystem.currentTimeMillis() / 100L) % NUM_FRAMES);
            if (f < 0) f = 0;
            Image img = arr[f];
            if (img != null)
            {
                g.drawImageScale(img, x, y, w, h, 0);
            }
        }
    }
}
