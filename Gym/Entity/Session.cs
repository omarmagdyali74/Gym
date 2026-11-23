namespace Gym.Entity
{
    public class Session
    {
        public int Id { get; set; }
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity {  get; set; }
        public string Description {  get; set; }
        public Trainer Trainer { get; set; }    
        public int TrainerID {  get; set; }
    }
}
