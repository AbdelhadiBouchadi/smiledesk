using System;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class TreatmentForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly TreatmentRepository repository = new TreatmentRepository();
        // 0 when adding a new treatment
        private readonly int treatmentId;

        public TreatmentForm()
        {
            InitializeComponent();
            ApplyStyles();
            Text = "Add treatment";
            cboDuration.SelectedIndex = -1;
        }

        public TreatmentForm(int treatmentId)
        {
            InitializeComponent();
            ApplyStyles();
            this.treatmentId = treatmentId;
            Text = "Edit treatment";
            lblPriceHint.Visible = true;
        }

        private void ApplyStyles()
        {
            Theme.StyleTextBox(txtName);
            Theme.StyleTextBox(txtPrice);
            Theme.StyleComboBox(cboDuration);
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnSave);
        }

        private void TreatmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (treatmentId == 0)
                {
                    return;
                }
                Treatment treatment = repository.GetById(treatmentId);
                txtName.Text = treatment.Name;
                txtPrice.Text = treatment.Price.ToString(CultureInfo.InvariantCulture);
                cboDuration.SelectedItem = treatment.DurationMinutes + " min";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Session.CurrentUser.IsAdmin)
                {
                    return;
                }
                if (!ValidateForm())
                {
                    return;
                }

                decimal price;
                TryReadPrice(out price);

                Treatment treatment = new Treatment();
                treatment.Id = treatmentId;
                treatment.Name = txtName.Text.Trim();
                treatment.Price = price;
                // the item reads "45 min", the database keeps the number
                treatment.DurationMinutes = Convert.ToInt32(cboDuration.SelectedItem.ToString().Replace(" min", ""));

                if (treatmentId == 0)
                {
                    repository.Add(treatment);
                }
                else
                {
                    // each appointment keeps its own copy of the price, so a new price doesn't touch old balances
                    repository.Update(treatment);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the treatment." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ParrotButton doesn't pass its DialogResult to the form, so Cancel sets it here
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

        // shows the first problem under its field and stops there
        private bool ValidateForm()
        {
            string name = txtName.Text.Trim();
            decimal price;

            if (name == "")
            {
                Theme.ShowFieldError(txtName, lblNameError, "Enter the treatment name.");
                txtName.Focus();
                return false;
            }
            if (repository.NameExists(name, treatmentId))
            {
                Theme.ShowFieldError(txtName, lblNameError, "A treatment with this name already exists.");
                txtName.Focus();
                return false;
            }
            if (txtPrice.Text.Trim() == "")
            {
                Theme.ShowFieldError(txtPrice, lblPriceError, "Enter a price.");
                txtPrice.Focus();
                return false;
            }
            if (!TryReadPrice(out price) || price <= 0)
            {
                Theme.ShowFieldError(txtPrice, lblPriceError, "Enter a price above 0.");
                txtPrice.Focus();
                return false;
            }
            if (cboDuration.SelectedIndex == -1)
            {
                Theme.ShowFieldError(cboDuration, lblDurationError, "Choose a duration.");
                cboDuration.Focus();
                return false;
            }
            return true;
        }

        // a Turkish keyboard types "1500,50", so the comma is read as the decimal point
        private bool TryReadPrice(out decimal price)
        {
            string text = txtPrice.Text.Trim().Replace(",", ".");
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price);
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtName, lblNameError);
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtPrice, lblPriceError);
        }

        private void cboDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(cboDuration, lblDurationError);
        }
    }
}
