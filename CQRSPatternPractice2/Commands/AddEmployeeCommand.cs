using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Commands
{
    public class AddEmployeeCommand:IRequest<Employee>
    {
        public string? Name { get; set; }

        public string? Email{ get; set; }

        public int? Age { get; set; }

        public int? DeptId { get; set; }
    }
}
