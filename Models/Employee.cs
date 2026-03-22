using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Token.Models;

[Index("EmployeeUserName", Name = "UQ__Employee__89DFCFF8941561BC", IsUnique = true)]
public partial class Employee
{
    [Key]
    public int Id { get; set; }

    public int? ManagerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Role { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EmployeeUserName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EmployeePassword { get; set; }

    [ForeignKey("ManagerId")]
    [InverseProperty("Employees")]
    public virtual Manager? Manager { get; set; }
}
