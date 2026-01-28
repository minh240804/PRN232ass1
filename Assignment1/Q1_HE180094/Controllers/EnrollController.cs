using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Q1_HE180094.Models;
using Q1_HE180094.Models.DTOs;

namespace Q1_HE180094.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    public class EnrollController : ControllerBase
    {
        private readonly Assignment1Prn232Context _context;
        public EnrollController(Assignment1Prn232Context context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult EnrollStudent([FromBody] EnrollmentDTO enrollment)
        {
            if (enrollment == null || enrollment.StudentId <= 0 || enrollment.CourseId <= 0)
            {
                return BadRequest("Invalid enrollment data.");
            }

            var student = _context.Students.Find(enrollment.StudentId);
            if (student == null)
            {
                return NotFound($"Student with ID {enrollment.StudentId} not found.");
            }

            var course = _context.Courses.Find(enrollment.CourseId, enrollment.StudentId);
            if (course != null)
            {
                return Conflict("Student is already enrolled in this course.");
            }


            var enroll = new Enrollment
            {
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollmentDate,
                Grade = enrollment.Grade
            };
            _context.Enrollments.Add(enroll);
            _context.SaveChanges();
            return Ok("Student enrolled successfully.");
        }
    }
}
