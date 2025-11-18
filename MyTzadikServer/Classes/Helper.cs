using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyTzadikServer.Classes
{
    public class Helper
    {
        public static int GetUserRole(ClaimsPrincipal User)
        {
            int role;
            var userRoleClaim = User.FindFirst("Role");
            int.TryParse(userRoleClaim.Value, out role);

            return role;
        }        

        public static int GetUserID(ClaimsPrincipal User)
        {
            //set it to a general Customer id.
            int userId = 0;
            var customerIdClaim = User.FindFirst("UserId");
            if (customerIdClaim != null)
            {
                int.TryParse(customerIdClaim.Value, out userId);
            }

            return userId;
        }
    }
}
