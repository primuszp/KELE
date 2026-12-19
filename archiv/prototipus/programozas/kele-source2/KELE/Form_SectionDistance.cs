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
    public partial class Form_SectionDistance : Form
    {
        public int SectionDistance
        {
            get { return (int)numericUpDown_Section.Value; }
        }
        
        public Form_SectionDistance()
        {
            InitializeComponent();
        }

        public Form_SectionDistance(int Dist)
        {
            InitializeComponent();
            if (Dist < 1 || Dist > 1000) Dist = 1;
            numericUpDown_Section.Value = Dist;
        }

        private void button_Ok_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
