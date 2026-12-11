using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DarkControlPanel
{
    // A thin vertical scroll bar drawn in the dark theme.
    // Drag the thumb, click the track, or use the arrow keys, Page Up, Page Down, Home and End.
    public class DarkScrollBar : Control
    {
        private const int MinThumbHeight = 36;

        private int scrollValue;            // 0 = top, 100 = bottom
        private float thumbRatio = 0.3f;    // how much of the content is visible (0 to 1)
        private bool dragging;
        private bool hovering;
        private int dragOffset;             // distance between the mouse and the top of the thumb

        public event EventHandler ValueChanged;

        public DarkScrollBar()
        {
            Width = 20;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }

        public int Value
        {
            get { return scrollValue; }
            set
            {
                int v = Math.Max(0, Math.Min(100, value));   // keep it between 0 and 100
                if (v == scrollValue) return;

                scrollValue = v;
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }

        // A big thumb means most of the content is already visible, like a real scroll bar.
        public float ThumbRatio
        {
            get { return thumbRatio; }
            set
            {
                thumbRatio = Math.Max(0.05f, Math.Min(1f, value));
                Invalidate();
            }
        }

        private int ThumbHeight
        {
            get { return Math.Max(MinThumbHeight, (int)(Height * thumbRatio)); }
        }

        private int ThumbTop
        {
            get { return (int)((Height - ThumbHeight) * scrollValue / 100f); }
        }

        // Turns a mouse position into a scroll value from 0 to 100.
        private void MoveThumbTo(int mouseY)
        {
            int free = Height - ThumbHeight;
            if (free <= 0) return;
            Value = (int)Math.Round((mouseY - dragOffset) * 100f / free);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            dragging = true;

            // Grab the thumb where we clicked it. Clicking the empty track centres the thumb there.
            bool onThumb = e.Y >= ThumbTop && e.Y <= ThumbTop + ThumbHeight;
            dragOffset = onThumb ? e.Y - ThumbTop : ThumbHeight / 2;

            MoveThumbTo(e.Y);
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) MoveThumbTo(e.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            dragging = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovering = false;
            Invalidate();
        }

        // Tell Windows that these keys belong to this control.
        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Home:
                case Keys.End:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Up) Value -= 5;
            if (e.KeyCode == Keys.Down) Value += 5;
            if (e.KeyCode == Keys.PageUp) Value -= 20;
            if (e.KeyCode == Keys.PageDown) Value += 20;
            if (e.KeyCode == Keys.Home) Value = 0;
            if (e.KeyCode == Keys.End) Value = 100;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int centre = Width / 2;
            Rectangle track = new Rectangle(centre - 3, 0, 6, Height - 1);
            Rectangle thumb = new Rectangle(centre - 4, ThumbTop, 8, ThumbHeight - 1);
            Color thumbColour = (dragging || hovering) ? Theme.Accent : Theme.TextMuted;

            using (GraphicsPath trackPath = Theme.RoundedRect(track, 3))
            using (GraphicsPath thumbPath = Theme.RoundedRect(thumb, 4))
            using (SolidBrush trackBrush = new SolidBrush(Theme.Border))
            using (SolidBrush thumbBrush = new SolidBrush(thumbColour))
            using (Pen focusRing = new Pen(Color.White, 1f))
            {
                g.FillPath(trackBrush, trackPath);
                g.FillPath(thumbBrush, thumbPath);
                if (Focused) g.DrawPath(focusRing, thumbPath);   // small cue for keyboard users
            }
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    }
}
