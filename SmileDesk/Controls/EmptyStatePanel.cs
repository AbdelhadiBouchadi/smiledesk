using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmileDesk.Controls
{
    public partial class EmptyStatePanel : UserControl
    {
        public event EventHandler ActionClicked;

        public EmptyStatePanel()
        {
            InitializeComponent();
            Theme.StylePrimary(btnEmptyAction);
        }

        public void ShowState(Image icon, string title, string text, string buttonText, bool primary)
        {
            picEmpty.Image = icon;
            lblEmptyTitle.Text = title;
            lblEmptyText.Text = text;
            btnEmptyAction.ButtonText = buttonText;
            btnEmptyAction.Visible = buttonText != "";
            if (primary)
            {
                Theme.StylePrimary(btnEmptyAction);
            }
            else
            {
                Theme.StyleSecondary(btnEmptyAction);
            }
            CenterChildren();
        }

        // the labels change width with their text, so they are centred again after every change
        private void CenterChildren()
        {
            int top = (pnlInner.Height - 151) / 2;
            picEmpty.Left = (pnlInner.Width - picEmpty.Width) / 2;
            picEmpty.Top = top;
            lblEmptyTitle.Left = (pnlInner.Width - lblEmptyTitle.Width) / 2;
            lblEmptyTitle.Top = top + 61;
            lblEmptyText.Left = (pnlInner.Width - lblEmptyText.Width) / 2;
            lblEmptyText.Top = top + 87;
            btnEmptyAction.Left = (pnlInner.Width - btnEmptyAction.Width) / 2;
            btnEmptyAction.Top = top + 119;
        }

        private void pnlInner_Resize(object sender, EventArgs e)
        {
            CenterChildren();
        }

        private void btnEmptyAction_Click(object sender, EventArgs e)
        {
            try
            {
                if (ActionClicked != null)
                {
                    ActionClicked(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
