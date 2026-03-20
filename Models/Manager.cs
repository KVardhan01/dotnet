using System;
using System.Collections.Generic;

namespace Token.Models;

public partial class Manager
{
    public int Id { get; set; }

    public string ManagerName { get; set; } = null!;

    public string ManagerUserName { get; set; } = null!;

    public string ManagerPassword { get; set; } = null!;

    public string Department { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
