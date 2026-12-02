namespace Gym.ViewModels.Plan
{
    public class PlanViewModel
    {
        public string Name { get; set; }
        public int Id {  get; set; }
        public string Description { get; set; }
        public int Durationdays {  get; set; }
        public decimal Price {  get; set; }
        public bool IsActive { get; set; }

    }
}
