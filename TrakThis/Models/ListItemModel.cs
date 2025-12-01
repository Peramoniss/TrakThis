using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrakThis.Models;
public class ListItemModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Rating { get; set; }
    public int PositionInList { get; set; }

    public DateTime? DateAdded { get; set; }
    public DateTime? Timestamp { get; set; }

    public string? BackgroundColor { get; set; }

    [Required]
    public int OwningListId { get; set; } // Store the owning list's Id, not the whole object

    [ForeignKey("OwningListId")]
    public ListModel? OwningList {get; set; }

    [NotMapped]
    public IFormFile? ImageFile { get; set; }
    public string? ImageFilePath {get; set; }

}