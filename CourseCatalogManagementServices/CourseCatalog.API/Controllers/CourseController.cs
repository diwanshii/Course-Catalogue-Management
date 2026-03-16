using CourseCatalogManagementServices.CourseCatalog.Application.Interface;
using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalogManagementServices.CourseCatalog.API.Controllers
{
    [Route("Courses / [Controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {

        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }
        [HttpGet("/{PageNo}")]
        [Authorize]
        public async Task<IActionResult> GetCourses(int PageNo)
        {
            
            try
            {
                var Courses = await _courseService.GetCoursesAsync(PageNo);
                
                return Ok(Courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while retrieving courses.", Details = ex.Message });
            }
        }

        [HttpGet("/value/{id}")]
        [Authorize]
        public async Task<IActionResult> GetCourseById(int id)
        {
            try
            {
                var FoundCourse = await _courseService.GetByIdAsync(id);
                if (FoundCourse == null)
                {
                    return NotFound(new { Message = "Course not found" });
                }
                return Ok(FoundCourse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An errror occurred while retreiving the course", Details=ex.Message});
            }
        }

        [HttpPost("/Create")]
        [Authorize(Roles ="Instructor,Admin")]
        public async Task<IActionResult> CreateCourse([FromBody] Course course)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

               await _courseService.CreateCourseAsync(course);

                return CreatedAtAction(nameof(GetCourseById), new { id = course.CourseID }, course);
            }
            
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating" });
            }
           
        }

        [HttpDelete("/delete")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                var FoundCourse = await _courseService.GetByIdAsync(id);
                if(FoundCourse == null)
                {
                    return NotFound(new {Message="Course not available for deletion"});
                }
                _courseService.DeleteCourseAsync(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting course" });
            }
        }

        [HttpPatch("/{id}")]
        [Authorize(Roles ="admin,Instructor")]
        public async Task<IActionResult> PatchCourse(int id, JsonPatchDocument<Course> patchDoc)
        { if (patchDoc == null)
                return BadRequest();
           var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            patchDoc.ApplyTo(course, error =>
            {
                ModelState.AddModelError(
                    error.AffectedObject.GetType().Name,
                    error.ErrorMessage);
            });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
          return NoContent(); }

        [HttpPost("/enroll/{id}")]
        [Authorize(Roles ="Student")]

        public async Task<IActionResult> Enroll(int id)
        {
            var Enrolled= await _courseService.EnrollCourseAsync(id);

            if (Enrolled==false)
            {
                return BadRequest("Course Capacity full");
            }

            return Ok("Course Enrollment Successfull");
        }
    }
}
