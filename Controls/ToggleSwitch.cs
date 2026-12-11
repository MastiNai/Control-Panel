using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DarkControlPanel
{
    // A small on/off switch drawn by hand. Click it, or press Space, to flip it.
    public class ToggleSwitch : Control
    {
        private bool isOn;
        private float position;                  // 0 = knob on the left (off), 1 = on the right (on)
        private readonly Timer slideTimer = new Timer();

        public event EventHandler CheckedChanged;

        // When false the knob jumps straight to its place instead of sliding.
        public bool Animate { get; set; }

        public ToggleSwitch()
        {
            Size = new Size(54, 28);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            Animate = true;

            slideTimer.Interval = 15;
            slideTimer.Tick += OnSlideTick;
        }

        public bool Checked
        {
            get { return isOn; }
            set
            {
                if (isOn == value) return;
                isOn = value;

                if (Animate)
                {
                    slideTimer.Start();
                }
                else
                {
                    position = isOn ? 1f : 0f;
                    Invalidate();
                }

                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        // Moves the knob a bit closer to its target on every tick (easing).
        private void OnSlideTick(object sender, EventArgs e)
        {
            float target = isOn ? 1f : 0f;
            position += (target - position) * 0.3f;

            if (Math.Abs(target - position) < 0.02f)
            {
                position = target;
                slideTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space) Checked = !Checked;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);
            Color trackColour = Theme.Blend(Theme.TrackOff, Theme.Accent, position);

            using (GraphicsPath path = Theme.RoundedRect(track, Height / 2))
            using (SolidBrush fill = new SolidBrush(trackColour))
            using (Pen outline = new Pen(Theme.TextMuted, 1.5f))
            {
                g.FillPath(fill, path);
                if (Focused) g.DrawPath(outline, path);   // small cue for keyboard users
            }

            int knobSize = Height - 8;
            float knobX = 4 + position * (Width - knobSize - 8);
            using (SolidBrush knob = new SolidBrush(Color.White))
            {
                g.FillEllipse(knob, knobX, 4, knobSize, knobSize);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) slideTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
