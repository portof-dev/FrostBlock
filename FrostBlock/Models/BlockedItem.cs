namespace FrostBlock.Models;
public class BlockedItem
{

    public int Id{get;set;}
    public int UserId{get;set;}
    public string Target{get;set;} = string.Empty;
    public string Type {get;set;} = string.Empty;

    public bool IsActive {get;set;}

}