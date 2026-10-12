using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using PharmaPOS.Contracts.Events;

namespace EmployeeAdminPortal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPublishEndpoint _publishEndpoint;

    public EmployeesController(ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint)
    {
        _dbContext = dbContext;
        _publishEndpoint = publishEndpoint;
    }

    [HttpGet]
    public IActionResult GetAllEmployees()
        => Ok(_dbContext.Employees.ToList());

    [HttpGet("{id:guid}")]
    public IActionResult GetEmployeeId(Guid id)
    {
        var emp = _dbContext.Employees.Find(id);
        if (emp is null) return NotFound();
        return Ok(emp);
    }

    [HttpPost]
    public async Task<IActionResult> AddEmployee(AddEmployeeDto dto)
    {
        var emp = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Salary = dto.Salary,
        };

        _dbContext.Employees.Add(emp);
        _dbContext.SaveChanges();

        await _publishEndpoint.Publish(new EmployeeCreatedEvent(emp.id, emp.Name, emp.Email, emp.Phone, emp.Salary));

        return Ok(emp);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEmployee(Guid id, UpdateEmployeeDto dto)
    {
        var emp = _dbContext.Employees.Find(id);
        if (emp is null) return NotFound();

        emp.Name = dto.Name;
        emp.Email = dto.Email;
        emp.Phone = dto.Phone;
        emp.Salary = dto.Salary;
        _dbContext.SaveChanges();

        await _publishEndpoint.Publish(new EmployeeUpdatedEvent(emp.id, emp.Name, emp.Email, emp.Phone, emp.Salary));

        return Ok(emp);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        var emp = _dbContext.Employees.Find(id);
        if (emp is null) return NotFound();

        _dbContext.Employees.Remove(emp);
        _dbContext.SaveChanges();

        await _publishEndpoint.Publish(new EmployeeDeletedEvent(id, emp.Email));

        return Ok();
    }
}