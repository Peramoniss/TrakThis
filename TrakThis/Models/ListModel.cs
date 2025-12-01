using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrakThis.Models;
public class ListModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [Required]
    public int OwnerId { get; set; } // Store the owner's Id, not the whole object

    [ForeignKey("OwnerId")]
    public UserModel? Owner { get; set; } // Keep navigation, but not required in form

    [NotMapped]
    public IFormFile? ImageFile { get; set; }
    public string? ImageFilePath { get; set; } // Store the file path or name in the database
    
    [InverseProperty("OwningList")]
    public List<ListItemModel>? ListItems { get; set; }
}