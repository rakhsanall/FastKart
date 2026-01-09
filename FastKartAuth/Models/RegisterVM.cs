using System.ComponentModel.DataAnnotations;

namespace FastKartAuth.Models
{
    public class RegisterVM
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
        [Required,DataType(DataType.Password),Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
        public string Username { get; set; }

    }
}
