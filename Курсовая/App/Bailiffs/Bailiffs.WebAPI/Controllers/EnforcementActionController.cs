using Microsoft.AspNetCore.Mvc;
using Bailiffs.Application.Services;
using Bailiffs.Application.DTO;
using Bailiffs.Application;

namespace Bailiffs.WebAPI
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnforcementActionController : ControllerBase
    {
        private readonly IEnforcementActionService _service;
        public EnforcementActionController(IEnforcementActionService service)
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
            var ea = await _service.GetByIdAsync(id);
            if (ea == null) return NotFound();
            var dto = Mapper.MapToDto(ea);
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
            var ea = await _service.GetByIdAsync(id);
            if (ea == null) return NotFound();
            return Ok(new EnforcementActionEditDto
            {
                Id = ea.Id,
                CaseId = ea.CaseId,
                ActionDate = ea.ActionDate,
                ActionType = ea.ActionType,
                Description = ea.Description,
                Result = ea.Result
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EnforcementActionCreateUpdateDto dto)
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
                return StatusCode(500, new { message = "Произошла ошибка при создании исполнительного действия", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EnforcementActionCreateUpdateDto dto)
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
                return StatusCode(500, new { message = "Произошла ошибка при обновлении исполнительного действия", error = ex.Message });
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

