using CourseCenter.Api.Leads;
using CourseCenter.Api.Leads.DTOs;
using CourseCenter.Api.Enrollments;
using CourseCenter.Api.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CourseCenter.Api.Users;
using CourseCenter.Api.Users.Authorization;



namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/leads")]
    [Authorize(Roles = "Admin,Employee")]
    public class LeadsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LeadsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================
        // GET: api/leads
        // =====================
        [HttpGet]
        public IActionResult GetAll([FromQuery] LeadStatus? status)
        {
            var query = _context.Leads
                .Include(l => l.AssignedUser)
                .AsQueryable();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                query = query.Where(l => l.AssignedUserId == userId);
            }

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            var leads = query.Select(l => new
            {
                l.Id,
                l.FullName,
                l.Phone,
                l.Email,
                l.Status,
                l.Source,
                AssignedTo = l.AssignedUser != null ? l.AssignedUser.FullName : null,
                l.CreatedAt
            }).ToList();

            return Ok(leads);
        }

        // =====================
        // POST: api/leads
        // =====================
        [HttpPost]
        public IActionResult Create(Lead lead)
        {
            _context.Leads.Add(lead);
            _context.SaveChanges();

            return Ok("Lead created");
        }

        // =====================
        // PUT: api/leads/{id}/status
        // =====================
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, LeadStatus status)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
                return NotFound();

            lead.Status = status;
            _context.SaveChanges();

            return Ok("Lead status updated");
        }

        // =====================
        // POST: api/leads/{id}/convert
        // =====================
        [Authorize(Policy = "LEADS_CONVERT")]
        [HttpPost("{id}/convert")]
        public IActionResult Convert(int id, int courseId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
                if (lead == null)
                    return NotFound("Lead not found");

                if (lead.Status == LeadStatus.Converted)
                    return BadRequest("Lead already converted");

                // 1️⃣ Create Student
                var student = new Student
                {
                    FullName = lead.FullName,
                    PhoneNumber = lead.Phone,
                    Email = lead.Email,
                    IsActive = true
                };

                _context.Students.Add(student);
                _context.SaveChanges();

                // 2️⃣ Create Enrollment
                var enrollment = new Enrollment
                {
                    StudentId = student.Id,
                    CourseId = courseId
                };

                _context.Enrollments.Add(enrollment);

                // 3️⃣ Update Lead
                lead.Status = LeadStatus.Converted;

                _context.SaveChanges();
                transaction.Commit();

                return Ok("Lead converted successfully");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        [HttpPost("{id}/notes")]
        public IActionResult AddNote(int id, CreateLeadNoteDto dto)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
                return NotFound("Lead not found");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var note = new LeadNote
            {
                LeadId = id,
                Note = dto.Note,
                CreatedByUserId = userId
            };

            _context.LeadNotes.Add(note);
            _context.SaveChanges();

            return Ok("Note added");
        }
        [HttpGet("{id}/notes")]
        public IActionResult GetNotes(int id)
        {
            var notes = _context.LeadNotes
                .Where(n => n.LeadId == id)
                .Include(n => n.CreatedByUser)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.Note,
                    CreatedBy = n.CreatedByUser.FullName,
                    n.CreatedAt
                })
                .ToList();

            return Ok(notes);
        }
        [HttpPut("{id}/assign")]
        [Authorize(Roles = "Admin")]
        public IActionResult AssignLead(int id, AssignLeadDto dto)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
                return NotFound("Lead not found");

            var user = _context.Users.FirstOrDefault(u => u.Id == dto.UserId && u.IsActive);
            if (user == null)
                return BadRequest("Invalid user");

            lead.AssignedUserId = dto.UserId;
            _context.SaveChanges();

            return Ok("Lead assigned successfully");
        }
        [HttpPut("{id}/follow-up")]
        public IActionResult SetFollowUp(int id, SetFollowUpDto dto)
        {
            var lead = _context.Leads.FirstOrDefault(l => l.Id == id);
            if (lead == null)
                return NotFound("Lead not found");

            lead.FollowUpDate = dto.FollowUpDate;
            lead.FollowUpReason = dto.Reason;

            _context.SaveChanges();

            return Ok("Follow-up set successfully");
        }
        [HttpGet("follow-ups/today")]
        public IActionResult TodayFollowUps()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            var today = DateTime.Today;

            var query = _context.Leads
                .Where(l =>
                    l.FollowUpDate.HasValue &&
                    l.FollowUpDate.Value.Date == today
                );

            if (!isAdmin)
                query = query.Where(l => l.AssignedUserId == userId);

            var leads = query.Select(l => new
            {
                l.Id,
                l.FullName,
                l.Phone,
                l.Status,
                l.FollowUpReason
            }).ToList();

            return Ok(leads);
        }
        [HttpGet("follow-ups/overdue")]
        public IActionResult OverdueFollowUps()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            var today = DateTime.Today;

            var query = _context.Leads
                .Where(l =>
                    l.FollowUpDate.HasValue &&
                    l.FollowUpDate.Value.Date < today &&
                    l.Status != LeadStatus.Converted &&
                    l.Status != LeadStatus.Lost
                );

            if (!isAdmin)
                query = query.Where(l => l.AssignedUserId == userId);

            return Ok(query.Select(l => new
            {
                l.Id,
                l.FullName,
                l.Phone,
                l.FollowUpDate
            }).ToList());
        }

    }
}
