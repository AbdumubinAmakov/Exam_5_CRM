using System;

namespace Domain.Entities;

public class Student
{
    public int id{get;set;}
    public string firstname{get;set;}=string.Empty;
    public string lastname{get;set;}=string.Empty;
    public string phone{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public DateTime CreatedDate{get;set;}

}
