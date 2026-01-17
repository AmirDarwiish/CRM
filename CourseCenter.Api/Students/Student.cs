namespace CourseCenter.Api.Students
{
    public class Student
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string? NationalId { get; set; }
        public string? Gender { get; set; }
        public DateTime DateOfBirth { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

}
