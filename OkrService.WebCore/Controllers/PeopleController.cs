using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class PeopleController : ApiControllerBase
    {
        private readonly IPeopleService peopleService;
        private readonly ICommonService commonService;
        private readonly ILogger<PeopleController> _logger;

        public PeopleController(ILoggerFactory loggerFactory, IPeopleService peopleServices, ICommonService commonServices) : base(loggerFactory)
        {
            peopleService = peopleServices;
            commonService = commonServices;
            _logger = loggerFactory.CreateLogger<PeopleController>();
        }

        [Route("EmployeeView")]
        [HttpGet]
        public async Task<IActionResult> EmployeeView(long empId, int cycle, int year)
        {
            Logger.LogInformation("PeopleController EmployeeView Called");
            PayloadCustom<PeopleResponse> payloadOutputSave = new PayloadCustom<PeopleResponse>();
            UserIdentity loginUserEmployeeView = await commonService.GetUserIdentity();
            if (loginUserEmployeeView == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await peopleService.EmployeeView(empId, cycle, year, UserToken, loginUserEmployeeView);
                if (payloadOutputSave.Entity.OkrCount > 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;

                    LogModel logModel = new LogModel { CommonLogModel = CommonLogModel, UniqueId = Constants.SearchUser, SearchUserId = empId };
                    commonService.LoggingInfo(logModel);
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no Okr for the particular EmployeeId.");
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = (int)HttpStatusCode.BadRequest;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("PeopleView")]
        [HttpGet]
        public async Task<IActionResult> PeopleView(long empId, int cycle, int year, [FromQuery] List<string> searchTexts)
        {
            PayloadCustom<List<PeopleViewResponse>> payloadOutputSave = new PayloadCustom<List<PeopleViewResponse>>();
            UserIdentity loginUserPeopleAlignmentView = await commonService.GetUserIdentity();
            if (loginUserPeopleAlignmentView == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle });

            if (ModelState.IsValid)
            {
                PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
                {
                    EmployeeId = empId,
                    IsNested = false,
                    ActionLevel = 0,
                    ParentObjList = new List<ParentObjectiveResponse>(),
                    PeopleViewResponse = new List<PeopleViewResponse>()
                };
                payloadOutputSave.Entity = await peopleService.AllPeopleViewResponse(peopleViewRequest, searchTexts, cycle, loginUserPeopleAlignmentView.OrganisationId);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("Recognition")]
        [HttpPost]
        public async Task<IActionResult> Recognition(long goalKeyId, long employeeId, long sourceId)
        {
            PayloadCustom<long> payloadOutputSave = new PayloadCustom<long>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (goalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyId);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await peopleService.Recognition(goalKeyId, employeeId, userIdentity, UserToken, sourceId);

                if (payloadOutputSave.Entity > 0)

                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.GoalKey, Constants.RecognitionMsg);
                    payloadOutputSave.Status = Response.StatusCode;
                }

                else
                {
                    payloadOutputSave.MessageList.Add("Result", "Unable to add recognition");
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = Response.StatusCode;
                }

            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }
            return Ok(payloadOutputSave);
        }
        #region Private Methods

        private void SetModelStateError(ModelStateError modelStateError)
        {
            if (modelStateError.EmpId == 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (modelStateError.Cycle == 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (modelStateError.Year != null && modelStateError.Year == 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);
        }

        #endregion
    }
}
