using MedicineApi.Models;
using MedicineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicineApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _service;
        private readonly ILogger<MedicineController> _logger;

        public MedicineController(IMedicineService service, ILogger<MedicineController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var medicines = _service.GetAllMedicines();
            return Ok(medicines);
        }

        [HttpGet("{name}")]
        public IActionResult GetByName(string name)
        {
            var medicine = _service.GetMedicineByName(name);
            if (medicine == null)
            {
                _logger.LogWarning($"Medicine not found: {name}");
                return NotFound();
            }
            return Ok(medicine);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Medicine medicine)
        {
            _service.AddMedicine(medicine);
            return CreatedAtAction(nameof(GetByName), new { name = medicine.FullName }, medicine);
        }

        [HttpPut]
        public IActionResult Update([FromBody] Medicine medicine)
        {
            _service.UpdateMedicine(medicine);
            return NoContent();
        }

        [HttpDelete("{name}")]
        public IActionResult Delete(string name)
        {
            _service.DeleteMedicine(name);
            return NoContent();
        }
    }
}
