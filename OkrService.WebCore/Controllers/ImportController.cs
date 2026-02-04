using Microsoft.AspNetCore.Http;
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
    public class ImportController : ApiControllerBase
    {
        private readonly IImportService _importService;
        private readonly ICommonService _commonService;
        private readonly ILogger<ImportController> _logger;

        public ImportController(ILoggerFactory loggerFactory, IImportService importService, ICommonService commonServices) : base(loggerFactory)
        {
            _importService = importService;
            _commonService = commonServices;
            _logger = loggerFactory.CreateLogger<ImportController>();
        }


        [HttpPost]
        public async Task<IActionResult> ImportOkr(List<ImportObjectivesRequest> importObjectivesRequests)
        {
            PayloadCustom<ImportObjectivesRequest> payloadOutputSave = new PayloadCustom<ImportObjectivesRequest>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            foreach (ImportObjectivesRequest item in importObjectivesRequests)
            {
                if (item.EmployeeId == 0)
                    ModelState.AddModelError(Constants.EmpId, Constants.EmpIdMsg);
                if (item.ObjectiveCycleId == 0)
                    ModelState.AddModelError(Constants.Cycle, Constants.CycleMsg);
                if (string.IsNullOrEmpty(item.ObjectiveName))
                    ModelState.AddModelError(Constants.ObjectiveName, Constants.ObjectiveNameMsg);
                if (item.Year == 0)
                    ModelState.AddModelError(Constants.Year, Constants.YearMsg);

                foreach (ImportKeyResults data in item.ImportKeyResults)
                {
                    if (string.IsNullOrEmpty(data.KeyDescription))
                        ModelState.AddModelError(Constants.KeyDescription, Constants.KeyDescriptionMsg);
                }

            }
            if (ModelState.IsValid)
            {
                payloadOutputSave.EntityList = await _importService.ImportOkr(importObjectivesRequests, loginUser);
                if (payloadOutputSave.EntityList.Count > 0)
                {
                    payloadOutputSave.MessageList.Add("result", Constants.ImportOkr);
                    payloadOutputSave.IsSuccess = true;
                    payloadOutputSave.Status = (int)HttpStatusCode.OK;
                }
                else
                {
                    payloadOutputSave.MessageList.Add("Result", "There is no Import Library.");
                    payloadOutputSave.IsSuccess = false;
                    payloadOutputSave.Status = Response.StatusCode;
                }
            }
            else
                payloadOutputSave = GetPayloadStatus(payloadOutputSave);


            return Ok(payloadOutputSave);
        }


        [HttpGet]
        public async Task<IActionResult> GetImportLibrary()
        {
            PayloadCustom<ImportLibraryResponse> payloadOutputSave = new PayloadCustom<ImportLibraryResponse>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payloadOutputSave.Entity = await _importService.ImportOkrLibrary(loginUser);
            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageList.Add("result", Constants.ImportLibrary);
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no Import Library.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }


        [Route("ImportCategory")]
        [HttpGet]
        public async Task<IActionResult> GetImportCategoryLibrary()
        {
            PayloadCustom<ImportCategoryResponse> payloadOutputSave = new PayloadCustom<ImportCategoryResponse>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payloadOutputSave.EntityList = await _importService.ImportLibrary();
            if (payloadOutputSave.EntityList.Count > 0)
            {
                payloadOutputSave.MessageList.Add("result", Constants.ImportCategoryLibrary);
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no Import Category.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("ImportOkr")]
        [HttpPost]
        public async Task<IActionResult> GetImportOkr(ImportOkrRequest importOkrRequest)
        {
            PayloadCustom<PageResults<ImportResponse>> payloadOutputSave = new PayloadCustom<PageResults<ImportResponse>>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            payloadOutputSave.Entity = await _importService.GetImportOkr(importOkrRequest);
            if (payloadOutputSave.Entity != null)
            {
                payloadOutputSave.MessageList.Add("result", Constants.ImportOkr);
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
            }
            else
            {
                payloadOutputSave.MessageList.Add("Result", "There is no OKR.");
                payloadOutputSave.IsSuccess = false;
                payloadOutputSave.Status = Response.StatusCode;
            }

            return Ok(payloadOutputSave);
        }

        [Route("BulkImportLibrary")]
        [HttpPost]
        public async Task<IActionResult> BulkUploadImportLibrary(IFormFile formFile)
        {
            PayloadCustom<bool> payloadOutputSave = new PayloadCustom<bool>();

            UserIdentity loginUser = await _commonService.GetUserIdentity();
            if (loginUser == null)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            var result = await _importService.BulkUploadImportLibrary(formFile,loginUser.EmployeeId);
            if (result.Entity)
            {
                payloadOutputSave.MessageList.Add("result", "Upload successfully.");
                payloadOutputSave.IsSuccess = true;
                payloadOutputSave.Status = (int)HttpStatusCode.OK;
                payloadOutputSave.Entity = true;
            }
            else
            {

                payloadOutputSave.IsSuccess = result.IsSuccess;
                payloadOutputSave.Status = result.Status;
                payloadOutputSave.Entity = false;
                payloadOutputSave.MessageList = result.MessageList;
            }

            return Ok(payloadOutputSave);
        }
    }
}
