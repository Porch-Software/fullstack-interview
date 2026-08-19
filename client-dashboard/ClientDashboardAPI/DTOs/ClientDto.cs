using System.Collections.Generic;

namespace ClientDashboardAPI.DTOs
{
    public class PhoneNumberDto
    {
        public int Id { get; set; }
        public string Number { get; set; }
    }

    public class ClientDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsArchived { get; set; }
        public List<PhoneNumberDto> PhoneNumbers { get; set; } = new List<PhoneNumberDto>();
    }
}
