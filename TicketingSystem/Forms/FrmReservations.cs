using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TicketingSystem.Data;

namespace TicketingSystem.Forms
{
    public partial class FrmReservations : Form
    {
        private int selectedId = 0; // 0 means no row selected

        // Discount types and their rates (same position = same discount)
        private static readonly string[] DiscountTypes = { "None", "Student", "Senior Citizen", "PWD" };
        private static readonly int[] DiscountRates = { 0, 20, 20, 20 };

        public FrmReservations()
        {
            InitializeComponent();
        }

        private void FrmReservations_Load(object sender, EventArgs e)
        {
            UiTheme.StyleCrudForm(lblTitle, btnAdd, btnUpdate, btnDelete, btnClear, dgvReservations);

            cboPaymentStatus.Items.AddRange(new object[] { "Pending", "Paid", "Cancelled" });
            FillDiscountList();
            LoadSchedules();
            LoadReservations();

            this.BeginInvoke((Action)(() =>
            {
                dgvReservations.CurrentCell = null;
                dgvReservations.ClearSelection();
            }));
        }

        // Fill the discount list, for example "Student (20%)"
        private void FillDiscountList()
        {
            for (int i = 0; i < DiscountTypes.Length; i++)
                cboDiscount.Items.Add(DiscountTypes[i] + " (" + DiscountRates[i] + "%)");
            cboDiscount.SelectedIndex = 0;
        }

        // Fill the schedule ComboBox with readable text
        private void LoadSchedules()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT s.ScheduleId, s.FarePerSeat,
                         t.TrainNumber + ' | ' + o.StationName + ' > ' + d.StationName
                         + ' | ' + CONVERT(NVARCHAR(30), s.DepartureTime, 100) AS ScheduleText
                  FROM Schedules s
                  JOIN Trains t   ON s.TrainId = t.TrainId
                  JOIN Stations o ON s.OriginStationId = o.StationId
                  JOIN Stations d ON s.DestinationStationId = d.StationId
                  ORDER BY s.DepartureTime");
            if (dt == null) return;

            cboSchedule.DisplayMember = "ScheduleText";
            cboSchedule.ValueMember = "ScheduleId";
            cboSchedule.DataSource = dt;
        }

        // READ: JOIN so the grid shows names instead of IDs
        private void LoadReservations()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT r.ReservationId, r.ScheduleId, r.PassengerName, r.ContactNumber,
                         t.TrainNumber, o.StationName AS Origin, d.StationName AS Destination,
                         s.DepartureTime, r.SeatCount, r.DiscountType, r.DiscountPercent,
                         r.Fare, r.PaymentStatus, r.ReservedOn
                  FROM Reservations r
                  JOIN Schedules s ON r.ScheduleId = s.ScheduleId
                  JOIN Trains t    ON s.TrainId = t.TrainId
                  JOIN Stations o  ON s.OriginStationId = o.StationId
                  JOIN Stations d  ON s.DestinationStationId = d.StationId
                  ORDER BY r.ReservedOn DESC");

            if (dt != null)
            {
                dgvReservations.DataSource = dt;
                dgvReservations.Columns["ReservationId"].Visible = false;
                dgvReservations.Columns["ScheduleId"].Visible = false;
                dgvReservations.Columns["DiscountPercent"].Visible = false;

                dgvReservations.Columns["PassengerName"].HeaderText = "Passenger";
                dgvReservations.Columns["ContactNumber"].HeaderText = "Contact";
                dgvReservations.Columns["TrainNumber"].HeaderText = "Train";
                dgvReservations.Columns["DepartureTime"].HeaderText = "Departure";
                dgvReservations.Columns["SeatCount"].HeaderText = "Seats";
                dgvReservations.Columns["DiscountType"].HeaderText = "Discount";
                dgvReservations.Columns["Fare"].HeaderText = "Total Fare";
                dgvReservations.Columns["PaymentStatus"].HeaderText = "Payment";
                dgvReservations.Columns["ReservedOn"].HeaderText = "Booked On";
                dgvReservations.Columns["DepartureTime"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                dgvReservations.Columns["ReservedOn"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                dgvReservations.Columns["Fare"].DefaultCellStyle.Format = "N2";
            }
            ClearFields();
        }

        // Fare per seat of the schedule picked in the ComboBox
        private decimal GetFarePerSeat()
        {
            DataRowView row = cboSchedule.SelectedItem as DataRowView;
            if (row == null) return 0;
            return Convert.ToDecimal(row["FarePerSeat"]);
        }

        // Discount type and rate picked in the discount ComboBox
        private string GetDiscountType()
        {
            int i = cboDiscount.SelectedIndex;
            return i >= 0 ? DiscountTypes[i] : "None";
        }

        private int GetDiscountPercent()
        {
            int i = cboDiscount.SelectedIndex;
            return i >= 0 ? DiscountRates[i] : 0;
        }

        // Total fare = seats x fare per seat, minus the discount
        private decimal ComputeFare()
        {
            decimal subtotal = GetFarePerSeat() * nudSeats.Value;
            decimal total = Math.Round(subtotal * (100 - GetDiscountPercent()) / 100m, 2);
            txtFare.Text = total.ToString("N2");
            return total;
        }

        // Recompute whenever the schedule, seat count or discount changes
        private void cboSchedule_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComputeFare();
        }

        private void nudSeats_ValueChanged(object sender, EventArgs e)
        {
            ComputeFare();
        }

