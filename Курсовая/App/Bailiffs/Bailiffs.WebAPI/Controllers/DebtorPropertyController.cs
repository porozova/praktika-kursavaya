using Microsoft.AspNetCore.Mvc;
using Bailiffs.Application.Services;
using Bailiffs.Application.DTO;
using Bailiffs.Application;

namespace Bailiffs.WebAPI
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebtorPropertyController : ControllerBase
    {
        private readonly IDebtorPropertyService _service;
        public DebtorPropertyController(IDebtorPropertyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            var result = data.Select(Mapper.MapToDto).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dp = await _service.GetByIdAsync(id);
            if (dp == null) return NotFound();
            var dto = Mapper.MapToDto(dp);
            return Ok(dto);
        }

        [HttpGet("search/{term}")]
        public async Task<IActionResult> Search(string term)
        {
            var data = await _service.SearchAsync(term);
            var result = data.Select(Mapper.MapToDto).ToList();
            return Ok(result);
        }

        [HttpGet("{id}/edit")]
        public async Task<IActionResult> GetByIdForEdit(int id)
        {
            var dp = await _service.GetByIdAsync(id);
            if (dp == null) return NotFound();
            return Ok(new DebtorPropertyEditDto
            {
                Id = dp.Id,
                DebtorId = dp.DebtorId,
                PropertyType = dp.PropertyType,
                Description = dp.Description,
                EstimatedValue = dp.EstimatedValue,
                IsArrested = dp.IsArrested
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DebtorPropertyCreateUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState });
            }

            try
            {
                var entity = Mapper.MapToEntity(dto);
                var created = await _service.CreateAsync(entity);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, Mapper.MapToDto(created));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Произошла ошибка при создании имущества должника", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DebtorPropertyCreateUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState });
            }

            try
            {
                var entity = Mapper.MapToEntity(dto);
                var updated = await _service.UpdateAsync(id, entity);
                if (updated == null) return NotFound();
                return Ok(Mapper.MapToDto(updated));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Произошла ошибка при обновлении имущества должника", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

