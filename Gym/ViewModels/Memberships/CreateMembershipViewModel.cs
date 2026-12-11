using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Required (ErrorMessage ="Please Choose a Member")]
        [Display(Name = "Member")]
        public int MemberId {  get; set; }

        [Required(ErrorMessage = "Please Choose a Plan")]
        [Display(Name = "Plan")]

        public int PlanId {  get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime ?StartDate { get; set; }
    }
}
