using System.ComponentModel.DataAnnotations;

namespace StudCrudWebApplication.Model
{
    public class Student
    {
        [Key]
        [Required]
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public int StudentAge { get; set; }

        [Required]
        public string StudentCourse { get; set; }

    }
}
