using System.ComponentModel.DataAnnotations;

namespace Q1_HE180094.Models.DTOs
{
    public class InstructorDTO
    {
        [Key]
        public int Instructor { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }

        public DateOnly? HireDate { get; set; }
    }

    public class InstructorPatchDTO
    {
        public string? Email { get; set; }
    }
}
