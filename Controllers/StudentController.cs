using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManageApp.Data;
using StudentManageApp.Models.Entities;
using StudentManageApp.Services.Interfaces;


namespace StudentManageApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _service.GetAllStudentsAsync();
            return View(students);
        }

        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
            {

                foreach(var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(student);
                //Console.WriteLine("Model is INVALID ❌");
                //return View(student);
            }
            
            await _service.AddStudentAsync(student);
            return RedirectToAction("Index");

        }
    }
}
