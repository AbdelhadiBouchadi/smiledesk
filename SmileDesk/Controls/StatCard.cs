using System.Windows.Forms;

namespace SmileDesk.Controls
{
    public partial class StatCard : UserControl
    {
        public StatCard()
        {
            InitializeComponent();
            // painted off-screen first, so the border doesn't flicker when the card redraws
            DoubleBuffered = true;
        }

        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; }
        }

        public string Value
        {
            get { return lblValue.Text; }
            set { lblValue.Text = value; }
        }

        public string Hint
        {
            get { return lblHint.Text; }
            set { lblHint.Text = value; }
        }

        private void StatCard_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(e.Graphics, Width, Height);
        }
    }
}
