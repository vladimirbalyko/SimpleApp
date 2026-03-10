using Microsoft.AspNetCore.Mvc;
using SimpleApi.Models;
using SimpleApi.Services;

namespace SimpleApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/external-objects")]
    [ApiVersion("1.0")]
    public class ExternalObjectsController : Controller
    {
        private readonly IExternalObjectsService _service;

        public ExternalObjectsController(IExternalObjectsService service)
        {
            _service = service;
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync()
        {
            var result = await _service.GetAndSaveObjectsAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var objects = await _service.GetObjectsAsync();
            return Ok(objects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                var obj = await _service.GetObjectAsync(id);
                return Ok(obj);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ExternalObjectCreateDto dto)
        {
            var created = await _service.CreateObjectAsync(dto);

            return Ok(created);
            // return CreatedAtAction(nameof(Post), created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] ExternalObjectCreateDto dto)
        {
            var updated = await _service.UpdateObjectAsync(id, dto);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _service.DeleteObjectAsync(id);
                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("db")]
        public async Task<IActionResult> GetFromDb()
        {
            var objects = await _service.GetObjectsFromDbAsync();
            return Ok(objects);
        }

        [HttpGet("db/{id}")]
        public async Task<IActionResult> GetFromDbById(string id)
        {
            var objects = await _service.GetObjectFromDbAsync(id);
            return Ok(objects);
        }

        [HttpDelete("db/{id}")]
        public async Task<IActionResult> DeleteFromDb(string id)
        {
            try
            {
                await _service.DeleteObjectFromDb(id);
                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("db")]
        public async Task<IActionResult> InsertToDb([FromBody] ExternalObjectCreateDto dto)
        {
            var created = await _service.InsertObjectInDbAsync(dto);

            return Ok(created);
            // return CreatedAtAction(nameof(Post), created);
        }

        [HttpPut("db/{id}")]
        public async Task<IActionResult> UpdateInDb(string id, [FromBody] ExternalObjectCreateDto dto)
        {
            var updated = await _service.UpdateObjectInDbAsync(id, dto);
            return Ok(updated);
        }
    }
}
