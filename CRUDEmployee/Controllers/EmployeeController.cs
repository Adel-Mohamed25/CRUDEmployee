using CRUDEmployee.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUDEmployee.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index(string name)
        {
            var employees = EmployeeData.Employees;

            if (!string.IsNullOrEmpty(name))
                employees = employees.Where(e => e.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                                     .ToList();

            return View(employees);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = EmployeeData.Employees.FirstOrDefault(e => e.ID == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            employee.ID = EmployeeData.GenerateId();
            EmployeeData.Employees.Add(employee);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = EmployeeData.Employees.FirstOrDefault(e => e.ID == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee updated)
        {
            var employee = EmployeeData.Employees.FirstOrDefault(e => e.ID == updated.ID);
            if (employee == null)
                return NotFound();

            employee.FullName = updated.FullName;
            employee.Age = updated.Age;
            employee.Salary = updated.Salary;

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var employee = EmployeeData.Employees.FirstOrDefault(e => e.ID == id);
            if (employee == null)
                return NotFound();

            EmployeeData.Employees.Remove(employee);
            return RedirectToAction("Index");
        }

    }
}
