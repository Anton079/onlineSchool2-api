using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace online_school.StudentIdCards.Models
{
    [Table("studentIdCards")]
    public class StudetIdCard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("stundetId")]
        public int StundetId { get; set; }

        [Required]
        [Column("cardNumber")]
        public string CardNumber { get; set; }
    }
}
