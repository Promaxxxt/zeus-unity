namespace Game3
{
    using System;

    public class TabCommand : BaseCommand
    {
        public static Image menu, menu1;
        public TabCommand(string caption, Action action) : base(caption, action)
        {
            this.caption = caption;
            this.action = action;
            this.w = (menu != null) ? menu.getWidth() : 28;
            this.h = (menu != null) ? menu.getHeight() : 28;
        }
        public static void loadBG()
        {
            menu = GameCanvas.loadImage("/mainImage/myTexture2dnut.png");
            menu1 = GameCanvas.loadImage("/mainImage/myTexture2dnutF.png");
        }
        public override void paint(mGraphics g)
        {
            Image bg = (isFocus && menu1 != null) ? menu1 : menu;
            if (bg != null)
            {
                this.w = bg.getWidth();
                this.h = bg.getHeight();
                g.drawImage(bg, x, y);
            }
            int cx = x + w / 2;
            int cy = y + h / 2 - mFont.tahoma_7b_yellow.getHeight() / 2;
            mFont.tahoma_7b_dark.drawString(g, caption, cx + 1, cy + 1, mFont.CENTER);
            mFont.tahoma_7b_yellow.drawString(g, caption, cx, cy, mFont.CENTER);
        }

        public override bool isPointerInside()
        {
            isFocus = false;
            if (GameCanvas.isPointerHoldIn(x, y, w, h))
            {
                if (GameCanvas.isPointerDown)
                {
                    isFocus = true;
                }
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    return true;
                }
            }
            return false;
        }
        public override void Invoke()
        {
            GameCanvas.clearAllPointerEvent();
            action?.Invoke();
        }
    }
}
