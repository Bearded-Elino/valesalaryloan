using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Employer.Dtos.Responses
{
    public class CsvRowErrorDto
    {
        public int RowNumber { get; set; }
        public string Reason { get; set; }
    }
}
