using System.ComponentModel.DataAnnotations;

namespace CustomerManager.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj imię")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Podaj nazwisko")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Podaj email")]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public string? City { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}


