using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Common;
using Vale.Employer.Dtos.Requests;
using Vale.Employer.Dtos.Responses;

namespace Vale.Employer.Interfaces
{
    public interface IEmployerAppService
    {
        Task<PortalAccountResponseDto> CreatePortalAccountAsync(CreatePortalAccountDto input);
    }
}
