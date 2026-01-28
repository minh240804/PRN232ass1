namespace Q1_HE180094.Models.DTOs
{
    public class EnrollmentDTO
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public DateOnly? EnrollmentDate { get; set; }

        public double? Grade { get; set; }
    }
}
