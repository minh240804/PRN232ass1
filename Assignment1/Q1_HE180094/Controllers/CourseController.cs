using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Q1_HE180094.Models;
using Q1_HE180094.Models.DTOs;

namespace Q1_HE180094.Controllers
{
    [Route("api/course")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly Assignment1Prn232Context _context;
        public CourseController(Assignment1Prn232Context context)
        {
            _context = context;
        }

        [HttpGet("/topic/{keyword}")]
        public async Task<ActionResult<IEnumerable<string>>> GetCoursesByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest("Keyword cannot be null or empty.");
            }

            var courses = await _context.Courses
                .Where(c => c.Title != null && c.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Select(c => new CourseTopicDTo { Title = c.Title!, Topics = c.Topics.Select(t => new TopicDTO
                {
                    TopicId = t.TopicId,
                    Name = t.Name,
                }).ToList() })
                .ToListAsync();

            if (courses == null || courses.Count == 0)
            {
                return NoContent();
            }

            return Ok(courses);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCourse(int id, [FromBody] CoursePutDTO courseDto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }
            if (!string.IsNullOrWhiteSpace(courseDto.Title))
            {
                course.Title = courseDto.Title;
            }
            if (!string.IsNullOrWhiteSpace(courseDto.Description))
            {
                course.Description = courseDto.Description;
            }
            if (courseDto.InstructorId.HasValue)
            {
                var instructor = await _context.Instructors.FindAsync(courseDto.InstructorId.Value);
                if (instructor == null)
                {
                    return BadRequest($"Instructor with ID {courseDto.InstructorId.Value} does not exist.");
                }
                course.InstructorId = courseDto.InstructorId.Value;
            }
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return Ok("Course updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Topics)
                .FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            if (await _context.Enrollments.AnyAsync(e => e.CourseId == id))
            {
                return BadRequest("Course has enrolled students.");
            }
 
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return Ok("Course deleted successfully.");
        }
    }
}
