using System;

namespace Domain.Entities;

public class Groupp
{
    public int id{get;set;}
    public string name{get;set;}=string.Empty;
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public DateTime CreatedDate{get;set;}
}
