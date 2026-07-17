using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRecordsMVC.Data;
using StudentRecordsMVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
namespace StudentRecordsMVC.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var studentsQuery = _context.Students.Include(s => s.Course).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))     
            {
                studentsQuery = studentsQuery.Where(s =>
                s.FirstName.Contains(searchTerm) ||
                s.LastName.Contains(searchTerm) ||
                s.StudentNumber.Contains(searchTerm) ||
               (s.Course != null && s.Course.CourseName.Contains(searchTerm)));
            }

            ViewData["CurrentSearch"] = searchTerm;
            var students = await studentsQuery.ToListAsync();
            return View(students);
        }
        [Authorize]
        public async Task<IActionResult> Create()
        {
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
         [Bind("StudentNumber,FirstName,LastName,Email,PhoneNumber,CourseId,EnrollmentDate,Average")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.Include(s => s.Course).FirstOrDefaultAsync(s => s.Id == id); 
            if (student == null) return NotFound(); return View(student);

        }
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.Include(s => s.Course).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", student.CourseId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,StudentNumber,FirstName,LastName,EnrollmentDate,CourseId,Email,PhoneNumber,Average")] Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseName", student.CourseId);
            return View(student);
        

        }
        [Authorize]

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.Include(s => s.Course).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
