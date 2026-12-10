using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using TicketingSystem.Data;

namespace TicketingSystem.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errLogin.Clear();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validation: block empty input
            if (username == "")
            {
                errLogin.SetError(txtUsername, "Username is required.");
                return;
            }
            if (password == "")
            {
                errLogin.SetError(txtPassword, "Password is required.");
                return;
            }

            // Parameterized query: compare hashed password
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT UserId, FullName, Role FROM Users WHERE Username = @u AND PasswordHash = @p",
                new SqlParameter("@u", username),
                new SqlParameter("@p", HashPassword(password)));

            if (dt == null) return; // DBHelper already showed the error

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Wrong username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Save who logged in
            DataRow row = dt.Rows[0];
            SessionInfo.UserId = (int)row["UserId"];
            SessionInfo.FullName = row["FullName"].ToString();
            SessionInfo.Role = row["Role"].ToString();

            // Open main form, close the app when it closes
            FrmMain main = new FrmMain();
            main.FormClosed += (s, args) => this.Close();
            this.Hide();
            main.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // SHA256 as uppercase hex, same format the SQL seed script stored
        private static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            UiTheme.StyleTitle(lblTitle);
            UiTheme.StyleButton(btnLogin, UiTheme.Primary);
            UiTheme.StyleButton(btnExit, UiTheme.Neutral);
            // If the database is down, block the Login button
            if (!DBHelper.TestConnection())
                btnLogin.Enabled = false;
        }
    }
}