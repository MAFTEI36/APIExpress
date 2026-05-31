using APIExpress.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace APIExpress.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _config;

        public AdminController(IConfiguration config)
        {
            _config = config;
        }

        // =========================
        // 🔐 ADMIN AUTH CHECK
        // =========================
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        private IActionResult AdminRedirect()
        {
            return RedirectToAction("Login", "AdminLogin");
        }

        // =========================
        // DASHBOARD 🔐
        // =========================
        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return AdminRedirect();

            int totalForms = 0;
            List<int> expLabels = new();
            List<int> expData = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();

            // TOTAL FORMS
            SqlCommand totalCmd =
                new SqlCommand("SELECT COUNT(*) FROM Applicants", con);
            totalForms = (int)totalCmd.ExecuteScalar();

            // EXPERIENCE STATS
            SqlCommand expCmd = new SqlCommand(@"
                SELECT YearsExperience, COUNT(*) AS Total
                FROM Applicants
                GROUP BY YearsExperience
                ORDER BY YearsExperience", con);

            SqlDataReader r = expCmd.ExecuteReader();
            while (r.Read())
            {
                expLabels.Add((int)r["YearsExperience"]);
                expData.Add((int)r["Total"]);
            }

            ViewBag.TotalForms = totalForms;
            ViewBag.ExpLabels = expLabels;
            ViewBag.ExpData = expData;

            return View();
        }

        // =========================
        // APPLICANTS TABLE 🔐
        // =========================
        public IActionResult Applicants()
        {
            if (!IsAdmin())
                return AdminRedirect();

            List<ApplicantsFullAdminVM> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            con.Open();

            string sql = @"
SELECT
    a.ApplicantID,
    a.FirstName,
    a.LastName,
    a.DateOfBirth,
    a.Phone,
    a.YearsExperience,
    a.WeeksAway,
    a.HasCorporation,
    a.CreatedAt,
    a.DriversLicensePath,
    a.MedicalCardPath,

    ad.AddressLine1,
    ad.AddressLine2,
    ad.City,
    ad.State,
    ad.ZipCode,

    w.CompanyName,
    w.PhoneNumber AS WorkPhone,
    w.Position,
    w.ReasonForLeaving,
    w.StartDate,
    w.EndDate,

    r.FirstName AS RefFirstName,
    r.LastName AS RefLastName
FROM Applicants a
LEFT JOIN Addresses ad ON a.ApplicantID = ad.ApplicantID
LEFT JOIN WorkHistory w ON a.ApplicantID = w.ApplicantID
LEFT JOIN ReferencesInfo r ON a.ApplicantID = r.ApplicantID
ORDER BY a.CreatedAt DESC";

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new ApplicantsFullAdminVM
                {
                    ApplicantID = (int)r["ApplicantID"],
                    FirstName = r["FirstName"].ToString(),
                    LastName = r["LastName"].ToString(),
                    DateOfBirth = (DateTime)r["DateOfBirth"],
                    Phone = r["Phone"].ToString(),
                    YearsExperience = (int)r["YearsExperience"],
                    WeeksAway = r["WeeksAway"].ToString(),
                    HasCorporation = (bool)r["HasCorporation"],
                    CreatedAt = (DateTime)r["CreatedAt"],

                    DriversLicensePath = r["DriversLicensePath"]?.ToString(),
                    MedicalCardPath = r["MedicalCardPath"]?.ToString(),

                    AddressLine1 = r["AddressLine1"]?.ToString(),
                    AddressLine2 = r["AddressLine2"]?.ToString(),
                    City = r["City"]?.ToString(),
                    State = r["State"]?.ToString(),
                    ZipCode = r["ZipCode"]?.ToString(),

                    CompanyName = r["CompanyName"]?.ToString(),
                    WorkPhone = r["WorkPhone"]?.ToString(),
                    Position = r["Position"]?.ToString(),
                    ReasonForLeaving = r["ReasonForLeaving"]?.ToString(),
                    StartDate = r["StartDate"] as DateTime?,
                    EndDate = r["EndDate"] as DateTime?,

                    RefFirstName = r["RefFirstName"]?.ToString(),
                    RefLastName = r["RefLastName"]?.ToString()
                });
            }

            return View(list);
        }

        // =========================
        // DELETE APPLICANT 🔐
        // =========================
        [HttpPost]
        public IActionResult DeleteApplicant(int id)
        {
            if (!IsAdmin())
                return AdminRedirect();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            con.Open();

            string sql = @"
DELETE FROM ReferencesInfo WHERE ApplicantID = @id;
DELETE FROM WorkHistory WHERE ApplicantID = @id;
DELETE FROM Addresses WHERE ApplicantID = @id;
DELETE FROM Applicants WHERE ApplicantID = @id;
";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Applicants");
        }
    }
}
