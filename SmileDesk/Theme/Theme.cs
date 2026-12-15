using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

namespace SmileDesk
{
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(255, 255, 255);
        public static readonly Color Subtle = Color.FromArgb(250, 250, 250);
        public static readonly Color Muted = Color.FromArgb(244, 244, 245);
        public static readonly Color Border = Color.FromArgb(228, 228, 231);
        public static readonly Color Input = Color.FromArgb(212, 212, 216);
        public static readonly Color Placeholder = Color.FromArgb(161, 161, 170);
        public static readonly Color MutedText = Color.FromArgb(113, 113, 122);
        public static readonly Color SecondaryText = Color.FromArgb(82, 82, 91);
        public static readonly Color Foreground = Color.FromArgb(24, 24, 27);
        public static readonly Color AccentSubtle = Color.FromArgb(240, 253, 250);
        public static readonly Color Focus = Color.FromArgb(13, 148, 136);
        public static readonly Color Primary = Color.FromArgb(15, 118, 110);
        public static readonly Color PrimaryHover = Color.FromArgb(17, 94, 89);
        public static readonly Color PrimaryPressed = Color.FromArgb(19, 78, 74);
        public static readonly Color Destructive = Color.FromArgb(220, 38, 38);
        public static readonly Color DestructiveHover = Color.FromArgb(185, 28, 28);
        public static readonly Color DestructiveSubtle = Color.FromArgb(254, 242, 242);

