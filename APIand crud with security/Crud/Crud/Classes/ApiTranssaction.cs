using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static Crud.Model.Crud;

namespace Crud.Classes
{
    public class ApiTranssaction
    {

        public List<Customer> GetCustomerList()
        {
            var options = new RestClientOptions("https://localhost:44313")
            {
                Authenticator = new RestSharp.Authenticators.HttpBasicAuthenticator("admin", "1234")
            };
            var client = new RestClient(options);
            var request = new RestRequest("/api/customer/GetCustomerList", Method.Get);
            RestResponse response = client.Execute(request);

            var result = response.Content;

            List<Customer> customersList = JsonConvert.DeserializeObject<List<Customer>>(result);

            return customersList;
        }

        public Customer GetCustomerById(string customerId)
        {
            var clientUrl = new RestClientOptions("https://localhost:44313")
            {
                Authenticator = new RestSharp.Authenticators.HttpBasicAuthenticator("admin ", "1234")
            };
            var client = new RestClient(clientUrl);
            var request = new RestRequest($"/api/customer/GetCustomerByCusID/{customerId}", Method.Get);
            RestResponse response = client.Execute(request);

            var result = response.Content;

            if (string.IsNullOrEmpty(result))
            {
                // Handle case where no customer is found
                return null;
            }

            Customer customer = JsonConvert.DeserializeObject<Customer>(result);

            return customer;
        }

        public bool InsertData(Customer customer)
        {
            var clientUrl = new RestClientOptions("https://localhost:44314") { 
            
            };
            var client = new RestClient(clientUrl);
            var request = new RestRequest("/api/customer/AddCustomer", Method.Post);
            request.AddHeader("Content-Type", "application/json");

            var body = JsonConvert.SerializeObject(customer);
            request.AddStringBody(body, DataFormat.Json);

            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                return true;
            }

            return false;
        }

    }
}
