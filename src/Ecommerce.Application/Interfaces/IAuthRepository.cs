using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Domain.Entities;


namespace Ecommerce.Application.Interfaces
{
    public interface IAuthRepository
    {

        Task<string> Register(AuthDto.RegisterDto register);
        Task<string> Login(AuthDto.LoginDto login);

    }
}
