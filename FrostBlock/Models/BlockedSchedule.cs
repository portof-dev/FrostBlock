namespace FrostBlock.Models;


public class BlockedSchedule
{
    public int Id {get;set;}
    public int BlockedItemId {get;set;}
    public int DayOfWeek {get;set;}
    public TimeOnly StartTime {get;set;} // ** GUARDA O HORARIO EM ESPECIFICO
    public TimeOnly Endtime {get;set;}

    public bool IsEnabled {get;set;}
}