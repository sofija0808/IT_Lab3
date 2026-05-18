namespace WebApplication4.Models;

public class Doctor
{
    public int Id { get; set; }
    public string name { get; set; }
    
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
  //relacija 1-1
    public int HospitalId{get; set;}
    public Hospital? Hospital { get; set; }
}