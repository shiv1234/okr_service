using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class DefaultOkrController : ApiControllerBase
    {
        private readonly IDefaultOkrService _defaultOkrService;
        private readonly ICommonService _commonService;
        public DefaultOkrController(ILoggerFactory loggerFactory, ICommonService commonServices, IDefaultOkrService defaultOkrService) : base(loggerFactory)
        {
            _defaultOkrService = defaultOkrService;
            _commonService = commonServices;
        }
        [Route("List")]
        [HttpPost]
        public async Task<IActionResult> GetDefaultOkrList(DefaultOkrListRequest request)
        {
            PayloadCustom<DefaultOkrListResponse> payload = new PayloadCustom<DefaultOkrListResponse>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.GetDefaultOkrList(request, loginUser);
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.Status = (int)HttpStatusCode.OK;
            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }

        [HttpGet("List/{defaultGoalObjectiveId}")]
        public async Task<IActionResult> GetDefaultOkrDetails(long defaultGoalObjectiveId)
        {
            PayloadCustom<GetDefaultOkrDetailsResponse> payload = new PayloadCustom<GetDefaultOkrDetailsResponse>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.GetDefaultOkrDetails(defaultGoalObjectiveId, loginUser);
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.Status = (int)HttpStatusCode.OK;
            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDefaultOkr(long id, bool isGoalObjective)
        {
            PayloadCustom<long> payload = new PayloadCustom<long>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.DeleteDefaultOkr(id, isGoalObjective, loginUser, UserToken);
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.Status = (int)HttpStatusCode.OK;
            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDefaultOkr(CreateDefaultOkrRequest request)
        {
            PayloadCustom<CreateDefaultOkrRequest> payload = new PayloadCustom<CreateDefaultOkrRequest>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (request.TeamCycleDetailId == 0)
                ModelState.AddModelError("TeamCycleDetailId", Constants.InvalidYear);
            if (string.IsNullOrEmpty(request.Name))
                ModelState.AddModelError(Constants.ObjectiveName, Constants.ObjectiveNameMsg);
            if (request.AssignType == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("AssignType", Constants.AssignTypeRequired);
            if (request.NatureTypeId == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("NatureTypeId", Constants.RequiredField);
            if (request.Status == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("Status", Constants.RequiredField);
            if (request.DefaultGoalKeys.Select(x => x.DefaultGoalKeyAssignMappings).Count() == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("AssignId", "At least 1 role/user is needed to be mapped on OKR.");
            if (request.Status != (int)EnumDefaultOkrStatus.Draft)
            {
                foreach (DefaultGoalKeyRequest goalKey in request.DefaultGoalKeys)
                {
                    if (string.IsNullOrEmpty(goalKey.Name))
                        ModelState.AddModelError(Constants.KeyDescription, Constants.KeyDescriptionMsg);
                    if (goalKey.MetricType == (int)Metrics.Currency && goalKey.CurrencyId == 0)
                        ModelState.AddModelError(Constants.CurrencyId, Constants.CurrencyIdMessage);
                    if (goalKey.MetricType == 0)
                        ModelState.AddModelError(Constants.Metric, Constants.MetricMessage);
                    if (goalKey.Status == 0)
                        ModelState.AddModelError("GoalKeyStatus", Constants.RequiredField);
                    if (goalKey.StartDate > goalKey.EndDate)
                        ModelState.AddModelError(Constants.StartDate, Constants.StartDateGreaterMsg);

                    foreach (DefaultGoalKeyAssignMappingRequest goalKeyMapping in goalKey.DefaultGoalKeyAssignMappings)
                    {
                        if (goalKeyMapping.StartValue == 0 && goalKeyMapping.TargetValue == 0)
                            ModelState.AddModelError("TargetValue", Constants.TargetValueMessage);
                    }
                }
            }

            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.CreateDefaultOkr(request, loginUser);
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                if (request.Status == (int)EnumDefaultOkrStatus.Draft)
                    payload.MessageList.Add(Constants.Result, Constants.DefultOKRInDraft);
                else if (request.Status == (int)EnumDefaultOkrStatus.Unpublished)
                    payload.MessageList.Add(Constants.Result, Constants.DefultOKRCreated);
                payload.Status = (int)HttpStatusCode.OK;

            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }
        [HttpPut]
        public async Task<IActionResult> EditDefaultOkr(CreateDefaultOkrRequest request)
        {
            PayloadCustom<CreateDefaultOkrRequest> payload = new PayloadCustom<CreateDefaultOkrRequest>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (request.DefaultGoalObjectiveId == 0)
                ModelState.AddModelError("DefaultGoalObjectiveId", Constants.DefaultGoalObjectiveIdMsg);
            if (request.TeamCycleDetailId == 0)
                ModelState.AddModelError("TeamCycleDetailId", Constants.InvalidYear);
            if (string.IsNullOrEmpty(request.Name))
                ModelState.AddModelError(Constants.ObjectiveName, Constants.ObjectiveNameMsg);
            if (request.AssignType == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("AssignType", Constants.AssignTypeRequired);
            if (request.NatureTypeId == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("NatureTypeId", Constants.RequiredField);
            if (request.Status == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("Status", Constants.RequiredField);

            if (request.DefaultGoalKeys.Select(x => x.DefaultGoalKeyAssignMappings).Count() == 0 && request.Status != (int)EnumDefaultOkrStatus.Draft)
                ModelState.AddModelError("AssignId", "At least 1 role/user is needed to be mapped on OKR.");
            if (request.Status != (int)EnumDefaultOkrStatus.Draft)
            {
                foreach (DefaultGoalKeyRequest goalKey in request.DefaultGoalKeys)
                {
                    if (string.IsNullOrEmpty(goalKey.Name))
                        ModelState.AddModelError(Constants.KeyDescription, Constants.KeyDescriptionMsg);
                    if (goalKey.MetricType == (int)Metrics.Currency && goalKey.CurrencyId == 0)
                        ModelState.AddModelError(Constants.CurrencyId, Constants.CurrencyIdMessage);
                    if (goalKey.MetricType == 0)
                        ModelState.AddModelError(Constants.Metric, Constants.MetricMessage);
                    if (goalKey.Status == 0)
                        ModelState.AddModelError("GoalKeyStatus", Constants.RequiredField);
                    if (goalKey.StartDate > goalKey.EndDate)
                        ModelState.AddModelError(Constants.StartDate, Constants.StartDateGreaterMsg);

                    foreach (DefaultGoalKeyAssignMappingRequest goalKeyMapping in goalKey.DefaultGoalKeyAssignMappings)
                    {
                        if (goalKeyMapping.StartValue == 0 && goalKeyMapping.TargetValue == 0)
                            ModelState.AddModelError("TargetValue", Constants.TargetValueMessage);
                    }
                }
            }
            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.EditDefaultOkr(request, loginUser);
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                if (request.Status == (int)EnumDefaultOkrStatus.Draft)
                    payload.MessageList.Add(Constants.Result, Constants.DefultOKRInDraft);
                else if (request.Status == (int)EnumDefaultOkrStatus.Unpublished)
                    payload.MessageList.Add(Constants.Result, Constants.DefultOKRUpdated);
                payload.Status = (int)HttpStatusCode.OK;

            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }

        [Route("CloneOkr")]
        [HttpPost]
        public async Task<IActionResult> CloneDefaultOkr(CloneDefaultOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (request.DefaultGoalObjectiveId == 0)
                ModelState.AddModelError("DefaultGoalObjectiveId", Constants.DefaultGoalObjectiveIdMsg);


            if (ModelState.IsValid)
            {
                payload = await _defaultOkrService.CloneDefaultOkr(request, loginUser);
                if (payload != null && payload.Entity)
                {
                    payload.MessageType = EnumMessageType.Success.ToString();
                    payload.IsSuccess = true;
                    payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreated);
                    payload.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payload.MessageType = EnumMessageType.Error.ToString();
                    payload.IsSuccess = false;
                    payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreatedError);
                    payload.Status = (int)HttpStatusCode.BadRequest;
                }

            }
            else
                payload = GetPayloadStatus(payload);

            return Ok(payload);
        }

        [HttpPost]
        [Route("BulkValidate")]
        [ProducesResponseType(typeof(Payload<BulkDefultOkrUploadValidateResponse>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UploadBulkValidate([Required] IFormFile formFile)
        {
            PayloadCustom<BulkDefultOkrUploadValidateResponse> payloadBulkUpload = new PayloadCustom<BulkDefultOkrUploadValidateResponse>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            BulkDefultOkrUploadValidateRequest request = new BulkDefultOkrUploadValidateRequest
            {
                UserIdentity = loginUser,
                FormFile = formFile

            };

            payloadBulkUpload = await _defaultOkrService.UploadBulkValidate(request);


            return Ok(payloadBulkUpload);
        }

        [HttpPost]
        [Route("bulk")]
        [ProducesResponseType(typeof(Payload<BulkDefultOkrUploadResponse>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UploadBulk([Required] IFormFile formFile)
        {

            PayloadCustom<bool> payloadBulkUpload = new PayloadCustom<bool>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            BulkDefultOkrUploadValidateRequest request = new BulkDefultOkrUploadValidateRequest
            {
                UserIdentity = loginUser,
                FormFile = formFile

            };

            payloadBulkUpload = await _defaultOkrService.UploadBulk(request);


            return Ok(payloadBulkUpload);
        }



        [Route("PublishOkr")]
        [HttpPost]
        public async Task<IActionResult> PublishOkr(PublishOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);
            payload = await _defaultOkrService.PublishDefaultOkrs(request, loginUser);
            if (payload.Entity)
            {
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreated);
                payload.Status = (int)HttpStatusCode.OK;
            }

            return Ok(payload);
        }

        [Route("CopyDefaultOkr")]
        [HttpPost]
        public async Task<IActionResult> GetCopyDefaultOkr(DefaultCopyOkrRequest request)
        {
            PayloadCustom<PageResults<DefaultCopyResponse>> payload = new PayloadCustom<PageResults<DefaultCopyResponse>>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payload.Entity = await _defaultOkrService.GetDefaultCopyOkr(request);
            if (payload.Entity != null)
            {
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreated);
                payload.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payload.MessageType = EnumMessageType.Error.ToString();
                payload.IsSuccess = false;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreatedError);
                payload.Status = (int)HttpStatusCode.BadRequest;
            }
            return Ok(payload);
        }

        [Route("CopyOkr")]
        [HttpPost]
        public async Task<IActionResult> CreateCopyDefaultOkr(List<DefaultCopyObjectiveRequest> request)
        {
            PayloadCustom<DefaultCopyObjectiveRequest> payload = new PayloadCustom<DefaultCopyObjectiveRequest>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payload.EntityList = await _defaultOkrService.CreateCopyDefaultOkr(request, loginUser);
            if (payload.EntityList.Count > 0)
            {
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreated);
                payload.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payload.MessageType = EnumMessageType.Error.ToString();
                payload.IsSuccess = false;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreatedError);
                payload.Status = (int)HttpStatusCode.BadRequest;
            }
            return Ok(payload);
        }

        [Route("RePublishOkr")]
        [HttpPost]
        public async Task<IActionResult> RePublishOkr(RepublishRequest republishRequest)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);
            payload = await _defaultOkrService.RePublishDefaultOkrs(republishRequest, loginUser);
            if (payload.Entity)
            {
                payload.MessageType = EnumMessageType.Success.ToString();
                payload.IsSuccess = true;
                payload.MessageList.Add(Constants.Result, Constants.CloneOKRCreated);
                payload.Status = (int)HttpStatusCode.OK;
            }

            return Ok(payload);
        }

    }
}
