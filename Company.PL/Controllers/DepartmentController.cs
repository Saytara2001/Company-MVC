using Company.BLL.Interfaces;
using Company.DAL.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Company.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentController(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await _repository.GetAll();
            return View(departments);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
                return NotFound();

            var department = await _repository.Get(id);

            if(department == null)
                return NotFound();

            return View(department);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if(ModelState.IsValid)
            {
                await _repository.Create(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }
        public async Task<IActionResult> Update(int? id)
        {
            var department = await _repository.Get(id);
            return View(department);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Department department)
        {
            if (ModelState.IsValid)
            {
                await _repository.Update(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _repository.Get(id);

            if (department == null)
                return NotFound();

            await _repository.Delete(department);

            return RedirectToAction(nameof(Index));
        }
    }
}
