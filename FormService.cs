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
    public partial class FormService : Form
    {
        //System.Windows.Forms.DataGridViewSelectedRowCollection
        DataRow service;
        public FormService()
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

        private void FormService_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "examDataSet.Service_tab". При необходимости она может быть перемещена или удалена.
            this.service_tabTableAdapter1.Fill(this.examDataSet.Service_tab);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if(service is null)
            {
                string name = textBoxName.Text;
                decimal price= Convert.ToDecimal(textBoxCost.Text);
                try
                {
                    service_tabTableAdapter1.Insert(name, price);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                string name = textBoxName.Text;
                string price = textBoxCost.Text;
                try
                {
                    service.SetField("name", name);
                    service.SetField("price", price);
                    service_tabTableAdapter1.Update(this.examDataSet.Service_tab);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            MessageBox.Show("Изменения успешны");
            FormService_Load(this, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //MessageBox.Show("login = " + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString()
                //dataGridView1.SelectedRows[0].Cells[0].Value.ToString()
                //);
            service = this.examDataSet.Service_tab.Select($"name = '{dataGridView1.Rows[e.RowIndex].Cells[1].Value}'").First();
            textBoxName.Text = service["name"].ToString();
            textBoxCost.Text = service["price"].ToString();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (service is null)
            {
                MessageBox.Show("Не выбран пользователь");
            }
            else
            {
                try
                {
                    service_tabTableAdapter1.Delete((int)service["id"], service["name"].ToString(), Convert.ToDecimal(service["price"]));
                    MessageBox.Show("Успешное удаление");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            FormService_Load(this, e);
        }
    }
}
