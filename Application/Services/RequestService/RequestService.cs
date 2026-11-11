using Application.Repositories;
using Application.Services.RequestService.Dto;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService
{
    public class RequestService : IRequestService
    {
        private readonly IGenericRepository<Request> _requestRepository;
        private readonly IGenericRepository<RequestDetail> _requestDetailtRepository;
        private readonly IGenericRepository<RequestHistory> _requestHistoryRepository;

        public RequestService (IGenericRepository<Request> requestRepository , IGenericRepository<RequestDetail> requestDetailtRepository , IGenericRepository<RequestHistory> requestHistoryRepository)
        {
            _requestRepository = requestRepository;
            _requestDetailtRepository = requestDetailtRepository;
            _requestHistoryRepository = requestHistoryRepository;
        }

        public async Task CreateRequest(CreateRequestDto input)
        {
            var request = new Request
            {
                Id = Guid.NewGuid(),
                Title = input.Title,
                Description = input.Description,
                Status = RequestStatus.New,
                UserId = input.UserId,
                CategoryId = input.CategoryId,
                CreatedAt = DateTime.Now,
                //TechnicianId = null
            };

            await _requestRepository.InsertAsync(request);
            await _requestRepository.SaveChangesAsync();

            var requestDetails = new RequestDetail
            {
                Id = Guid.NewGuid() ,
                Location = input.Location,
                RequestId = request.Id,
                //UserNotes = null,
               // TechnicianNotes = null,
               // PhotoURL = null
            };

            await _requestDetailtRepository.InsertAsync(requestDetails);
            await _requestDetailtRepository.SaveChangesAsync();

            var requestHistory = new RequestHistory
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.Now,
                Comment = "New Request",
                OldStatus = RequestStatus.New,
                NewStatus = RequestStatus.New,
                UserId = request.UserId,
                RequestId = request.Id
            };

            await _requestHistoryRepository.InsertAsync(requestHistory);
            await _requestHistoryRepository.SaveChangesAsync();
        }
    }
}
