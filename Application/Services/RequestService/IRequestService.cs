using Application.Services.RequestService.Dto;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService
{
    public interface IRequestService
    {
        Task CreateRequest (CreateRequestDto input);
        Task UpdateRequest (Guid id ,UpdateRequestDto input);
        Task<List<GetRequestsDto>> GetRequests ();
        Task UpdateTechnician(Guid requestId, Guid technicianId);
        Task<List<GetRequestsDto>> GetMyRequests ();
        Task UpdateStatus(Guid id , UpdateStatusDto input);
        Task<List<GetRequestsDto>> GetAssignedRequests();
        Task<GetRequestDetailsDto> GetRequestDetails(Guid id);
        Task CancelRequest(Guid id);
        Task CloseRequest(Guid id, CloseRequestDto input);
        Task UpdateImage(Guid requestId, IFormFile imageUrl);
        Task DeleteImage(Guid requestId);
        Task DeleteRequest (Guid id);
    }
}
