using Microsoft.EntityFrameworkCore;
using MyTzadikDAL.Enums;
using MyTzadikDAL.Models;
using MyTzadikDAL.SQLServer.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private MyZadikContext myZadikContext { get; set; }
        public AuthRepository(MyZadikContext myZadikContext)
        {
            this.myZadikContext = myZadikContext;
        }

        public async Task<UserModel> Login(LoginModel loginModel)
        {
            var userModel = (await myZadikContext.Procedures.GetUserLoginAsync(loginModel.UserName, loginModel.Password))
                .FirstOrDefault()
                .ToModel();

            return userModel;
        }


        public async Task<UserModel> Register(RegisterModel registerModel)
        {
            var userModel = new UserModel
            {
                Error = new List<string>()
            };

            if (registerModel.Password != registerModel.ConfirmPassword)
            {
                userModel.Error.Add("הסיסמא ואימות הסיסמא אינם תואמים");
            }

            if (await ValidateDuplicateUserName(registerModel.Email))
            {
                userModel.Error.Add("שם משתמש זה כבר קיים במערכת");
            }
            
            if (userModel.Error.Count > 0)
            {
                return userModel;
            }

            await myZadikContext.Procedures.RegisterUserAsync(
                registerModel.UserName,
                registerModel.Email,
                registerModel.Password,
                (int)UserRolesEnum.Customer
            );

            var loginResult = await Login(new LoginModel
            {
                UserName = registerModel.Email,
                Password = registerModel.Password
            });

            // Populate the user model with login info
            userModel.UserName = loginResult.UserName;
            userModel.UserRoleId = loginResult.UserRoleId;

            return userModel;
        }


        private async Task<bool> ValidateDuplicateUserName(string email)
        {
            return await myZadikContext.Users.AnyAsync(x => x.Email == email);
        }
    }
}
