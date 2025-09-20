
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crud.Model.Crud;

namespace Crud.Classes
{
    public class DbTransaction
    {
        private string cn;
        public DbTransaction(string constring)
        {
            cn = constring;
        }

        public bool InsertData(Customer cus)
        {

            // SQL Insert query with parameters
            string query = "INSERT INTO Customer (CustomerNo, Name, Contact) VALUES (@CustomerNo, @Name, @Contact)";

            using (SqlConnection connection = new SqlConnection(cn))
            {
                try
                {
                    // Create command with parameters
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerNo", cus.CustomerNo);
                    command.Parameters.AddWithValue("@Name", cus.Name);
                    command.Parameters.AddWithValue("@Contact", cus.Contact);

                    // Open the connection and execute the query
                    connection.Open();
                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public bool DeleteData(string cusID)
        {

            // SQL Insert query with parameters
            string query = "Delete from Customer where  CustomerNo = @CustomerNo";

            using (SqlConnection connection = new SqlConnection(cn))
            {
                try
                {
                    // Create command with parameters
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerNo", cusID);

                    // Open the connection and execute the query
                    connection.Open();
                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public Customer GetCustomer(string cusID)
        {
            string query = "SELECT CustomerNo, Name, Contact FROM Customer WHERE CustomerNo = @CustomerNo";

            using (SqlConnection connection = new SqlConnection(cn))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@CustomerNo", SqlDbType.NVarChar, 50).Value = cusID;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Assuming you have a Customer model
                                Customer customer = new Customer
                                {
                                    CustomerNo = reader["CustomerNo"].ToString(),
                                    Name = reader["Name"].ToString(),
                                    Contact = reader["Contact"].ToString()
                                };

                                return customer;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }

            return null;

        }

        public bool UpdateData(Customer cus)
        {

            // SQL Insert query with parameters
            //string query = "INSERT INTO Customer (CustomerNo, Name, Contact) VALUES (@CustomerNo, @Name, @Contact)";

            string query = "Update Customer set Contact = @Contact, Name = @Name where CustomerNo = @CustomerNo";

            using (SqlConnection connection = new SqlConnection(cn))
            {
                try
                {
                    // Create command with parameters
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerNo", cus.CustomerNo);
                    command.Parameters.AddWithValue("@Name", cus.Name);
                    command.Parameters.AddWithValue("@Contact", cus.Contact);

                    // Open the connection and execute the query
                    connection.Open();
                    command.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }



    }
}
