using System.ComponentModel.DataAnnotations;

namespace TrakThis.Models;
public class LoginModel
{
    [Required]
    public string username { get; set; }

    [Required]
    public string password { get; set; }
}