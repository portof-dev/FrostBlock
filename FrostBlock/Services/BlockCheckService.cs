using FrostBlock.Data;
using Microsoft.EntityFrameworkCore;




namespace FrostBlock.Services;

public class BlockCheckService
{
    private readonly AppDbContext _context;

    public BlockCheckService(AppDbContext context)
    {
        _context = context;
    }


    //!! METODO que verifica se um site/app esta bloqueado AGORA
    public async Task <bool> IsTargetBlockedAsync(string target)
    {
        //? Buscar o item bloqueado pelo alvo [Ex: "instagram"]
        var blockedItem = await _context.BlockedItems.FirstOrDefaultAsync(i => i.Target.ToLower() == target.ToLower() && i.IsActive);


        //*** se o item não existe ou não esta ativo, não está bloqueado
        if (blockedItem == null)
        {
            return false;
        }


        //?? Verificar se há alguma sessão de foco ativa no momento para este usuario

        var now = DateTime.UtcNow;
        var activeFocusSession = await _context.FocusSessions.FirstOrDefaultAsync(s => s.UserId == blockedItem.UserId && s.StartTime <= now && s.EndTime >= now);

        //?? se houver uma sessão de foco ativa, o site está bloqueado!!
        if (activeFocusSession != null)
        {
            return true;
        }
            

        // FUTURAMENTE IMPLEMENTAR OS HORARIOS Checados AGENDADOS 


        return false;

    }
}

