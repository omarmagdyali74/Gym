namespace Gym.ViewModels.Member
{
    public class MemberDeatailsviewmodel : MemberViewModel
    { 
        
         public string DOb { get; set; }
        public string Address{ get; set; }
        public string ?planname {  get; set; }
        public string? MembershipstartDate { get; set; }
        public string? MembershipendtDate { get; set; }

        public string? Membershipstatus { get; set; }


    }
}
