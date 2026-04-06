using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Domain.Authenticate
{
    public interface IAuthenticate
    {
        Task<bool> Authenticate(string email, string password);
        Task<bool> Register(string email, string password);
        Task Logout();
    }
}
