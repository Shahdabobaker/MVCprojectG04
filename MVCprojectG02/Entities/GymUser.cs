using MVCprojectG02.Entities.Enum;

namespace MVCprojectG02.Entities;
public abstract class GymUser : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
}
