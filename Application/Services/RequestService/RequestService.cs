using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.RequestService.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly ICurrentUserSevice _currentUser;
        private readonly IGenericRepository<TechnicianCategory> _technicianRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public RequestService (IGenericRepository<Request> requestRepository , IGenericRepository<RequestDetail> requestDetailtRepository , IGenericRepository<RequestHistory> requestHistoryRepository , IGenericRepository<User> userRepository , IGenericRepository<Role> roleRepository , ICurrentUserSevice currentUser , IGenericRepository<TechnicianCategory> technicianRepository, IHttpContextAccessor httpContextAccessor , IConfiguration configuration)
        {
            _requestRepository = requestRepository;
            _requestDetailtRepository = requestDetailtRepository;
            _requestHistoryRepository = requestHistoryRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _currentUser = currentUser;
            _technicianRepository = technicianRepository;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public async Task CreateRequest(CreateRequestDto input)
        {
            var request = new Request
            {
                Id = Guid.NewGuid(),
                Title = input.Title,
                Description = input.Description,
                Status = RequestStatus.New,
                UserId = _currentUser.UserId.Value,
                CategoryId = input.CategoryId,
                CreatedAt = DateTime.Now,
                //TechnicianId = null
            };

            await _requestRepository.InsertAsync(request);
            await _requestRepository.SaveChangesAsync();

            string? imageUrl = null;

            if (input.Image != null)
            {
                imageUrl = await UploadImage(input.Image);
            }

            var requestDetails = new RequestDetail
            {
                Id = Guid.NewGuid() ,
                Location = input.Location,
                RequestId = request.Id,
                //UserNotes = null,
               // TechnicianNotes = null,
               PhotoURL = imageUrl
            };

            await _requestDetailtRepository.InsertAsync(requestDetails);
            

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

        public async Task<List<GetRequestsDto>> GetRequests()
        {
            
            var requestDetail = _requestDetailtRepository.GetAll().Include(x => x.request).Include(x => x.request.user).Include(x => x.request.category).Include(x => x.request.technician);

            
            var result = requestDetail.Select(data => new GetRequestsDto
            {
                Id = data.request.Id,
                Title = data.request.Title,
                Description = data.request.Description,
                Status = data.request.Status,
                UserName = data.request.user.Name,
                TechnicianName = data.request.technician.Name,
                CategoryName = data.request.category.Name,
                Location = data.Location,
                Image = data.PhotoURL
            }).ToList();

            return result;
        }

        public async Task<List<GetRequestsDto>> GetMyRequests()
        {
            var requestDetail = _requestDetailtRepository.GetAll().Where(x => x.request.user.Id == _currentUser.UserId.Value).Include(x => x.request).Include(x => x.request.user).Include(x => x.request.category).Include(x => x.request.technician);
            

            var result = requestDetail.Select(data => new GetRequestsDto
            {
                Id = data.request.Id,
                Title = data.request.Title,
                Description = data.request.Description,
                Status = data.request.Status,
                UserName = data.request.user.Name,
                TechnicianName = data.request.technician.Name,
                CategoryName = data.request.category.Name,
                Location = data.Location,
                Image= data.PhotoURL
            }).ToList();

            return result;
        }

        public async Task UpdateRequest(Guid id ,UpdateRequestDto input)
        {
            
            var request = await _requestRepository.GetByIdAsync(id);
            var requestDetail = await _requestDetailtRepository.GetAll().FirstOrDefaultAsync(x => x.RequestId == id);

            if (request == null )
            {
                throw new Exception("Request not found");
            }

            if (request.UserId != _currentUser.UserId)
            {
                throw new UnauthorizedAccessException();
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
                request.CategoryId = input.CategoryId.Value;
            }

            string? oldPhotoUrl = null;

            if ((input.Location != null || input.Image != null) && requestDetail != null)
            {
                if (input.Location != null)
                {
                    requestDetail.Location = input.Location;
                }

                if (input.Image != null)
                {
                    oldPhotoUrl = requestDetail.PhotoURL;                     
                    requestDetail.PhotoURL = await UploadImage(input.Image);  
                }

                await _requestDetailtRepository.UpdateAsync(requestDetail);
            }

            await _requestRepository.UpdateAsync(request);
            await _requestRepository.SaveChangesAsync();

            DeleteImageFile(oldPhotoUrl);
        }

        public async Task UpdateStatus(Guid id, UpdateStatusDto input)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            var requestDetail = _requestDetailtRepository.GetAll()
                .FirstOrDefault(x => x.RequestId == id);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.TechnicianId == null)
            {
                throw new Exception("Assign a technician first");
            }

            if (_currentUser.Role == "Technician" && request.TechnicianId != _currentUser.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            var allowed = new Dictionary<RequestStatus, RequestStatus[]>
            {
                { RequestStatus.New , new [] {RequestStatus.InProgress} } ,
                {RequestStatus.InProgress , new []{RequestStatus.ReSolved} }
            };

            if(!allowed.TryGetValue(request.Status , out var next) || !next.Contains(input.code))
            {
                throw new Exception("Invalid status transition");
            }

            if (input.code == RequestStatus.ReSolved && string.IsNullOrWhiteSpace(input.comment))
            {
                throw new Exception("Technician notes are required when resolving");
            }

            if (requestDetail != null && input.comment != null)
            {
                requestDetail.TechnicianNotes = input.comment;
                await _requestDetailtRepository.UpdateAsync(requestDetail);
            }

            var requestHistory = new RequestHistory
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.Now,
                Comment = "Update Status",
                OldStatus = request.Status,
                NewStatus = input.code,
                UserId = _currentUser.UserId.Value,
                RequestId = request.Id
            };

            request.Status = input.code;

            await _requestRepository.UpdateAsync(request);
            await _requestHistoryRepository.InsertAsync(requestHistory);
            await _requestRepository.SaveChangesAsync();
        }

        public async Task UpdateTechnician(Guid requestId , Guid technicianId)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.Status != RequestStatus.New && request.Status != RequestStatus.InProgress)
            {
                throw new Exception("Cannot assign a technician to this request");
            }

            var technician = await _userRepository.GetByIdAsync(technicianId);

            if (technician == null)
            {
                throw new Exception("Technician not found");
            }

            var role = await _roleRepository.GetByIdAsync(technician.RoleId);

            if (role.Code != SystemRole.Technician)
            {
                throw new Exception("This user not a technician");
            }

            var technicianCategory = await _technicianRepository.GetAll().AnyAsync(x => x.TechnicianId == technicianId && x.CategoryId == request.CategoryId);

            if (!technicianCategory)
            {
                throw new Exception("Technician is not specialized in this category");
            }

            request.TechnicianId = technicianId;

            await _requestRepository.UpdateAsync(request);

            var requesrtHistory = new RequestHistory
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.Now,
                Comment = "Add technician",
                OldStatus = request.Status,
                NewStatus = request.Status,
                UserId = _currentUser.UserId.Value,
                RequestId = request.Id
            };

            await _requestHistoryRepository.InsertAsync(requesrtHistory);
            await _requestHistoryRepository.SaveChangesAsync();
        }

        public async Task<List<GetRequestsDto>> GetAssignedRequests()
        {
            var technician = _currentUser.UserId.Value;
            var requests = _requestDetailtRepository.GetAll().Where(x => x.request.TechnicianId == technician)
                .Include(x => x.request).Include(x => x.request.user)
                .Include(x => x.request.category).Include(x => x.request.technician);

            var result = requests.Select(data => new GetRequestsDto
            {
                Id = data.request.Id,
                Title = data.request.Title,
                Description = data.request.Description,
                Status = data.request.Status,
                UserName = data.request.user.Name,
                TechnicianName = data.request.technician.Name,
                CategoryName = data.request.category.Name,
                Location = data.Location,
                Image = data.PhotoURL
            }).ToList();

            return result;
        }

        public async Task<GetRequestDetailsDto> GetRequestDetails(Guid id)
        {
            var request = await _requestRepository.GetAll()
                .Include(x => x.user).Include(x => x.technician)
                .Include(x => x.category).Include(x => x.requestHistory)
                .FirstOrDefaultAsync(x => x.Id == id);

            if(request == null)
            {
                throw new Exception("Request not found");
            }

            var userId = _currentUser.UserId;
            var canView = _currentUser.Role == "Admin" || request.UserId == userId || request.TechnicianId == userId;

            if (!canView)
            {
                throw new UnauthorizedAccessException();
            }

            var requestDetail = await _requestDetailtRepository.GetAll()
                .FirstOrDefaultAsync(x => x.RequestId == id);

            var result = new GetRequestDetailsDto
            {
                Id = request.Id,
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                UserName = request.user.Name,
                TechnicianName = request.technician?.Name,
                CategoryName = request.category.Name,
                Location = requestDetail?.Location,
                TechnicianNotes = requestDetail?.TechnicianNotes,
                CreatedAt = request.CreatedAt,
                Rating = request.Rating,
                Image = requestDetail?.PhotoURL,
                History = request.requestHistory.OrderBy(x => x.CreatedOn)
                .Select(x => new RequestHistoryDto
                {
                    OldStatus = x.OldStatus,
                    NewStatus = x.NewStatus,
                    Comment = x.Comment,
                    CreatedOn = x.CreatedOn,
                }).ToList()
            };

            return result;
        }

        public async Task CancelRequest(Guid id)
        {
            var request = await _requestRepository.GetByIdAsync(id);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.UserId != _currentUser.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            if (request.Status != RequestStatus.New)
            {
                throw new Exception("Only new requests can be cancelled");
            }

            var history = new RequestHistory
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.Now,
                Comment = "Cancel Request",
                OldStatus = request.Status,
                NewStatus = RequestStatus.Canceled,
                UserId = _currentUser.UserId.Value,
                RequestId = request.Id
            };

            request.Status = RequestStatus.Canceled;

            await _requestRepository.UpdateAsync(request);
            await _requestHistoryRepository.InsertAsync(history);
            await _requestRepository.SaveChangesAsync();
        }

        public async Task CloseRequest(Guid id, CloseRequestDto input)
        {
            var request = await _requestRepository.GetByIdAsync(id);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.UserId != _currentUser.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            if (request.Status != RequestStatus.ReSolved)
            {
                throw new Exception("Only resolved requests can be closed");
            }

            request.Rating = input.Rating;
            request.RatingComment = input.Comment;

            var history = new RequestHistory
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.Now,
                Comment = "Close Request",
                OldStatus = request.Status,
                NewStatus = RequestStatus.Done,
                UserId = _currentUser.UserId.Value,
                RequestId = request.Id
            };

            request.Status = RequestStatus.Done;

            await _requestRepository.UpdateAsync(request);
            await _requestHistoryRepository.InsertAsync(history);
            await _requestRepository.SaveChangesAsync();
        }

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSize = 5 * 1024 * 1024;   

        private async Task<string> UploadImage(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                throw new Exception("Only JPG, PNG or WEBP images are allowed");
            }

            if (image.Length > MaxImageSize)
            {
                throw new Exception("Image must be 5 MB or less");
            }

            var baseUploadPath = _configuration["FileStorage:UploadPath"];
            var uploadFolder = Path.Combine(baseUploadPath, "Requests");
            Directory.CreateDirectory(uploadFolder);   

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var httpRequest = _httpContextAccessor.HttpContext.Request;
            var baseUrl = $"{httpRequest.Scheme}://{httpRequest.Host}";

            return $"{baseUrl}/External/Requests/{fileName}";
        }

        private void DeleteImageFile (string? imageUrl)
        {
            if(string.IsNullOrEmpty(imageUrl))
            {
                return;
            }

                var fileName = Path.GetFileName(imageUrl);
                var baseUploadPath = _configuration["FileStorage:UploadPath"];
                var filePath = Path.Combine(baseUploadPath, "Requests", fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
        }

        public async Task UpdateImage(Guid requestId, IFormFile image)
        {
            var detail = await _requestDetailtRepository.GetAll()
                .Include(x => x.request)
                .FirstOrDefaultAsync(x => x.RequestId == requestId);

            if (detail == null)
            {
                throw new Exception("Request not found");
            }

            if (_currentUser.UserId != detail.request.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            if (detail.request.Status != RequestStatus.New)
            {
                throw new Exception("You cannot modify the request");
            }

            var oldPhotoUrl = detail.PhotoURL;
            detail.PhotoURL = await UploadImage(image);

            await _requestDetailtRepository.UpdateAsync(detail);
            await _requestDetailtRepository.SaveChangesAsync();

            DeleteImageFile(oldPhotoUrl);
        }

        public async Task DeleteRequest(Guid id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            
            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (request.UserId != _currentUser.UserId && _currentUser.Role != "Admin")
            {
                throw new UnauthorizedAccessException();
            }

            if (request.Status != RequestStatus.New)
            {
                throw new Exception("Only new requests can be deleted");
            }

            var requestDetail = await _requestDetailtRepository.GetAll().FirstOrDefaultAsync(x => x.RequestId == id);

            var histories = await _requestHistoryRepository.GetAll()
                .Where(x => x.RequestId == id)
                .ToListAsync();

            foreach (var history in histories)
            {
                _requestHistoryRepository.Delete(history);
            }

            var photoUrl = requestDetail?.PhotoURL;

            if (requestDetail != null)
            {
                _requestDetailtRepository.Delete(requestDetail);
            }

            _requestRepository.Delete(request);
            await _requestRepository.SaveChangesAsync();

            DeleteImageFile(photoUrl);
        }

        public async Task DeleteImage(Guid requestId)
        {
            
            var request = await _requestDetailtRepository.GetAll().Include(x => x.request).FirstOrDefaultAsync(x => x.RequestId == requestId);

            if (request == null)
            {
                throw new Exception("Request not found");
            }

            if (_currentUser.UserId != request.request.UserId)
            {
                throw new UnauthorizedAccessException();
            }

            if (request.PhotoURL != null)
            {
                DeleteImageFile(request.PhotoURL);
                request.PhotoURL = null;

                await _requestDetailtRepository.UpdateAsync(request);
                await _requestDetailtRepository.SaveChangesAsync();
            }
        }
    }
}
