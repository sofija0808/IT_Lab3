namespace WebApplication4.Models;

public class Hospital
{
    public int Id { get; set; }
    
    public string imageURL {get; set;}
    public string name {get; set;}
    public string address {get; set;}
    
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    
}