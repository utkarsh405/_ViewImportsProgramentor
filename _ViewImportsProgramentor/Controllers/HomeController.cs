using _ViewImportsProgramentor.Models;
using Microsoft.AspNetCore.Mvc;

namespace _ViewImportsProgramentor.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>
            {
                new Student {Id=1,Name="Alice",Age=20},
                new Student {Id=2,Name="Bob",Age=22},
                new Student {Id=3,Name="Charlie",Age=23}
            };
            return View(students);
        }

        public IActionResult About()
        {
            List<Student> students = new List<Student>
            {
                new Student {Id=1,Name="Alice",Age=20},
                new Student {Id=2,Name="Bob",Age=22},
                new Student {Id=3,Name="Charlie",Age=23}
            };
            return View(students);
        }

        public IActionResult Contact()
        {
            List<Student> students = new List<Student>
            {
                new Student {Id=1,Name="Alice",Age=20},
                new Student {Id=2,Name="Bob",Age=22},
                new Student {Id=3,Name="Charlie",Age=23}
            };
            return View(students);
        }
    }
}
