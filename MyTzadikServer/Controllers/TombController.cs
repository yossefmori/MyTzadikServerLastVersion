using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyTzadikDAL;
using MyTzadikDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTzadikServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TombController : Controller
    {
        private readonly ILogger<TombController> _logger;
        public ITombRepository tombRepository;
        public TombController(ITombRepository tombRepository, ILogger<TombController> logger)
        {
            this.tombRepository = tombRepository;
            _logger = logger;
        }
        
        [HttpGet("GetTomb/{TombId:int}")]
        public async Task<ActionResult> GetTomb(int TombId)
        {
            try
            {
                var result = await tombRepository.GetTomb(TombId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        [HttpGet("GetTombs")]
        public async Task<ActionResult> GetTombs()
        {
            try
            {
                var result = await tombRepository.GetTombs();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        [HttpPost("Navigate")]
        public async Task<ActionResult> Navigate(List<NavigateModel> navigateModelList)
        {
            try
            {
                int userId = Classes.Helper.GetUserID(User);
                var result = await tombRepository.Navigate(navigateModelList, userId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }
        
        [HttpGet("GetUserHistory")]
        public async Task<ActionResult> GetUserHistory()
        {
            try
            {
                int userId = Classes.Helper.GetUserID(User);
                if (userId <= 0) return null; 

                var result = await tombRepository.GetUserHistory(userId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving data from the database {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }
    }
}
