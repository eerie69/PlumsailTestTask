using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using server.DTOs;
using server.Interfaces;
using server.Models;

namespace server.Services
{
    public class InMemorySubmissionService : ISubmissionService
    {
        private readonly List<FormSubmission> _submissions = new();
        
        public Task<SubmissionDto> CreateAsync(CreateSubmissionDto createDto)
        {
            var entity = new FormSubmission
            {
                Id = Guid.NewGuid(),
                FormName = createDto.FormName,
                SubmittedAt = DateTime.UtcNow,
                FormDataJson = JsonSerializer.Serialize(createDto.FormData)
            };
            
            _submissions.Add(entity);
            
            var dto = new SubmissionDto
            {
                Id = entity.Id,
                FormName = entity.FormName,
                SubmittedAt = entity.SubmittedAt,
                FormData = createDto.FormData
            };
            
            return Task.FromResult(dto);
        }
        
        public Task<List<SubmissionDto>> GetAllAsync()
        {
            var dtos = _submissions.Select(entity => new SubmissionDto
            {
                Id = entity.Id,
                FormName = entity.FormName,
                SubmittedAt = entity.SubmittedAt,
                FormData = JsonSerializer.Deserialize<Dictionary<string, object>>(entity.FormDataJson) ?? new()
            }).ToList();
            
            return Task.FromResult(dtos);
        }
        
        public Task<List<SubmissionDto>> SearchAsync(SearchDto searchDto)
        {
            var results = _submissions
                .Where(entity => 
                    (string.IsNullOrEmpty(searchDto.FormName) || 
                     entity.FormName.Contains(searchDto.FormName)) &&
                    (string.IsNullOrEmpty(searchDto.SearchTerm) ||
                     entity.FormDataJson.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase))
                )
                .Select(entity => new SubmissionDto
                {
                    Id = entity.Id,
                    FormName = entity.FormName,
                    SubmittedAt = entity.SubmittedAt,
                    FormData = JsonSerializer.Deserialize<Dictionary<string, object>>(entity.FormDataJson) ?? new()
                }).ToList();
            
            return Task.FromResult(results);
        }
    }
}