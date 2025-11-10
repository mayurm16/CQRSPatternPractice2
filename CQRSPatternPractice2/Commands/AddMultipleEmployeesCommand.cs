using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Commands
{
    public class AddMultipleEmployeesCommand : IRequest<List<Employee>>
    {
        public List<AddEmployeeCommand>? AddEmployees {get; set;}
    }
}