        // "Segoe UI Semibold" is its own font family in WinForms, not FontStyle.Bold
        public static readonly Font StatValueFont = new Font("Segoe UI Semibold", 20.25F);
        public static readonly Font PageTitleFont = new Font("Segoe UI Semibold", 15.75F);
        public static readonly Font SectionTitleFont = new Font("Segoe UI Semibold", 12F);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.75F);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 9.75F);
        public static readonly Font LabelFont = new Font("Segoe UI Semibold", 9F);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F);
        public static readonly Font HintFont = new Font("Segoe UI", 8.25F);
        public static readonly Font OverlineFont = new Font("Segoe UI Semibold", 8.25F);

        // the style name goes in Tag so SetEnabled can put the colours back;
        // ButtonImage is cleared because ParrotButton ships with a 72 px sample image
        public static void StylePrimary(ParrotButton b)
        {
            b.Tag = "primary";
            b.ButtonImage = null;
            b.BackgroundColor = Primary;
            b.HoverBackgroundColor = PrimaryHover;
            b.ClickBackColor = PrimaryPressed;
            b.TextColor = Color.White;
            b.HoverTextColor = Color.White;
            b.ClickTextColor = Color.White;
        }

        public static void StyleSecondary(ParrotButton b)
        {
            b.Tag = "secondary";
            b.ButtonImage = null;
            b.BackgroundColor = Muted;
            b.HoverBackgroundColor = Border;
            b.ClickBackColor = Input;
            b.TextColor = Foreground;
            b.HoverTextColor = Foreground;
            b.ClickTextColor = Foreground;
        }

        public static void StyleDelete(ParrotButton b)
        {
            b.Tag = "delete";
            b.ButtonImage = null;
            b.BackgroundColor = Muted;
            b.HoverBackgroundColor = DestructiveSubtle;
            b.ClickBackColor = DestructiveSubtle;
            b.TextColor = Destructive;
            b.HoverTextColor = DestructiveHover;
            b.ClickTextColor = DestructiveHover;
        }

        public static void StyleDanger(ParrotButton b)
        {
            b.Tag = "danger";
            b.ButtonImage = null;
            b.BackgroundColor = Destructive;
            b.HoverBackgroundColor = DestructiveHover;
            b.ClickBackColor = DestructiveHover;
            b.TextColor = Color.White;
            b.HoverTextColor = Color.White;
            b.ClickTextColor = Color.White;
        }

        // ParrotButton has no disabled colours, so a disabled button is repainted grey by hand
        public static void SetEnabled(ParrotButton b, bool on)
        {
            b.Enabled = on;
            if (!on)
            {
                b.BackgroundColor = Muted;
                b.HoverBackgroundColor = Muted;
                b.ClickBackColor = Muted;
                b.TextColor = Placeholder;
                b.HoverTextColor = Placeholder;
                b.ClickTextColor = Placeholder;
            }
            else if ((string)b.Tag == "primary")
            {
                StylePrimary(b);
            }
            else if ((string)b.Tag == "delete")
            {
                StyleDelete(b);
            }
            else if ((string)b.Tag == "danger")
            {
                StyleDanger(b);
            }
            else
            {
                StyleSecondary(b);
            }
            b.Invalidate();
        }

        public static void StyleTextBox(MetroTextBox t)
        {
            t.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            t.IsDerivedStyle = false;
            t.BackColor = Background;
            t.ForeColor = Foreground;
            t.BorderColor = Input;
            t.HoverColor = Placeholder;
            t.DisabledBackColor = Subtle;
            t.DisabledBorderColor = Border;
            t.DisabledForeColor = Placeholder;
            // MetroTextBox only knows hover, so the focus border is swapped by hand
            t.Enter += new EventHandler(TextBox_Enter);
            t.Leave += new EventHandler(TextBox_Leave);
        }

        private static void TextBox_Enter(object sender, EventArgs e)
        {
            MetroTextBox t = (MetroTextBox)sender;
            if (t.BorderColor != Destructive)
            {
                t.BorderColor = Focus;
            }
        }

        // Leave is raised by the inner TextBox, so the sender is that TextBox and not the MetroTextBox
        private static void TextBox_Leave(object sender, EventArgs e)
        {
            MetroTextBox t = (MetroTextBox)((Control)sender).Parent;
            if (t.BorderColor != Destructive)
            {
                t.BorderColor = Input;
            }
        }

        public static void ShowFieldError(MetroTextBox t, Label error, string message)
        {
            t.BorderColor = Destructive;
            t.HoverColor = Destructive;
            error.Text = message;
            error.Visible = true;
        }

        public static void ClearFieldError(MetroTextBox t, Label error)
        {
            if (t.BorderColor == Destructive)
            {
                t.BorderColor = t.ContainsFocus ? Focus : Input;
            }
            t.HoverColor = Placeholder;
            error.Visible = false;
        }

        public static void ShowFieldError(MetroComboBox c, Label error, string message)
        {
            c.BorderColor = Destructive;
            c.Invalidate();
            error.Text = message;
            error.Visible = true;
        }

        public static void ClearFieldError(MetroComboBox c, Label error)
        {
            c.BorderColor = Input;
            c.Invalidate();
            error.Visible = false;
        }

        public static void StyleComboBox(MetroComboBox c)
        {
            c.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            c.IsDerivedStyle = false;
            c.BackColor = Background;
            c.BackgroundColor = Background;
            c.ForeColor = Foreground;
            c.BorderColor = Input;
            c.ArrowColor = MutedText;
            c.SelectedItemBackColor = AccentSubtle;
            c.SelectedItemForeColor = Foreground;
            c.DisabledBackColor = Subtle;
            c.DisabledBorderColor = Border;
            c.DisabledForeColor = Placeholder;
        }

        public static void StyleCheck(HopeCheckBox c)
        {
            c.EnabledCheckedColor = Focus;
            c.EnabledUncheckedColor = Input;
            c.CheckedColor = Foreground;
            c.EnabledStringColor = Foreground;
            c.DisabledColor = Border;
            c.DisabledStringColor = Placeholder;
            c.BackColor = Background;
        }

        public static void StyleRadio(HopeRadioButton r)
        {
            r.EnabledCheckedColor = Focus;
            r.EnabledUncheckedColor = Input;
            r.CheckedColor = Foreground;
            r.EnabledStringColor = Foreground;
            r.DisabledColor = Border;
            r.DisabledStringColor = Placeholder;
            r.BackColor = Background;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Background;
            g.CellBorderStyle = DataGridViewCellBorderStyle.None;
            g.RowHeadersVisible = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoGenerateColumns = false;
            g.RowTemplate.Height = 36;

            // without this the header ignores our colours and uses the Windows theme
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersDefaultCellStyle.BackColor = Muted;
            g.ColumnHeadersDefaultCellStyle.ForeColor = SecondaryText;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Muted;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = SecondaryText;
            g.ColumnHeadersDefaultCellStyle.Font = LabelFont;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            g.DefaultCellStyle.BackColor = Background;
            g.DefaultCellStyle.ForeColor = Foreground;
            g.DefaultCellStyle.Font = BodyFont;
            g.DefaultCellStyle.SelectionBackColor = AccentSubtle;
            g.DefaultCellStyle.SelectionForeColor = Foreground;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Subtle;
        }

        // a Panel can't round its own corners, so cards draw an 8 px rounded border in Paint
        public static void DrawCardBorder(Graphics graphics, int width, int height)
        {
            int diameter = 16;
            int right = width - 1 - diameter;
            int bottom = height - 1 - diameter;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(right, 0, diameter, diameter, 270, 90);
                path.AddArc(right, bottom, diameter, diameter, 0, 90);
                path.AddArc(0, bottom, diameter, diameter, 90, 90);
                path.CloseFigure();
                using (Pen pen = new Pen(Border, 1))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.DrawPath(pen, path);
                }
            }
        }

        // adds a closed rounded rectangle to a path; used by NavButton and the icons
        public static void AddRoundedRectangle(GraphicsPath path, RectangleF r, float radius)
        {
            float d = radius * 2;
            path.StartFigure();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
        }

        // whole amounts without decimals ("₺4,250"), others with two ("₺1,250.50")
        public static string Money(decimal value)
        {
            CultureInfo english = CultureInfo.GetCultureInfo("en-US");
            if (value == Math.Floor(value))
            {
                return "₺" + value.ToString("N0", english);
            }
            return "₺" + value.ToString("N2", english);
        }
    }
}
