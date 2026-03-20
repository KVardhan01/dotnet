using System;
using System.Collections.Generic;

namespace Token.Models;

public partial class Employee
{
    public int Id { get; set; }

    public int? ManagerId { get; set; }

    public string? Role { get; set; }

    public string? EmployeeUserName { get; set; }

    public string? EmployeePassword { get; set; }

    public virtual Manager? Manager { get; set; }
}
