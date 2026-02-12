using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace RentalHomes.Models;


public class Inquiry
{
    public int Id { get; set; }
    
    [Required]
    public int HomeId { get; set; }
    
    [ValidateNever]
    public Home? Home { get; set; }
    
    [Required]
    public string RequesterName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string RequesterEmail { get; set; } = string.Empty;
    
    [Required]
    public string Message { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
