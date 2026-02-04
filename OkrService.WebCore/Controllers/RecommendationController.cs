using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.WebCore.Controllers
{
    public class RecommendationController : ApiControllerBase
    {
        private readonly IRecommendationService _recommendationService;
        private readonly ICommonService commonService;
        private readonly ILogger<RecommendationController> Logger;


        public RecommendationController(ILoggerFactory loggerFactory, IRecommendationService recommendationService, ICommonService commonServices) : base(loggerFactory)
        {
            _recommendationService = recommendationService;
            commonService = commonServices;
            Logger = loggerFactory.CreateLogger<RecommendationController>();
        }

        [Route("objectiverecommendation")]
        [HttpPost]
        public async Task<IActionResult> ObjectiveRecommendation(OkrRecommendationRequest request)
        {
            PayloadCustom<ObjectiveRecommendationResponse> payload = new PayloadCustom<ObjectiveRecommendationResponse>();
            if (!IsActiveToken)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _recommendationService.UserRecommandationObjective(request);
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

        [Route("generatemoreokr")]
        [HttpPost]
        public async Task<IActionResult> GenerateMoreOkr(GenerateMoreOkrRequest request)
        {
            PayloadCustom<SectionData> payload = new PayloadCustom<SectionData>();
            if (!IsActiveToken)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _recommendationService.GenerateMoreOkr(request);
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


        [Route("keyresultrecommendation")]
        [HttpPost]
        public async Task<IActionResult> KeyResultRecommendation(OkrRecommendationRequest request)
        {
            PayloadCustom<KRRecommendationResponse> payload = new PayloadCustom<KRRecommendationResponse>();
            if (!IsActiveToken)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _recommendationService.UserRecommandationKeyResult(request);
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

        [Route("generatemorekr")]
        [HttpPost]
        public async Task<IActionResult> GenerateMorekr(GenerateMoreOkrRequest request)
        {
            PayloadCustom<KRSectionData> payload = new PayloadCustom<KRSectionData>();
            if (!IsActiveToken)
            {
                return StatusCode((int)HttpStatusCode.Unauthorized);
            }
            if (ModelState.IsValid)
            {
                payload = await _recommendationService.GenerateMoreKr(request);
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


    }
}
