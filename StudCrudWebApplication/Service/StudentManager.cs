using Microsoft.Extensions.Logging;
using StudCrudWebApplication.Dto;
using StudCrudWebApplication.Model;

namespace StudCrudWebApplication.Service
{
    public class StudentManager
    {
        private readonly StudentContext studentContext;
        private readonly ILogger<StudentManager> _logger;

        public StudentManager(StudentContext conText,
                              ILogger<StudentManager> logger)
        {
            studentContext = conText;
            _logger = logger;
        }

        // GET ALL
        public List<StudentResponseDto> GetAll()
        {
            List<StudentResponseDto> response = new List<StudentResponseDto>();

            _logger.LogInformation("Fetching all students from database");

            var students = studentContext.Students.ToList();

            if (students != null && students.Any())
            {
                response = students.Select(e => new StudentResponseDto
                {
                    StudentId = e.StudentId,
                    StudentName = e.StudentName,
                    StudentAge = e.StudentAge,
                    StudentCourse = e.StudentCourse
                }).ToList();

                _logger.LogInformation("Fetched {Count} students successfully", response.Count);
            }
            else
            {
                _logger.LogWarning("No students found in database");
            }

            return response;
        }

        // GET BY ID
        public StudentResponseDto Get(int studentId)
        {
            StudentResponseDto response = null;

            _logger.LogInformation("Fetching student with Id: {StudentId}", studentId);

            var student = studentContext.Students.Find(studentId);

            if (student != null)
            {
                response = new StudentResponseDto
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    StudentAge = student.StudentAge,
                    StudentCourse = student.StudentCourse
                };

                _logger.LogInformation("Student found with Id: {StudentId}", studentId);
            }
            else
            {
                _logger.LogWarning("Student not found with Id: {StudentId}", studentId);
            }

            return response;
        }

        // CREATE
        public StudentResponseDto Create(CreateStudentDto dto)
        {
            StudentResponseDto response = null;

            _logger.LogInformation("Creating new student");

            if (dto != null)
            {
                var student = new Student
                {
                    StudentName = dto.StudentName,
                    StudentAge = dto.StudentAge,
                    StudentCourse = dto.StudentCourse
                };

                studentContext.Students.Add(student);
                studentContext.SaveChanges();

                response = new StudentResponseDto
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    StudentAge = student.StudentAge,
                    StudentCourse = student.StudentCourse
                };

                _logger.LogInformation("Student created successfully with Id: {StudentId}", student.StudentId);
            }
            else
            {
                _logger.LogWarning("Create failed. DTO was null");
            }

            return response;
        }

        // UPDATE
        public StudentResponseDto Update(int studentId, UpdateStudentDto dto)
        {
            StudentResponseDto response = null;

            _logger.LogInformation("Updating student with Id: {StudentId}", studentId);

            var student = studentContext.Students.Find(studentId);

            if (student != null)
            {
                if (dto != null)
                {
                    student.StudentName = dto.StudentName;
                    student.StudentAge = dto.StudentAge;
                    student.StudentCourse = dto.StudentCourse;

                    studentContext.SaveChanges();

                    response = new StudentResponseDto
                    {
                        StudentId = student.StudentId,
                        StudentName = student.StudentName,
                        StudentAge = student.StudentAge,
                        StudentCourse = student.StudentCourse
                    };

                    _logger.LogInformation("Student updated successfully with Id: {StudentId}", studentId);
                }
                else
                {
                    _logger.LogWarning("Update failed. DTO was null for Id: {StudentId}", studentId);
                }
            }
            else
            {
                _logger.LogWarning("Update failed. Student not found with Id: {StudentId}", studentId);
            }

            return response;
        }

        // DELETE
        public bool Delete(int studentId)
        {
            bool isDeleted = false;

            _logger.LogInformation("Deleting student with Id: {StudentId}", studentId);

            var student = studentContext.Students.Find(studentId);

            if (student != null)
            {
                studentContext.Students.Remove(student);
                studentContext.SaveChanges();

                isDeleted = true;

                _logger.LogInformation("Student deleted successfully with Id: {StudentId}", studentId);
            }
            else
            {
                _logger.LogWarning("Delete failed. Student not found with Id: {StudentId}", studentId);
            }

            return isDeleted;
        }
    }
}