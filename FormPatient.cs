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
    public partial class FormPatient : Form
    {
        //System.Windows.Forms.DataGridViewSelectedRowCollection
        DataRow patient;
        public FormPatient()
        {
            InitializeComponent();
        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            FormMain formMain = new FormMain();
            this.Hide();
            formMain.ShowDialog();
            this.ShowDialog();
        }

        private void buttonClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void FormPatient_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "examDataSet.Patient_tab". При необходимости она может быть перемещена или удалена.
            this.patient_tabTableAdapter1.Fill(this.examDataSet.Patient_tab);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if(patient is null)
            {
                string login = textBoxLogin.Text;
                string pass=textBoxPass.Text;
                try
                {
                    patient_tabTableAdapter1.Insert(login, pass);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                string login = textBoxLogin.Text;
                string pass = textBoxPass.Text;
                try
                {
                    patient.SetField("login", login);
                    patient.SetField("password", pass);
                    patient_tabTableAdapter1.Update(this.examDataSet.Patient_tab);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            MessageBox.Show("Изменения успешны");
            FormPatient_Load(this, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //MessageBox.Show("login = " + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString()
                //dataGridView1.SelectedRows[0].Cells[0].Value.ToString()
                //);
            patient = this.examDataSet.Patient_tab.Select($"login = '{dataGridView1.Rows[e.RowIndex].Cells[1].Value}'").First();
            textBoxLogin.Text = patient["login"].ToString();
            textBoxPass.Text = patient["password"].ToString();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (patient is null)
            {
                MessageBox.Show("Не выбран пользователь");
            }
            else
            {
                try
                {
                    patient_tabTableAdapter1.Delete((int)patient["id"], patient["login"].ToString(), patient["password"].ToString());
                    MessageBox.Show("Успешное удаление");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            FormPatient_Load(this, e);
        }
    }
}
