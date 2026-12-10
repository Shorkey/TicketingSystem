using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TicketingSystem.Data;

namespace TicketingSystem.Forms
{
    public partial class FrmStations : Form
    {
        private int selectedId = 0; // 0 means no row selected

        public FrmStations()
        {
            InitializeComponent();
        }

        private void FrmStations_Load(object sender, EventArgs e)
        {
            UiTheme.StyleCrudForm(lblTitle, btnAdd, btnUpdate, btnDelete, btnClear, dgvStations);

            LoadStations();
            // Runs after the form finishes showing, so it can remove the auto-selected first row
            this.BeginInvoke((Action)(() =>
            {
                dgvStations.CurrentCell = null;
                dgvStations.ClearSelection();
            }));
        }

        // READ: fill the grid
        private void LoadStations()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT StationId, StationName, City FROM Stations ORDER BY StationName");
            if (dt != null)
            {
                dgvStations.DataSource = dt;
                dgvStations.Columns["StationId"].Visible = false; // hide the ID
            }
            ClearFields();
        }

        // One check per field: shows or clears the red icon, returns true if valid
        private bool CheckStationName()
        {
            string v = txtStationName.Text.Trim();
            if (v == "")
            {
                errStations.SetError(txtStationName, "Station name is required.");
                return false;
            }
            if (!Validator.IsPlaceName(v))
            {
                errStations.SetError(txtStationName, "Use letters, numbers, spaces, . ' - only (2 to 100 characters).");
                return false;
            }
            errStations.SetError(txtStationName, "");
            return true;
        }

        private bool CheckCity()
        {
            string v = txtCity.Text.Trim();
            if (v == "")
            {
                errStations.SetError(txtCity, "City is required.");
                return false;
            }
            if (!Validator.IsPlaceName(v))
            {
                errStations.SetError(txtCity, "Use letters, numbers, spaces, . ' - only (2 to 100 characters).");
                return false;
            }
            errStations.SetError(txtCity, "");
            return true;
        }

        // Used by Add and Update. Both checks run so both icons show.
        private bool ValidateInput()
        {
            bool nameOk = CheckStationName();
            bool cityOk = CheckCity();
            return nameOk && cityOk;
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                "INSERT INTO Stations (StationName, City) VALUES (@name, @city)",
                new SqlParameter("@name", txtStationName.Text.Trim()),
                new SqlParameter("@city", txtCity.Text.Trim()));

            if (rows > 0)
            {
                MessageBox.Show("Station added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStations();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a station in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                "UPDATE Stations SET StationName = @name, City = @city WHERE StationId = @id",
                new SqlParameter("@name", txtStationName.Text.Trim()),
                new SqlParameter("@city", txtCity.Text.Trim()),
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Station updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStations();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a station in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this station?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            // If schedules use this station, DBHelper shows the "linked" message
            int rows = DBHelper.ExecuteNonQuery(
                "DELETE FROM Stations WHERE StationId = @id",
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Station deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStations();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Click a row: copy its values into the text boxes
        private void dgvStations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header clicked
            try
            {
                DataGridViewRow row = dgvStations.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["StationId"].Value);
                txtStationName.Text = row.Cells["StationName"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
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
            txtStationName.Clear();
            txtCity.Clear();
            errStations.Clear();
            dgvStations.CurrentCell = null;   // remove the highlighted row
            dgvStations.ClearSelection();
            txtStationName.Focus();
        }

        private void txtStationName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CheckStationName();
        }

        private void txtCity_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CheckCity();
        }
    }
}