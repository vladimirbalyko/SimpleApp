using System.ComponentModel.DataAnnotations;

namespace SimpleApi.Entities
{
    public class UserEntity
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "First name must be between 2 and 50 characters.")]
        [MaxLength(50)] // на всякий случай для базы
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        [MaxLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string PasswordHash { get; set; } = null!;

        [Range(18, 99, ErrorMessage = "Age must be between 18 and 99.")]
        public byte? Age { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = null!; // "Male", "Female", "Other"

        [StringLength(200)]
        public string? Address { get; set; }

        // Пример кастомной валидации с регуляркой
        [RegularExpression(@"^[A-Z]{2}\d{4}$", ErrorMessage = "CustomCode must match pattern: 2 uppercase letters followed by 4 digits.")]
        public string? CustomCode { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
