using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Utils
{
    public static class Ui
    {
        public static Button Button(string text, int width = 100)
        {
            return new Button { Text = text, Width = width, Height = 32, Margin = new Padding(5) };
        }

        public static Label Label(string text, int width = 110)
        {
            return new Label { Text = text, Width = width, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(5, 8, 5, 5) };
        }

        public static TextBox TextBox(int width = 190)
        {
            return new TextBox { Width = width, Margin = new Padding(5) };
        }

        public static DataGridView Grid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };
        }
    }
}
