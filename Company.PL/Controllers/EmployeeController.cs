using AutoMapper;
using Company.BLL.Interfaces;
using Company.DAL.Entities;
using Company.PL.Helper;
using Company.PL.Models;
using Microsoft.AspNetCore.Mvc;
namespace Company.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public EmployeeController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index(string searchvalue = "")
        {
            if (string.IsNullOrEmpty(searchvalue))
            {
                var employees = await unitOfWork.EmployeeRepository.GetAll();
                var mappedEmployee = mapper.Map<IEnumerable<EmployeeViewModel>>(employees);
                return View(mappedEmployee);
            }
            else
            {
                var employees = await unitOfWork.EmployeeRepository.Search(searchvalue);
                var mappedEmployee = mapper.Map<IEnumerable<EmployeeViewModel>>(employees);
                return View(mappedEmployee);
            }
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await unitOfWork.DepartmentRepository.GetAll();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel employee)
        {
            var mappedEmployee = mapper.Map<Employee>(employee);
            if (ModelState.IsValid)
            {
                mappedEmployee.ImageName = DocumentSettings.UploadFile(employee.Image, "imgs");
                await unitOfWork.EmployeeRepository.Create(mappedEmployee);
                return RedirectToAction(nameof(Index));
            }
            //repeat this line so it cann't back to create again above.
            //try to remove it but take care
            ViewBag.Departments = await unitOfWork.DepartmentRepository.GetAll();
            return View(mappedEmployee);
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await unitOfWork.EmployeeRepository.Get(id);

            if (employee == null)
                return NotFound();
            TempData["ImageName"] = employee.ImageName;
            var mappedEmployee = mapper.Map<Employee, EmployeeViewModel>(employee);
            return View(mappedEmployee);
        }
        [HttpPost]
        public async Task<IActionResult> Update(EmployeeViewModel employee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    employee.ImageName = TempData["ImageName"] as string;
                    if (employee.Image != null)
                    {
                        //delete old image from images
                        DocumentSettings.DeleteFile(employee.ImageName, "imgs");
                        //upload new image to images
                        employee.ImageName = DocumentSettings.UploadFile(employee.Image, "imgs");
                    }
                    var mappedEmployee = mapper.Map<EmployeeViewModel, Employee>(employee);
                    await unitOfWork.EmployeeRepository.Update(mappedEmployee);
                    return RedirectToAction(nameof(Index));

                }
                catch (Exception ex)
                {
                    return BadRequest("Expetion Error" + ex.Message);
                }
            }
            return View(employee);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await unitOfWork.EmployeeRepository.Get(id);

            if (employee == null)
                return NotFound();

            var mappedEmployee = mapper.Map<EmployeeViewModel>(employee);

            return View(mappedEmployee);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await unitOfWork.EmployeeRepository.Get(id);

            if (employee == null)
                return NotFound();

            //var pathImage = "wwwroot/files/imgs/" + employee.ImageName;
            DocumentSettings.DeleteFile(employee.ImageName, "imgs");
            await unitOfWork.EmployeeRepository.Delete(employee);
            return RedirectToAction(nameof(Index));
        }

    }
}
