using static System.Collections.Specialized.BitVector32;

namespace MVCprojectG02.Entities;

public class Trainer : GymUser
{
    public DateTime HireDate { get; set; }
    public Specialties Specialties { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}