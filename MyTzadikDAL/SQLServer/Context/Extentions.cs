using MyTzadikDAL.Models;
using MyTzadikDAL.SQLServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.SQLServer.Context
{
    public static class Extentions
    {
        public static  TombsModel ToModel(this GetTombResult source)
        {
            if (source == null)
                return null;

            return new TombsModel
            {
                TombName = source.TombName,
                TombDesc = source.TombDesc,
                TombId = source.TombId,
                Location = new Coordinate
                {
                    lat = source.Latitude,
                    lng = source.Longitude
                }
            };
        }

        public static TombsModel ToModel(this GetTombsResult source)
        {
            if (source == null)
                return null;

            return new TombsModel
            {
                TombName = source.TombName,
                TombDesc = source.TombDesc,
                TombId = source.TombId,
                Location = new Coordinate
                {
                    lat = source.Latitude,
                    lng = source.Longitude
                }
            };
        }

        public static UserModel ToModel(this GetUserLoginResult source)
        {
            if (source == null)
                return null;

            return new UserModel
            {
                UserName = source.UserName,
                UserId = source.UserId,
                UserRoleId = source.UserRoleId,                
            };
        }

        public static UserHistoryModel ToModel(this GetHistoryByUserIdResult source)
        {
            if (source == null)
                return null;

            return new UserHistoryModel
            {
                TombId = source.TombId,
                TombName = source.TombName,
                TombDesc = source.TombDesc,
                Longitude = source.Longitude,
                Latitude = source.Latitude,
                UpdateTime = source.UpdateTime,
                UserId = source.UserId,
                SiteTypeDesc = source.SiteTypeDesc,
            };
        }
        
    }
}
