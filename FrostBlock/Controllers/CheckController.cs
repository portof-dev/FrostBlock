
using FrostBlock.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrostBlock.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CheckController : ControllerBase
{   
    
    private readonly BlockCheckService _blockCheckService;


    // Injeção de dependecia o .Net entrega o serviço pronto aqui
    public CheckController(BlockCheckService blockCheckService)
    {
        _blockCheckService = blockCheckService;
    }


    //?? GET: /api/check?target=instagram.com
    [HttpGet]
    public async Task<IActionResult> CheckSite ([FromQuery] string target)
    {
        if (string.IsNullOrWhiteSpace(target))
        {
            return BadRequest(new { message = "Informe o parâmetro 'target' na URL."});
        }

        bool isBlocked =  await _blockCheckService.IsTargetBlockedAsync(target);

        return Ok(new
        {
            target = target,
            isBlocked = isBlocked,
            checkedAt = DateTime.UtcNow
        });
    }

}

