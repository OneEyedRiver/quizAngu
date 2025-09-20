using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CustomerApi.Models
{
    public class Student
    {
        public class StudentModel
        {
            public int id { get; set; }

            public string no { get; set; }
            public string name { get; set; }
            public string course { get; set; }
        }
    }
}