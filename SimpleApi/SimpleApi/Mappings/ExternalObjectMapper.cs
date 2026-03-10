using SimpleApi.Entities;
using SimpleApi.Models;
using System.Text.Json;

namespace SimpleApi.Mappings
{
    public static class ExternalObjectMapper
    {
        public static ExternalObjectEntity ToEntity(this ExternalObjectDto dto)
        {
            return new ExternalObjectEntity
            {
                ExternalId = dto.Id,
                Name = dto.Name,
                DataJson = dto.Data is null ? null : JsonSerializer.Serialize(dto.Data)
            };
        }
    }
}
