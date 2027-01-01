using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using FluentValidation.Results;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        [NonAction]
        public ModelStateDictionary ToModelState(ValidationResult result)
        {
            var modelStateDictionary = new ModelStateDictionary();
            foreach (var error in result.Errors)
                modelStateDictionary.AddModelError(error.PropertyName, error.ErrorMessage);

            return modelStateDictionary;
        }
    }
}