using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SmartStudyContext _context;

        public AdminController(SmartStudyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ManageSchedule()
        {
            var schedules = await _context.EmploiDuTemps.Include(e => e.Groupe).ToListAsync();
            return View(schedules);
        }

        [HttpGet]
        public IActionResult CreateSchedule()
        {
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchedule(long groupeId)
        {
            var adminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            
            var schedule = new EmploiDuTemp
            {
                GroupeId = groupeId,
                AdminId = adminId
            };

            _context.EmploiDuTemps.Add(schedule);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageSchedule");
        }

        [HttpPost]
        public async Task<IActionResult> GenerateBulletin(long etudiantId)
        {
            var bulletin = new Bulletin
            {
                EtudiantId = etudiantId,
                AdminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value),
                DateGeneration = DateTime.Now,
                Statut = 1 
            };

            _context.Bulletins.Add(bulletin);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
