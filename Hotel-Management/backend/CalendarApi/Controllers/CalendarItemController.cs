using Microsoft.AspNetCore.Mvc;
using Backend.Services;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/calendaritem")]
    public sealed class CalendarItemController : ControllerBase
    {
        private readonly CalendarItemService _service;

        public CalendarItemController(CalendarItemService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("LoadSampleData")]
        public IActionResult LoadSampleData()
        {
            _service.LoadSampleData();
            return Ok();
        }

        [HttpPost]
        [Route("AddBooking")]
        public IActionResult AddBooking(string Guest, DateTime AStart, DateTime AEnd, string AStatus)
        {
            _service.AddBooking(Guest, AStart, AEnd, AStatus);
            return Ok();
        }

        [HttpPost]
        [Route("DeleteBooking")]
        public IActionResult DeleteBooking(int Index)
        {
            _service.DeleteBooking(Index);
            return Ok();
        }

        [HttpPost]
        [Route("GetItems")]
        public IActionResult GetItems()
        {
            var result = _service.GetItems();
            return Ok(result);
        }

    }
}
