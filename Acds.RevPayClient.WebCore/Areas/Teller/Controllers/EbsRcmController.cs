using Acds.Core;
using Acds.Core.Web.Framework.Controllers;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services.EbsRcm;
using Microsoft.AspNetCore.Mvc;

namespace RevpayIbileMFB.Controllers
{
    //[Area("Teller")]
    //[Route("teller" + "/[controller]")]
    public class EbsRcmController : BaseController
    {
        private readonly IEbsRcmService _ebsRcmService;
        private readonly IEbsRcmIntServices _ebsRcmIntServices;

        public EbsRcmController ( IEbsRcmService ebsRcmService, IEbsRcmIntServices ebsRcmIntServices, IWebHelper webHelper ) : base(webHelper)
        {
            _ebsRcmService = ebsRcmService;
            _ebsRcmIntServices = ebsRcmIntServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetBillTypes ()
        {
            var billTypes = await _ebsRcmIntServices.GetAllBillTypes();
            return Ok(billTypes);
        }


        [HttpGet]

        public async Task<IActionResult> GetAgencyCodes ()
        {
            var agencyCodes = await _ebsRcmIntServices.GetAllAgencies();
            return Ok(agencyCodes);
        }
        [HttpGet]

        public async Task<IActionResult> SearchAgencyCodes ( string search )
        {
            var agencyCodes = await _ebsRcmIntServices.GetAllAgencies(search);
            return Ok(agencyCodes);
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueCodes ( string agencyCode )
        {
            var revenueCodes = await _ebsRcmService.GetRevenueCodes(agencyCode);
            return Ok(revenueCodes.ToList());
        }

        [HttpGet]
        public async Task<IActionResult> SearchRevenueCodes ( string agencyCode, string revenue )
        {
            var revenueCodes = await _ebsRcmIntServices.GetRevenuesByAgencyCode(agencyCode, revenue);
            return Ok(revenueCodes.ToList());
        }

        [HttpGet]
        public async Task<IActionResult> GetVerifyPayer ( [FromQuery] string number )
        {
            if (string.IsNullOrEmpty(number))
            {
                return BadRequest("Number parameter is required.");
            }
            var verifyPayer = await _ebsRcmService.ValidatePayerId(number);

            return Ok(verifyPayer);
        }
    }
}