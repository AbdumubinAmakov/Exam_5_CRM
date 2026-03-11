using System;

namespace Domain.Entities;

public class TimeTable
{
    public int id{get;set;}
    public int dayOfWeek{get;set;}
    public DateTime fromTime{get;set;}
    public DateTime toTime{get;set;}
    public DateTime createdDate{get;set;}
    public DateTime updatedDate{get;set;}
    public int groupid{get;set;}


}
