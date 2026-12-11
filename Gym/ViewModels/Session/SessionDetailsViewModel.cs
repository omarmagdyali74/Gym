namespace Gym.ViewModels.Session
{
    public class SessionDetailsViewModel
    {
        public int Id {  get; set; }
        public string TrainerName { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; }
        public TimeSpan Duration => EndDate - StartDate;
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate < DateTime.Now ? "Completed" : "Ongoing";
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";

    }
}
