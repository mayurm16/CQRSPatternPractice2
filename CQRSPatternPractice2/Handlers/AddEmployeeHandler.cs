using MediatR;
using CQRSPatternPractice2.Commands;
using CQRSPatternPractice2.Models;
using CQRSPatternPractice2.Data;

namespace CQRSPatternPractice2.Handlers
{
    public class AddEmployeeHandler : IRequestHandler<AddEmployeeCommand, Employee>
    {
        private readonly AppDbContext _context;

        public AddEmployeeHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> Handle(AddEmployeeCommand command, CancellationToken cancellationToken)
        {
            var emp = new Employee() { Age = command.Age, Deptid = command.DeptId, Email= command.Email, Name=command.Name };
            await _context.Employees.AddAsync(emp,cancellationToken);
            await _context.SaveChangesAsync();
            return emp;
        }
    }
}
