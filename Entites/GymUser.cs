namespace MVC_ASS2.Entites
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; }

        public string? Email { get; set; }

        public string Phone { get; set; }

        public DateOnly DateofBirth { get; set; }

        public Gender Gender { get; set; }

        public Address? Address { get; set; }
    }
}
