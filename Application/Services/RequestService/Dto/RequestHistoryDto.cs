using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.RequestService.Dto
{
    public class RequestHistoryDto
    {
        public RequestStatus OldStatus { get; set; }
        public RequestStatus NewStatus { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
