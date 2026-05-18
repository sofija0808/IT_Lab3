using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WebApplication4.Models;

namespace WebApplication4;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>  options) : IdentityDbContext(options)
{
    
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Hospital> Hospitals { get; set; }
}