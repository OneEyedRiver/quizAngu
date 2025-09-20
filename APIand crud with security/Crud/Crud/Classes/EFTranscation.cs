using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crud.Model.Crud;

namespace Crud.Classes
{
    public class EFTranscation
    {
        private readonly EFDbContext _context;

        public EFTranscation()
        {
            _context = new EFDbContext();
        }

        public bool InsertData(Customer cus)
        {


            try
            {
                using (var context = new EFDbContext())
                {
                    context.Customer.Add(cus);
                    int rowsAffected = context.SaveChanges();
                    return rowsAffected > 0;
                }


            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public bool UpdateData(Customer cus)
        {

            try
            {

                using (var context = new EFDbContext())
                {
                    var customer = context.Customer.Find(cus.ID);

                    if (customer != null)
                    {
                        customer.CustomerNo = cus.CustomerNo;
                        customer.Name = cus.Name;
                        customer.Contact = cus.Contact;

                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0; // Return true if at least one row was affected
                    }

                    return false; // Return false if no record was found
                }

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteData(string cusID)
        {

            try
            {
                using (var context = new EFDbContext())
                {
                    var customer = context.Customer.Where(x => x.CustomerNo == cusID).FirstOrDefault();
                    if (customer == null)
                        return false;

                    context.Customer.Remove(customer);
                    int rowsAffected = context.SaveChanges();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Customer GetCustomer(string cusID)
        {
            try
            {
                using (var context = new EFDbContext())
                {
                    return context.Customer.Where(x => x.CustomerNo == cusID).FirstOrDefault(); // Find customer by ID
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving data: {ex.Message}");
                return null; // Return null if an error occurs
            }

        }
    }
}
