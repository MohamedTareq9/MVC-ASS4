namespace MVC_ASS2.Entites
{
    public class Membership:BaseEntity
    {

     public DateTime StartDate { get; set; }

     public DateTime EndDate { get; set; }

     public int MemberId { get; set; }

     public Member Member { get; set; } = null!;

     public int PlanId { get; set; }

      public Plans Plan { get; set; } = null!;
        public string? Status => DateTime.Now <StartDate ? "UpComing": DateTime.Now<EndDate?"Active": "Expired";
    }
}
