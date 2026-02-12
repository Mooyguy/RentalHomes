using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentalHomes.Models;

public class Home
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }
    
    public string? ImageUrl { get; set; }
    
    [ValidateNever]
    public string OwnerId { get; set; } = string.Empty;
    
    [ValidateNever]
    public IdentityUser? Owner { get; set; }
    
    [ValidateNever]
    public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
}