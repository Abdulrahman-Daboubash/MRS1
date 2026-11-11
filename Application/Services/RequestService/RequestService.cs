using Application.Repositories;
using Application.Services.RequestService.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<GetRequests>> GetRequests()
        {
            
            var requestDetail = _requestDetailtRepository.GetAll().Include(x => x.request).Include(x => x.request.user).Include(x => x.request.category).Include(x => x.request.technician);

            
            var result = requestDetail.Select(data => new GetRequests
            {
                Id = data.request.Id,
                Title = data.request.Title,
                Description = data.request.Description,
                Status = data.request.Status,
                UserName = data.request.user.Name,
                TechnicianName = data.request.technician.Name,
                CategoryName = data.request.category.Name,
                Location = data.Location
            }).ToList();

            return result;
        }

        public async Task UpdateRequest(Guid id ,UpdateRequestDto input)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            var requestDetail = await _requestDetailtRepository.GetByIdAsync(id);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.Status != RequestStatus.New)
            {
                throw new Exception("You cannot modify the request");
            }

            if (input.Title != null)
            {
                request.Title = input.Title;
            }

            if (input.Description != null)
            {
                request.Description = input.Description;
            }

            if (input.CategoryId != null)
            {
                request.CategoryId = input.CategoryId;
            }

            if (input.Location != null)
            {
                requestDetail.Location = input.Location;
            }

            await _requestDetailtRepository.UpdateAsync(requestDetail);
            await _requestRepository.UpdateAsync(request);

            await _requestRepository.SaveChangesAsync();
        }

        public async Task UpdateTechnician(Guid requestId , Guid technicianId)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            request.TechnicianId = technicianId;

            await _requestRepository.UpdateAsync(request);
            await _requestRepository.SaveChangesAsync();
        }
    }
}
