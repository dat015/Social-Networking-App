using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using server.DTO;
using server.DTO.AuthDTO;
using server.Models;

namespace Message_app.Interfaces
{
    public interface IAuthSV
    {
        Task<LoginRespose> VerifyUser(LoginDTO model);
        Task<User> RegisterUser(UserDTO model);
        
    }
}