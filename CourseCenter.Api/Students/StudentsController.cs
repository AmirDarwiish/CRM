using Microsoft.AspNetCore.Mvc;
using CourseCenter.Api.Students.Dtos;


namespace CourseCenter.Api.Students
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

        // GET: api/Students/5
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }
        // GET: api/Students/amir
        [HttpGet("by-name")]
        public IActionResult GetByName(string fullname)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.FullName == fullname);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create(CreateStudentRequest request)
        {
            var student = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                NationalId = request.NationalId,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,
                CreatedAt = DateTime.UtcNow
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }


    }
}
