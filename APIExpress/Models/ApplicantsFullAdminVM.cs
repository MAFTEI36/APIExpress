namespace APIExpress.Models
{
    public class ApplicantsFullAdminVM
    {
        // APPLICANT
        public int ApplicantID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public int YearsExperience { get; set; }
        public string WeeksAway { get; set; }
        public bool HasCorporation { get; set; }
        public DateTime CreatedAt { get; set; }

        // FILES
        public string DriversLicensePath { get; set; }
        public string MedicalCardPath { get; set; }

        // ADDRESS
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        // WORK HISTORY
        public string CompanyName { get; set; }
        public string WorkPhone { get; set; }
        public string Position { get; set; }
        public string ReasonForLeaving { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // REFERENCES
        public string RefFirstName { get; set; }
        public string RefLastName { get; set; }
    }
}
