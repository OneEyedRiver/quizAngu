using Crud.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using static CustomerApi.Models.Student;

namespace CustomerApi.Controllers
{
    [RoutePrefix("api/student")]
    public class StudentController : ApiController
    {
        DapperTransaction dapper = new DapperTransaction();


        [HttpGet]
        [Route("GetStudentList")]//     api/GetCustomerList
        public IEnumerable<StudentModel> GetStudentList()
        {
            return dapper.GetStudentList();
        }



        [HttpPost]
        [Route("AddStudent")] //     api/AddCustomer         with attached json
        public IHttpActionResult AddStudent(StudentModel student)
        {
            // customers.Add(product);

            dapper.InsertStudent(student);
            return Ok(student);
        }

        [HttpPost]
        [Route("DeleteStudent")] //     api/AddCustomer         with attached json
        public IHttpActionResult DeleteStudent(string studentNo)
        {
            foreach (var studNo in studentNo.Split(','))
            {
                dapper.DeleteStudent(studNo);
            }

            return Ok();
        }


        [HttpGet]
        [Route("GetCount")]
        public int GetCount(string course)
        {
            return dapper.GetCount(course);
        }




        [HttpGet]
        [Route("GetCountAll")]
        public int GetCountAll()
        {
            return dapper.GetCountAll().Count;
        }


    }
}