using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Common;
using Vale.Employer.Dtos.Requests;
using Vale.Employer.Dtos.Responses;
using Vale.Employer.Interfaces;
using Volo.Abp.AspNetCore.Mvc;


namespace Vale.Employer.Controllers.Employers
{
    [Route("api/employer")]
    [ApiController]
    public class EmployersController : AbpController
    {
        private readonly IEmployerAppService _employerAppService;

        public EmployersController(IEmployerAppService employerAppService)
        {
            _employerAppService = employerAppService;
        }

        [HttpPost("portal/register")]
        [Authorize]
        public async Task<SResponse<PortalAccountResponseDto>> CreatePortalAccountAsync(
            [FromBody] CreatePortalAccountDto input)
        {
            var result = await _employerAppService.CreatePortalAccountAsync(input);
            return SResponse<PortalAccountResponseDto>.Succeed("Portal account created successfully", result);
        }
    }
}