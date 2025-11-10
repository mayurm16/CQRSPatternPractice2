using CQRSPatternPractice2.Queries;
using CQRSPatternPractice2.Models;
using MediatR;
using CQRSPatternPractice2.Data;
using Microsoft.EntityFrameworkCore;

namespace CQRSPatternPractice2.Handlers
{
    public class GetAllEmployeesQueryHandler:IRequestHandler<GetAllEmployeesQuery, List<Employee>>
    {
        private readonly AppDbContext _context;
        public GetAllEmployeesQueryHandler(AppDbContext context) => _context = context;

        public async Task<List<Employee>> Handle(GetAllEmployeesQuery query, CancellationToken token)
        {
            var empList =  await _context.Employees.AsNoTracking().ToListAsync(token);
            return empList;
        }
    }
}
