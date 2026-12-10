using DigitalWallet.API.Models.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ILogger<TransactionController> logger;

        public TransactionController(ILogger<TransactionController> _logger)  
        {
           this.logger = _logger;
        }

        [HttpPost]
        public IActionResult OnWebhookReceived(string bankName)
        {
            #region will need to work better on exception handling, this is just a start
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(bankName))
                return BadRequest(ModelState);
            #endregion

            #region horrible code but it's just a start
            string lowerCaseBankName = bankName.ToLower();
            if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessPaytechBank();
            }
            else if (bankName.Equals(lowerCaseBankName, StringComparison.CurrentCultureIgnoreCase))
            {
                return ProcessAcmeBank();
            }
            #endregion
            return Ok("Another bank");
            //return Ok();
        }

        #region Just a start, these should be added to some generic architecture
        private OkObjectResult ProcessPaytechBank()
        {
            logger.LogInformation("paytech");
            return Ok("paytech");
        }

        private OkObjectResult ProcessAcmeBank()
        {
            logger.LogInformation("acme");
            return Ok("acme");
        }
        #endregion
    }
}
