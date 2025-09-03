using BusinessLogic.PersonService.CompositePersonService;
using Microsoft.AspNetCore.Mvc;

namespace IdealRatingTaskTry.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _PersonService;
        public PersonController(IPersonService personService)
        {
            _PersonService = personService;
        }
        [HttpGet]
        [Route("GetPersonData")]
        public async Task<IActionResult> GetPersonData(string ? PersonName ,string ?Country)
        {
            var Res =  await _PersonService.ReadData(PersonName, Country);
            return Ok(Res);
        }
    }
}
