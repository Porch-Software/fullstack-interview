using System;
using System.Collections.Generic;

namespace ClientDashboardAPI.Dtos
{
    public class ClientDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public List<string> PhoneNumbers { get; set; } = new List<string>();

        public bool IsArchived { get; set; }

        public DateTime? ArchivedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
