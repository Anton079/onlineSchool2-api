using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace online_school.Enrolments.Models
{
    [Table("enrolments")]
    public class Enrolment
    {

        [Required]
        [Column("studentId")]
        public int StudentId { get; set; }

        [Required]
        [Column("courseId")]
        public int CourseId { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
