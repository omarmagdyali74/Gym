using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        [Display(Name ="Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "PlanDescription is Required")]
        public string PlanDescription { get; set; }
        [Required(ErrorMessage = "Durataionsdays is Required")]
        [Range(1,365,ErrorMessage = "Durataionsdays must be between 1 AND 365")]
        [Display(Name ="Duration (days)")]
        public int Durataionsdays {  get; set; }
        [Required(ErrorMessage ="Price is Required")]
        public decimal Price {  get; set; }
    }
}
