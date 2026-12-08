namespace FrostBlock.Models;

public class FocusSession
{
    
    public int Id {get;set;}
    public int UserId {get;set;}
    public DateTime StartTime{get;set;}
    public DateTime EndTime{get;set;}
    public bool IsStrick{get;set;}
    public string Status{get;set;} = string.Empty;
}