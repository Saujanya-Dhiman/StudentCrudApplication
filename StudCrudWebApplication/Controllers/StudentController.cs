using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudCrudWebApplication.Dto;
using StudCrudWebApplication.Service;

namespace StudCrudWebApplication.Controllers
{
    [ApiController]
    [Route("api/Students")]
    public class StudentController : ControllerBase
    {
        private readonly StudentManager studentManager;
        private readonly ILogger<StudentController> _logger;

        public StudentController(StudentManager studentService,
                                 ILogger<StudentController> logger)
        {
            studentManager = studentService;
            _logger = logger;
        }

        // GET ALL
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            IActionResult response;

            _logger.LogInformation("GetAll API called");

            var students = studentManager.GetAll();

            if (students == null || !students.Any())
            {
                _logger.LogWarning("No students found in database");

                response = NotFound(new
                {
                    message = "No Students Found"
                });
            }
            else
            {
                _logger.LogInformation("Successfully fetched {Count} students", students.Count);

                response = Ok(new
                {
                    message = "Students Fetched Successfully",
                    data = students
                });
            }

            return response;
        }

        // GET BY ID
        [HttpGet("GetById/{id}")]
        public IActionResult Get(int id)
        {
            IActionResult response;

            _logger.LogInformation("GetById API called with Id: {StudentId}", id);

            var student = studentManager.Get(id);

            if (student == null)
            {
                _logger.LogWarning("Student not found with Id: {StudentId}", id);

                response = NotFound(new
                {
                    message = "Student Not Found"
                });
            }
            else
            {
                _logger.LogInformation("Student found with Id: {StudentId}", id);

                response = Ok(new
                {
                    message = "Student Found Successfully",
                    data = student
                });
            }

            return response;
        }

        // CREATE
        [HttpPost("Create")]
        public IActionResult Create([FromBody] CreateStudentDto dto)
        {
            IActionResult response;

            _logger.LogInformation("Create API called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while creating student");

                response = BadRequest(ModelState);
            }
            else
            {
                var createdStudent = studentManager.Create(dto);

                if (createdStudent == null)
                {
                    _logger.LogError("Student creation failed");

                    response = BadRequest(new
                    {
                        message = "Student Could Not Be Created"
                    });
                }
                else
                {
                    _logger.LogInformation("Student created successfully with Id: {StudentId}", createdStudent.StudentId);

                    response = Ok(new
                    {
                        message = "Student Created Successfully",
                        data = createdStudent
                    });
                }
            }

            return response;
        }

        // UPDATE
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, [FromBody] UpdateStudentDto dto)
        {
            IActionResult response;

            _logger.LogInformation("Update API called for Id: {StudentId}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while updating student Id: {StudentId}", id);

                response = BadRequest(ModelState);
            }
            else
            {
                var updatedStudent = studentManager.Update(id, dto);

                if (updatedStudent == null)
                {
                    _logger.LogWarning("Update failed. Student not found with Id: {StudentId}", id);

                    response = NotFound(new
                    {
                        message = "Student Not Found"
                    });
                }
                else
                {
                    _logger.LogInformation("Student updated successfully with Id: {StudentId}", id);

                    response = Ok(new
                    {
                        message = "Student Updated Successfully",
                        data = updatedStudent
                    });
                }
            }

            return response;
        }

        // DELETE
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            IActionResult response;

            _logger.LogInformation("Delete API called for Id: {StudentId}", id);

            var deleted = studentManager.Delete(id);

            if (!deleted)
            {
                _logger.LogWarning("Delete failed. Student not found with Id: {StudentId}", id);

                response = NotFound(new
                {
                    message = "Student Not Found"
                });
            }
            else
            {
                _logger.LogInformation("Student deleted successfully with Id: {StudentId}", id);

                response = Ok(new
                {
                    message = "Student Deleted Successfully"
                });
            }

            return response;
        }
    }
}