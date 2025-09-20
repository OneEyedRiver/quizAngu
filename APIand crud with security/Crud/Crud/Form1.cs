using Crud.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Crud.Model.Crud;

namespace Crud
{
    public partial class Form1 : Form
    {
        Config config = new Config();
        bool isForUpdate = false;
        int customrerID = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnSave.Text = "Save";

            List<Item> items = new List<Item>
            {
                new Item { Id = 1, Name = "Basic" },
                new Item { Id = 2, Name = "Dapper" },
                new Item { Id = 3, Name = "Entity Framework" },
                new Item { Id = 4, Name = "API" }
            };

            comboBox1.DataSource = items;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";


           // RefreshGrid();
        }

        private void RefreshGrid()
        {
            ApiTranssaction apiTrans = new ApiTranssaction();
            List<Customer> customers = apiTrans.GetCustomerList();


            dataGridView1.DataSource = customers;
            dataGridView1.Columns.Remove("ID");

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            EFTranscation efTrans = new EFTranscation();

            Customer cus = new Customer
            {
                ID = customrerID,
                CustomerNo = txCustomerNo.Text,
                Name = txCustomerName.Text,
                Contact = txConatctNo.Text
            };

            int selectedId = (int)comboBox1.SelectedValue;

            bool isSave = false;

            isSave = SaveData(cus, selectedId);

            if (isSave)
            {
                RefreshGrid();
                MessageBox.Show("Saves Successfully");
            }
            else
            {
                MessageBox.Show("Failed");
            }

            txCustomerName.Enabled = false;
            txConatctNo.Enabled = false;

            txConatctNo.Text = "";
            txCustomerName.Text = "";
            txCustomerNo.Text = "";

            btnSave.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = false;
            btnCancel.Enabled = false;

            btnSave.Text = "Save";

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string conString = config.GetConString();
            DbTransaction dbTrans = new DbTransaction(conString);

            int selectedId = (int)comboBox1.SelectedValue;

            bool isDeleted = DeleteData(txCustomerNo.Text, selectedId);

            if (isDeleted)
            {
                MessageBox.Show("delete Successfully");
            }
            else
            {
                MessageBox.Show("Failed");
            }

            txCustomerName.Enabled = false;
            txConatctNo.Enabled = false;

            txConatctNo.Text = "";
            txCustomerName.Text = "";
            txCustomerNo.Text = "";

            btnSave.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = false;
            btnCancel.Enabled = false;

            btnSave.Text = "Save";

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string conString = config.GetConString();
            DbTransaction dbTrans = new DbTransaction(conString);

            int selectedId = (int)comboBox1.SelectedValue;

            Customer cus = SearchData(txCustomerNo.Text, selectedId);

            if (cus != null)
            {
                customrerID = !string.IsNullOrEmpty(cus.ID.ToString()) ? cus.ID : 0;
                txCustomerNo.Text = cus.CustomerNo;
                txCustomerName.Text = cus.Name;
                txConatctNo.Text = cus.Contact;

                txCustomerName.Enabled = true;
                txConatctNo.Enabled = true;

                btnCancel.Enabled = true;
                btnDelete.Enabled = true;
                btnSave.Enabled = true;

                isForUpdate = true;
                btnSave.Text = "Update";

                MessageBox.Show("Record Found.");
            }
            else
            {
                isForUpdate = false;
                btnSave.Text = "Save";

                MessageBox.Show("Not Found");

            }

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            txCustomerName.Enabled = true;
            txConatctNo.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txCustomerName.Enabled = false;
            txConatctNo.Enabled = false;

            txConatctNo.Text = "";
            txCustomerName.Text = "";
            txCustomerNo.Text = "";

            btnSave.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = false;
            btnCancel.Enabled = false;

            btnSave.Text = "Save";

        }


        private bool SaveData(Customer cus, int sw)
        {

            string conString = config.GetConString();

            switch (sw)
            {
                case 1:
                    DbTransaction dbTrans = new DbTransaction(conString);
                    if (isForUpdate)
                    {
                        return dbTrans.UpdateData(cus);
                    }
                    else
                    {
                        return dbTrans.InsertData(cus);
                    }


                case 2:

                    DapperTransaction dapTrans = new DapperTransaction(conString);
                    if (isForUpdate)
                    {
                        return dapTrans.UpdateData(cus);
                    }
                    else
                    {
                        return dapTrans.InsertData(cus);
                    }


                case 3:
                    EFTranscation efTrans = new EFTranscation();


                    if (isForUpdate)
                    {
                        return efTrans.UpdateData(cus);
                    }
                    else
                    {
                        return efTrans.InsertData(cus);
                    }

                case 4:

                    ApiTranssaction apiTranssaction = new ApiTranssaction();
                    if (isForUpdate)
                    {
                        return false;
                    }
                    else
                    {
                        return apiTranssaction.InsertData(cus);
                    }

                default:
                    return false;

            }

        }

        private Customer SearchData(string cusNo, int sw)
        {

            string conString = config.GetConString();

            Customer customer = new Customer();

            switch (sw)
            {
                case 1:
                    DbTransaction dbTrans = new DbTransaction(conString);
                    customer = dbTrans.GetCustomer(cusNo);
                    break;

                case 2:
                    DapperTransaction dapTrans = new DapperTransaction(conString);
                    customer = dapTrans.GetUserById(cusNo);
                    break;

                case 3:
                    EFTranscation efTrans = new EFTranscation();
                    customer = efTrans.GetCustomer(cusNo);
                    break;

                case 4:
                    ApiTranssaction apiTrans = new ApiTranssaction();
                    customer = apiTrans.GetCustomerById(cusNo);
                    break;

            }

            return customer;

        }

        private bool DeleteData(string cusNo, int sw)
        {

            string conString = config.GetConString();

            bool isDeleted = false;

            switch (sw)
            {
                case 1:
                    DbTransaction dbTrans = new DbTransaction(conString);
                    dbTrans.DeleteData(cusNo);
                    break;

                case 2:
                    DapperTransaction dapTrans = new DapperTransaction(conString);
                    isDeleted = dapTrans.DeleteData(cusNo);
                    break;

                case 3:
                    EFTranscation efTrans = new EFTranscation();
                    isDeleted = efTrans.DeleteData(cusNo);
                    break;


            }

            return isDeleted;

        }

        public class Item
        {
            public int Id { get; set; }
            public string Name { get; set; }

        }

    }
}
