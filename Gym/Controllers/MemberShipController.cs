using Gym.Servicies.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMembershipsService _membersService;
        public MemberShipController(IMembershipsService membersService)
        {
            _membersService = membersService;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var membership=await _membersService.GetAllMembershipsAsync(ct);
            return View(membership);
        }
    }
}
