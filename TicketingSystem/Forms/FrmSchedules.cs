using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TicketingSystem.Data;

namespace TicketingSystem.Forms
{
    public partial class FrmSchedules : Form
    {
        private int selectedId = 0; // 0 means no row selected

        public FrmSchedules()
        {
            InitializeComponent();
        }

        private void FrmSchedules_Load(object sender, EventArgs e)
        {
            UiTheme.StyleCrudForm(lblTitle, btnAdd, btnUpdate, btnDelete, btnClear, dgvSchedules);

            LoadCombos();
            LoadSchedules();

            this.BeginInvoke((Action)(() =>
            {
                dgvSchedules.CurrentCell = null;
                dgvSchedules.ClearSelection();
            }));
        }

        // Fill the three ComboBoxes from the database
        private void LoadCombos()
        {
            DataTable trains = DBHelper.ExecuteQuery(
                "SELECT TrainId, TrainNumber + ' - ' + TrainName AS TrainText FROM Trains ORDER BY TrainNumber");
            // Two separate tables, or origin and destination would change together
            DataTable origins = DBHelper.ExecuteQuery(
                "SELECT StationId, StationName FROM Stations ORDER BY StationName");
            DataTable destinations = DBHelper.ExecuteQuery(
                "SELECT StationId, StationName FROM Stations ORDER BY StationName");

            if (trains == null || origins == null || destinations == null) return;

            cboTrain.DisplayMember = "TrainText";
            cboTrain.ValueMember = "TrainId";
            cboTrain.DataSource = trains;

            cboOrigin.DisplayMember = "StationName";
            cboOrigin.ValueMember = "StationId";
            cboOrigin.DataSource = origins;

            cboDestination.DisplayMember = "StationName";
            cboDestination.ValueMember = "StationId";
            cboDestination.DataSource = destinations;
        }

        // READ: JOIN so the grid shows names instead of IDs
        private void LoadSchedules()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                @"SELECT s.ScheduleId, s.TrainId, s.OriginStationId, s.DestinationStationId,
                         t.TrainNumber, o.StationName AS Origin, d.StationName AS Destination,
                         s.DepartureTime, s.ArrivalTime, s.FarePerSeat
                  FROM Schedules s
                  JOIN Trains t   ON s.TrainId = t.TrainId
                  JOIN Stations o ON s.OriginStationId = o.StationId
                  JOIN Stations d ON s.DestinationStationId = d.StationId
                  ORDER BY s.DepartureTime");

            if (dt != null)
            {
                dgvSchedules.DataSource = dt;

                // Hide the ID columns
                dgvSchedules.Columns["ScheduleId"].Visible = false;
                dgvSchedules.Columns["TrainId"].Visible = false;
                dgvSchedules.Columns["OriginStationId"].Visible = false;
                dgvSchedules.Columns["DestinationStationId"].Visible = false;

                // Friendly headers and formats
                dgvSchedules.Columns["TrainNumber"].HeaderText = "Train";
                dgvSchedules.Columns["DepartureTime"].HeaderText = "Departure";
                dgvSchedules.Columns["ArrivalTime"].HeaderText = "Arrival";
                dgvSchedules.Columns["FarePerSeat"].HeaderText = "Fare / Seat";
                dgvSchedules.Columns["DepartureTime"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                dgvSchedules.Columns["ArrivalTime"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                dgvSchedules.Columns["FarePerSeat"].DefaultCellStyle.Format = "N2";
            }
            ClearFields();
        }

        // Block empty or illogical input
        private bool ValidateInput()
        {
            errSchedules.Clear();
            bool ok = true;

            if (cboTrain.SelectedValue == null)
            {
                errSchedules.SetError(cboTrain, "Select a train.");
                ok = false;
            }
            if (cboOrigin.SelectedValue == null)
            {
                errSchedules.SetError(cboOrigin, "Select an origin station.");
                ok = false;
            }
            if (cboDestination.SelectedValue == null)
            {
                errSchedules.SetError(cboDestination, "Select a destination station.");
                ok = false;
            }
            if (cboOrigin.SelectedValue != null && cboDestination.SelectedValue != null &&
                Convert.ToInt32(cboOrigin.SelectedValue) == Convert.ToInt32(cboDestination.SelectedValue))
            {
                errSchedules.SetError(cboDestination, "Destination must be different from origin.");
                ok = false;
            }
            if (dtpArrival.Value <= dtpDeparture.Value)
            {
                errSchedules.SetError(dtpArrival, "Arrival must be after departure.");
                ok = false;
            }
            return ok;
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                @"INSERT INTO Schedules (TrainId, OriginStationId, DestinationStationId,
                                         DepartureTime, ArrivalTime, FarePerSeat)
                  VALUES (@train, @from, @to, @dep, @arr, @fare)",
                new SqlParameter("@train", Convert.ToInt32(cboTrain.SelectedValue)),
                new SqlParameter("@from", Convert.ToInt32(cboOrigin.SelectedValue)),
                new SqlParameter("@to", Convert.ToInt32(cboDestination.SelectedValue)),
                new SqlParameter("@dep", dtpDeparture.Value),
                new SqlParameter("@arr", dtpArrival.Value),
                new SqlParameter("@fare", nudFare.Value));

            if (rows > 0)
            {
                MessageBox.Show("Schedule added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSchedules();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a schedule in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                @"UPDATE Schedules
                  SET TrainId = @train, OriginStationId = @from, DestinationStationId = @to,
                      DepartureTime = @dep, ArrivalTime = @arr, FarePerSeat = @fare
                  WHERE ScheduleId = @id",
                new SqlParameter("@train", Convert.ToInt32(cboTrain.SelectedValue)),
                new SqlParameter("@from", Convert.ToInt32(cboOrigin.SelectedValue)),
                new SqlParameter("@to", Convert.ToInt32(cboDestination.SelectedValue)),
                new SqlParameter("@dep", dtpDeparture.Value),
                new SqlParameter("@arr", dtpArrival.Value),
                new SqlParameter("@fare", nudFare.Value),
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Schedule updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSchedules();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a schedule in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this schedule?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            // If reservations use this schedule, DBHelper shows the "linked" message
            int rows = DBHelper.ExecuteNonQuery(
                "DELETE FROM Schedules WHERE ScheduleId = @id",
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Schedule deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSchedules();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Click a row: copy values into the input controls
        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvSchedules.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["ScheduleId"].Value);
                cboTrain.SelectedValue = Convert.ToInt32(row.Cells["TrainId"].Value);
                cboOrigin.SelectedValue = Convert.ToInt32(row.Cells["OriginStationId"].Value);
                cboDestination.SelectedValue = Convert.ToInt32(row.Cells["DestinationStationId"].Value);
                dtpDeparture.Value = Convert.ToDateTime(row.Cells["DepartureTime"].Value);
                dtpArrival.Value = Convert.ToDateTime(row.Cells["ArrivalTime"].Value);
                nudFare.Value = Convert.ToDecimal(row.Cells["FarePerSeat"].Value);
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
            if (cboTrain.Items.Count > 0) cboTrain.SelectedIndex = 0;
            if (cboOrigin.Items.Count > 0) cboOrigin.SelectedIndex = 0;
            if (cboDestination.Items.Count > 1) cboDestination.SelectedIndex = 1;
            dtpDeparture.Value = DateTime.Now;
            dtpArrival.Value = DateTime.Now.AddHours(2);
            nudFare.Value = 500;
            errSchedules.Clear();
            dgvSchedules.CurrentCell = null;
            dgvSchedules.ClearSelection();
        }
    }
}