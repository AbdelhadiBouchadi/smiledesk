using System.Drawing;
using System.Windows.Forms;

namespace SmileDesk
{
    // the default menu renderer paints blue Office gradients; this keeps the menu flat white and grey
    public class SmileColorTable : ProfessionalColorTable
    {
        public SmileColorTable()
        {
            UseSystemColors = false;
        }

        public override Color MenuStripGradientBegin { get { return Color.White; } }
        public override Color MenuStripGradientEnd { get { return Color.White; } }
        public override Color ToolStripDropDownBackground { get { return Color.White; } }
        public override Color MenuItemSelected { get { return Color.FromArgb(244, 244, 245); } }
        public override Color MenuItemSelectedGradientBegin { get { return Color.FromArgb(244, 244, 245); } }
        public override Color MenuItemSelectedGradientEnd { get { return Color.FromArgb(244, 244, 245); } }
        public override Color MenuItemPressedGradientBegin { get { return Color.FromArgb(244, 244, 245); } }
        public override Color MenuItemPressedGradientEnd { get { return Color.FromArgb(244, 244, 245); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(228, 228, 231); } }
        public override Color MenuBorder { get { return Color.FromArgb(228, 228, 231); } }
        public override Color ImageMarginGradientBegin { get { return Color.White; } }
        public override Color ImageMarginGradientMiddle { get { return Color.White; } }
        public override Color ImageMarginGradientEnd { get { return Color.White; } }
        public override Color SeparatorDark { get { return Color.FromArgb(228, 228, 231); } }
    }
}
