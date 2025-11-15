using System;

namespace SmartLibrary.Models
{
    public enum Role { Administrator, Member }

    public class User
    {
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; }
    public string Email { get; set; }
    public Role Role { get; set; } = Role.Member;

        public override string ToString() => $"{FullName} ({Email}) [{Role}] - {Id}";
    }
}
