namespace FrostBlock.DTOs;

public class BlockedItemCreateDto
{
    public string Target {get;set;}  = string.Empty; //** APP em especifico "instagram"
    public string Type {get;set;} = string.Empty; //** "Website" ou APP para bloquear    
}