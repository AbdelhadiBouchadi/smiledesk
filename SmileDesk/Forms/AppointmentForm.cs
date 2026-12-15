using System;
using System.Data;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Models;

namespace SmileDesk.Forms
{
    public partial class AppointmentForm : ReaLTaiizor.Forms.MetroForm
    {
        private readonly AppointmentRepository repository = new AppointmentRepository();
        // 0 when booking a new appointment
        private readonly int appointmentId;
        // the saved appointment on Edit, null on Add
        private Appointment original;

        public AppointmentForm(DateTime day)
        {
            InitializeComponent();
            ApplyStyles();
            Text = "Book appointment";
            // a new appointment is always Scheduled, so there is no status to choose
            lblStatus.Visible = false;
            cboStatus.Visible = false;
            if (day == DateTime.Today)
            {
                dtpStartsAt.Value = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
            }
            else
            {
                dtpStartsAt.Value = day.AddHours(9);
            }
        }

        public AppointmentForm(int appointmentId)
        {
            InitializeComponent();
            ApplyStyles();
            this.appointmentId = appointmentId;
            Text = "Edit appointment";
        }

        private void ApplyStyles()
        {
            Theme.StyleComboBox(cboPatient);
            Theme.StyleComboBox(cboTreatment);
            Theme.StyleComboBox(cboStatus);
            Theme.StyleTextBox(txtNotes);
            Theme.StyleSecondary(btnCancel);
            Theme.StylePrimary(btnSave);
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                cboPatient.DisplayMember = "FullName";
                cboPatient.ValueMember = "Id";
                cboPatient.DataSource = new PatientRepository().GetNames();
                cboTreatment.DisplayMember = "Name";
                cboTreatment.ValueMember = "Id";
                cboTreatment.DataSource = new TreatmentRepository().Search("");

                if (appointmentId == 0)
                {
                    // binding selects the first row; the user should pick a patient and a treatment on purpose
                    cboPatient.SelectedIndex = -1;
                    cboTreatment.SelectedIndex = -1;
                    return;
                }
                original = repository.GetById(appointmentId);
                cboPatient.SelectedValue = original.PatientId;
                cboTreatment.SelectedValue = original.TreatmentId;
                dtpStartsAt.Value = original.StartsAt;
                cboStatus.SelectedItem = original.Status;
                txtNotes.Text = original.Notes;
                // once paid, a dearer or cheaper treatment would make the balance wrong or negative
                cboTreatment.Enabled = !repository.HasPayments(appointmentId);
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

                Appointment appointment = new Appointment();
                appointment.Id = appointmentId;
                appointment.PatientId = Convert.ToInt32(cboPatient.SelectedValue);
                appointment.TreatmentId = Convert.ToInt32(cboTreatment.SelectedValue);
                appointment.StartsAt = dtpStartsAt.Value;
                appointment.Status = SelectedStatus();
                appointment.Notes = txtNotes.Text.Trim() == "" ? null : txtNotes.Text.Trim();
                // the price is copied at booking, so a later price-list change doesn't rewrite this balance
                if (original != null && original.TreatmentId == appointment.TreatmentId)
                {
                    appointment.Price = original.Price;
                }
                else
                {
                    appointment.Price = Convert.ToDecimal(SelectedTreatment()["Price"]);
                }

                if (appointmentId == 0)
                {
                    appointment.CreatedBy = Session.CurrentUser.Id;
                    repository.Add(appointment);
                }
                else
                {
                    repository.Update(appointment);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the appointment." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (cboPatient.SelectedIndex == -1)
            {
                Theme.ShowFieldError(cboPatient, lblPatientError, "Choose a patient.");
                cboPatient.Focus();
                return false;
            }
            if (cboTreatment.SelectedIndex == -1)
            {
                Theme.ShowFieldError(cboTreatment, lblTreatmentError, "Choose a treatment.");
                cboTreatment.Focus();
                return false;
            }

            DateTime start = dtpStartsAt.Value;
            int duration = Convert.ToInt32(SelectedTreatment()["DurationMinutes"]);
            DateTime end = start.AddMinutes(duration);

            // only on Add: on Edit the dentist marks this morning's visits Done in the afternoon
            if (appointmentId == 0 && start < DateTime.Now)
            {
                ShowStartsAtError("The start time is in the past.");
                return false;
            }
            if (start.DayOfWeek == DayOfWeek.Sunday)
            {
                ShowStartsAtError("The clinic is closed on Sundays.");
                return false;
            }
            if (start.Hour < 9 || end > start.Date.AddHours(19))
            {
                ShowStartsAtError("Book between 09:00 and 19:00.");
                return false;
            }
            // two appointments overlap when each one starts before the other ends
            if (SelectedStatus() != "Cancelled" && repository.HasOverlap(start, end, appointmentId))
            {
                ShowStartsAtError("This time overlaps another appointment.");
                return false;
            }
            return true;
        }

        // the DateTimePicker has no border we can colour, so only the red label shows the error
        private void ShowStartsAtError(string message)
        {
            lblStartsAtError.Text = message;
            lblStartsAtError.Visible = true;
            dtpStartsAt.Focus();
        }

        private string SelectedStatus()
        {
            if (appointmentId == 0)
            {
                return "Scheduled";
            }
            return cboStatus.SelectedItem.ToString();
        }

        // each item of a combo bound to a DataTable is a DataRowView, so the row's other columns are at hand
        private DataRowView SelectedTreatment()
        {
            return (DataRowView)cboTreatment.SelectedItem;
        }

        private void cboPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(cboPatient, lblPatientError);
        }

        private void cboTreatment_SelectedIndexChanged(object sender, EventArgs e)
        {
            Theme.ClearFieldError(cboTreatment, lblTreatmentError);
            if (cboTreatment.SelectedIndex == -1)
            {
                lblTreatmentInfo.Text = "";
                return;
            }
            DataRowView row = SelectedTreatment();
            lblTreatmentInfo.Text = Theme.Money(Convert.ToDecimal(row["Price"])) + " · " + row["DurationMinutes"] + " min";
        }

        private void dtpStartsAt_ValueChanged(object sender, EventArgs e)
        {
            lblStartsAtError.Visible = false;
        }
    }
}
