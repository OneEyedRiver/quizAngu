using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crud.Classes
{
    public class Config
    {
        public string GetConString()
        {

            string connStr = ConfigurationManager.ConnectionStrings["constring"].ConnectionString;

            return connStr;
        }
    }
}
