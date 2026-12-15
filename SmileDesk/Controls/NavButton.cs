using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmileDesk.Controls
{
    // a sidebar item we paint ourselves, so the icon, the text and the background
    // always change together: normal, hover, selected and keyboard focus
    public class NavButton : Control
    {
        private IconName icon = IconName.LayoutGrid;
        private bool selected;
        private bool hovered;

        public NavButton()
        {
            // double buffering stops the flicker when the hover colour changes
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Size = new Size(208, 36);
            Font = Theme.BodyFont;
            BackColor = Theme.Subtle;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        [DefaultValue(IconName.LayoutGrid)]
        public IconName Icon
        {
            get { return icon; }
            set
            {
                icon = value;
                Invalidate();
            }
        }

        // selecting one item clears the other NavButtons in the same panel
        [DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set
            {
                selected = value;
                if (selected && Parent != null)
                {
                    foreach (Control control in Parent.Controls)
                    {
                        NavButton other = control as NavButton;
                        if (other != null && other != this)
                        {
                            other.selected = false;
                            other.Invalidate();
                        }
                    }
                }
                Invalidate();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            Selected = true;
            base.OnClick(e);
        }

        // Enter and Space open the page, like a normal button
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill = BackColor;
            Color foreground = Theme.SecondaryText;
            Font font = Font;
            if (!Enabled)
            {
                foreground = Theme.Placeholder;
            }
            else if (selected)
            {
                fill = Theme.AccentSubtle;
                foreground = Theme.Primary;
                font = Theme.ButtonFont;
            }
            else if (hovered)
            {
                fill = Theme.Muted;
                foreground = Theme.Foreground;
            }

            // the background is inset by one pixel so the antialiased corners stay inside the control
            RectangleF box = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = new GraphicsPath())
            {
                Theme.AddRoundedRectangle(path, box, 6);
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    graphics.FillPath(brush, path);
                }
                // ShowFocusCues is only true after Tab, so a mouse click shows no ring
                if (Focused && ShowFocusCues)
                {
                    using (Pen pen = new Pen(Theme.Focus, 1))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }

            Rectangle iconBounds = new Rectangle(10, (Height - 16) / 2, 16, 16);
            // 2.5 on the 24 grid is about 1.7 px at 16 px: Lucide's 2 looks too faint this small
            Icons.Draw(graphics, icon, iconBounds, foreground, 2.5f);

            Rectangle textBounds = new Rectangle(36, 0, Width - 44, Height);
            TextRenderer.DrawText(graphics, Text, font, textBounds, foreground, fill, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
