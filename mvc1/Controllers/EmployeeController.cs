using Microsoft.AspNetCore.Mvc;
using mvc1.Models;

namespace mvc1.Controllers
{
    public class EmployeeController : Controller
    {

        // localhost:7243/Employee/Index/5?name=John
        public ActionResult Index(int id)
        {
            //EmployeeSampleData empData = new EmployeeSampleData();
            //Employee emp = empData.GetEmpDetails(id);

            var employee = new List<Employee> { 
            new Employee { Id = 1, Name = "Alice", Department = "HR", Address = "123 Main", Salary = 50000M },
            new Employee { Id = 2, Name = "Bob", Department = "IT", Address = "456 Oak", Salary = 60000M },
            new Employee { Id = 3, Name = "Charlie", Department = "Finance", Address = "789 Pine", Salary = 65000M },
            new Employee { Id = 4, Name = "Diana", Department = "Marketing", Address = "321 Maple", Salary = 52000M }

            };

            int num = 101;
            string showData = "";
            if (num % 2 == 0)
            {
             showData = "Even Number";
            }else
            {
             showData = "Odd Number";
            }
             ViewBag.ShowData = showData; 
           // ViewData["ShowData"] = showData;
            ViewData["CompanyName"] = "Capgemini INC.";
            ViewData["Employee"] = employee;
            return View(employee) ;
        }

        //public IActionResult capgemini()
        //{
        //    return View();
        //}
        //public IActionResult Details()
        //{
        //    return View();
        //}

        //public IActionResult Delete()
        //{
        //    return View();
        //}
    }
}
