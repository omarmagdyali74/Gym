using Gym.Entity.Enums;

namespace Gym.Entity
{
    public class Trainer:User
    {
        public DateTime HireDate { get; set; }
        public Specialties Speciality { get; set; }
        public ICollection<Session> sessions {  get; set; }
    }
}
