using MyTzadikDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL
{
    public interface ITombRepository
    {
        Task<TombsModel> GetTomb(int TombId);
        Task<List<TombsModel>> GetTombs();
        Task<bool> AppendHistory(HistoryModel historyModel);
        Task<bool> Navigate(List<NavigateModel> navigateModelList, int UserId);
        Task<List<UserHistoryModel>> GetUserHistory(int userId);
    }
}
