using CourseCenter.Api.Students;
using CourseCenter.Api.Courses;

namespace CourseCenter.Api.Enrollments
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    }
}
