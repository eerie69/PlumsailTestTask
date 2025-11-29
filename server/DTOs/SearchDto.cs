using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace server.DTOs
{
    public class SearchDto
    {
        public string? FormName { get; set; }
        public string? SearchTerm { get; set; }
    }
}