using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserEnvironment
{
    public partial class PathPopupForm : Form
    {
        public string InitialValueNames { get; set; }

        public string VariableValueText { get; private set; }

        public PathPopupForm()
        {
            InitializeComponent();
        }

        private void PathPopupForm_Load(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("", typeof(string));

            string[] pathSplitted = InitialValueNames.Split(';');

            foreach(string pathItem in pathSplitted)
            {
                dataTable.Rows.Add(pathItem);
            }

            dataGridViewPathVariables.DataSource = dataTable;
            dataGridViewPathVariables.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;


            DataTable dataTable = dataGridViewPathVariables.DataSource as DataTable;
            if (dataTable != null)
            {
                var items = dataTable.Rows.Cast<DataRow>()
                            .Select(r => (r[0] == DBNull.Value) ? "" : r[0].ToString().Trim())
                            .Where(s => s.Length > 0); // optional: skip empty entries
                VariableValueText = string.Join(";", items);
            }
            else
            {
                // Fallback: read directly from DataGridView cells
                var items = new List<string>();
                foreach (DataGridViewRow row in dataGridViewPathVariables.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cell = row.Cells[0].Value;
                    var s = cell == null ? "" : cell.ToString().Trim();
                    if (s.Length > 0) items.Add(s); // optional: skip empty entries
                }
                VariableValueText = string.Join(";", items);
                VariableValueText += ";";
            }

            CloseDialog();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            CloseDialog();
        }

        private void CloseDialog()
        {
            this.Close();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            int newRowIndex = dataGridViewPathVariables.NewRowIndex;
            if (newRowIndex >= 0)
            {
                // choose a column to place the caret in (use 0 or a specific column index)
                int colIndex = 0;
                dataGridViewPathVariables.CurrentCell = dataGridViewPathVariables[colIndex, newRowIndex];
                dataGridViewPathVariables.BeginEdit(true);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            dataGridViewPathVariables.CurrentCell = dataGridViewPathVariables.SelectedCells[0];
            dataGridViewPathVariables.Focus();
            dataGridViewPathVariables.BeginEdit(true);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var sel = dataGridViewPathVariables.SelectedCells[0];
            if (!sel.ReadOnly) sel.Value = DBNull.Value;
        }

        private void buttonMoveUp_Click(object sender, EventArgs e)
        {
            if (dataGridViewPathVariables.CurrentCell == null) return;
            int row = dataGridViewPathVariables.CurrentCell.RowIndex;
            int col = dataGridViewPathVariables.CurrentCell.ColumnIndex;
            if (row <= 0) return; // already at top or header

            var aboveRow = dataGridViewPathVariables.Rows[row - 1];
            var thisRow = dataGridViewPathVariables.Rows[row];

            // Prevent moving into the NewRow
            if (aboveRow.IsNewRow) return;

            // If bound to a data source (DataTable / BindingList), swap the data in the underlying source instead.
            // For unbound grid, swap cell values across all columns to move the row.
            for (int c = 0; c < dataGridViewPathVariables.ColumnCount; c++)
            {
                var tmp = aboveRow.Cells[c].Value;
                aboveRow.Cells[c].Value = thisRow.Cells[c].Value;
                thisRow.Cells[c].Value = tmp;
            }

            // keep user on the same column but now at row-1
            dataGridViewPathVariables.CurrentCell = dataGridViewPathVariables[col, row - 1];
            dataGridViewPathVariables.Focus();
        }

        private void buttonMoveDown_Click(object sender, EventArgs e)
        {
            if (dataGridViewPathVariables.CurrentCell == null) return;
            int row = dataGridViewPathVariables.CurrentCell.RowIndex;
            int col = dataGridViewPathVariables.CurrentCell.ColumnIndex;
            // Cannot move down if next row is new row or out of range
            if (row < 0 || row >= dataGridViewPathVariables.RowCount - 1) return;
            var nextRow = dataGridViewPathVariables.Rows[row + 1];
            var thisRow = dataGridViewPathVariables.Rows[row];
            if (nextRow.IsNewRow) return;

            for (int c = 0; c < dataGridViewPathVariables.ColumnCount; c++)
            {
                var tmp = nextRow.Cells[c].Value;
                nextRow.Cells[c].Value = thisRow.Cells[c].Value;
                thisRow.Cells[c].Value = tmp;
            }

            dataGridViewPathVariables.CurrentCell = dataGridViewPathVariables[col, row + 1];
            dataGridViewPathVariables.Focus();
        }
    
    }
}
