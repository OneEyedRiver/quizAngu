using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crud.Model
{
    public class Crud
    {

        //public class Customer {

        //    public string CustomerNo { get; set; }
        //    public string  Name { get; set; }
        //    public string Contact { get; set; }

        //}

        public class Customer
        {
            [Key]
            [Required]
            public int ID { get; set; }

            [Required]
            [MaxLength(50)]
            public string CustomerNo { get; set; }

            [Required]
            [MaxLength(255)]
            public string Name { get; set; }

            [Required]
            [MaxLength(100)]
            public string Contact { get; set; }
        }
    }
}
