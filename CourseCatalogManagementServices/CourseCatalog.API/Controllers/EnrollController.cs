using CourseCatalogManagementServices.CourseCatalog.Application.Interface;
using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseCatalogManagementServices.CourseCatalog.API.Controllers
{
    [ApiController]
    [Route("/enroll/[controller]")]
    public class EnrollController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IAuthRepository _authRepository;
        public EnrollController(IEnrollmentService enrollmentService,IAuthRepository authRepository)
        {
            _enrollmentService = enrollmentService;
            _authRepository = authRepository;
        }

        [HttpPost("/{CourseId}")]
        [Authorize(Roles ="student")]

        public async Task<IActionResult> Enrollment(int CourseId)
        {
            var userName = User.Identity.Name;

            var user = await _authRepository.GetUserAsync(userName);
            if (user == null)
                return Unauthorized();

            var result = await _enrollmentService.EnrollAsync(user.UserID, CourseId);
            if (!result)
                return BadRequest("Enrollment failed");

            return Ok("Enrolled successfully");
        }

        [HttpPost("/delete/{EnrollmentId}")]
        [Authorize(Roles ="student")]

        public async Task<IActionResult> Delete(int EnrollmentId)
        {
            var result =await _enrollmentService.DeleteEnrollmentAsync(EnrollmentId);
            if (!result)
                return BadRequest("Enrollment deletion failed");

            return Ok("Deletion successfully");
        }
    }
}
