namespace Gym.Entity
{
    public class Member:User
    {
        public DateTime JoinedDate {  get; set; }
        public string ?Phote {  get; set; }
        public ICollection<Membership> plans {  get; set; }
    }
}
