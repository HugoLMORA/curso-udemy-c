using System.ComponentModel.DataAnnotations;

namespace WebApi2.Models
{
    public class Category
    {
        [Key]
     public int id { get; set; }
        [Required]

        public string MyPropety { get; set; } = string.Empty;
        [Required]

        public DateTime CreationDate { get; set; }




    }
}
