using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class StrategicObjectiveController : ApiControllerBase
    {
        private readonly IStrategicObjectiveService _soService;
        private readonly ICommonService commonService;
        private readonly ILogger<AlignmentController> Logger;


        public StrategicObjectiveController(ILoggerFactory loggerFactory, IStrategicObjectiveService soService, ICommonService commonServices) : base(loggerFactory)
        {
            _soService = soService;
            commonService = commonServices;
            Logger = loggerFactory.CreateLogger<AlignmentController>();
        }


        #region Creation
        [Route("sodetail")]
        [HttpPost]
        public async Task<IActionResult> CreationSoDetail(SoCreationPageRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (string.IsNullOrEmpty(request.SoName))
                ModelState.AddModelError("SoName", Constants.RequiredField);

            if (request.TimeFrameStartDate == null || request.TimeFrameEndDate == null)
                ModelState.AddModelError("timeStartDate", Constants.RequiredField);

            if (ModelState.IsValid)
            {
                payload = await _soService.CreationSoDetail(request, Convert.ToInt64(userIdentity.EmployeeId), UserToken);
                if (payload.Status == (int)HttpStatusCode.Forbidden)
                    return StatusCode((int)HttpStatusCode.Forbidden);

                return Ok(payload);
            }
            else
            {
                payload = GetPayloadStatus(payload);

            }
            return Ok(payload);
        }

        [Route("sodetail")]
        [HttpPut]
        public async Task<IActionResult> EditSoDetail(SoUpdateRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (request.SoDetailsId <= 0)
                ModelState.AddModelError("SoDetailsId", Constants.RequiredField);

            if (ModelState.IsValid)
            {
                payload = await _soService.EditSoDetail(request, Convert.ToInt64(userIdentity.EmployeeId), UserToken);
                return Ok(payload);
            }
            else
            {
                payload = GetPayloadStatus(payload);

            }
            return Ok(payload);
        }

        [HttpDelete]
        [Route("sodetail")]
        public async Task<IActionResult> DeleteSoDetail(long soDetailsId)
        {
            PayloadCustom<bool> payloadSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (soDetailsId == 0)
                ModelState.AddModelError("soDetailsId", Constants.SoDetailsIdMsg);
            if (ModelState.IsValid)
            {
                payloadSave = await _soService.DeleteSoDetail(soDetailsId, Convert.ToInt64(userIdentity.EmployeeId));

            }
            else
            {
                payloadSave = GetPayloadStatus(payloadSave);
            }

            return Ok(payloadSave);

        }


        [HttpDelete]
        [Route("soTimeframe")]
        public async Task<IActionResult> DeleteTimeFrame(long soTimeframeId)
        {
            PayloadCustom<bool> payloadSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (soTimeframeId == 0)
                ModelState.AddModelError("soTimeframeId", Constants.SoTimeframeIdMsg);
            if (ModelState.IsValid)
            {
                payloadSave = await _soService.DeleteTimeFrame(soTimeframeId, Convert.ToInt64(userIdentity.EmployeeId));

            }
            else
            {
                payloadSave = GetPayloadStatus(payloadSave);
            }

            return Ok(payloadSave);

        }

        [HttpDelete]
        [Route("perspective")]
        public async Task<IActionResult> DeleteSoPerspective(long soPerspectiveMappingId)
        {
            PayloadCustom<bool> payloadSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (soPerspectiveMappingId == 0)
                ModelState.AddModelError("SoPerspectiveMappingId", Constants.SoPerspectiveMappingIdMsg);
            if (ModelState.IsValid)
            {
                payloadSave = await _soService.DeleteSoDetail(soPerspectiveMappingId, Convert.ToInt64(userIdentity.EmployeeId));

            }
            else
            {
                payloadSave = GetPayloadStatus(payloadSave);
            }

            return Ok(payloadSave);

        }


        [Route("SearchSoLinked")]
        [HttpPost]
        public async Task<IActionResult> GetSoLinked(SoLinkedRequest request)
        {
            PayloadCustom<SOLinkedOkrResponse> payloadOutputSave = new PayloadCustom<SOLinkedOkrResponse>();

            UserIdentity loginUserMyGoal = await commonService.GetUserIdentity();
            if (loginUserMyGoal == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await _soService.SearchLinkedOkrs(request);
                if (payloadOutputSave.EntityList.Count > 0)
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

        [HttpGet]
        [Route("SoDetails")]
        public async Task<IActionResult> GetSoDetails(int timeFrameId, int pageIndex, int pageSize, long soDetailsId)
        {
            PayloadCustomList<GetSoPermission> payloadSave = new PayloadCustomList<GetSoPermission>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (timeFrameId == 0)
                ModelState.AddModelError("timeFrameId", Constants.TimeFrameId);
            if (ModelState.IsValid)
            {
                PayloadCustomList<GetSoPermission> data = await _soService.GetSoResponse(timeFrameId, pageIndex, pageSize, userIdentity.EmployeeId, soDetailsId);
                if (data.Status == 403)
                {
                    payloadSave.Entity = data.Entity;
                    payloadSave.IsSuccess = false;
                    payloadSave.Status = (int)HttpStatusCode.Forbidden;
                    payloadSave.MessageList.Add("result", Constants.SoPermission);
                    return StatusCode((int)HttpStatusCode.Forbidden);
                }
                else
                {
                    payloadSave.Entity = data.Entity;
                    payloadSave.PaggingInfo = data.PaggingInfo;
                    payloadSave.MessageType = EnumMessageType.Success.ToString();
                    payloadSave.IsSuccess = true;
                    payloadSave.Status = Response.StatusCode;
                }
            }
            else
            {
                foreach (System.Collections.Generic.KeyValuePair<string, Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateEntry> state in ModelState)
                {
                    foreach (Microsoft.AspNetCore.Mvc.ModelBinding.ModelError error in state.Value.Errors)
                    {
                        payloadSave.MessageList.Add(state.Key, error.ErrorMessage);
                    }
                }
                payloadSave.IsSuccess = false;
                payloadSave.Status = (int)HttpStatusCode.BadRequest;
            }

            return Ok(payloadSave);

        }

        [Route("LinkedOkrs")]
        [HttpGet]
        public async Task<IActionResult> GetLinkedOkrs(long soDetailsId)
        {
            PayloadCustom<GetSoLinked> payloadOutputSave = new PayloadCustom<GetSoLinked>();

            UserIdentity loginUserMyGoal = await commonService.GetUserIdentity();
            if (loginUserMyGoal == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await _soService.GetLinkedOKrs(soDetailsId);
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

        [Route("ScoreManual")]
        [HttpPut]
        public async Task<IActionResult> UpdateScoreManual(long soDetailsId, decimal score)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();
            UserIdentity loginUserMyGoal = await commonService.GetUserIdentity();
            if (loginUserMyGoal == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await _soService.UpdateScoreManual(soDetailsId, score, loginUserMyGoal.EmployeeId);
                if (payloadOutputSave.Entity)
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

        [Route("EditTimeFrame")]
        [HttpPut]
        public async Task<IActionResult> EditTimeFrame(EditTimeFrameRequest request)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();
            UserIdentity loginUserMyGoal = await commonService.GetUserIdentity();
            if (loginUserMyGoal == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                PayloadCustom<bool> data = await _soService.EditTimeFrame(request, loginUserMyGoal);
                if (data.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                    payloadOutputSave.Entity = data.Entity;
                }
                else
                {
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                    payloadOutputSave.Entity = data.Entity;
                }

            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }
            return Ok(payloadOutputSave);
        }


        #endregion

        #region Private Method

        private void SetModelStateError(ModelStateError modelState)
        {
            if (modelState.EmpId != null && modelState.EmpId == 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (modelState.Cycle != null && modelState.Cycle == 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (modelState.Year != null && modelState.Year == 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);

            if (modelState.ObjName != "-DoNotValidate-" && modelState.ObjName == "")
                ModelState.AddModelError(Constants.ObjectiveName, Constants.ObjectiveNameMsg);

            if (modelState.StartDate != null && Convert.ToString(modelState.StartDate) == null)
                ModelState.AddModelError(Constants.StartDate, Constants.StartDateMsg);

            if (modelState.EndDate != null && Convert.ToString(modelState.EndDate) == null)
                ModelState.AddModelError(Constants.EndDate, Constants.EndDateMsg);

            if (modelState.GoalTypeId != null && modelState.GoalTypeId == 0)
                ModelState.AddModelError(Constants.Goal, Constants.GoalTypeMsg);

            if (modelState.GoalNatureId != null && modelState.GoalNatureId == 0)
                ModelState.AddModelError(Constants.GoalNatureId, Constants.GoalNatureIdMsg);

        }

        #endregion

    }
}
