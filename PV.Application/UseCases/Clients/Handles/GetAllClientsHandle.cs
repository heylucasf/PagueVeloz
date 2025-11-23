using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Clients.Handles
{
    public class GetAllClientsHandle : IRequestHandler<GetAllClientsQuery, IEnumerable<ClientResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public GetAllClientsHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<ClientResponseDto>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            var clients = await _unitOfWork.Clients.GetAllAsync(cancellationToken);
            return clients.Select(ClientResponseDto.FromClient);
        }
    }
}
