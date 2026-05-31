using Microsoft.AspNetCore.Http;
using System;

namespace APIExpress.Models
{
    public class ApplyModel
    {
        // =====================
        // REQUIRED
        // =====================
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = null!;

        public string Address1 { get; set; } = null!;
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string ZipCode { get; set; } = null!;

        public int ExperienceYears { get; set; }
        public string WeeksAway { get; set; } = null!;
        public string HasCorporation { get; set; } = null!;

        public IFormFile DriversLicense { get; set; } = null!;
        public IFormFile MedicalCard { get; set; } = null!;

        // =====================
        // OPTIONAL
        // =====================
        public string? Address2 { get; set; }

        // WORK HISTORY (OPTIONAL)
        public string? CompanyName { get; set; }
        public string? CompanyPhone { get; set; }
        public string? Position { get; set; }
        public string? ReasonForLeaving { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // REFERENCES (OPTIONAL)
        public string? ReferenceFirstName { get; set; }
        public string? ReferenceLastName { get; set; }
    }
}
