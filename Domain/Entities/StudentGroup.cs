using System;

namespace Domain.Entities;

public class StudentGroup
{
    public int id{get;set;}
    public int studentid{get;set;}
    public int groupid{get;set;}
    public DateTime JoinedDate {get;set;}
}
