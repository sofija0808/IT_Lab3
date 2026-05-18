using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models;

public class Patient
{
    public int Id { get; set; }
    
    [StringLength(5)]
    public string PatientCode{get; set;}
    public string gender { get; set; }
    public required string name  { get; set; }

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}