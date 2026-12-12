
using FrostBlock.Data;
using FrostBlock.DTOs;
using FrostBlock.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FrostBlock.Controllers;





[ApiController]
[Route("api/[controller]")]
public class BlockedItemsController : ControllerBase
{
    private readonly AppDbContext _context;


    //? Injeção de Dependencia o .NET nos entrega  o contexto do banco automaticamente aqui

    public BlockedItemsController(AppDbContext context)
    {
        _context = context;
    }



    //** GET: LISTAR TODOS OS ITENS BLOQUEADOS
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _context.BlockedItems.ToListAsync();
        return Ok(items);
    }
    //** POST: Cadastrar Um novo item para Bloqueio
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BlockedItemCreateDto dto)
    {
        //Validação Simples
        if (string.IsNullOrWhiteSpace(dto.Target))
        {
            return BadRequest (new { message = "O alvo (Target) não pode ser vazio."});
        }

        //? EVITA Cadastar o mesmo site duas vezes 
        var jaExiste = await _context.BlockedItems.AnyAsync(i => i.Target.ToLower() == dto.Target.ToLower());
        if (jaExiste)
        {
            return Conflict(new {message = "Este item já está Cadastrado."});
        }


        var blockedItem = new BlockedItem
        {
            Target = dto.Target,
            Type = dto.Type,
            IsActive = true,
            UserId = 1 // login fixado no 1 até ter login 
        };

        _context.BlockedItems.Add(blockedItem);
        await _context.SaveChangesAsync();


        return CreatedAtAction(nameof(GetAll), new { id =  blockedItem.Id}, blockedItem);
    }
}

