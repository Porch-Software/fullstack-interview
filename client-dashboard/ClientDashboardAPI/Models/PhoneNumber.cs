using System;

namespace ClientDashboardAPI.Models
{
    public class PhoneNumber
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        // Maps from PhoneNumbers.PhoneNumber
        public string Number { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
