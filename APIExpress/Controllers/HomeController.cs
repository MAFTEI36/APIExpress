using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using APIExpress.Models;
using System.IO;

namespace APIExpress.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;

        public HomeController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(ApplyModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string licensePath = null;
            string medicalPath = null;

            if (model.DriversLicense != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/licenses");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(model.DriversLicense.FileName);
                using var fs = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                model.DriversLicense.CopyTo(fs);
                licensePath = "/uploads/licenses/" + fileName;
            }

            if (model.MedicalCard != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/medical");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(model.MedicalCard.FileName);
                using var fs = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                model.MedicalCard.CopyTo(fs);
                medicalPath = "/uploads/medical/" + fileName;
            }

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();

            var cmd = new SqlCommand(@"
INSERT INTO Applicants
(FirstName, LastName, DateOfBirth, Phone, YearsExperience, WeeksAway, HasCorporation,
 DriversLicensePath, MedicalCardPath)
OUTPUT INSERTED.ApplicantID
VALUES
(@FN,@LN,@DOB,@PH,@EXP,@WKS,@CORP,@DL,@MC)", con);

            cmd.Parameters.AddWithValue("@FN", model.FirstName);
            cmd.Parameters.AddWithValue("@LN", model.LastName);
            cmd.Parameters.AddWithValue("@DOB", model.DateOfBirth);
            cmd.Parameters.AddWithValue("@PH", model.Phone);
            cmd.Parameters.AddWithValue("@EXP", model.ExperienceYears);
            cmd.Parameters.AddWithValue("@WKS", model.WeeksAway);
            cmd.Parameters.AddWithValue("@CORP", model.HasCorporation == "Yes");
            cmd.Parameters.AddWithValue("@DL", (object?)licensePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MC", (object?)medicalPath ?? DBNull.Value);

            int applicantId = (int)cmd.ExecuteScalar();

            var addr = new SqlCommand(@"
INSERT INTO Addresses
(ApplicantID, AddressLine1, AddressLine2, City, State, ZipCode)
VALUES
(@ID,@A1,@A2,@C,@S,@Z)", con);

            addr.Parameters.AddWithValue("@ID", applicantId);
            addr.Parameters.AddWithValue("@A1", model.Address1);
            addr.Parameters.AddWithValue("@A2", (object?)model.Address2 ?? DBNull.Value);
            addr.Parameters.AddWithValue("@C", model.City);
            addr.Parameters.AddWithValue("@S", model.State);
            addr.Parameters.AddWithValue("@Z", model.ZipCode);
            addr.ExecuteNonQuery();

            if (!string.IsNullOrWhiteSpace(model.CompanyName))
            {
                var work = new SqlCommand(@"
INSERT INTO WorkHistory
(ApplicantID, CompanyName, PhoneNumber, Position, ReasonForLeaving, StartDate, EndDate)
VALUES
(@ID,@COMP,@PH,@POS,@R,@ST,@EN)", con);

                work.Parameters.AddWithValue("@ID", applicantId);
                work.Parameters.AddWithValue("@COMP", model.CompanyName);
                work.Parameters.AddWithValue("@PH", (object?)model.CompanyPhone ?? DBNull.Value);
                work.Parameters.AddWithValue("@POS", (object?)model.Position ?? DBNull.Value);
                work.Parameters.AddWithValue("@R", (object?)model.ReasonForLeaving ?? DBNull.Value);
                work.Parameters.AddWithValue("@ST", (object?)model.StartDate ?? DBNull.Value);
                work.Parameters.AddWithValue("@EN", (object?)model.EndDate ?? DBNull.Value);
                work.ExecuteNonQuery();
            }

            if (!string.IsNullOrWhiteSpace(model.ReferenceFirstName) ||
                !string.IsNullOrWhiteSpace(model.ReferenceLastName))
            {
                var r = new SqlCommand(@"
INSERT INTO ReferencesInfo
(ApplicantID, FirstName, LastName)
VALUES
(@ID,@FN,@LN)", con);

                r.Parameters.AddWithValue("@ID", applicantId);
                r.Parameters.AddWithValue("@FN", (object?)model.ReferenceFirstName ?? DBNull.Value);
                r.Parameters.AddWithValue("@LN", (object?)model.ReferenceLastName ?? DBNull.Value);
                r.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
