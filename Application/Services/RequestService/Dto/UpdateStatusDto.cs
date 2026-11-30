using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService.Dto
{
    public class UpdateStatusDto
    {
        public RequestStatus code { get; set; }
        public string? comment { get; set; }
    }
}
