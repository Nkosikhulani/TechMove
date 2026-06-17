using Microsoft.AspNetCore.Mvc;
using TechMove.Models;
using TechMove.Services;

[ApiController]
[Route("api/[controller]")]
public class ServiceRequestApiController : ControllerBase
{
    private readonly IServiceRequestService _service;

    public ServiceRequestApiController(IServiceRequestService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ServiceRequestCreateModel model)
    {
        // Your logic here
        return Ok(new { message = "Request created successfully" });
    }
}