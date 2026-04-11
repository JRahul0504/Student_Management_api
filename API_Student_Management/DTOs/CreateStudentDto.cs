namespace API_Student_Management.DTOs
{
    public class CreateStudentDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }
        public string? Course { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
