using System.ComponentModel.DataAnnotations;

namespace StudCrudWebApplication.Dto
{
    public class CreateStudentDto
    {
        [Required]
        public string StudentName { get; set; }

        [Required]
        public int StudentAge { get; set; }

        [Required]
        public string StudentCourse { get; set; }

    }
}
