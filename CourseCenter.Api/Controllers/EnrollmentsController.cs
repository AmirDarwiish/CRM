using CourseCenter.Api.Enrollments;
using CourseCenter.Api.Enrollments.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    [Authorize(Roles = "Admin")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/enrollments
        [HttpPost]
        public IActionResult Enroll(int studentId, int courseId)
        {
            var studentExists = _context.Students.Any(s => s.Id == studentId);
            if (!studentExists)
                return BadRequest("Invalid student");

            var course = _context.Courses.FirstOrDefault(c => c.Id == courseId && c.IsActive);
            if (course == null)
                return BadRequest("Invalid course");

            var alreadyEnrolled = _context.Enrollments.Any(e =>
                e.StudentId == studentId &&
                e.CourseId == courseId &&
                e.Status == EnrollmentStatus.Active
            );

            if (alreadyEnrolled)
                return BadRequest("Student already enrolled");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId
            };

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return Ok("Student enrolled successfully");
        }
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, UpdateEnrollmentStatusDto dto)
        {
            var enrollment = _context.Enrollments.FirstOrDefault(e => e.Id == id);
            if (enrollment == null)
                return NotFound("Enrollment not found");

            // Business rule example:
            if (enrollment.Status == EnrollmentStatus.Cancelled)
                return BadRequest("Cancelled enrollment cannot be updated");

            enrollment.Status = dto.Status;
            _context.SaveChanges();

            return Ok("Status updated successfully");
        }
        [HttpGet]
        public IActionResult GetAll([FromQuery] EnrollmentStatus? status)
        {
            var query = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(e => e.Status == status.Value);
            }

            var result = query.Select(e => new
            {
                e.Id,
                Student = e.Student.FullName,
                Course = e.Course.Name,
                Status = e.Status.ToString(),
                e.EnrollmentDate
            }).ToList();

            return Ok(result);
        }

    }
}
