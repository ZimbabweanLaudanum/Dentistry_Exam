using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exam
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonPatient_Click(object sender, EventArgs e)
        {
            FormPatient frm = new FormPatient();
            this.Hide();
            frm.ShowDialog();

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonApplication_Click(object sender, EventArgs e)
        {
            FormApplication frm = new FormApplication();
            this.Hide();
            frm.ShowDialog();
            this.ShowDialog();
        }

        private void buttonService_Click(object sender, EventArgs e)
        {
            FormService frm = new FormService();
            this.Hide();
            frm.ShowDialog();
            this.ShowDialog();
        }
    }
}
