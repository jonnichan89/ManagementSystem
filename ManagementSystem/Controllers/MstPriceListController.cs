using ManagementSystem.Common.Models;
using ManagementSystem.Common.Utilities;
using ManagementSystem.Data.Models;
using ManagementSystem.DataServices.Service;
using Microsoft.AspNetCore.Mvc;

namespace ManagementSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MstPriceListController : ControllerBase
    {
        private readonly ILogger<MstPriceListController> _logger;
        private readonly MstPriceListService _service;

        public MstPriceListController(ILogger<MstPriceListController> logger, MstPriceListService service)
        {
            _logger = logger;
            _service = service;
        }

        private ServiceActionResult Safe(Func<ServiceActionResult, ServiceActionResult> work)
        {
            var result = new ServiceActionResult();
            try
            {
                return work(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MstPriceList request failed.");
                result.ActionIsSuccess = false;
                result.ErrorMessage = ExceptionHelper.GetErrorMessage(ex, true);
                return result;
            }
        }

        [HttpGet]
        public ActionResult<ServiceActionResult> Get() => Ok(Safe(r =>
        {
            r.ActionResult = _service.GetMstPriceLists();
            r.ActionIsSuccess = true;
            return r;
        }));

        [HttpGet("{plId}")]
        public ActionResult<ServiceActionResult> Get([FromRoute] int plId) => Ok(Safe(r =>
        {
            r.ActionResult = _service.GetMstPriceListById(plId);
            r.ActionIsSuccess = r.ActionResult != null;
            return r;
        }));

        [HttpPost]
        public ActionResult<ServiceActionResult> Add([FromBody] MstPriceList model) => Ok(Safe(r =>
        {
            r.ModelValidations = _service.CanContinueAction(ServiceAction.Add, model);
            if (r.ModelValidations.Count == 0)
            {
                r.ActionResult = _service.CreateMstPriceList(model);
                r.ActionIsSuccess = (int)r.ActionResult > 0;
            }
            return r;
        }));

        [HttpPut("{plId}")]
        public ActionResult<ServiceActionResult> Update([FromRoute] int plId, [FromBody] MstPriceList model) => Ok(Safe(r =>
        {
            model.PLId = plId;
            r.ModelValidations = _service.CanContinueAction(ServiceAction.Update, model);
            if (r.ModelValidations.Count == 0)
            {
                r.ActionResult = _service.UpdateMstPriceList(model);
                r.ActionIsSuccess = (int)r.ActionResult > 0;
            }
            return r;
        }));

        [HttpDelete("{plId}")]
        public ActionResult<ServiceActionResult> Delete([FromRoute] int plId) => Ok(Safe(r =>
        {
            r.ModelValidations = _service.CanContinueAction(ServiceAction.Delete, new MstPriceList { PLId = plId });
            if (r.ModelValidations.Count == 0)
            {
                r.ActionResult = _service.DeleteMstPriceList(plId);
                r.ActionIsSuccess = (bool)r.ActionResult;
            }
            return r;
        }));
    }
}