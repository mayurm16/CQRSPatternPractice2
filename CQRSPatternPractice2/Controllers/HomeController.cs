using CQRSPatternPractice2.Commands;
using CQRSPatternPractice2.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CQRSPatternPractice2.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;

        public HomeController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken token)
        {
            var employees = await _mediator.Send(new GetAllEmployeesQuery(), token);
            return Json(employees);
        }

        [HttpGet("getById/{Id:int}")]
        public async Task<IActionResult> GetById(int Id, CancellationToken token)
        {
            var employee = await _mediator.Send(new GetEmployeeByIdQuery { Id = Id}, token);

            if (employee == null)
                return NotFound();

            return Json(employee);
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromBody]AddEmployeeCommand cmd, CancellationToken token)
        {
            var employee = await _mediator.Send(cmd, token);
            return CreatedAtAction(nameof(Index), new { id=employee.Id },employee);
        }

        [HttpPost("AddMultipleEmployees")]
        public async Task<IActionResult> AddMultipleEmployees([FromBody]List<AddEmployeeCommand> cmd, CancellationToken token)
        {   
            
            var employeeList = await _mediator.Send(new AddMultipleEmployeesCommand
            {
                AddEmployees = cmd
            }, token);
            return Ok("Employee Added");
        }

        [HttpPatch("updateEmployee/{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody]UpdateEmployeeCommand cmd, CancellationToken token)
        {
            cmd.Id = id;
            var updatedEmployee = await _mediator.Send(cmd, token);
            if (updatedEmployee == null)
                return NotFound();

            return Json(updatedEmployee);
        }

        [HttpDelete("RemoveEmployee/{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id, CancellationToken token)
        {
            var emp = await _mediator.Send(new GetEmployeeByIdQuery { Id = id }, token);
            var isDeleted = await _mediator.Send(new DeleteEmployeeCommand { Id = id });

            if (!isDeleted)
            {
                return NotFound($"Employee with id:{id} Not found");
            }
            return Ok($"Employee {emp.Name} has been removed");
        }

    }
}
