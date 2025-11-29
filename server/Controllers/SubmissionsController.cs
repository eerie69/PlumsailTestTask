using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using server.DTOs;
using server.Interfaces;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _submissionService;

        public SubmissionsController(ISubmissionService submissionService)
        {
            _submissionService = submissionService;
        }

        [HttpPost]
        public async Task<ActionResult<SubmissionDto>> CreateSubmission([FromBody] CreateSubmissionDto createDto)
        {
            try
            {
                var submission = await _submissionService.CreateAsync(createDto);
                return Ok(submission);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating submission: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<SubmissionDto>>> GetAllSubmissions()
        {
            try
            {
                var submissions = await _submissionService.GetAllAsync();
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving submissions: {ex.Message}");
            }
        }

        [HttpPost("search")]
        public async Task<ActionResult<List<SubmissionDto>>> SearchSubmissions([FromBody] SearchDto searchDto)
        {
            try
            {
                var results = await _submissionService.SearchAsync(searchDto);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error searching submissions: {ex.Message}");
            }
        }
    }
}