using API_Day01.Data.Dbcontexts;
using API_Day01.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_Day01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : Controller
    {

        private readonly TestDbContext _context;
        public CourseController(TestDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult get()
        {
            var courses = _context.Courses.ToList();
            if(courses !=null)
            {
                return Ok(courses);
            }
            return NotFound("No courses found");
        }
        [HttpDelete("{id}")]
        public IActionResult deleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if(course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
                return Ok("Course deleted successfully");
            }
            return NotFound("Course not found");
        }
        [HttpPut("{id}")]
        public IActionResult put(int id,Courses course)
        {
            var existingCourse = _context.Courses.Find(id);
            if(existingCourse.Id != course.Id)
            {
               return BadRequest("Course ID mismatch");
            }
            if(existingCourse == null)
            {
                return NotFound("Course not found");
            }
            
            existingCourse.Crs_name = course.Crs_name;
            existingCourse.Crs_desc = course.Crs_desc;
            existingCourse.Duration = course.Duration;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPost]
        public IActionResult post(Courses course)
        {

            if(course == null)
            {
                return BadRequest("Course is null");
            }
            _context.Courses.Add(course);
            _context.SaveChanges();
            return CreatedAtAction(nameof(get), new { id = course.Id }, course);
        }

        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            var course = _context.Courses.Find(id);
            if(course != null)
            {
                return Ok(course);
            }
            return NotFound("Course not found");
        }

        [HttpGet("{name:alpha}")]
        public IActionResult couseByName(string name)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Crs_name == name);
            if(course != null)
            {
                return Ok(course);
            }
            return NotFound("Course not found");
        }
    }

}
