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
    public partial class PopupForm : Form
    {
        //public DialogResult Result { get; private set; }
        public String VariableNameText { get; private set; }
        public String VariableValueText { get; private set; }

        public String InitialVariableNameText { get; set; }
        public String InitialVariableValueText { get; set; }
        public PopupForm()
        {
            InitializeComponent();
        }

        private void PopupForm_Load(object sender, EventArgs e)
        {
            textBoxVariableName.Text = InitialVariableNameText ?? string.Empty;
            textBoxVariableValue.Text = InitialVariableValueText ?? string.Empty;
        }

        public void UpdateFormText(String text)
        {
            this.Text = text;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            VariableNameText = textBoxVariableName.Text;
            VariableValueText = textBoxVariableValue.Text;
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


    }
}
