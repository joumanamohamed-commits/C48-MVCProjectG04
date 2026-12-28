using C48_MVCProjectG02.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace C48_MVCProjectG02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetAllMembersAsync(ct);
            return View(Members);
        }
    }
}

