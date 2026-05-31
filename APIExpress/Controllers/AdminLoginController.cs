using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using APIExpress.Models;

namespace APIExpress.Controllers
{
    public class AdminLoginController : Controller
    {
        private readonly IConfiguration _config;

        public AdminLoginController(IConfiguration config)
        {
            _config = config;
        }

        // ================= HASH =================
        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return BitConverter.ToString(bytes)
                .Replace("-", "")
                .ToLower();
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            string cs = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT PasswordHash FROM AdminUsers WHERE Username=@u";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@u", username);

            var dbHash = cmd.ExecuteScalar() as string;

            if (dbHash == null || dbHash != Hash(password))
            {
                ViewBag.Error = "Date incorecte";
                return View();
            }

            HttpContext.Session.SetString("IsAdmin", "true");
            HttpContext.Session.SetString("AdminUser", username);

            return RedirectToAction("Index", "Admin");
        }

        // ================= RESET PASSWORD =================
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string username, string oldPassword, string newPassword)
        {
            string cs = _config.GetConnectionString("DefaultConnection");

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string select = "SELECT PasswordHash FROM AdminUsers WHERE Username=@u";
            using SqlCommand cmd = new SqlCommand(select, con);
            cmd.Parameters.AddWithValue("@u", username);

            var dbHash = cmd.ExecuteScalar() as string;

            if (dbHash == null || dbHash != Hash(oldPassword))
            {
                ViewBag.Error = "Username sau parola veche incorecta";
                return View();
            }

            string update = "UPDATE AdminUsers SET PasswordHash=@p WHERE Username=@u";
            using SqlCommand upd = new SqlCommand(update, con);
            upd.Parameters.AddWithValue("@p", Hash(newPassword));
            upd.Parameters.AddWithValue("@u", username);
            upd.ExecuteNonQuery();

            return RedirectToAction("Login");
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
