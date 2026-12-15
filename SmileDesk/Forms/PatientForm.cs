using System;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class PatientForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly PatientRepository repository = new PatientRepository();
        // 0 when adding a new patient
        private readonly int patientId;

        public PatientForm()
        {
            InitializeComponent();
            ApplyStyles();
            Text = "Add patient";
            dtpBirthDate.Value = DateTime.Today.AddYears(-30);
        }

        public PatientForm(int patientId)
        {
            InitializeComponent();
            ApplyStyles();
            this.patientId = patientId;
            Text = "Edit patient";
            dtpBirthDate.Value = DateTime.Today.AddYears(-30);
        }

        private void ApplyStyles()
        {
            Theme.StyleTextBox(txtFullName);
            Theme.StyleTextBox(txtPhone);
            Theme.StyleRadio(rdoMale);
            Theme.StyleRadio(rdoFemale);
            Theme.StyleCheck(chkHasAllergy);
            Theme.StyleTextBox(txtAllergyNotes);
            Theme.StyleTextBox(txtNotes);
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnSave);
            // set in code because the Designer can only write a fixed date, and today changes
            dtpBirthDate.MaxDate = DateTime.Today;
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (patientId == 0)
                {
                    return;
                }
                Patient patient = repository.GetById(patientId);
                txtFullName.Text = patient.FullName;
                txtPhone.Text = patient.Phone;
                if (patient.BirthDate.HasValue)
                {
                    dtpBirthDate.Value = patient.BirthDate.Value;
                }
                rdoMale.Checked = patient.Gender == "Male";
                rdoFemale.Checked = patient.Gender == "Female";
                // ticked first, because unticking clears the notes box
                chkHasAllergy.Checked = patient.HasAllergy;
                txtAllergyNotes.Text = patient.AllergyNotes;
                txtNotes.Text = patient.Notes;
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
                if (!ValidateForm())
                {
                    return;
                }

                Patient patient = new Patient();
                patient.Id = patientId;
                patient.FullName = txtFullName.Text.Trim();
                patient.Phone = txtPhone.Text.Replace(" ", "");
                patient.BirthDate = dtpBirthDate.Value.Date;
                if (rdoMale.Checked)
                {
                    patient.Gender = "Male";
                }
                else if (rdoFemale.Checked)
                {
                    patient.Gender = "Female";
                }
                else
                {
                    patient.Gender = null;
                }
                patient.HasAllergy = chkHasAllergy.Checked;
                patient.AllergyNotes = chkHasAllergy.Checked ? txtAllergyNotes.Text.Trim() : null;
                patient.Notes = txtNotes.Text.Trim() == "" ? null : txtNotes.Text.Trim();

                if (patientId == 0)
                {
                    repository.Add(patient);
                }
                else
                {
                    repository.Update(patient);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the patient." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string fullName = txtFullName.Text.Trim();
            // spaces are allowed while typing ("0532 418 27 90") but never stored
            string phone = txtPhone.Text.Replace(" ", "");

            if (fullName == "")
            {
                Theme.ShowFieldError(txtFullName, lblFullNameError, "Enter the patient's full name.");
                txtFullName.Focus();
                return false;
            }
            if (phone == "")
            {
                Theme.ShowFieldError(txtPhone, lblPhoneError, "Enter a phone number.");
                txtPhone.Focus();
                return false;
            }
            if (!IsDigitsOnly(phone))
            {
                Theme.ShowFieldError(txtPhone, lblPhoneError, "Phone must contain digits only.");
                txtPhone.Focus();
                return false;
            }
            if (phone.Length != 10 && phone.Length != 11)
            {
                Theme.ShowFieldError(txtPhone, lblPhoneError, "Phone must have 10 or 11 digits.");
                txtPhone.Focus();
                return false;
            }
            if (chkHasAllergy.Checked && txtAllergyNotes.Text.Trim() == "")
            {
                Theme.ShowFieldError(txtAllergyNotes, lblAllergyNotesError, "Describe the allergy.");
                txtAllergyNotes.Focus();
                return false;
            }
            return true;
        }

        // char.IsDigit would also accept digits from other alphabets, so the range is checked by hand
        private bool IsDigitsOnly(string text)
        {
            foreach (char c in text)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }

        private void chkHasAllergy_CheckedChanged(object sender, EventArgs e)
        {
            txtAllergyNotes.Enabled = chkHasAllergy.Checked;
            if (!chkHasAllergy.Checked)
            {
                txtAllergyNotes.Text = "";
                Theme.ClearFieldError(txtAllergyNotes, lblAllergyNotesError);
            }
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtFullName, lblFullNameError);
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtPhone, lblPhoneError);
        }

        private void txtAllergyNotes_TextChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(txtAllergyNotes, lblAllergyNotesError);
        }
    }
}
