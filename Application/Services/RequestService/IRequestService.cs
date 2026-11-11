using Application.Services.RequestService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService
{
    public interface IRequestService
    {
        Task CreateRequest(CreateRequestDto input);
    }
}
