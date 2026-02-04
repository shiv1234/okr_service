using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class MyGoalsController : ApiControllerBase
    {
        private readonly IMyGoalsService myGoalsService;
        private readonly ICommonService commonService;
        private readonly IProgressBarCalculationService progressBarCalculationService;
        private readonly ILogger<MyGoalsController> _logger;

        public MyGoalsController(ILoggerFactory loggerFactory, IMyGoalsService myGoalsServices, ICommonService commonServices, IProgressBarCalculationService progressBarCalculationServices) : base(loggerFactory)
        {
            myGoalsService = myGoalsServices;
            commonService = commonServices;
            progressBarCalculationService = progressBarCalculationServices;
            _logger = loggerFactory.CreateLogger<MyGoalsController>();
        }

        [Route("Goals")]
        [HttpPost]
        public async Task<IActionResult> InsertGoalObjective(List<MyGoalsRequest> myGoalsRequests)
        {
            Logger.LogInformation("MyGoalsController InsertGoalObjective Called");
            int goalStatusType = (int)GoalStatus.Public;
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);

            PayloadCustom<MyGoalsRequest> payloadOutputSave = new PayloadCustom<MyGoalsRequest>();
            if (myGoalsRequests.Count == 1)
                goalStatusType = myGoalsRequests[0].GoalStatusId;

            foreach (MyGoalsRequest item in myGoalsRequests)
            {
                if (item.GoalStatusId == GoalStatus.Draft.GetHashCode())
                {
                    SetModelStateError(new ModelStateError
                    {
                        ObjName = item.ObjectiveName,
                        EmpId = item.EmployeeId,
                        Cycle = item.ObjectiveCycleId,
                        Year = item.Year
                    });
                }
                else
                {
                    SetModelStateError(new ModelStateError
                    {
                        ObjName = item.ObjectiveName,
                        EmpId = item.EmployeeId,
                        Cycle = item.ObjectiveCycleId,
                        Year = item.Year,
                        StartDate = item.StartDate,
                        EndDate = item.EndDate,
                        GoalTypeId = item.GoalTypeId,
                        GoalNatureId = item.GoalNatureId

                    });
                    ValidateKrModelState(item);
                }
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await myGoalsService.InsertGoalObjective(myGoalsRequests, userIdentity, UserToken);
                if (payloadOutputSave.EntityList.Count > 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, (goalStatusType == (int)GoalStatus.Draft) ? Constants.DraftGoalCreationSuccessful : Constants.GoalCreationSuccessful);
                    payloadOutputSave.Status = Response.StatusCode;

                    LogModel logModel = new LogModel { CommonLogModel = CommonLogModel, UniqueId = Constants.ObjCreated, ObjStatus = myGoalsRequests[0].GoalStatusId, ObjCycle = myGoalsRequests[0].ObjectiveCycleId };
                    commonService.LoggingInfo(logModel);
                }
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);

            return Ok(payloadOutputSave);
        }

        [Route("Goals")]
        [HttpDelete]
        public async Task<IActionResult> DeleteOkr(long employeeId, long goalObjectiveId, int goalType, bool isDeleteFromAI = false)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (employeeId <= 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (goalType <= 0 || goalType > 2)
            {
                ModelState.AddModelError(Constants.Goal, "Invalid Goal Type");
            }

            if (goalObjectiveId <= 0)
            {
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);
            }
            else
            {
                GoalObjective goalMappingDetails = myGoalsService.GetGoalObjective(goalObjectiveId);
                if (goalMappingDetails == null)
                {
                    ModelState.AddModelError(Constants.Result, "There is no Objective.");
                }
                else
                {
                    if (goalMappingDetails.EmployeeId != employeeId)
                    {
                        ModelState.AddModelError(Constants.Result, Constants.DeleteOkrPermission);
                    }
                }
            }
            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.DeleteOkrKr(employeeId, goalObjectiveId, goalType, userIdentity, UserToken, isDeleteFromAI);

                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalDeleted);
                    payloadOutputSave.Status = Response.StatusCode;

                    LogModel logModel = new LogModel { CommonLogModel = CommonLogModel, UniqueId = Constants.ObjDeleted };
                    commonService.LoggingInfo(logModel);
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "There is no update.");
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

        [Route("TeamOKR")]
        [HttpDelete]
        public async Task<IActionResult> DeleteOkrTeam(long employeeId, long goalObjectiveId, int goalType, long teamId)
        {
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>
            {
                Entity = await myGoalsService.DeleteOkrKrTeam(employeeId, goalObjectiveId, goalType, teamId, userIdentity, UserToken)
            };

            if (payloadOutputSave.Entity)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalDeleted);
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("GoalCreation")]
        [HttpGet]
        public async Task<IActionResult> GetTypeOfGoalCreation()
        {
            UserIdentity loginUserGetTypeOfGoalCreation = await commonService.GetUserIdentity();
            if (loginUserGetTypeOfGoalCreation == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<TypeOfGoalCreation> payloadOutputSave = new PayloadCustom<TypeOfGoalCreation>
            {
                EntityList = myGoalsService.GetTypeOfGoalCreations()
            };

            if (payloadOutputSave.EntityList != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("Goals")]
        [HttpPut]
        public async Task<IActionResult> UpdateObjective(MyGoalsRequest myGoalsRequests)
        {
            PayloadCustom<MyGoalsRequest> payloadOutputSave = new PayloadCustom<MyGoalsRequest>();

            UserIdentity loginUserUpdateObjective = await commonService.GetUserIdentity();
            if (loginUserUpdateObjective == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (myGoalsRequests.GoalStatusId != GoalStatus.Draft.GetHashCode())
            {
                SetModelStateError(new ModelStateError
                {
                    ObjName = myGoalsRequests.ObjectiveName,
                    EmpId = myGoalsRequests.EmployeeId,
                    Cycle = myGoalsRequests.ObjectiveCycleId,
                    Year = myGoalsRequests.Year,
                    StartDate = myGoalsRequests.StartDate,
                    EndDate = myGoalsRequests.EndDate,
                    GoalTypeId = myGoalsRequests.GoalTypeId,
                    GoalNatureId = myGoalsRequests.GoalNatureId

                });
                ValidateKrModelState(myGoalsRequests);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UpdateObjective(myGoalsRequests, loginUserUpdateObjective, UserToken);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add("Result", Constants.ObjectiveSaved);
                    payloadOutputSave.Status = Response.StatusCode;

                    LogModel logModel = new LogModel { CommonLogModel = CommonLogModel, UniqueId = Constants.ObjUpdated, ObjStatus = myGoalsRequests.GoalStatusId, ObjCycle = myGoalsRequests.ObjectiveCycleId };
                    commonService.LoggingInfo(logModel);
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("MyGoal")]
        [HttpGet]
        public async Task<IActionResult> MyGoal(long empId, int cycle, int year)
        {
            PayloadCustom<MyGoalResponse> payloadOutputSave = new PayloadCustom<MyGoalResponse>();

            UserIdentity loginUserMyGoal = await commonService.GetUserIdentity();
            if (loginUserMyGoal == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.MyGoal(empId, cycle, year, UserToken, loginUserMyGoal);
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

        [Route("Contributors")]
        [HttpDelete]
        public async Task<IActionResult> DeleteContributors(long employeeId, long goalKeyId, bool isDeleteFromAI = false)
        {
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<string> payloadOutputSave = new PayloadCustom<string>
            {
                Entity = await myGoalsService.DeleteContributors(employeeId, goalKeyId, (int)GoalType.GoalKey, userIdentity, UserToken, false, isDeleteFromAI)
            };

            if (payloadOutputSave.Entity == "")
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add(Constants.Result, Constants.ContributorDeleted);
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("GetContributors")]
        [HttpGet]
        public async Task<IActionResult> GetContributorsByGoalTypeAndId(int goalType, long goalId)
        {
            UserIdentity loginUserGetContributorsByGoalTypeAndId = await commonService.GetUserIdentity();
            if (loginUserGetContributorsByGoalTypeAndId == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustomGenric<ContributorsResponse> payloadOutputGet = new PayloadCustomGenric<ContributorsResponse>
            {
                EntityList = myGoalsService.GetContributorsByGoalTypeAndId(goalType, goalId, UserToken, loginUserGetContributorsByGoalTypeAndId)
            };

            if (payloadOutputGet.EntityList != null)
            {
                payloadOutputGet.MessageType = EnumMessageType.Success.ToString();
                payloadOutputGet.IsSuccess = true;
                payloadOutputGet.Status = Response.StatusCode;
            }

            return Ok(payloadOutputGet);
        }

        [Route("keyScore")]
        [HttpPut]
        public async Task<IActionResult> UpdateKeyScore(KeyScoreUpdate keyScoreUpdate)
        {
            UserIdentity loginUserUpdateKeyScore = await commonService.GetUserIdentity();
            if (loginUserUpdateKeyScore == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<string> payloadOutputSave = new PayloadCustom<string>
            {
                Entity = await myGoalsService.UpdateKeyScore(keyScoreUpdate, loginUserUpdateKeyScore, UserToken)
            };

            if (payloadOutputSave.Entity == "")
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add("Result", "key Score is updated Successfully");
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("Align")]
        [HttpGet]
        public async Task<IActionResult> AlignOkr(long empId, int cycle, int year)
        {
            UserIdentity loginUserAlignOkr = await commonService.GetUserIdentity();
            if (loginUserAlignOkr == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<AlignResponse> payloadOutputSave = new PayloadCustom<AlignResponse>
            {
                Entity = await myGoalsService.AlignObjective(empId, cycle, year, UserToken, loginUserAlignOkr)
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add("Result", "Okr is Align");
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("AskUnLock")]
        [HttpPost]
        public async Task<IActionResult> UnLockObjectives(UnLockRequest unLockRequest)
        {
            PayloadCustom<string> payloadOutputSave = new PayloadCustom<string>();
            UserIdentity loginUserUnLockObjectives = await commonService.GetUserIdentity();
            if (loginUserUnLockObjectives == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (unLockRequest != null)
            {
                bool lockStatus = await myGoalsService.IsAlreadyRequestedAsync(unLockRequest);
                if (lockStatus)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add("unlockStatus", "Seems like you have already made a request.");
                }
                else
                {
                    string saveResult = await myGoalsService.LockGoals(unLockRequest, UserToken);
                    if (saveResult == "")
                    {
                        payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                        payloadOutputSave.IsSuccess = true;
                        payloadOutputSave.MessageList.Add("unlockStatus", "Unlock request raised successfully.");
                    }
                }
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add("unlockStatus", "Request is not valid");
                payloadOutputSave.Status = (int)HttpStatusCode.BadRequest;
            }

            return Ok(payloadOutputSave);
        }

        [Route("GetKeyDetail")]
        [HttpGet]
        public async Task<IActionResult> GetKeyDetail(int type, long typeId)
        {
            UserIdentity loginUserGetKeyDetail = await commonService.GetUserIdentity();
            if (loginUserGetKeyDetail == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<MyGoalDetailResponse> payloadOutputSave = new PayloadCustom<MyGoalDetailResponse>
            {
                Entity = myGoalsService.MyGoalDetailResponse(type, typeId, UserToken)
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("GoalType", "There is no Objective.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = (int)HttpStatusCode.BadRequest;
            }

            return Ok(payloadOutputSave);
        }

        [Route("UnLockApprove")]
        [HttpPost]
        public async Task<IActionResult> UnLockApprove(UnLockRequest unLockRequest)
        {
            UserIdentity loginUserUnLockApprove = await commonService.GetUserIdentity();
            if (loginUserUnLockApprove == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<UnLockLog> payloadOutputSave = new PayloadCustom<UnLockLog>();

            SetModelStateError(new ModelStateError { EmpId = unLockRequest.EmployeeId, Cycle = unLockRequest.Cycle, Year = unLockRequest.Year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UnLockGoal(unLockRequest, loginUserUnLockApprove);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add("Result", "Objective reset Successfully");
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("BulkUnlockApprove")]
        [HttpPost]
        public async Task<IActionResult> BulkUnlockApprove(List<UnLockRequest> unLockRequest)
        {
            UserIdentity loginUserBulkUnlockApprove = await commonService.GetUserIdentity();
            if (loginUserBulkUnlockApprove == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<long> payloadOutputSave = new PayloadCustom<long>
            {
                Entity = await myGoalsService.BulkUnlockApprove(unLockRequest, loginUserBulkUnlockApprove, UserToken)
            };

            if (payloadOutputSave.Entity.ToString() == "0")
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add("Result", "User(s) are already unlocked.");
                payloadOutputSave.Status = Response.StatusCode;
            }
            else if (payloadOutputSave.Entity.ToString() != "0")
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add("Result", payloadOutputSave.Entity.ToString() + " user(s) unlocked successfully");
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("UnlockLog")]
        [HttpGet]
        public async Task<IActionResult> UnlockLog()
        {

            UserIdentity loginUserUnlockLog = await commonService.GetUserIdentity();
            if (loginUserUnlockLog == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<UnLockLog> payloadOutputSave = new PayloadCustom<UnLockLog>
            {
                EntityList = myGoalsService.UnlockLog()
            };

            if (payloadOutputSave.EntityList != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("GoalType", "There is no Objective.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("AlignStatus")]
        [HttpGet]
        public async Task<IActionResult> AlignStatus(long employeeId, int sourceType, long sourceId, bool isMetricChange)
        {

            UserIdentity loginUserAlignStatus = await commonService.GetUserIdentity();
            if (loginUserAlignStatus == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<AlignStatusResponse> payloadOutputStatus = new PayloadCustom<AlignStatusResponse>
            {
                Entity = myGoalsService.AlignStatus(employeeId, sourceType, sourceId, isMetricChange)
            };

            if (payloadOutputStatus.Entity != null)
            {
                payloadOutputStatus.MessageType = EnumMessageType.Success.ToString();
                payloadOutputStatus.IsSuccess = true;
                payloadOutputStatus.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputStatus.MessageList.Add("GoalType", "There is no Objective.");
                payloadOutputStatus.IsSuccess = true;
                payloadOutputStatus.Status = Response.StatusCode;
            }

            return Ok(payloadOutputStatus);
        }

        [Route("DownloadPdf")]
        [HttpPost]
        public async Task<IActionResult> DownloadPdf(long empId, int cycle, int year)
        {


            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<MyGoalsPdfResponse> payloadOutputSave = new PayloadCustom<MyGoalsPdfResponse>();

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.DownloadPDf(empId, cycle, year, UserToken, loginUser);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add("Result", "Pdf Download successful");
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("UpdateSequence")]
        [HttpPut]
        public async Task<IActionResult> UpdateGoalSequence(List<UpdateSequenceRequest> updateSequenceRequests)
        {

            UserIdentity loginUserUpdate = await commonService.GetUserIdentity();
            if (loginUserUpdate == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputStatus = new PayloadCustom<bool>
            {
                Entity = await myGoalsService.UpdateOkrSequence(updateSequenceRequests, loginUserUpdate)
            };

            if (payloadOutputStatus.Entity)
            {
                payloadOutputStatus.MessageType = EnumMessageType.Success.ToString();
                payloadOutputStatus.IsSuccess = true;
                payloadOutputStatus.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputStatus.MessageList.Add("Result", "There is no update.");
                payloadOutputStatus.IsSuccess = true;
                payloadOutputStatus.Status = Response.StatusCode;
            }

            return Ok(payloadOutputStatus);
        }

        [Route("KrContributors")]
        [HttpGet]
        public async Task<IActionResult> GetKrStatusContributors(int goalType, long goalId)
        {

            UserIdentity loginUserGetContributors = await commonService.GetUserIdentity();
            if (loginUserGetContributors == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (goalId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMessage);

            PayloadCustomGenric<KrStatusContributorResponse> payloadOutputGet = new PayloadCustomGenric<KrStatusContributorResponse>();
            if (ModelState.IsValid)
            {
                payloadOutputGet.EntityList = myGoalsService.GetKrStatusContributors(goalType, goalId, UserToken);

                if (payloadOutputGet.EntityList != null)
                {
                    payloadOutputGet.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputGet.IsSuccess = true;
                    payloadOutputGet.Status = Response.StatusCode;
                }
            }

            return Ok(payloadOutputGet);
        }

        [Route("GoalKey")]
        [HttpPut]
        public async Task<IActionResult> UpdateGoalKeyAttributes(MyGoalsDetails goalsDetails)
        {
            UserIdentity loginUserUpdateGoalKey = await commonService.GetUserIdentity();
            if (loginUserUpdateGoalKey == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<long> payloadOutputSave = new PayloadCustom<long>();
            if (goalsDetails.GoalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMessage);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UpdateGoalAttributes(goalsDetails, loginUserUpdateGoalKey, UserToken);
                if (payloadOutputSave.Entity != 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalKeyUpdate);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);

            return Ok(payloadOutputSave);
        }


        [Route("GoalKeyDetail/{goalKeyId}")]
        [HttpGet]
        public async Task<IActionResult> GetKeyDetails(long goalKeyId)
        {
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (goalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMessage);

            GoalKey goalKeyDetails = myGoalsService.GetGoalKeyDetails(goalKeyId);

            if (goalKeyDetails == null)
                ModelState.AddModelError(Constants.GoalKey, Constants.InvalidGoalKeyIdMsg);

            PayloadCustom<KeyDetailsResponse> payloadOutputSave = new PayloadCustom<KeyDetailsResponse>();

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.GetKeyDetails(goalKeyId, UserToken, userIdentity);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalKeyFetched);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("GoalObjectiveDetail/{goalObjectiveId}")]
        [HttpGet]
        public async Task<IActionResult> GetGoalByGoalObjectiveId(long goalObjectiveId)
        {

            UserIdentity userIdentity = await commonService.GetUserIdentity();

            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (goalObjectiveId <= 0)
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);

            GoalObjective objectiveDetails = myGoalsService.GetGoalObjective(goalObjectiveId);

            if (objectiveDetails == null)
                ModelState.AddModelError(Constants.GoalObjective, Constants.InvalidGoalMsg);

            PayloadCustom<GoalObjectiveResponse> payloadOutput = new PayloadCustom<GoalObjectiveResponse>();

            if (ModelState.IsValid)
            {
                payloadOutput.Entity = await myGoalsService.GetGoalByGoalObjectiveId(goalObjectiveId, UserToken, userIdentity);
                if (payloadOutput.Entity != null)
                {
                    payloadOutput.MessageType = EnumMessageType.Success.ToString();
                    payloadOutput.IsSuccess = true;
                    payloadOutput.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutput = GetPayloadStatus(payloadOutput);
            }
            return Ok(payloadOutput);
        }

        [Route("GoalObjective")]
        [HttpPut]
        public async Task<IActionResult> UpdateGoalObjective(UpdateGoalRequest updateGoalRequest)
        {
            PayloadCustom<long> payloadOutputSave = new PayloadCustom<long>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null || userIdentity?.EmployeeId <= 0)
                return StatusCode((int)HttpStatusCode.Unauthorized);

            if (updateGoalRequest.GoalObjectiveId <= 0)
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UpdateGoalObjective(updateGoalRequest, userIdentity, UserToken);
                if (payloadOutputSave.Entity != 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add("Result", Constants.GoalUpdatedSuccessfully);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);

            return Ok(payloadOutputSave);
        }

        [Route("Contributor")]
        [HttpPost]
        public async Task<IActionResult> AddContributor([FromBody] ContributorDetailRequest contributorDetails)
        {
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (contributorDetails.EmployeeId <= 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);
            if (contributorDetails.ImportedId <= 0)
                ModelState.AddModelError(Constants.ImportedId, Constants.ImportedIdMessage);
            if (contributorDetails.ImportedType <= 0)
                ModelState.AddModelError(Constants.ImportedType, Constants.ImportedTypeMessage);
            if (myGoalsService.IsKeyImportedGoal(contributorDetails.ImportedId, contributorDetails.EmployeeId))
            {
                ModelState.AddModelError(Constants.IsAlreadyAligned, Constants.IsAlreadyAlignedMessage);
            }
            ////User cannot assign himself as contributor in his own KR
            if (myGoalsService.GetKeyFromKeyId(contributorDetails.ImportedId).EmployeeId == contributorDetails.EmployeeId)
            {
                ModelState.AddModelError(Constants.Contributor, Constants.ContributorMessage);
            }
            PayloadCustom<ContributorDetailRequest> payloadOutputSave = new PayloadCustom<ContributorDetailRequest>();

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.AddContributor(contributorDetails, userIdentity, UserToken);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalCreationSuccessful);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("UpdateKrValue")]
        [HttpPut]

        public async Task<IActionResult> UpdateKrValue(KrValueUpdate krValueUpdate)
        {
            PayloadCustom<KrCalculationResponse> payloadOutputSave = new PayloadCustom<KrCalculationResponse>();
            UserIdentity userIdentity = commonService.GetUserIdentity().Result;
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (krValueUpdate.Year <= 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);
            if (krValueUpdate.GoalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMsg);
            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await progressBarCalculationService.UpdateKrValue(krValueUpdate,
                    userIdentity, UserToken, null, true, true);
                if (payloadOutputSave.Entity.GoalKeyId == 0)
                {
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.KeyValue);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.KeyValueUpdate);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }


            return Ok(payloadOutputSave);
        }

        [Route("GoalDescription")]
        [HttpPut]
        public async Task<IActionResult> UpdateGoalDescription(UpdateGoalDescriptionRequest updateGoalDescriptionRequest)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (updateGoalDescriptionRequest.GoalId <= 0)
                ModelState.AddModelError(Constants.Goal, Constants.GoalMsg);
            if (updateGoalDescriptionRequest.GoalType <= 0)
                ModelState.AddModelError(Constants.Goal, Constants.GoalTypeMsg);
            if (string.IsNullOrEmpty(updateGoalDescriptionRequest.Description))
                ModelState.AddModelError(Constants.Goal, Constants.ObjectiveNameMsg);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UpdateGoalDescription(updateGoalDescriptionRequest, userIdentity, UserToken);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Goal, Constants.GoalSuccessMsg);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("BecomeContributor")]
        [HttpPost]
        public async Task<IActionResult> BecomeContributor(AddContributorRequest addContributorRequest)
        {
            PayloadCustom<long> payloadOutputSave = new PayloadCustom<long>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (addContributorRequest.GoalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyId);

            if (addContributorRequest.GoalStatusId == (int)GoalStatus.Draft)
                ModelState.AddModelError(Constants.GoalStatusId, Constants.GoalKeyId);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.BecomeContributor(addContributorRequest, userIdentity, UserToken);
                if (payloadOutputSave.Entity == 1)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Goal, Constants.GoalSuccessMsg);
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }
            return Ok(payloadOutputSave);
        }

        [Route("LinkObjectiveDetail")]
        [HttpGet]
        public async Task<IActionResult> LinkObjectivesAsync(long searchEmployeeId, int searchEmployeeCycleId)
        {
            PayloadCustom<LinkedObjectiveResponse> payloadOutputSave = new PayloadCustom<LinkedObjectiveResponse>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            payloadOutputSave.EntityList = await myGoalsService.LinkObjectivesAsync(searchEmployeeId, searchEmployeeCycleId, UserToken, userIdentity);
            if (payloadOutputSave.EntityList.Count > 0)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add(Constants.Goal, Constants.NoRecordMsg);
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("ResetOkr")]
        [HttpPut]
        public async Task<IActionResult> ResetOkr(long employeeId, long goalObjectiveId, int goalType)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (employeeId <= 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (goalObjectiveId <= 0)
            {
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);
            }
            else
            {
                GoalObjective goalMappingDetails = myGoalsService.GetGoalObjective(goalObjectiveId);
                if (goalMappingDetails == null)
                {
                    ModelState.AddModelError(Constants.Result, Constants.NoOkrReset);
                }
                else
                {
                    if (goalMappingDetails.EmployeeId != employeeId)
                    {
                        ModelState.AddModelError(Constants.Result, Constants.ResetOkrPermission);
                    }
                }
            }

            if (goalType <= 0 || goalType > 2)
            {
                ModelState.AddModelError(Constants.Goal, "Invalid Goal Type");
            }


            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.ResetOkr(employeeId, goalObjectiveId, goalType, userIdentity, UserToken);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalReset);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "There is no update.");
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

        [Route("ChangeOwner")]
        [HttpPut]
        public async Task<IActionResult> ChangeOwner(long goalObjectiveId, long newOwner)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (newOwner <= 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (goalObjectiveId <= 0)
            {
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.ChangeOwner(userIdentity, goalObjectiveId, newOwner, UserToken);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.OwnerChange);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "You can only change owner if your okr in public mode");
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

        [Route("UpdateKrValueAlignmentMap")]
        [HttpPut]
        public async Task<IActionResult> UpdateKrValueAlignmentMap(KrValueUpdate krValueUpdate)
        {
            UserIdentity userIdentity = commonService.GetUserIdentity().Result;
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            PayloadCustom<KrCalculationAlignmentMapResponse> payloadOutputSave = new PayloadCustom<KrCalculationAlignmentMapResponse>
            {
                EntityList = await progressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity, UserToken, null, true),
                MessageType = EnumMessageType.Success.ToString(),
                IsSuccess = true
            };
            payloadOutputSave.MessageList.Add(Constants.Result, Constants.KeyValueUpdate);
            payloadOutputSave.Status = Response.StatusCode;

            return Ok(payloadOutputSave);
        }

        [Route("UpdateTeamLeaderOkr")]
        [HttpPut]
        public async Task<IActionResult> UpdateTeamLeaderOkr(UpdateTeamLeaderOkrRequest teamLeaderOkrRequest)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();
            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (teamLeaderOkrRequest.TeamId <= 0)
                ModelState.AddModelError(Constants.TeamId, Constants.TeamIdMsg);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.UpdateTeamLeaderOkr(teamLeaderOkrRequest, userIdentity, UserToken);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.UpdateLeaderTeamOkr);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "There is no update.");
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

        [Route("UpdateDueDate")]
        [HttpPut]
        public async Task<IActionResult> UpdateDueDate(UpdateDueDateRequest updateDueDate)
        {
            PayloadCustom<DueDateResponse> payloadOutputSave = new PayloadCustom<DueDateResponse>();
            UserIdentity userIdentity = commonService.GetUserIdentity().Result;
            if (userIdentity == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);

            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await myGoalsService.UpdateDueDateAlignment(updateDueDate, userIdentity, UserToken, true);
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.MessageList.Add(Constants.Result, Constants.DueDateUpdate);
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);

            return Ok(payloadOutputSave);

        }

        [Route("IsAnyOkr")]
        [HttpGet]
        public async Task<IActionResult> IsAnyOkr()
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>
            {
                Entity = await myGoalsService.IsAnyOkr(loginUser.EmployeeId)
            };

            if (payloadOutputSave.Entity)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no OKR.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("GetObjectiveDetails")]
        [HttpGet]
        public async Task<IActionResult> GetObjectiveDetailsAsync(long goalObjectiveId, int goalType)
        {
            UserIdentity userIdentity = await commonService.GetUserIdentity();

            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (goalObjectiveId <= 0)
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);
            if (goalType <= 0)
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalTypeMsg);

            GoalObjective objectiveDetails = myGoalsService.GetGoalObjective(goalObjectiveId);

            if (objectiveDetails == null)
                ModelState.AddModelError(Constants.GoalObjective, Constants.InvalidGoalMsg);

            PayloadCustom<ObjectiveDetailsResponse> payloadOutput = new PayloadCustom<ObjectiveDetailsResponse>();

            if (ModelState.IsValid)
            {
                payloadOutput.Entity = await myGoalsService.GetObjectiveDetailsAsync(goalObjectiveId, goalType, userIdentity, UserToken);
                if (payloadOutput.Entity != null)
                {
                    payloadOutput.MessageType = EnumMessageType.Success.ToString();
                    payloadOutput.IsSuccess = true;
                    payloadOutput.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutput = GetPayloadStatus(payloadOutput);
            }
            return Ok(payloadOutput);
        }

        [Route("IsAnyTeamOkr")]
        [HttpGet]
        public async Task<IActionResult> IsAnyTeamOkr(long teamId)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>
            {
                Entity = await myGoalsService.IsAnyTeamOkr(teamId)
            };

            if (payloadOutputSave.Entity)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no OKR.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }


        [Route("LinkCheckInKeyResults")]
        [HttpGet]
        public async Task<IActionResult> CheckInKeyResults(long empId)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<CheckInKeyResultResponse> payloadOutputSave = new PayloadCustom<CheckInKeyResultResponse>
            {
                EntityList = await myGoalsService.GetCheckInKeyResult(empId)
            };

            if (payloadOutputSave.EntityList.Count > 0)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no KR.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("UnderAndOverAssign")]
        [HttpPost]
        public async Task<IActionResult> UnderAndOverAssign(UnderAssignAndOverAssignRequest underAssignAndOverAssign)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<UnderAssignOverAssignValueResponse> payloadOutputSave = new PayloadCustom<UnderAssignOverAssignValueResponse>
            {
                Entity = await myGoalsService.UnderAndOverAssign(underAssignAndOverAssign)
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no KR.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("ResetOkrType")]
        [HttpPut]
        public async Task<IActionResult> ResetOkrType(long employeeId, long goalObjectiveId, int teamId)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (employeeId <= 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (goalObjectiveId <= 0)
            {
                ModelState.AddModelError(Constants.GoalObjective, Constants.GoalObjectiveId);
            }
            else
            {
                GoalObjective goalMappingDetails = myGoalsService.GetGoalObjective(goalObjectiveId);
                if (goalMappingDetails == null)
                {
                    ModelState.AddModelError(Constants.Result, Constants.NoOkrReset);
                }
                else
                {
                    if (goalMappingDetails.EmployeeId != employeeId)
                    {
                        ModelState.AddModelError(Constants.Result, Constants.ResetOkrPermission);
                    }
                }
            }

            if (teamId < 0)
            {
                ModelState.AddModelError(Constants.TeamId, Constants.TeamIdMsg);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await myGoalsService.ResetOkrType(goalObjectiveId, teamId, userIdentity);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalReset);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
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
        [Route("UpdatePercentageScore")]
        [HttpPut]
        public async Task<IActionResult> UpdatePercentageScore(int cycleId)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await progressBarCalculationService.UpdatePercentageScore(cycleId);
                if (payloadOutputSave.Entity)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.MessageList.Add(Constants.Result, Constants.GoalReset);
                    payloadOutputSave.Status = Response.StatusCode;
                }
                else
                {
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

        [Route("addobjective")]
        [HttpPost]
        public async Task<IActionResult> AddObjective(AddObjRequest addObjRequest)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (string.IsNullOrEmpty(addObjRequest.ObjectiveName))
                ModelState.AddModelError(Constants.GoalObjective, Constants.ObjectiveNameMsg);
            PayloadCustom<long> payloadOutput = new PayloadCustom<long>();

            if (ModelState.IsValid)
            {
                payloadOutput.Entity = await myGoalsService.AddObjective(addObjRequest, loginUser.EmployeeId);
                if (payloadOutput.Entity != null)
                {
                    payloadOutput.MessageType = EnumMessageType.Success.ToString();
                    payloadOutput.IsSuccess = true;
                    payloadOutput.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutput = GetPayloadStatus(payloadOutput);
            }

            return Ok(payloadOutput);
        }

        [Route("addkeyresult")]
        [HttpPost]
        public async Task<IActionResult> AddKeyResult(AddKrRequest addObjRequest)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (string.IsNullOrEmpty(addObjRequest.KrName))
                ModelState.AddModelError(Constants.GoalObjective, Constants.KeyDescriptionMsg);

            PayloadCustom<KrResponse> payloadOutput = new PayloadCustom<KrResponse>();

            if (ModelState.IsValid)
            {
                payloadOutput.Entity = await myGoalsService.AddKr(addObjRequest, loginUser.EmployeeId);
                if (payloadOutput.Entity != null)
                {
                    payloadOutput.MessageType = EnumMessageType.Success.ToString();
                    payloadOutput.IsSuccess = true;
                    payloadOutput.Status = Response.StatusCode;
                }
            }
            else
            {
                payloadOutput = GetPayloadStatus(payloadOutput);
            }

            return Ok(payloadOutput);
        }

        [Route("recommendationFilter")]
        [HttpGet]
        public async Task<IActionResult> RecommendationFilter(int searchType)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<RecommendationFilterResponse> payloadOutputSave = new PayloadCustom<RecommendationFilterResponse>
            {
                Entity = await myGoalsService.RecommendationFilter(loginUser.EmployeeId, searchType)
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "No recommendation filter available");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("updateContributorValueOfPercentage")]
        [HttpGet]
        public async Task<IActionResult> UpdateContributorValueOfPercentage()
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>
            {
                Entity = await progressBarCalculationService.UpdateContributorValueOfPercentage()
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "No recommendation filter available");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        #region Private Methods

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

        private void ValidateKrModelState(MyGoalsRequest myGoalsRequest)
        {
            foreach (MyGoalsDetails data in myGoalsRequest.MyGoalsDetails)
            {
                ModelStateError modelState = new ModelStateError()
                {
                    KeyDesc = data.KeyDescription,
                    MetricId = data.MetricId,
                    CurrencyId = data.CurrencyId,
                    TargetValue = data.TargetValue,
                    StartDate = data.StartDate,
                    DueDate = data.DueDate
                };

                if (modelState.KeyDesc != "-DoNotValidate-" && modelState.KeyDesc == "")
                    ModelState.AddModelError(Constants.KeyDescription, Constants.KeyDescriptionMsg);

                if (modelState.MetricId == (int)Metrics.Currency && modelState.CurrencyId == 0)
                    ModelState.AddModelError(Constants.CurrencyId, Constants.CurrencyIdMessage);

                if (modelState.MetricId == 0)
                    ModelState.AddModelError(Constants.Metric, Constants.MetricMessage);

                if (modelState.DueDate > myGoalsRequest.EndDate)
                    ModelState.AddModelError(Constants.DueDate, Constants.DueDateMsg);
            }
        }

        #endregion
    }
}
