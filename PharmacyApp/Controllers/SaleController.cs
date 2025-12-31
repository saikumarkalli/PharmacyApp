using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Services.SaleService;

namespace PharmacyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _service;
        public SaleController(ISaleService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Sell(int medicineId, int quantity)
        {
            _service.RecordSale(medicineId, quantity);
            return Ok("Sale recorded");
        }

        [HttpGet]
        public IActionResult GetSales()
        {
            return Ok(_service.GetSales());
        }
    }
}
