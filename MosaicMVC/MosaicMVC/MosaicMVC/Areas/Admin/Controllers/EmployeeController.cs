using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MosaicMVC.Contexts;
using MosaicMVC.Models;
using MosaicMVC.ViewModels;
using System.Threading.Tasks;

namespace MosaicMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class EmployeeController(MocaicDbContext _context, IWebHostEnvironment _webHostEnvironment) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(e => new EmployeeVM
            {
                Id = e.Id,
                FullName = e.FullName,
                Description = e.Description,
                ImagePath = e.ImagePath,
                PositionID = e.PositionID,
                PositionName = e.Position.Status
            }).ToListAsync();

            return View(employees);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {

            var positions=await _context.Positions.Select(x=>new SelectListItem() { Text=x.Status,Value=x.Id.ToString()}).ToListAsync();
            
            ViewBag.Positions = positions;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (vm.Image == null)
            {
                ModelState.AddModelError("Image", "Image can not be empty! Please choose an image!");
                return View(vm);
            }

            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
            string path = Path.Combine(wwwRootPath, "images", fileName);

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await vm.Image.CopyToAsync(fileStream);
            }

            Employee employee = new Employee()
            {
                FullName = vm.FullName,
                Description = vm.Description,
                PositionID = vm.PositionID,
                ImagePath = fileName
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return BadRequest();

            if (!string.IsNullOrEmpty(employee.ImagePath))
            {
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", employee.ImagePath);

                if (System.IO.File.Exists(folderPath))
                {
                    System.IO.File.Delete(folderPath);
                }
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return BadRequest();

            EmployeeVM vm = new EmployeeVM()
            {
                FullName = employee.FullName,
                Description = employee.Description,
                ImagePath = employee.ImagePath,
                PositionID = employee.PositionID
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(EmployeeVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var existEmployee = await _context.Employees.FindAsync(vm.Id);

            if (existEmployee == null)
                return NotFound();

            if (vm.Image != null)
            {
                if (!string.IsNullOrEmpty(existEmployee.ImagePath))
                {
                    string oldPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existEmployee.ImagePath);

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string newFileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
                string newPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", newFileName);

                using (var fileStream = new FileStream(newPath, FileMode.Create))
                {
                    await vm.Image.CopyToAsync(fileStream);
                }

                existEmployee.ImagePath = newFileName;
            }

            existEmployee.FullName = vm.FullName;
            existEmployee.Description = vm.Description;
            existEmployee.PositionID = vm.PositionID;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
