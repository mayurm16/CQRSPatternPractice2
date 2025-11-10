using MediatR;
using CQRSPatternPractice2.Models;
namespace CQRSPatternPractice2.Queries
{
    public class GetEmployeeByIdQuery:IRequest<Employee>
    {
        public int Id { get; set; }
    }
}
