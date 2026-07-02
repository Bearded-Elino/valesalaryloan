using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Employer.Dtos.Responses
{
    public class CsvUploadResultDto
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<CsvRowErrorDto> Errors { get; set; } = new();
    }
}
