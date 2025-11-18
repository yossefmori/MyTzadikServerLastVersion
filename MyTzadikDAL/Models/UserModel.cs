using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Models
{
    public class UserModel
    {
        public string UserName { get; set; }
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public List<string> Error { get; set; }
    }
}
