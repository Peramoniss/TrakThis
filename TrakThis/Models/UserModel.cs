using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrakThis.Models;

public class UserModel
{
    [Key]
    public int Id  { get; set; }

    [Required, StringLength(20)]
    public string username { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [PasswordValidation]
    public string password { get; set; } = string.Empty;
    
    [NotMapped]
    [Required, Compare("password", ErrorMessage = "Passwords do not match")]
    [DataType(DataType.Password)]
    public string passwordConfirm { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string email { get; set; } = string.Empty;

    [InverseProperty("Owner")]
    public List<ListModel>? Lists { get; set; }


}
