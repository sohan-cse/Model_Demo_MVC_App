using Microsoft.AspNetCore.Mvc;
using Model_Demo_MVC_App.Models;

namespace Model_Demo_MVC_App.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult StudentDetails()
        {

            var students =new List<Student>
            {
                 new Student()
                 { 
                    id = 2,
                    name = "Md Ibn Masud Sohan",
                    gender= "male",
                    age = 24,
                    course = "ASP.NET Core MVC"
                 }
            };

            return View(students);
        }
    }
}
