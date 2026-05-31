using Microsoft.AspNetCore.Mvc;

namespace APIExpress.Models
{
    public class ResetPasswordVM
    {
        public string Username { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}