using System;
using System.Windows.Forms;
using TicketingSystem.Data;
using System.Drawing;
namespace TicketingSystem.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            lblWelcome.ForeColor = UiTheme.Primary;
            statMain.BackColor = UiTheme.Primary;
            lblUser.ForeColor = Color.White;

            // Show who is logged in
            lblUser.Text = "User: " + SessionInfo.FullName + " (" + SessionInfo.Role + ")";
            lblWelcome.Text = "Welcome, " + SessionInfo.FullName + "!";

            // Only Admin can manage stations, trains, schedules
            mnuManage.Visible = (SessionInfo.Role == "Admin");
        }

        // Shows a form inside the panel (used in Steps 7 and 8)
        private void LoadForm(Form child)
        {
            // Remove whatever is showing now
            while (pnlContainer.Controls.Count > 0)
                pnlContainer.Controls[0].Dispose();

            child.TopLevel = false;                      // lets a form live inside a panel
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContainer.Controls.Add(child);
            child.Show();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Log out now?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Restart(); // starts the app again at the login form
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuStations_Click(object sender, EventArgs e)
        {
            LoadForm(new FrmStations());
        }

        private void mnuTrains_Click(object sender, EventArgs e)
        {
            LoadForm(new FrmTrains());
        }

        private void mnuSchedules_Click(object sender, EventArgs e)
        {
            LoadForm(new FrmSchedules());
        }

        private void mnuReservations_Click(object sender, EventArgs e)
        {
            LoadForm(new FrmReservations());
        }
    }
}