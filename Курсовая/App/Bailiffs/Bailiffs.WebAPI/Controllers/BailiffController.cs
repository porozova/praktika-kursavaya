using Microsoft.AspNetCore.Mvc;
using Bailiffs.Application.Services;
using Bailiffs.Application.DTO;
using Bailiffs.Application;

namespace Bailiffs.WebAPI
{
    [ApiController]
    [Route("api/[controller]")]
    public class BailiffController : ControllerBase
    {
        private readonly IBailiffService _service;
        public BailiffController(IBailiffService service)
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
            var b = await _service.GetByIdAsync(id);
            if (b == null) return NotFound();
            var dto = Mapper.MapToDto(b);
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
            var b = await _service.GetByIdAsync(id);
            if (b == null) return NotFound();
            return Ok(new BailiffEditDto
            {
                Id = b.Id,
                Name = b.Name,
                Rank = b.Rank,
                Department = b.Department,
                IsActive = b.IsActive
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BailiffCreateUpdateDto dto)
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
                return StatusCode(500, new { message = "Произошла ошибка при создании судебного пристава", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BailiffCreateUpdateDto dto)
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
                return StatusCode(500, new { message = "Произошла ошибка при обновлении судебного пристава", error = ex.Message });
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

