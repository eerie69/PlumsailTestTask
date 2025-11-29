using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace server.Models
{
    public class FormSubmission
    {
        public Guid Id { get; set; }
        public string FormName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string FormDataJson { get; set; } = string.Empty; 
    }
}