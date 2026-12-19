using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace KELE
{
    public partial class Form_Section : Form
    {
        public int Section = 0;

        public Form_Section()
        {
            InitializeComponent();
        }

        private void button_Ok_Click(object sender, EventArgs e)
        {
            try
            {
                Section = Convert.ToInt32(textBox_Section.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch
            {
                textBox_Section.Text = Section.ToString();
            }
        }

        private void Form_Section_Load(object sender, EventArgs e)
        {
            textBox_Section.Text = Section.ToString();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
