using Codefirst.Data;
using Codefirst.Models;
using Microsoft.AspNetCore.Mvc;

namespace Codefirst.Controllers
{
    public class StudentController : Controller
    {
        private myContext _context;

        public StudentController (myContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Student std)
        {
           _context.tbl_students.Add(std);
            _context.SaveChanges();
            return RedirectToAction("Fetch");
        }

        public IActionResult Fetch()
        {
            var students = _context.tbl_students.ToList();
            return View(students);
        }

        public IActionResult delete(int id)
        {
            var student = _context.tbl_students.Find(id);
            _context.tbl_students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("Fetch");
        }

        public IActionResult update(int id)
        {
            var student_row = _context.tbl_students.Find(id);
            return View(student_row);
        }

        [HttpPost]
        public IActionResult update(Student std)
        {
            _context.tbl_students.Update(std);
            _context.SaveChanges();
            return RedirectToAction("Fetch");
        }
    }
}






