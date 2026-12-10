using DigitalWallet.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(ILogger<TransactionController> _logger,
                                       ITransactionRepository _transactionRepository) : ControllerBase
    {
        private readonly ILogger<TransactionController> logger = _logger;
        private readonly ITransactionRepository transactionRepository = _transactionRepository;



        [HttpPost]
        public IActionResult OnWebhookReceived(string bankName)
        {
            #region will need to work better on exception handling, this is just a start
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(bankName))
                return BadRequest(ModelState);
            #endregion

            var bankResult = transactionRepository.ProcessIncomingTransaction(bankName);

            return Ok(bankResult);
            //return Ok();
        }

        
    }
}
