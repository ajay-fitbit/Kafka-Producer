using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Kafka_Producer_UI.Models
{
    public class User
    {
        public string UserId { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public char IsActive { get; set; }
        /*
        public DateTime EntryDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AccountType { get; set; }
        public string UserName { get; set; }
        public string PWD { get; set; }
        */
    }
}
