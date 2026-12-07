namespace Gym.ViewModels.Trainer
{
    public class TrainerDetailsViewModel:TrainerViewModel
    {
        public string DOB {  get; set; }
        public string Gender { get; set; }
        public string HireDate {  get; set; }
        public string ?Sessions {  get; set; }

    }
}
