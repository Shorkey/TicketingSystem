using System.Drawing;
using System.Windows.Forms;

namespace TicketingSystem.Data
{
    // One place for the app's colors and styles
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(30, 90, 160);  // blue
        public static readonly Color Success = Color.FromArgb(40, 150, 80);  // green
        public static readonly Color Danger = Color.FromArgb(200, 55, 55);  // red
        public static readonly Color Neutral = Color.FromArgb(110, 120, 130); // gray

        public static void StyleTitle(Label title)
        {
            title.ForeColor = Primary;
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        }

        public static void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 30;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(220, 225, 230);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 250);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 245);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        // One call styles a whole Add / Update / Delete / Clear form
        public static void StyleCrudForm(Label title, Button add, Button update,
                                         Button delete, Button clear, DataGridView grid)
        {
            StyleTitle(title);
            StyleButton(add, Success);
            StyleButton(update, Primary);
            StyleButton(delete, Danger);
            StyleButton(clear, Neutral);
            StyleGrid(grid);
        }
    }
}