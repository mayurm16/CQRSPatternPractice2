using CQRSPatternPractice2.Commands;
using CQRSPatternPractice2.Data;
using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Handlers
{
    public class AddMultipleEmployeeHandler:IRequestHandler<AddMultipleEmployeesCommand, List<Employee>>
    {
        private readonly AppDbContext _context;

        public AddMultipleEmployeeHandler(AppDbContext context)=>_context=context;

        public async Task<List<Employee>> Handle(AddMultipleEmployeesCommand command, CancellationToken token)
        {

            List<Employee> employees = new List<Employee>();
            foreach(AddEmployeeCommand cmd in command.AddEmployees)
            {
                if(cmd != null)
                {
                    employees.Add(new Employee { Age = cmd.Age, Deptid = cmd.DeptId, Email = cmd.Email, Name = cmd.Name });
                }
            }
            await _context.Employees.AddRangeAsync(employees, token);
            await _context.SaveChangesAsync(token);

            return employees;

        }
    }
}
