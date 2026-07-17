using System.ComponentModel.DataAnnotations;


namespace StudentRecordsMVC.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage =  "Course name is required")]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; } = string.Empty;



        public List<Student> Students { get; set; } = new();
    }
}
