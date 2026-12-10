using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TicketingSystem.Data
{
    // One place for all database access. Forms never open connections themselves.
    public static class DBHelper
    {
        // Reads the connection string saved in App.config
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["TicketingDB"].ConnectionString;

        // SELECT: returns rows as a DataTable (null if something failed)
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            try
            {
                // using = connection closes automatically, even on error
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(table); // Fill opens and closes the connection
                    }
                }
                return table;
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // INSERT / UPDATE / DELETE: returns rows affected (-1 if it failed)
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }
        // Returns true if the database can be reached. Shows a friendly message if not.
        public static bool TestConnection()
        {
            SqlConnection conn = null;
            try
            {
                conn = new SqlConnection(connStr);
                conn.Open();
                return true;
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot connect to the database.\nCheck that LocalDB is running and TicketingDB exists.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                // Always runs, success or error: release the connection
                if (conn != null) conn.Dispose();
            }
        }
        // Turns SQL error numbers into messages a user understands
        private static void ShowSqlError(SqlException ex)
        {
            string msg;
            switch (ex.Number)
            {
                case 547:               // foreign key or CHECK constraint
                    msg = "This record is linked to other records, or the value breaks a database rule.";
                    break;
                case 2627:              // duplicate key
                case 2601:
                    msg = "That value already exists. Duplicates are not allowed.";
                    break;
                case 53:                // cannot reach server
                case 4060:              // database not found
                    msg = "Cannot connect to the database. Check that TicketingDB exists and LocalDB is running.";
                    break;
                default:
                    msg = "Database error: " + ex.Message;
                    break;
            }
            MessageBox.Show(msg, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}