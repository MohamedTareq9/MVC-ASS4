using System.Security.Cryptography.Xml;
namespace MVC_ASS2.Entites
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
  
public Speciality Specialties { get; set; }
public ICollection < Session > Sessions { get; set; } = null !;
    }
}
