using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ClientDashboardAPI.Dtos
{
    // Client id comes from the route; phones are a full replacement list.
    public class UpdateClientRequest : IValidatableObject
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        public List<string> PhoneNumbers { get; set; } = new List<string>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PhoneNumbers == null)
            {
                yield break;
            }

            if (PhoneNumbers.Any(p => p != null && p.Length > 50))
            {
                yield return new ValidationResult(
                    "Each phone number cannot exceed 50 characters.",
                    new[] { nameof(PhoneNumbers) });
            }
        }
    }
}
