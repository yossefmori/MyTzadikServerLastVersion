using MyTzadikDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Repositories
{
    public class InMemory
    {
        public static readonly List<TombsModel> KivreiTzadikim = new List<TombsModel>
    {
        new TombsModel
        {
            TombId = 1,
            TombName = "קבר רחל",
            Location = new Coordinate { lat = 31.7054M, lng = 35.2035M },
            TombDesc = "נמצא בבית לחם, ליד ירושלים, ישראל."
        },
        new TombsModel
        {
            TombId = 2,
            TombName = "מערת המכפלה",
            Location = new Coordinate { lat = 31.5279M, lng = 35.0931M },
            TombDesc = "נמצא בחברון, ישראל."
        },
        new TombsModel
        {
            TombId = 3,
            TombName = "קבר רבי שמעון בר יוחאי",
            Location = new Coordinate { lat = 32.9837M, lng = 35.4934M },
            TombDesc = "נמצא במירון שדגכ שדגכ שדגכ שדגכ שדגכ שדגכ שדגכ שדגכ ."
        },
        new TombsModel
        {
            TombId = 4,
            TombName = "קבר רחל אשת רבי עקיבא",
            Location = new Coordinate { lat = 32.7856M, lng = 35.5259M },
            TombDesc = "הוסף תיאור כאן."
        },
        new TombsModel
        {
            TombId = 5,
            TombName = "קבר רבי מאיר בעל הנס",
            Location = new Coordinate { lat = 32.7953M, lng = 35.5276M },
            TombDesc = "הוסף תיאור כאן."
        },
        new TombsModel
        {
            TombId = 6,
            TombName = "קבר רבי יונתן בן עוזיאל",
            Location = new Coordinate { lat = 32.9943M, lng = 35.3563M },
            TombDesc = "הוסף תיאור כאן."
        },
        new TombsModel
        {
            TombId = 7,
            TombName = "קבר רבי יהודה הנשיא",
            Location = new Coordinate { lat = 32.7152M, lng = 35.1227M },
            TombDesc = "הוסף תיאור כאן."
        },
        new TombsModel
        {
            TombId = 8,
            TombName = "קבר רבי שמעון שזורי",
            Location = new Coordinate { lat = 32.93944208128797M, lng = 35.34188708781574M },
            TombDesc = "הוסף תיאור כאן."
        }
    };

    }
}
