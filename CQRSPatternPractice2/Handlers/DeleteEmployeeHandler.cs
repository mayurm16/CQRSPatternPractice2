using CQRSPatternPractice2.Commands;
using CQRSPatternPractice2.Data;
using MediatR;

namespace CQRSPatternPractice2.Handlers
{
    public class DeleteEmployeeHandler:IRequestHandler<DeleteEmployeeCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeleteEmployeeHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var emp =await _context.Employees.FindAsync(new object[] { request.Id }, cancellationToken);
            if(emp == null)
                return false;

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
