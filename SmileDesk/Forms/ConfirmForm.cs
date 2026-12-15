using System;
using System.Windows.Forms;

namespace SmileDesk.Forms
{
    public partial class ConfirmForm : ReaLTaiizor.Forms.MetroForm
    {
        public ConfirmForm()
        {
            InitializeComponent();
            Theme.StyleSecondary(btnCancel);
            Theme.StyleDanger(btnConfirm);
            // Cancel has focus first, so pressing Enter by habit doesn't confirm
            ActiveControl = btnCancel;
        }

        public static bool Ask(IWin32Window owner, string title, string message, string confirmText)
        {
            using (ConfirmForm form = new ConfirmForm())
            {
                form.Text = title;
                form.lblMessage.Text = message;
                form.btnConfirm.ButtonText = confirmText;
                return form.ShowDialog(owner) == DialogResult.OK;
            }
        }

        // ParrotButton doesn't pass its DialogResult to the form, so each button sets it here
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult = DialogResult.Cancel;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
