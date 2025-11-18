using MyTzadikDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL
{
    public interface IAuthRepository
    {
        Task<UserModel> Login(LoginModel loginModel);
        Task<UserModel> Register(RegisterModel registerModel);
    }
}
