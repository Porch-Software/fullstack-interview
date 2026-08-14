using System.Collections.Generic;

namespace ClientDashboardAPI.Models
{
    public class Client
    {
        public int ClientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string ContactEmail { get; set; }
        public bool IsArchived { get; set; }
        public string ImageOption { get; set; }
        public List<PhoneNumbers> PhoneNumbers { get; set; } = new List<PhoneNumbers>();
    }
}