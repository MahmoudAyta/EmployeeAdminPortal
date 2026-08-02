using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPortal.Controllers
{

    
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext) {
            this.dbContext = dbContext;
        }
        
        
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(dbContext.Employees.ToList());
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto) {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,
            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeId(Guid id)
        {
            var emp = dbContext.Employees.Find(id);
            if (emp is null) return NotFound();
            return Ok(emp);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var emp = dbContext.Employees.Find(id);
            if(emp is null)
            {
                return NotFound();
            }
            emp.Name = updateEmployeeDto.Name;
            emp.Email = updateEmployeeDto.Email;
            emp.Phone = updateEmployeeDto.Phone;
            emp.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();

            return Ok(emp);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id) {
            var emp = dbContext.Employees.Find(id);
            if(emp is null) return NotFound();

            dbContext.Employees.Remove(emp);
            dbContext.SaveChanges() ;
            return Ok();
        }

    }
}
