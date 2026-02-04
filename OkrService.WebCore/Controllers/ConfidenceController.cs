using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class ConfidenceController : ApiControllerBase
    {
        private readonly IConfidenceService _confidenceService;
        private readonly ICommonService _commonService;
        private readonly ILogger<ConfidenceController> _logger;

        public ConfidenceController(ILoggerFactory loggerFactory, IConfidenceService confidenceServices, ICommonService commonServices) : base(loggerFactory)
        {
            _confidenceService = confidenceServices;
            _commonService = commonServices;
            _logger = loggerFactory.CreateLogger<ConfidenceController>();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateConfidence(ConfidenceRequest confidenceRequest)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (confidenceRequest.GoalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMsg);
            if (confidenceRequest.ConfidenceId < 0 || confidenceRequest.ConfidenceId > 3)
                ModelState.AddModelError(Constants.Confidence, Constants.InvalidConfidence);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await _confidenceService.UpdateConfidence(confidenceRequest, loginUser);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageList.Add("result", Constants.ConfidenceSuccess);
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "There is no update.");
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            return Ok(payloadOutputSave);
        }


        [Route("Alert")]
        [HttpGet]
        public async Task<IActionResult> GetConfidenceAlert(int cycle)
        {
            PayloadCustom<ConfidenceAlertResponse> payloadOutputSave = new PayloadCustom<ConfidenceAlertResponse>();
            _logger.LogInformation("ConfidenceController GetConfidenceAlert Called");

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);

            if (cycle <= 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await _confidenceService.GetConfidenceAlert(loginUser, cycle);
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);

            return Ok(payloadOutputSave);
        }


    }
}
