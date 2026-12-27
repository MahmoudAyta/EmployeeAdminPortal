using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using PharmaPOS.Contracts.Events;

namespace EmployeeAdminPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IPublishEndpoint _publishEndpoint;

        public EmployeesController(ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint)
        {
            this.dbContext = dbContext;
            _publishEndpoint = publishEndpoint;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(dbContext.Employees.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,
            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            var published = await TryPublishAsync(new EmployeeCreatedEvent(
                employeeEntity.id,
                employeeEntity.Name,
                employeeEntity.Email,
                employeeEntity.Phone,
                employeeEntity.Salary
            ));

            if (!published)
            {
                return StatusCode(StatusCodes.Status202Accepted, new
                {
                    employee = employeeEntity,
                    warning = "Employee saved, but sync to PharmaPOS failed. Event was not sent."
                });
            }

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
        public async Task<IActionResult> UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var emp = dbContext.Employees.Find(id);
            if (emp is null) return NotFound();

            emp.Name = updateEmployeeDto.Name;
            emp.Email = updateEmployeeDto.Email;
            emp.Phone = updateEmployeeDto.Phone;
            emp.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();

            var published = await TryPublishAsync(new EmployeeUpdatedEvent(
                emp.id,
                emp.Name,
                emp.Email,
                emp.Phone,
                emp.Salary
            ));

            if (!published)
            {
                return StatusCode(StatusCodes.Status202Accepted, new
                {
                    employee = emp,
                    warning = "Employee updated, but sync to PharmaPOS failed. Event was not sent."
                });
            }

            return Ok(emp);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            var emp = dbContext.Employees.Find(id);
            if (emp is null) return NotFound();

            dbContext.Employees.Remove(emp);
            dbContext.SaveChanges();

            var published = await TryPublishAsync(new EmployeeDeletedEvent(emp.id, emp.Email));

            if (!published)
            {
                return StatusCode(StatusCodes.Status202Accepted, new
                {
                    warning = "Employee deleted, but sync to PharmaPOS failed. Event was not sent."
                });
            }

            return Ok();
        }

        #region Helper
        private async Task<bool> TryPublishAsync<T>(T message) where T : class
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await _publishEndpoint.Publish(message, cts.Token);
                return true;
            }
            catch (Exception ex)
            {
                HttpContext.RequestServices
                    .GetRequiredService<ILogger<EmployeesController>>()
                    .LogError(ex, "Failed to publish {Event}", typeof(T).Name);
                return false;
            }
        }
        #endregion
    }
}