using MyTzadikDAL.Models;
using MyTzadikDAL.SQLServer.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Repositories
{
    public class TombRepository : ITombRepository
    {
        private MyZadikContext myZadikContext { get; set; }
        public TombRepository(MyZadikContext myZadikContext)
        {
            this.myZadikContext = myZadikContext;
        }

        public async Task<TombsModel> GetTomb(int TombId)
        {            
            var currTomb = (await myZadikContext.Procedures.GetTombAsync(TombId))
                .FirstOrDefault()
                .ToModel();            

            return currTomb;
            //return InMemory.KivreiTzadikim.Where(x => x.TombId == TombId).FirstOrDefault();
        }

        public async Task<List<TombsModel>> GetTombs()
        {
            var tombList = (await myZadikContext.Procedures.GetTombsAsync())
                .Select(x => x.ToModel())
                .ToList();

            return tombList;
            //return InMemory.KivreiTzadikim.ToList();
        }

        public async Task<bool> AppendHistory(HistoryModel historyModel)
        {
            if (historyModel == null) return false;
            var isHistoryAppended = await myZadikContext.Procedures.AppendHistoryAsync(
                historyModel.UpdateTime, historyModel.TombId, historyModel.UserId);

            return isHistoryAppended > 0;           
        }

        public async Task<bool> Navigate(List<NavigateModel> navigateModelList, int userId)
        {
            if (navigateModelList == null || navigateModelList.Count == 0) return false;
            int recordUpdatedCnt = 0;

            foreach (var nav in navigateModelList)
            {                
                await AppendHistory(new HistoryModel()
                {                    
                    UpdateTime = DateTime.Now,
                    TombId = nav.TombId,
                    UserId = userId,
                });
                recordUpdatedCnt++;
            }
            //TODO think about the function return type and what do we want to return.
            return true;
        }


        public async Task<List<UserHistoryModel>> GetUserHistory(int userId)
        {
            if (userId <= 0) return null;
            //TODO get the defaule from date and to date from the client or from config parameter
            DateTime fromDate = DateTime.Now.AddDays(-10);
            DateTime toDate = DateTime.Now.AddDays(1);

            var userHistory = await myZadikContext.Procedures.GetHistoryByUserIdAsync(fromDate, toDate, userId);            

            if(userHistory != null && userHistory.Count > 0)
            {
                return userHistory.Select(x => x.ToModel()).ToList();
            }

            return null;
        }
    }
}
