using Microsoft.EntityFrameworkCore;
using SimpleApi.Data;
using SimpleApi.Entities;
using SimpleApi.Mappings;
using SimpleApi.Models;
using System.Net;

namespace SimpleApi.Services
{
    public interface IExternalObjectsService
    {
        Task<IEnumerable<ExternalObjectDto>> GetAndSaveObjectsAsync();

        Task<IEnumerable<ExternalObjectDto>> GetObjectsAsync();
        Task<ExternalObjectDto> GetObjectAsync(string id);
        Task<ExternalObjectDto> CreateObjectAsync(ExternalObjectCreateDto dto);
        Task<ExternalObjectDto> UpdateObjectAsync(string id, ExternalObjectCreateDto dto);
        Task DeleteObjectAsync(string id);

        // Methods for database operations
        Task<IEnumerable<ExternalObjectDto>> GetObjectsFromDbAsync();
        Task<ExternalObjectDto> GetObjectFromDbAsync(string id);
        Task DeleteObjectFromDb(string id);
        Task<ExternalObjectDto> InsertObjectInDbAsync(ExternalObjectCreateDto dto);
        Task<ExternalObjectDto> UpdateObjectInDbAsync(string id, ExternalObjectCreateDto dto);
    }

    public class ExternalObjectsService : IExternalObjectsService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApplicationDbContext _dbContext;

        public ExternalObjectsService(HttpClient httpClient, IHttpClientFactory httpClientFactory, ApplicationDbContext dbContext)
        {
            _httpClient = httpClient;
            _httpClientFactory = httpClientFactory;
            _dbContext = dbContext;
        }

        private HttpClient Client => _httpClientFactory.CreateClient("ExternalObjectsClient");

        public async Task<IEnumerable<ExternalObjectDto>> GetAndSaveObjectsAsync()
        {
            var objects = await Client.GetFromJsonAsync<IEnumerable<ExternalObjectDto>>("objects")
                          ?? Enumerable.Empty<ExternalObjectDto>();

            foreach (var obj in objects)
            {
                // Проверяем, не сохранён ли уже объект
                var exists = await _dbContext.ExternalObjects
                    .AnyAsync(x => x.ExternalId == obj.Id);

                if (exists)
                    continue;

                _dbContext.ExternalObjects.Add(obj.ToEntity());
            }

            await _dbContext.SaveChangesAsync();
            return objects;
        }

        public async Task<IEnumerable<ExternalObjectDto>> GetObjectsAsync()
        {
            var result = await Client.GetFromJsonAsync<IEnumerable<ExternalObjectDto>>("objects");

            return result ?? Enumerable.Empty<ExternalObjectDto>();
        }

        public async Task<ExternalObjectDto> GetObjectAsync(string id)
        {
            var result = await _httpClient.GetFromJsonAsync<ExternalObjectDto>($"objects/{id}");
            if (result == null)
            {
                throw new KeyNotFoundException($"Object with ID {id} not found.");
            }
            return result;
        }

        public async Task<ExternalObjectDto> CreateObjectAsync(ExternalObjectCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("objects", dto);
            response.EnsureSuccessStatusCode(); // выбросит исключение, если 4xx / 5xx
            var createdObject = await response.Content.ReadFromJsonAsync<ExternalObjectDto>();
            if (createdObject == null)
            {
                throw new Exception("Failed to create object.");
            }
            return createdObject;
        }

        public async Task<ExternalObjectDto> UpdateObjectAsync(string id, ExternalObjectCreateDto dto)
        {
            var putResponse = await _httpClient.PutAsJsonAsync($"objects/{id}", dto);

            if (putResponse.StatusCode == HttpStatusCode.MethodNotAllowed)
            {
                var patchRequest = new HttpRequestMessage(HttpMethod.Patch, $"objects/{id}")
                {
                    Content = JsonContent.Create(dto)
                };

                var patchResponse = await _httpClient.SendAsync(patchRequest);
                patchResponse.EnsureSuccessStatusCode();

                return (await patchResponse.Content.ReadFromJsonAsync<ExternalObjectDto>())!;
            }

            putResponse.EnsureSuccessStatusCode();
            return (await putResponse.Content.ReadFromJsonAsync<ExternalObjectDto>())!;
        }

        public async Task DeleteObjectAsync(string id)
        {
            var response = await _httpClient.DeleteAsync($"objects/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<IEnumerable<ExternalObjectDto>> GetObjectsFromDbAsync()
        {
            var entities = await _dbContext.ExternalObjects.ToListAsync();
            return entities.Select(e => new ExternalObjectDto
            {
                Id = e.ExternalId,
                Name = e.Name,
                Data = string.IsNullOrEmpty(e.DataJson)
                    ? null
                    : System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(e.DataJson)
            });
        }

        public async Task<ExternalObjectDto> GetObjectFromDbAsync(string id)
        {
            var entity = await _dbContext.ExternalObjects.FirstOrDefaultAsync(x => x.ExternalId == id);
            if (entity == null)
                throw new KeyNotFoundException($"Object with ID {id} not found in database.");
            return new ExternalObjectDto
            {
                Id = entity.ExternalId,
                Name = entity.Name,
                Data = string.IsNullOrEmpty(entity.DataJson)
                    ? null
                    : System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(entity.DataJson)
            };
        }

        public async Task DeleteObjectFromDb(string id)
        {
            var entity = await _dbContext.ExternalObjects.FirstOrDefaultAsync(x => x.ExternalId == id);

            if (entity == null)
                throw new KeyNotFoundException($"Object with ID {id} not found in database.");

            _dbContext.ExternalObjects.Remove(entity);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<ExternalObjectDto> InsertObjectInDbAsync(ExternalObjectCreateDto dto)
        {
            var entity = new ExternalObjectEntity
            {
                ExternalId = Guid.NewGuid().ToString(),
                Name = dto.Name,
                DataJson = System.Text.Json.JsonSerializer.Serialize(dto.Data)
            };

            _dbContext.ExternalObjects.Add(entity);

            await _dbContext.SaveChangesAsync();

            return new ExternalObjectDto
            {
                Id = entity.ExternalId,
                Name = entity.Name,
                Data = dto.Data
            };
        }

        public async Task<ExternalObjectDto> UpdateObjectInDbAsync(string id, ExternalObjectCreateDto dto)
        {
            var entity = await _dbContext.ExternalObjects.FirstOrDefaultAsync(x => x.ExternalId == id);
            if (entity == null)
                throw new KeyNotFoundException($"Object with ID {id} not found in database.");
            entity.Name = dto.Name;
            entity.DataJson = System.Text.Json.JsonSerializer.Serialize(dto.Data);
            await _dbContext.SaveChangesAsync();
            return new ExternalObjectDto
            {
                Id = entity.ExternalId,
                Name = entity.Name,
                Data = dto.Data
            };
        }

    }
}
