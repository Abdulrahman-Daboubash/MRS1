using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.AuthService.Dto
{
    public class RefreshAccessTokenDto
    {
        public string AccessToken { get; set; }    
        public string RefreshToken { get; set; }  
    }
}
