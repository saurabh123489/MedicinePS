using MedicineApi.Models;
using MedicineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicineApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaleRecordController : ControllerBase
    {
        private readonly ISaleRecordService _service;
        private readonly ILogger<SaleRecordController> _logger;

        public SaleRecordController(ISaleRecordService service, ILogger<SaleRecordController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var records = _service.GetAllSaleRecords();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var record = _service.GetSaleRecordById(id);
            if (record == null)
            {
                _logger.LogWarning($"Sale record not found: {id}");
                return NotFound();
            }
            return Ok(record);
        }

        [HttpPost]
        public IActionResult Add([FromBody] SaleRecord saleRecord)
        {
            _service.AddSaleRecord(saleRecord);
            return CreatedAtAction(nameof(GetById), new { id = saleRecord.Id }, saleRecord);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _service.DeleteSaleRecord(id);
            return NoContent();
        }
    }
}
