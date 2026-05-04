using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Assignment_2
{
    public partial class Form2 : Form
    {
        // 1. Class-level variables (accessible by all methods)
        // Update this string with the one from your Server Explorer properties!
        private string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        // This list fixes the 'productList does not exist' error for the LINQ part
        private List<Product> productList = new List<Product>();

        public Form2()
        {
            InitializeComponent();
        }

        // 2. The Load Button Method
        private void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT * FROM Products";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataSet ds = new DataSet();

                    adapter.Fill(ds, "Products");
                    dvgProducts.DataSource = ds.Tables["Products"];

                    // Optional: Sync the productList for LINQ analysis
                    SyncProductList(ds.Tables["Products"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // 3. The Parameterized Insert Method (Part c.i)
        private void InsertProduct(string name, decimal price, int qty)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "INSERT INTO Products (ProductName, Price, StockQuantity) VALUES (@name, @price, @qty)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@qty", qty);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
        }

        // 4. The LINQ Analysis (Part c.ii)
        private void RunProductAnalysis()
        {
            // LINQ query to find products with price > 100
            var expensiveProducts = from p in productList
                                    where p.Price > 100
                                    select p;

            int count = expensiveProducts.Count();
            decimal average = productList.Any() ? productList.Average(p => p.Price) : 0;

            MessageBox.Show($"Products > $100: {count}\nAverage Price: ${average:F2}");
        }

        // Helper method to populate the list for LINQ
        private void SyncProductList(DataTable table)
        {
            productList.Clear();
            foreach (DataRow row in table.Rows)
            {
                productList.Add(new Product
                {
                    Price = Convert.ToDecimal(row["Price"])
                });
            }
        }
    }


}