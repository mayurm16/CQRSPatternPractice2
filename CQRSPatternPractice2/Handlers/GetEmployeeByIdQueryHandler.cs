using CQRSPatternPractice2.Data;
using CQRSPatternPractice2.Models;
using CQRSPatternPractice2.Queries;
using MediatR;

namespace CQRSPatternPractice2.Handlers
{
    public class GetEmployeeByIdQueryHandler:IRequestHandler<GetEmployeeByIdQuery, Employee>
    {
        private readonly AppDbContext _context;

        public GetEmployeeByIdQueryHandler(AppDbContext context) => _context = context;

        public  async Task<Employee> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var emp = await _context.Employees.FindAsync(new object[] {  request.Id });
            return emp;
        }
    }
}
