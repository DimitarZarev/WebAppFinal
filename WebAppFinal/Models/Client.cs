using System.ComponentModel.DataAnnotations;

namespace WebAppFinal.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(60)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [StringLength(10, ErrorMessage = "Phone number has to be under 10 symbols")]
        public string PhoneNumber { get; set; }= string.Empty;
        public bool isAdult { get; set; }

    }
}
