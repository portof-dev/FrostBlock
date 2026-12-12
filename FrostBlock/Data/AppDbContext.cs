using Microsoft.EntityFrameworkCore;
using FrostBlock.Models;



namespace FrostBlock.Data;

public class AppDbContext : DbContext
{
   public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)

    {  
    } 
    //!! MAPEA AS ENTIDADES para Virarem tabela no banco de dados
    public DbSet<User> Users {get;set;}
    public DbSet<BlockedItem> BlockedItems {get;set;}
    public DbSet<FocusSession> FocusSessions {get;set;}

    public DbSet<BlockedSchedule> BlockedSchedules {get;set;}
}