        private void cboDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComputeFare();
        }

        private bool CheckPassengerName()
        {
            string v = txtPassengerName.Text.Trim();
            if (v == "")
            {
                errReservations.SetError(txtPassengerName, "Passenger name is required.");
                return false;
            }
            if (!Validator.IsPersonName(v))
            {
                errReservations.SetError(txtPassengerName, "Use letters, spaces, . ' - only (2 to 100 characters).");
                return false;
            }
            errReservations.SetError(txtPassengerName, "");
            return true;
        }

        private bool CheckContact()
        {
            string v = txtContact.Text.Trim();
            if (v == "")
            {
                errReservations.SetError(txtContact, "Contact number is required.");
                return false;
            }
            if (!Validator.IsPhoneNumber(v))
            {
                errReservations.SetError(txtContact, "Use 09171234567 or +639171234567.");
                return false;
            }
            errReservations.SetError(txtContact, "");
            return true;
        }

        private bool ValidateInput()
        {
            errReservations.Clear();
            bool ok = true;

            if (cboSchedule.SelectedValue == null)
            {
                errReservations.SetError(cboSchedule, "Select a schedule.");
                ok = false;
            }
            if (cboPaymentStatus.SelectedItem == null)
            {
                errReservations.SetError(cboPaymentStatus, "Select a payment status.");
                ok = false;
            }
            if (cboDiscount.SelectedIndex < 0)
            {
                errReservations.SetError(cboDiscount, "Select a discount type.");
                ok = false;
            }

            bool nameOk = CheckPassengerName();
            bool contactOk = CheckContact();
            return ok && nameOk && contactOk;
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                @"INSERT INTO Reservations (ScheduleId, UserId, PassengerName, ContactNumber,
                                            SeatCount, DiscountType, DiscountPercent, Fare, PaymentStatus)
                  VALUES (@sched, @user, @name, @contact, @seats, @dtype, @dpct, @fare, @status)",
                new SqlParameter("@sched", Convert.ToInt32(cboSchedule.SelectedValue)),
                new SqlParameter("@user", SessionInfo.UserId),
                new SqlParameter("@name", txtPassengerName.Text.Trim()),
                new SqlParameter("@contact", txtContact.Text.Trim()),
                new SqlParameter("@seats", (int)nudSeats.Value),
                new SqlParameter("@dtype", GetDiscountType()),
                new SqlParameter("@dpct", GetDiscountPercent()),
                new SqlParameter("@fare", ComputeFare()),
                new SqlParameter("@status", cboPaymentStatus.SelectedItem.ToString()));

            if (rows > 0)
            {
                MessageBox.Show("Ticket booked. Total fare: " + txtFare.Text, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a reservation in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                @"UPDATE Reservations
                  SET ScheduleId = @sched, PassengerName = @name, ContactNumber = @contact,
                      SeatCount = @seats, DiscountType = @dtype, DiscountPercent = @dpct,
                      Fare = @fare, PaymentStatus = @status
                  WHERE ReservationId = @id",
                new SqlParameter("@sched", Convert.ToInt32(cboSchedule.SelectedValue)),
                new SqlParameter("@name", txtPassengerName.Text.Trim()),
                new SqlParameter("@contact", txtContact.Text.Trim()),
                new SqlParameter("@seats", (int)nudSeats.Value),
                new SqlParameter("@dtype", GetDiscountType()),
                new SqlParameter("@dpct", GetDiscountPercent()),
                new SqlParameter("@fare", ComputeFare()),
                new SqlParameter("@status", cboPaymentStatus.SelectedItem.ToString()),
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Reservation updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a reservation in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this reservation?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int rows = DBHelper.ExecuteNonQuery(
                "DELETE FROM Reservations WHERE ReservationId = @id",
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Reservation deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Click a row: copy values into the input controls
        private void dgvReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvReservations.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["ReservationId"].Value);
                cboSchedule.SelectedValue = Convert.ToInt32(row.Cells["ScheduleId"].Value);
                txtPassengerName.Text = row.Cells["PassengerName"].Value.ToString();
                txtContact.Text = row.Cells["ContactNumber"].Value.ToString();
                nudSeats.Value = Convert.ToDecimal(row.Cells["SeatCount"].Value);
                cboPaymentStatus.SelectedItem = row.Cells["PaymentStatus"].Value.ToString();

                int typeIndex = Array.IndexOf(DiscountTypes, row.Cells["DiscountType"].Value.ToString());
                cboDiscount.SelectedIndex = typeIndex >= 0 ? typeIndex : 0;

                ComputeFare();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the selected row.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtPassengerName.Clear();
            txtContact.Clear();
            nudSeats.Value = 1;
            if (cboPaymentStatus.Items.Count > 0) cboPaymentStatus.SelectedIndex = 0;
            if (cboSchedule.Items.Count > 0) cboSchedule.SelectedIndex = 0;
            if (cboDiscount.Items.Count > 0) cboDiscount.SelectedIndex = 0;
            ComputeFare();
            errReservations.Clear();
            dgvReservations.CurrentCell = null;
            dgvReservations.ClearSelection();
            txtPassengerName.Focus();
        }

        private void txtPassengerName_Validating(object sender, CancelEventArgs e)
        {
            CheckPassengerName();
        }

        private void txtContact_Validating(object sender, CancelEventArgs e)
        {
            CheckContact();
        }
    }
}