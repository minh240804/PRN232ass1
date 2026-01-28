using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Q1_HE180094.Models;

namespace Q1_HE180094.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TopicController : ControllerBase
    {
        private readonly Assignment1Prn232Context _context;

        public TopicController(Assignment1Prn232Context context)
        {
            _context = context;
        }

        [HttpGet("{keyword}")]
        public ActionResult<IEnumerable<string>> GetTopicsByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest("Keyword cannot be null or empty.");
            }
            var topics = _context.Courses
                                 .Where(c => c.Title != null && c.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                                 .Select(c => c.Title!)
                                 .Distinct()
                                 .ToList();
            if (topics == null || topics.Count == 0) return NoContent();
            return Ok(topics);
        }
    }
}
