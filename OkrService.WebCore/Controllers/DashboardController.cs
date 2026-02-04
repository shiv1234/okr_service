using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class DashboardController : ApiControllerBase
    {
        private readonly IDashboardService dashboardService;
        private readonly ICommonService commonService;
        private readonly ILogger<DashboardController> logger;

        public DashboardController(ILoggerFactory loggerFactory, IDashboardService dashboardServices, ICommonService commonServices) : base(loggerFactory)
        {
            dashboardService = dashboardServices;
            commonService = commonServices;
            logger = loggerFactory.CreateLogger<DashboardController>();
        }

        [Route("GetGoalDetail")]
        [HttpGet]
        public async Task<IActionResult> GetGoalDetailById(long goalObjectiveId, int cycle, int year)
        {
            logger.LogInformation("DashboardController GetGoalDetailById Called");

            PayloadCustom<DashboardOkrResponse> payloadOutputSave = new PayloadCustom<DashboardOkrResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { ObjId = goalObjectiveId, Cycle = cycle, Year = year });

            GoalObjective goalObjective = await dashboardService.GetDeletedGoalObjective(goalObjectiveId);
            if (goalObjective != null)
            {
                return StatusCode((int)HttpStatusCode.Forbidden);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.GetGoalDetailById(goalObjectiveId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity.GoalObjectiveId != 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;

                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no Okr for the particular GoalId.");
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

        [Route("TeamOkrView")]
        [HttpGet]
        public async Task<IActionResult> GetTeamOkrCardDetails(long empId, int cycle, int year)
        {
            PayloadCustom<TeamOkrCardResponse> payloadOutputSave = new PayloadCustom<TeamOkrCardResponse>() { EntityList = new List<TeamOkrCardResponse>() };
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await dashboardService.GetTeamOkrCardDetails(empId, cycle, year);
                if (payloadOutputSave.EntityList.Count > 0)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no Team Okr for the particular EmployeeId.");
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


        [Route("TeamOkrGoalDetailsById")]
        [HttpGet]
        public async Task<IActionResult> GetTeamOkrGoalDetailsById(long teamId, long empId, int cycle, int year)
        {
            PayloadCustom<TeamOkrResponse> payloadOutputSave = new PayloadCustom<TeamOkrResponse>();

            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { TeamId = teamId, EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.GetTeamOkrDashboardById(teamId, empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no Team Okr for the particular EmployeeId.");
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }


        [Route("TeamOkrSequence")]
        [HttpPut]
        public async Task<IActionResult> UpdateTeamOkrCardSequence(List<UpdateTeamSequenceRequest> updateTeamSequenceRequests)
        {
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>
            {
                Entity = await dashboardService.UpdateTeamOkrCardSequence(updateTeamSequenceRequests, loginUserMyGoalAsync)
            };

            if (payloadOutputSave.Entity)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no update.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("DirectReports")]
        [HttpGet]
        public async Task<IActionResult> DirectReports(long empId, [FromQuery] List<string> searchTexts, int cycle, int year, string sortBy)
        {
            PayloadCustom<DirectReportsResponse> payloadOutputSave = new PayloadCustom<DirectReportsResponse>() { EntityList = new List<DirectReportsResponse>() };

            UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await dashboardService.AllDirectReportsResponseAsync(empId, searchTexts, cycle, year, UserToken, userIdentity, sortBy);
                if (payloadOutputSave.EntityList != null)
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



        [Route("AllOkrDashboard")]
        [HttpGet]
        public async Task<IActionResult> AllOkrDashboardAsync(long empId, int cycle, int year)
        {
            PayloadCustom<AllOkrDashboardResponse> payloadOutputSave = new PayloadCustom<AllOkrDashboardResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
                return StatusCode((int)HttpStatusCode.Unauthorized);

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.AllOkrDashboardAsync(empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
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

        [Route("DeltaScore")]
        [HttpGet]
        public async Task<IActionResult> DeltaScore(long empId, int cycle, int year)
        {
            PayloadCustom<DeltaResponse> payloadOutputSave = new PayloadCustom<DeltaResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (empId > 0 && loginUserMyGoalAsync.EmployeeId != empId)
                ModelState.AddModelError(Constants.EmpId, Constants.InvalidToken);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.DeltaScore(empId, cycle, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("result", "No record found");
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

        [Route("RecentContribution")]
        [HttpGet]
        public async Task<IActionResult> RecentContribution(long empId, int cycle, int year)
        {

            PayloadCustom<RecentContributionResponse> payloadOutputSave = new PayloadCustom<RecentContributionResponse>() { EntityList = new List<RecentContributionResponse>() };
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (empId > 0 && loginUserMyGoalAsync.EmployeeId != empId)
                ModelState.AddModelError(Constants.EmpId, Constants.InvalidToken);

            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await dashboardService.RecentContribution(empId, cycle, year, loginUserMyGoalAsync);
                if (payloadOutputSave.EntityList != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("result", "No record found");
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

        [Route("TeamGoals")]
        [HttpGet]
        public async Task<IActionResult> TeamGoalsAsync(long teamId, long empId, int cycle, int year)
        {
            PayloadCustom<List<EmailTeamLeaderResponse>> payloadOutputSave = new PayloadCustom<List<EmailTeamLeaderResponse>>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { TeamId = teamId, EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.GetTeamGoals(teamId, cycle, year);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("teamId", "There is no Okr for the particular TeamId.");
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

        [Route("VirtualAlignment")]
        [HttpGet]
        public async Task<IActionResult> VirtualAlignment(long goalObjectiveId)
        {
            PayloadCustom<VirtualAlignmentResponse> payloadOutputSave = new PayloadCustom<VirtualAlignmentResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payloadOutputSave.Entity = await dashboardService.GetVirtualAlignment(goalObjectiveId, loginUserMyGoalAsync, UserToken);
            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payloadOutputSave.MessageList.Add("teamId", "There is no virtual linking for this particular objective.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = (int)HttpStatusCode.BadRequest;
            }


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
                Entity = await dashboardService.IsAlreadyCreatedOkr(loginUser.EmployeeId)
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

        [Route("TeamDetailsById")]
        [HttpGet]
        public async Task<IActionResult> TeamDetailsById([Required] long teamId, [Required] long sourceId, long goalKeyId, bool isMetricChanged = false)
        {
            PayloadCustom<TeamDetails> payloadOutputSave = new PayloadCustom<TeamDetails>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payloadOutputSave.Entity = await dashboardService.TeamDetailsById(teamId, sourceId, goalKeyId, UserToken, isMetricChanged);
            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payloadOutputSave.MessageList.Add("teamId", "There is no team member available.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = (int)HttpStatusCode.BadRequest;
            }


            return Ok(payloadOutputSave);
        }

        [Route("Archive")]
        [HttpGet]
        public async Task<IActionResult> ArchiveDashboardAsync(long empId, int cycle, int year)
        {
            PayloadCustom<ArchiveDashboardResponse> payloadOutputSave = new PayloadCustom<ArchiveDashboardResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (empId > 0 && loginUserMyGoalAsync.EmployeeId != empId)
                ModelState.AddModelError(Constants.EmpId, Constants.InvalidToken);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.ArchiveDashboardAsync(empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no archive okr for the particular EmployeeId.");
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

        [Route("EmployeeScoreDetails")]
        [HttpGet]
        public async Task<IActionResult> GetEmployeeScoreDetails(long empId, int cycle, int year)
        {
            UserIdentity userIdentity = commonService.GetUserIdentity().Result;
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            PayloadCustom<EmployeeScoreResponse> payloadOutputSave = new PayloadCustom<EmployeeScoreResponse>
            {
                Entity = await dashboardService.GetEmployeeScoreDetails(empId, cycle, year, UserToken, userIdentity),
                MessageType = EnumMessageType.Success.ToString(),
                IsSuccess = true
            };
            payloadOutputSave.MessageList.Add(Constants.Result, Constants.Count);
            payloadOutputSave.Status = Response.StatusCode;

            return Ok(payloadOutputSave);
        }

        [Route("AllOkrProgressCard")]
        [HttpGet]
        public async Task<IActionResult> AllOkrProgressAsync(long empId, int cycle, int year)
        {
            PayloadCustom<AllOkrProgressResponse> payloadOutputSave = new PayloadCustom<AllOkrProgressResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.AllOkrProgressAsync(empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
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

        [Route("TeamOkrProgressCard")]
        [HttpGet]
        public async Task<IActionResult> GetTeamOkrProgressCardById(long teamId, long empId, int cycle, int year)
        {
            PayloadCustom<TeamOkrProgressCardResponse> payloadOutputSave = new PayloadCustom<TeamOkrProgressCardResponse>();

            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { TeamId = teamId, EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.GetTeamOkrProgressCardById(teamId, empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no Team Okr for the particular EmployeeId.");
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("CoachView")]
        [HttpGet]
        public async Task<IActionResult> CoachViewAsync(long empId, int cycle, int year)
        {
            PayloadCustom<CoachDashboardResponse> payloadOutputSave = new PayloadCustom<CoachDashboardResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (empId > 0 && loginUserMyGoalAsync.EmployeeId != empId)
                ModelState.AddModelError(Constants.EmpId, Constants.InvalidToken);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.CoachViewAsync(empId, cycle, year, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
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

        [Route("TeamView")]
        [HttpGet]
        public async Task<IActionResult> TeamView(long teamId, int cycle, int year)
        {
            UserIdentity loginUser = await commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            PayloadCustom<TeamViewResponse> payloadOutputSave = new PayloadCustom<TeamViewResponse>
            {
                Entity = await dashboardService.TeamView(teamId, cycle, year, UserToken, loginUser)
            };

            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no Team's OKR.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("AllOkrProgressLanding")]
        [HttpGet]
        public async Task<IActionResult> AllOkrProgressLanding(long empId, int cycle, int year)
        {
            PayloadCustom<AllOkrProgressLandingResponse> payloadOutputSave = new PayloadCustom<AllOkrProgressLandingResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.AllOkrProgressLanding(empId, cycle, year);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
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


        [Route("TeamAndDrEmployee")]
        [HttpPost]
        public async Task<IActionResult> TeamAndDrEmployee(TeamAndDrEmployeeRequest teamAndDrEmployeeRequest)
        {
            PayloadCustom<TeamAndDrEmployeeResponse> payloadOutputSave = new PayloadCustom<TeamAndDrEmployeeResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.TeamAndDrEmployee(teamAndDrEmployeeRequest);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no direct reporties or team member available");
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

        [Route("EmployeeTeam")]
        [HttpPost]
        public async Task<IActionResult> EmployeeTeam(EmployeeTeamRequest request)
        {
            PayloadCustom<EmployeeTeamResponse> payloadOutputSave = new PayloadCustom<EmployeeTeamResponse>();
            UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await dashboardService.EmployeeTeam(request);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("empId", "There is no direct reporties or team member available");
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

        #region Private Methods

        private void SetModelStateError(ModelStateError modelState)
        {
            if (modelState.EmpId != null && modelState.EmpId == 0)
                ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);

            if (modelState.Cycle != null && modelState.Cycle == 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (modelState.Year != null && modelState.Year == 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);

            if (modelState.ObjId != null && modelState.ObjId == 0)
                ModelState.AddModelError(Constants.Goal, Constants.GoalMsg);

            if (modelState.TeamId != null && modelState.TeamId == 0)
                ModelState.AddModelError(Constants.TeamId, Constants.TeamIdMsg);
        }

        #endregion
    }
}
