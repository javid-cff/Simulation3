using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MosaicMVC.Contexts;
using MosaicMVC.Models;
using MosaicMVC.ViewModels;
using System.Threading.Tasks;

namespace MosaicMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class PositionController(MocaicDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var positions = await _context.Positions.Select(p => new PositionVM 
            {
                Id = p.Id,
                Status = p.Status
            }).ToListAsync();

            return View(positions);
        }

        [HttpGet]
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PositionVM vm) 
        {
            if (!ModelState.IsValid)
                return View(vm);

            Position position = new Position()
            {
                Status = vm.Status
            };

            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id) 
        {
            var position = await _context.Positions.FindAsync(id);

            if (position == null)
                return BadRequest();

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id) 
        {
            var position = await _context.Positions.FindAsync(id);

            if (position == null)
                return BadRequest();

            PositionVM vm = new PositionVM() 
            { 
                Id = position.Id,
                Status = position.Status
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PositionVM vm) 
        {
            if (!ModelState.IsValid)
                return View(vm);

            var existPosition = await _context.Positions.FindAsync(vm.Id);

            if (existPosition == null)
                return NotFound();

            existPosition.Status = vm.Status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
