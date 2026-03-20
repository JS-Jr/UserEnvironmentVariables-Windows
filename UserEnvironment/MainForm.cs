using System;
using System.Collections;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Get the current user variable
            //string currentUser = Environment.UserName;

            // Create a DataTable to hold user environment variables
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Variable", typeof(string));
            dataTable.Columns.Add("Value", typeof(string));

            // Get all environment variables for the current user
            //var environmentVariables = Environment.GetEnvironmentVariables();
            var environmentVariables = Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User);

            // Add each environment variable to the DataTable
            foreach (DictionaryEntry de in environmentVariables)
            {
                dataTable.Rows.Add(de.Key.ToString(), de.Value.ToString());
            }

            //Clear
            dataGridViewUserEnvironmentVariable.Columns.Clear();

            // Bind the DataTable to the DataGridView
            dataGridViewUserEnvironmentVariable.DataSource = dataTable;


            // Set the first column width
            dataGridViewUserEnvironmentVariable.Columns[0].Width = 200; // Fixed width for "Variable"

            // Set the second column to fill the remaining space
            dataGridViewUserEnvironmentVariable.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Optionally, you can set header text
            dataGridViewUserEnvironmentVariable.Columns[0].HeaderText = "Variable";
            dataGridViewUserEnvironmentVariable.Columns[1].HeaderText = "Value";
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            PopupForm popupForm = new PopupForm();
            popupForm.UpdateFormText("New User Variable");
            DialogResult result = popupForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                // String variableName = popupForm.VariableNameText;
                // String variableValue = popupForm.VariableValueText;

                string variableName = popupForm.VariableNameText?.Trim();
                string variableValue = popupForm.VariableValueText ?? string.Empty;

                if (string.IsNullOrEmpty(variableName))
                {
                    MessageBox.Show("Variable name required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // Set user environment variable
                    Environment.SetEnvironmentVariable(variableName, variableValue, EnvironmentVariableTarget.User);

                    // Optionally show success
                    //MessageBox.Show("User environment variable saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the DataGridView source
                    RefreshUserEnvironmentVariablesGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to set environment variable: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (result == DialogResult.Cancel)
            {
                // Handle the cancel action if needed
                MessageBox.Show("Operation cancelled.");
            }


        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUserEnvironmentVariable.CurrentRow == null)
            {
                return;
            }


            string oldVariableName = dataGridViewUserEnvironmentVariable.CurrentRow.Cells["Variable"].Value?.ToString();
            string variableValue = dataGridViewUserEnvironmentVariable.CurrentRow.Cells["Value"].Value?.ToString();

            if (oldVariableName.Equals("Path"))
            {
                using (PathPopupForm pathPopupForm = new PathPopupForm())
                {
                    pathPopupForm.InitialValueNames = variableValue;
                    if (pathPopupForm.ShowDialog() == DialogResult.OK)
                    {
                        string newVariableValue = pathPopupForm.VariableValueText;

                        Environment.SetEnvironmentVariable(oldVariableName, newVariableValue, EnvironmentVariableTarget.User);
                        RefreshUserEnvironmentVariablesGrid();
                    }

                    
                }

                return;
            }
            

            using (PopupForm popupForm = new PopupForm())
            {
                popupForm.UpdateFormText("Edit User Variable");
                popupForm.InitialVariableNameText = oldVariableName;
                popupForm.InitialVariableValueText = variableValue;

                if (popupForm.ShowDialog() == DialogResult.OK)
                {
                    string newName = popupForm.VariableNameText?.Trim();
                    string newValue = popupForm.VariableValueText ?? string.Empty;

                    if (string.IsNullOrEmpty(newName))
                    {
                        MessageBox.Show("Variable name required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        // If name changed, remove the old variable first
                        if (!string.Equals(oldVariableName, newName, StringComparison.OrdinalIgnoreCase))
                        {
                            RemoveUserEnvironmentVariable(oldVariableName);
                        }

                        Environment.SetEnvironmentVariable(newName, newValue, EnvironmentVariableTarget.User);

                        RefreshUserEnvironmentVariablesGrid();
                        //MessageBox.Show("User environment variable saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to set environment variable: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            //string variableName = dataGridViewUserEnvironmentVariable.CurrentRow.Cells["Variable"].Value?.ToString();
            //RemoveUserEnvironmentVariable(variableName);
            //RefreshUserEnvironmentVariablesGrid();
        }

        private void RemoveUserEnvironmentVariable(string variableName)
        {
            Environment.SetEnvironmentVariable(variableName, null, EnvironmentVariableTarget.User);
        }


        private void RefreshUserEnvironmentVariablesGrid()
        {
            var env = Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User);
            var dt = new DataTable();
            dt.Columns.Add("Variable", typeof(string));
            dt.Columns.Add("Value", typeof(string));

            foreach (DictionaryEntry de in env)
                dt.Rows.Add(de.Key.ToString(), de.Value?.ToString() ?? string.Empty);

            dataGridViewUserEnvironmentVariable.DataSource = dt;
            dataGridViewUserEnvironmentVariable.Columns[0].Width = 200;
            dataGridViewUserEnvironmentVariable.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewUserEnvironmentVariable.Columns[0].HeaderText = "Variable";
            dataGridViewUserEnvironmentVariable.Columns[1].HeaderText = "Value";
        }


    }
}
