using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Models;
using PharmacyApp.Services.MedicineService;

namespace PharmacyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var medicines = _medicineService.GetAll();

            return Ok(medicines);
        }

        [HttpGet("getById")]
        public IActionResult Get([FromQuery] int id)
        {
            var medicine = _medicineService.GetById(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return Ok(medicine);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string query)
        {
            var results = _medicineService.SearchByName(query);
            return Ok(results);
        }

        [HttpPost]
        public IActionResult Add([FromBody] MedicineModel medicine)
        {
            _medicineService.Add(medicine);
            return Ok();
        }
    }
}
