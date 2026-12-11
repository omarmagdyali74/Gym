using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Session
{
    public class EditSessionViewModel
    {
        [DataType(DataType.DateTime)]

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "TrainedId is Required")]
        public int TrainerId { get; set; }
    }
}
