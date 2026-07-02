using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vale.Employer.Enums;

namespace Vale.Employer.Dtos.Responses
{
    public class PortalAccountResponseDto
    {
        public Guid CompanyId { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        public List<string> CompanyDomains { get; set; } = new();
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Industry Industry { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public CompanySize CompanySize { get; set; }

        public List<string> Branches { get; set; } = new();

        public string Status { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;

        public string? CreatedByName { get; set; }
        public string? ReviewedByName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
