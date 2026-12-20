namespace MVC_ASS2.Entites
{
    public class Member:GymUser
    {
   
public string? Photo { get; set; }

public ICollection<Membership> ?MemberSubscriptions { get; set; }
    }
}
