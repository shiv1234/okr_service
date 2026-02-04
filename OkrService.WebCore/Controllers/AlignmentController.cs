using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class AlignmentController : ApiControllerBase
    {
        private readonly IAlignmentService alignmentService;
        private readonly ICommonService commonService;
        private readonly ILogger<AlignmentController> Logger;

        public AlignmentController(ILoggerFactory loggerFactory, IAlignmentService alignmentServices, ICommonService commonServices) : base(loggerFactory)
        {
            alignmentService = alignmentServices;
            commonService = commonServices;
            Logger = loggerFactory.CreateLogger<AlignmentController>();
        }

        [Route("OkrView")]
        [HttpGet]
        public async Task<IActionResult> OkrView(long empId, [FromQuery] List<string> searchTexts, int cycle, int year, bool isTeams, long teamId)
        {
            Console.WriteLine("Alignment Controller - OkrView Start");
            Logger.LogInformation("Hello Information Log");
            PayloadCustom<AlignmentMapViewResponse> payloadOutputSave = new PayloadCustom<AlignmentMapViewResponse>();
            ViewModel.Request.UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle, Year = year });
            if (isTeams && teamId == 0)
            {
                payloadOutputSave.MessageType = EnumMessageType.Success.ToString();
                payloadOutputSave.IsSuccess = true;
                return Ok(payloadOutputSave);
            }

            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await alignmentService.OkrViewAllLevelResponseAsync(empId, searchTexts, cycle, year, isTeams, teamId, userIdentity);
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


        [Route("AlignmentView")]
        [HttpGet]
        public async Task<IActionResult> AlignmentView(long empId, int cycle, long teamId)
        {

            PayloadCustom<AlignmentMapOkrViewResponse> payloadOutputSave = new PayloadCustom<AlignmentMapOkrViewResponse>();
            ViewModel.Request.UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }

            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle });
            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await alignmentService.AlignmentMapOkrs(empId, cycle, teamId, userIdentity);
                if (payloadOutputSave.EntityList.Count > 0)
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

        [Route("AllKrList")]
        [HttpGet]
        public async Task<IActionResult> AllKrList(long empId, int cycle, int year, bool isTeams, long teamId)
        {

            PayloadCustom<ContributorsAndParentKR> payloadOutputSave = new PayloadCustom<ContributorsAndParentKR>();
            ViewModel.Request.UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            SetModelStateError(new ModelStateError { EmpId = empId, Cycle = cycle });
            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await alignmentService.AllKrs(empId, cycle, year, isTeams, teamId, userIdentity);
                if (payloadOutputSave.EntityList.Count > 0)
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

        [Route("RecentSearch")]
        [HttpGet]
        public async Task<IActionResult> GetRecentSearch(long empId)
        {

            PayloadCustom<RecentSearchResponse> payloadOutputSave = new PayloadCustom<RecentSearchResponse>();
            ViewModel.Request.UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            SetModelStateError(new ModelStateError { EmpId = empId });
            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await commonService.RecentSearches(empId);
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

        [Route("AlignmentReportees")]
        [HttpGet]
        public async Task<IActionResult> GetAlignmentDirectReportees(long empId)
        {

            PayloadCustom<AlignmentMapDirectReporteesResponse> payloadOutputSave = new PayloadCustom<AlignmentMapDirectReporteesResponse>();
            ViewModel.Request.UserIdentity userIdentity = await commonService.GetUserIdentity();
            if (userIdentity == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            SetModelStateError(new ModelStateError { EmpId = empId });
            if (ModelState.IsValid)
            {
                payloadOutputSave.Entity = await alignmentService.DirectReporteesResponse(empId);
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

            if (modelState.Cycle != null && modelState.Cycle == 0)
                ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);

            if (modelState.Year != null && modelState.Year == 0)
                ModelState.AddModelError(Constants.Year, Constants.YearMsg);

            if (modelState.ObjId != null && modelState.ObjId == 0)
                ModelState.AddModelError(Constants.ObjId, Constants.ObjIdMsg);

            if (modelState.OrgId != null && modelState.OrgId == 0)
                ModelState.AddModelError(Constants.OrgId, Constants.OrgIdMsg);
        }

        #endregion
    }
}
