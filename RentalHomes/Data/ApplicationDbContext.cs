using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentalHomes.Models;

namespace RentalHomes.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Home> Homes { get; set; }
    public DbSet<Inquiry> Inquiries { get; set; }
}