using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace EmployeeManagementSystem
{
    public partial class Form1: Form
    {
        private readonly HttpClient client = new HttpClient();

        string baseUrl = "https://localhost:7139/api/employees";
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Employee employee = new Employee()
                {
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Position = txtPosition.Text,
                    Salary = Convert.ToDecimal(txtSalary.Text),
                    HireDate = dtpDateHired.Value
                };

                var json = JsonConvert.SerializeObject(employee);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(baseUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Employee Added Successfully");

                    await LoadEmployees();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to Add Employee");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task LoadEmployees()
        {
            try
            {
                var response = await client.GetAsync(baseUrl);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var employees = JsonConvert.DeserializeObject<List<Employee>>(json);

                    dgvEmployees.DataSource = employees;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadEmployees();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Employee employee = new Employee()
                {
                    Id = Convert.ToInt32(txtId.Text),
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Position = txtPosition.Text,
                    Salary = Convert.ToDecimal(txtSalary.Text),
                    HireDate = dtpDateHired.Value
                };

                var json = JsonConvert.SerializeObject(employee);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync(baseUrl + "/" + employee.Id, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Employee Updated Successfully");

                    await LoadEmployees();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to Update Employee");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtId.Text);

                var response = await client.DeleteAsync(baseUrl + "/" + id);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Employee Deleted Successfully");

                    await LoadEmployees();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to Delete Employee");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtPosition.Text = row.Cells["Position"].Value.ToString();
                txtSalary.Text = row.Cells["Salary"].Value.ToString();

                if (row.Cells["HireDate"].Value != DBNull.Value &&
     row.Cells["HireDate"].Value != null)
                {
                    dtpDateHired.Value = Convert.ToDateTime(row.Cells["HireDate"].Value);
                }
                else
                {
                    dtpDateHired.Value = DateTime.Today;
                }
            }
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPosition.Clear();
            txtSalary.Clear();

            dtpDateHired.Value = DateTime.Now;
        }

    }
}
