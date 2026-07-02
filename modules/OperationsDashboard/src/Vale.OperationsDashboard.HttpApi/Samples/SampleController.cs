using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace Vale.OperationsDashboard.Samples;

[Area(OperationsDashboardRemoteServiceConsts.ModuleName)]
[RemoteService(Name = OperationsDashboardRemoteServiceConsts.RemoteServiceName)]
[Route("api/OperationsDashboard/sample")]
public class SampleController : OperationsDashboardController, ISampleAppService
{
    private readonly ISampleAppService _sampleAppService;

    public SampleController(ISampleAppService sampleAppService)
    {
        _sampleAppService = sampleAppService;
    }

    [HttpGet]
    public async Task<SampleDto> GetAsync()
    {
        return await _sampleAppService.GetAsync();
    }

    [HttpGet]
    [Route("authorized")]
    [Authorize]
    public async Task<SampleDto> GetAuthorizedAsync()
    {
        return await _sampleAppService.GetAsync();
    }
}
