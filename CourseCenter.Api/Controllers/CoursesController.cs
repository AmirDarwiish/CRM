using CourseCenter.Api.Courses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/courses")]
    [Authorize(Roles = "Admin")]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: api/courses
        // =========================
        [HttpGet]
        public IActionResult GetAll()
        {
            var courses = _context.Courses
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Code,
                    c.Price,
                    c.DurationInHours,
                    Category = c.Category.Name,
                    c.StartDate,
                    c.EndDate
                })
                .ToList();

            return Ok(courses);
        }

        // =========================
        // POST: api/courses
        // =========================
        [HttpPost]
        public IActionResult Create(Course course)
        {
            var categoryExists = _context.Categories
                .Any(c => c.Id == course.CategoryId && c.IsActive);

            if (!categoryExists)
                return BadRequest("Invalid category");

            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok("Course created");
        }

        // =========================
        // PUT: api/courses/{id}
        // =========================
        [HttpPut("{id}")]
        public IActionResult Update(int id, Course updated)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                return NotFound();

            course.Name = updated.Name;
            course.Code = updated.Code;
            course.Description = updated.Description;
            course.Price = updated.Price;
            course.DurationInHours = updated.DurationInHours;
            course.MaxStudents = updated.MaxStudents;
            course.StartDate = updated.StartDate;
            course.EndDate = updated.EndDate;
            course.CategoryId = updated.CategoryId;

            _context.SaveChanges();

            return Ok("Course updated");
        }

        // =========================
        // PUT: api/courses/{id}/disable
        // =========================
        [HttpPut("{id}/disable")]
        public IActionResult Disable(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                return NotFound();

            course.IsActive = false;
            _context.SaveChanges();

            return Ok("Course disabled");
        }
    }
}
