using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TicketingSystem.Data;
using System.ComponentModel;
namespace TicketingSystem.Forms
{
    public partial class FrmTrains : Form
    {
        private int selectedId = 0; // 0 means no row selected

        public FrmTrains()
        {
            InitializeComponent();
        }

        private void FrmTrains_Load(object sender, EventArgs e)
        {
            UiTheme.StyleCrudForm(lblTitle, btnAdd, btnUpdate, btnDelete, btnClear, dgvTrains);

            LoadTrains();

            // Remove the auto-selected first row after the form is shown
            this.BeginInvoke((Action)(() =>
            {
                dgvTrains.CurrentCell = null;
                dgvTrains.ClearSelection();
            }));
        }

        // READ
        private void LoadTrains()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT TrainId, TrainNumber, TrainName, Capacity FROM Trains ORDER BY TrainNumber");
            if (dt != null)
            {
                dgvTrains.DataSource = dt;
                dgvTrains.Columns["TrainId"].Visible = false;
            }
            ClearFields();
        }

        private bool CheckTrainNumber()
        {
            string v = txtTrainNumber.Text.Trim();
            if (v == "")
            {
                errTrains.SetError(txtTrainNumber, "Train number is required.");
                return false;
            }
            if (!Validator.IsTrainNumber(v))
            {
                errTrains.SetError(txtTrainNumber, "Use a format like T-100 (1 to 3 letters, a dash, 1 to 4 digits).");
                return false;
            }
            errTrains.SetError(txtTrainNumber, "");
            return true;
        }

        private bool CheckTrainName()
        {
            string v = txtTrainName.Text.Trim();
            if (v == "")
            {
                errTrains.SetError(txtTrainName, "Train name is required.");
                return false;
            }
            if (!Validator.IsPlaceName(v))
            {
                errTrains.SetError(txtTrainName, "Use letters, numbers, spaces, . ' - only (2 to 100 characters).");
                return false;
            }
            errTrains.SetError(txtTrainName, "");
            return true;
        }

        private bool ValidateInput()
        {
            bool numOk = CheckTrainNumber();
            bool nameOk = CheckTrainName();
            return numOk && nameOk;
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                "INSERT INTO Trains (TrainNumber, TrainName, Capacity) VALUES (@num, @name, @cap)",
                new SqlParameter("@num", txtTrainNumber.Text.Trim()),
                new SqlParameter("@name", txtTrainName.Text.Trim()),
                new SqlParameter("@cap", (int)nudCapacity.Value));

            if (rows > 0)
            {
                MessageBox.Show("Train added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrains();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a train in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput()) return;

            int rows = DBHelper.ExecuteNonQuery(
                "UPDATE Trains SET TrainNumber = @num, TrainName = @name, Capacity = @cap WHERE TrainId = @id",
                new SqlParameter("@num", txtTrainNumber.Text.Trim()),
                new SqlParameter("@name", txtTrainName.Text.Trim()),
                new SqlParameter("@cap", (int)nudCapacity.Value),
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Train updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrains();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a train in the list first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this train?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            // If schedules use this train, DBHelper shows the "linked" message
            int rows = DBHelper.ExecuteNonQuery(
                "DELETE FROM Trains WHERE TrainId = @id",
                new SqlParameter("@id", selectedId));

            if (rows > 0)
            {
                MessageBox.Show("Train deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrains();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Click a row: copy values into the input controls
        private void dgvTrains_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvTrains.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["TrainId"].Value);
                txtTrainNumber.Text = row.Cells["TrainNumber"].Value.ToString();
                txtTrainName.Text = row.Cells["TrainName"].Value.ToString();
                nudCapacity.Value = Convert.ToDecimal(row.Cells["Capacity"].Value);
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
            txtTrainNumber.Clear();
            txtTrainName.Clear();
            nudCapacity.Value = 100;
            errTrains.Clear();
            dgvTrains.CurrentCell = null;
            dgvTrains.ClearSelection();
            txtTrainNumber.Focus();
        }

        private void txtTrainNumber_Validating(object sender, CancelEventArgs e)
        {
            CheckTrainNumber();
        }

        private void txtTrainName_Validating(object sender, CancelEventArgs e)
        {
            CheckTrainName();
        }
    }
}