using System.Windows.Forms;

namespace SmileDesk.Controls
{
    // stands in for a page until its own module replaces it
    public partial class PlaceholderControl : UserControl
    {
        public PlaceholderControl()
        {
            InitializeComponent();
        }

        public PlaceholderControl(string pageTitle) : this()
        {
            PageTitle = pageTitle;
        }

        public string PageTitle
        {
            get { return lblPageTitle.Text; }
            set { lblPageTitle.Text = value; }
        }
    }
}
