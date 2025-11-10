using CQRSPatternPractice2.Models;
using MediatR;

namespace CQRSPatternPractice2.Queries
{
    public class GetAllEmployeesQuery:IRequest<List<Employee>>
    {
    }
}
