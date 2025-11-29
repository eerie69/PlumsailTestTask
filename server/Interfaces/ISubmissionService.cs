using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using server.DTOs;

namespace server.Interfaces
{
    public interface ISubmissionService
    {
        Task<SubmissionDto> CreateAsync(CreateSubmissionDto createDto);
        Task<List<SubmissionDto>> GetAllAsync();
        Task<List<SubmissionDto>> SearchAsync(SearchDto searchDto);
    }
}