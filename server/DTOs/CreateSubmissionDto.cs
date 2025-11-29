using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace server.DTOs
{
    public class CreateSubmissionDto
    {
        public string FormName { get; set; } = string.Empty;
        public Dictionary<string, object> FormData { get; set; } = new();
    }
}