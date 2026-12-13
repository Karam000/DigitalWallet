using AutoMapper;
using DigitalWallet.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DigitalWallet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(ILogger<TransactionController> _logger,
                                       ITransactionRepository _transactionRepository,
                                       IMapper _mapper) : ControllerBase
    {
        private readonly ILogger<TransactionController> logger = _logger;
        private readonly ITransactionRepository transactionRepository = _transactionRepository;
        private readonly IMapper mapper = _mapper;


        [HttpPost]
        public IActionResult OnWebhookReceived([FromBody] string payload, string bankName)
        {
            #region will need to work better on exception handling, this is just a start
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(bankName))
                return BadRequest(ModelState);
            #endregion

            var bankResult = transactionRepository.ProcessIncomingTransaction(payload,bankName);

            logger.LogInformation(bankResult);

            return Ok(bankResult);
        }

        
    }
}
