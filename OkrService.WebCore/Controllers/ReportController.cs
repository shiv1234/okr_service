using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class ReportController : ApiControllerBase
    {
        private readonly IReportService reportService;
        private readonly ICommonService commonService;

        public ReportController(ILoggerFactory loggerFactory, IReportService reportServices, ICommonService commonServices) : base(loggerFactory)
        {
            reportService = reportServices;
            commonService = commonServices;
        }

        [Route("MostLeastOkrRisk")]
        [HttpGet]
        public async Task<IActionResult> MostLeastOkrRisk(long empId, int cycle, long orgId, int year)
        {

            Logger.LogInformation("ReportController MostLeastOkrRisk Called");
            PayloadCustom<List<ReportMostLeastObjective>> payloadOutputSave = new PayloadCustom<List<ReportMostLeastObjective>>();
            ViewModel.Request.UserIdentity loginUserMostLeastOkrRisk = await commonService.GetUserIdentity();
            if (loginUserMostLeastOkrRisk == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.ReportMostLeastObjective(empId, cycle, year, orgId, UserToken);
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

        [Route("MostLeastOkrKeyResultRisk")]
        [HttpGet]
        public async Task<IActionResult> MostLeastOkrKeyResultRisk(long empId, int cycle, long orgId, int year)
        {
            PayloadCustom<List<ReportMostLeastObjectiveKeyResult>> payloadOutputSave = new PayloadCustom<List<ReportMostLeastObjectiveKeyResult>>();
            ViewModel.Request.UserIdentity loginUserMostLeastOkrKeyResultRisk = await commonService.GetUserIdentity();
            if (loginUserMostLeastOkrKeyResultRisk == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.ReportMostLeastObjectiveKeyResult(empId, cycle, year, orgId, UserToken);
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

        [Route("AvgOkrReport")]
        [HttpGet]
        public async Task<IActionResult> GetAvgOkrScoreReport(long empId, int cycleId, int year)
        {
            PayloadCustom<AvgOkrScoreResponse> payloadOutputSave = new PayloadCustom<AvgOkrScoreResponse>();
            ViewModel.Request.UserIdentity loginUserGetAvgOkrScoreReport = await commonService.GetUserIdentity();
            if (loginUserGetAvgOkrScoreReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            payloadOutputSave.Entity = await reportService.GetAvgOkrScoreReport(empId, cycleId, year, UserToken, loginUserGetAvgOkrScoreReport);
            payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
            payloadOutputSave.IsSuccess = true;
            return Ok(payloadOutputSave);
        }

        [Route("WeeklyKrReports")]
        [HttpGet]
        public async Task<IActionResult> GetWeeklyKrUpdates(long empId, int cycleId, int year)
        {
            PayloadCustom<UserGoalKeyResponse> payloadOutputSave = new PayloadCustom<UserGoalKeyResponse>();
            ViewModel.Request.UserIdentity loginUserGetWeeklyKrUpdates = await commonService.GetUserIdentity();
            if (loginUserGetWeeklyKrUpdates == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            payloadOutputSave.EntityList = await reportService.GetWeeklyKrUpdatesReport(empId, cycleId, year, UserToken, loginUserGetWeeklyKrUpdates);
            payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
            payloadOutputSave.IsSuccess = true;
            return Ok(payloadOutputSave);
        }

        [Route("KrUpdateGrowthCycle")]
        [HttpGet]
        public async Task<IActionResult> GetWeeklyReport(long empId, int cycleId, int year)
        {
            PayloadCustom<WeeklyReportResponse> payloadOutputSave = new PayloadCustom<WeeklyReportResponse>();
            ViewModel.Request.UserIdentity loginUserGetWeeklyReport = await commonService.GetUserIdentity();
            if (loginUserGetWeeklyReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            payloadOutputSave.Entity = await reportService.WeeklyReportResponse(empId, cycleId, year, UserToken, loginUserGetWeeklyReport);
            payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
            payloadOutputSave.IsSuccess = true;
            return Ok(payloadOutputSave);
        }

        [Route("ProgressReport")]
        [HttpGet]
        public async Task<IActionResult> ProgressReport(int cycle, int year, bool isOwnTeam = false)
        {
            PayloadCustom<List<ProgressReportResponse>> payloadOutputSave = new PayloadCustom<List<ProgressReportResponse>>();
            ViewModel.Request.UserIdentity loginUserProgressReport = await commonService.GetUserIdentity();
            if (loginUserProgressReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.ProgressReport(cycle, year, UserToken, loginUserProgressReport, isOwnTeam);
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

        [Route("QuarterReport")]
        [HttpGet]
        public async Task<IActionResult> QuarterReport(int cycle, int year, bool isOwnTeam = false)
        {
            PayloadCustom<List<QuarterReportResponse>> payloadOutputSave = new PayloadCustom<List<QuarterReportResponse>>();
            ViewModel.Request.UserIdentity loginUserQuarterReport = await commonService.GetUserIdentity();
            if (loginUserQuarterReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.QuarterReport(cycle, year, UserToken, loginUserQuarterReport, isOwnTeam);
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


        [Route("StatusReport")]
        [HttpGet]
        public async Task<IActionResult> StatusReport(int cycle, int year, bool isOwnTeam = false)
        {
            PayloadCustom<List<StatusReportResponse>> payloadOutputSave = new PayloadCustom<List<StatusReportResponse>>();
            ViewModel.Request.UserIdentity loginUserQuarterReport = await commonService.GetUserIdentity();
            if (loginUserQuarterReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            SetModelStateError(new ModelStateError { Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.StatusReport(cycle, year, UserToken, loginUserQuarterReport, isOwnTeam);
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

        [Route("engagementreport")]
        [HttpGet]
        public async Task<IActionResult> EngagementReport(int cycle, int year, bool isOwnTeam = false)
        {

            PayloadCustom<List<StatusReportResponse>> payloadOutputSave = new PayloadCustom<List<StatusReportResponse>>();
            ViewModel.Request.UserIdentity loginUserQuarterReport = await commonService.GetUserIdentity();

            if (loginUserQuarterReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                using MemoryStream stream = new MemoryStream();
                ClosedXML.Excel.XLWorkbook workBook = await reportService.EngagementReport(cycle, year, UserToken, loginUserQuarterReport, isOwnTeam);

                workBook.SaveAs(stream);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                }
                stream.Seek(0, SeekOrigin.Begin);
                return this.File(
                    fileContents: stream.ToArray(),
                    contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileDownloadName: Constants.EngagementReport
                );
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }

        [Route("orgReport")]
        [HttpGet]
        public async Task<IActionResult> OrgReport(int cycle, int year, bool isOwnTeam = false)
        {

            PayloadCustom<List<StatusReportResponse>> payloadOutputSave = new PayloadCustom<List<StatusReportResponse>>();
            ViewModel.Request.UserIdentity loginUserQuarterReport = await commonService.GetUserIdentity();

            if (loginUserQuarterReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { Cycle = cycle, Year = year });

            if (ModelState.IsValid)
            {
                using MemoryStream stream = new MemoryStream();
                ClosedXML.Excel.XLWorkbook workBook = await reportService.OrgReport(cycle, year, UserToken, loginUserQuarterReport, isOwnTeam);

                workBook.SaveAs(stream);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                }
                stream.Seek(0, SeekOrigin.Begin);
                return this.File(
                    fileContents: stream.ToArray(),
                    contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileDownloadName: Constants.OrgReport
                );
            }
            else
            {
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);
            }

            return Ok(payloadOutputSave);
        }



        [Route("TeamPerformance")]
        [HttpGet]
        public async Task<IActionResult> TeamPerformance(long empId, int cycleId, int year)
        {
            PayloadCustom<TeamPerformanceResponse> payloadOutputSave = new PayloadCustom<TeamPerformanceResponse>();
            ViewModel.Request.UserIdentity loginUserGetAvgOkrScoreReport = await commonService.GetUserIdentity();
            if (loginUserGetAvgOkrScoreReport == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            payloadOutputSave.Entity = await reportService.TeamPerformance(empId, cycleId, year, UserToken, loginUserGetAvgOkrScoreReport);
            payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
            payloadOutputSave.IsSuccess = true;
            return Ok(payloadOutputSave);
        }
        [Route("AuditWeeklyTrend")]
        [HttpGet]
        public async Task<IActionResult> AuditWeeklyTrend(long goalKeyId, int cycle)
        {
            PayloadCustom<WeeklyTrendResponse> payloadOutputSave = new PayloadCustom<WeeklyTrendResponse>();
            ViewModel.Request.UserIdentity loginUserMyGoalAsync = await commonService.GetUserIdentity();
            if (loginUserMyGoalAsync == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            if (goalKeyId <= 0)
                ModelState.AddModelError(Constants.GoalKey, Constants.GoalKeyMessage);


            if (cycle <= 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = reportService.WeeklyTrend(goalKeyId, cycle, UserToken, loginUserMyGoalAsync);
                if (payloadOutputSave.Entity != null)
                {
                    payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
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

            if (modelState.Cycle == 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (modelState.Year == 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);
        }

        #endregion
    }
}
