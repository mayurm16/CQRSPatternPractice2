using CQRSPatternPractice2.Commands;
using CQRSPatternPractice2.Data;
using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Handlers
{
    public class UpdateEmployeeHandler:IRequestHandler<UpdateEmployeeCommand, Employee>
    {
        private readonly AppDbContext _context; 
        public UpdateEmployeeHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> Handle(UpdateEmployeeCommand cmd, CancellationToken token)
        {
            var emp = await _context.Employees.FindAsync(new object[] { cmd.Id });
            if (emp == null)
                return emp;

            emp.Deptid = cmd.DeptId;
            emp.Name = cmd.Name;
            emp.Age = cmd.Age;
            emp.Email = cmd.Email;
            _context.Employees.Update(emp);
            await _context.SaveChangesAsync(token);
            return emp;
        }
    }
}
