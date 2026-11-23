using Gym.Entity.Enums;

namespace Gym.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email {  get; set; }
        public DateOnly DateOfBirth {  get; set; }
        public string phone {  get; set; }
        public Gender gender { get; set; }
        public Address address {  get; set; }
    }
}
