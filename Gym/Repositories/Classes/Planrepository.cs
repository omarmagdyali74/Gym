using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;

namespace Gym.Repositories.Classes
{
    public class Planrepository : GenericRepository<Plan> ,IPlanrepository
    {
        private readonly GymContext _context;
        public Planrepository(GymContext context):base(context) 
        {
           _context = context;
        }

       
    }
}
