using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum RequestStatus
    {
        New = 1,
        InProgress = 2,
        ReSolved = 3,
        Canceled = 4,
        Done = 5
    }
}
