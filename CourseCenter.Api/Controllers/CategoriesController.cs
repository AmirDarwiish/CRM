using CourseCenter.Api.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: api/categories
        // =========================
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _context.Categories
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    c.Name
                })
                .ToList();

            return Ok(categories);
        }

        // =========================
        // POST: api/categories
        // =========================
        [HttpPost]
        public IActionResult Create(string name)
        {
            if (_context.Categories.Any(c => c.Name == name))
                return BadRequest("Category already exists");

            var category = new Category
            {
                Name = name
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            return Ok("Category created");
        }

        // =========================
        // PUT: api/categories/{id}
        // =========================
        [HttpPut("{id}")]
        public IActionResult Update(int id, string name)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            category.Name = name;
            _context.SaveChanges();

            return Ok("Category updated");
        }

        // =========================
        // PUT: api/categories/{id}/disable
        // =========================
        [HttpPut("{id}/disable")]
        public IActionResult Disable(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            category.IsActive = false;
            _context.SaveChanges();

            return Ok("Category disabled");
        }
    }
}
