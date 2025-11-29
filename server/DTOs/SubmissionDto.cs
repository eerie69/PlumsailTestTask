using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace server.DTOs
{
    public class SubmissionDto
    {
        public Guid Id { get; set; }
        public string FormName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public Dictionary<string, object> FormData { get; set; } = new();
    }
}