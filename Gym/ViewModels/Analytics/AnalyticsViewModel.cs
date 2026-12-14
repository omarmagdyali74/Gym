namespace Gym.ViewModels.Analytics
{
    public class AnalyticsViewModel
    {
        public int TotalMembers {  get; set; }
        public int TotalTrainers { get; set; }

        public int ActiveMembers { get; set; }
        public int ActivePlans {  get; set; }
        public int UpComingSession { get; set; }
        public int CompleteSession { get; set; }
        public int OngoingSession { get; set; }
        public int TotalSessions => UpComingSession + CompleteSession + OngoingSession;
        public int ActiveMembersPercentage=>TotalMembers==0 ? 0 :(int) Math.Round(ActiveMembers * 100.0 / TotalMembers);


    }
}
