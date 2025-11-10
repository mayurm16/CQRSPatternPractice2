using MediatR;

namespace CQRSPatternPractice2.Commands
{
    public class DeleteEmployeeCommand:IRequest<bool>
    {
        public int Id { get; set; }
    }
}
