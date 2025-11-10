using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Commands
{
    public class UpdateEmployeeCommand:IRequest<Employee>
    {

        public int? Id { get; set; }

        public string? Name { get; set; }

        public string? Email { get; set; }

        public int? Age { get; set; }

        public int? DeptId { get; set; }
    }
}
