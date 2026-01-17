using CourseCenter.Api.Categories;

namespace CourseCenter.Api.Courses
{
    public class Course
    {
        public int Id { get; set; }

        // Basic Info
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;

        // Business
        public decimal Price { get; set; }
        public int DurationInHours { get; set; }
        public int MaxStudents { get; set; }

        // Dates
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Category
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Status & Audit
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
