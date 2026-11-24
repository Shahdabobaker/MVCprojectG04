namespace MVCprojectG02.Entities;

public class Member : GymUser
{
    public string? Photo { get; set; }

    // The join date is the insertion date (stored in the JoinDate column)
    public DateTime JoinDate => CreatedAt;

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}