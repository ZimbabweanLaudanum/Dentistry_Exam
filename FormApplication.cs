using exam.examDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exam
{
    public partial class FormApplication : Form
    {
        DataRow app;
        decimal price = 0;
        public FormApplication()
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
            Application.Exit();
        }

        private void FormApplication_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "examDataSet.Application_tab". При необходимости она может быть перемещена или удалена.
            this.application_tabTableAdapter1.Fill(this.examDataSet1.Application_tab);
            comboBoxPatient.DataSource = patient_tabTableAdapter1.GetData();
            comboBoxPatient.DisplayMember = "login";
            comboBoxPatient.ValueMember = "id";
            checkedListBox1.DataSource = service_tabTableAdapter1.GetData();
            checkedListBox1.DisplayMember = "name";
            checkedListBox1.ValueMember = "id";

        }

        private void buttonSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                //int i = service_tabTableAdapter1.GetData();
                int id = (int)comboBoxPatient.SelectedValue;
                DateTime time = (DateTime)dateTimePicker1.Value;
                application_tabTableAdapter1.InsertQuery(id, time);
                //MessageBox.Show(id + " " +time);

                int appID = (int)application_tabTableAdapter1.GetData().Max(a =>a.id);


                //MessageBox.Show(appID+" "+id);
                foreach (DataRowView i in checkedListBox1.CheckedItems)
                {
                    object value = i[checkedListBox1.ValueMember];
                    int serID = Convert.ToInt32(value);
                    //MessageBox.Show(serID.ToString());
                    exam.examDataSet.Service_tabRow ser = service_tabTableAdapter1.GetData().Where(s => s.id == serID).FirstOrDefault();
                    price += ser.price;
                    application_service_tabTableAdapter1.Insert(appID, serID);
                }

                var table = this.application_tabTableAdapter1.GetDataBy1();
                var app = table.Last();
                app.SetField("cost", price);
                this.application_tabTableAdapter1.Update(table);

                //app = application_tabTableAdapter1.GetDataBy1().First();
                //    //this.examDataSet1.Application_tab.Select($"id = {appID}").First();
                //app.SetField("cost", price);
                //application_tabTableAdapter1.Update(this.examDataSet1.Application_tab);

                MessageBox.Show("Запись создана успешно");
                labelPrice.Text = price.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            FormApplication_Load(this, e);
        }
    }
}
