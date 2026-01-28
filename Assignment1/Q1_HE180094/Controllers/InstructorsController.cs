using System.Net.Mail;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Q1_HE180094.Models;
using Q1_HE180094.Models.DTOs;

namespace Q1_HE180094.Controllers
{
    [Route("api/instructors")]
    [ApiController]
    public class InstructorsController : Controller
    {
        private readonly Assignment1Prn232Context _context;

        public InstructorsController(Assignment1Prn232Context context)
        {
            _context = context;
        }

        [HttpGet]
        [EnableQuery]
        public async Task<ActionResult<IEnumerable<InstructorDTO>>> GetInstructors()
        {
            var instructors = await _context.Instructors.ToListAsync();

            var result = instructors.Select(i => new InstructorDTO

            {
                Instructor = i.InstructorId,
                FullName = i.FullName,
                Email = i.Email,
                HireDate = i.HireDate
            }).ToList();
            if(result.Count == 0)
            {
                return NotFound("No instructors found.");
            }

            return Ok(result);
        }

        [HttpPatch("{id}")]
        [EnableQuery]
        public async Task<ActionResult> UpdateInstructorEmail(int id, [FromBody] InstructorPatchDTO instructorDto)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound($"Instructor with ID {id} not found.");
            }
            
            if(!IsValid(instructorDto.Email))
            {
                return BadRequest("Invalid email format.");
            }
            if (!string.IsNullOrWhiteSpace(instructorDto.Email))
            {
                instructor.Email = instructorDto.Email;
                await _context.SaveChangesAsync();
                return Ok("Instructor email updated successfully.");
            }
            else
            {
                return BadRequest("Email cannot be null or empty.");
            }
        }

        private bool IsValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
