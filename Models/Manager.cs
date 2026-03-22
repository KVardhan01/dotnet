using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Token.Models;

[Table("Manager")]
[Index("ManagerUserName", Name = "UQ__Manager__93B337624F9CDC83", IsUnique = true)]
public partial class Manager
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string ManagerName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ManagerUserName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ManagerPassword { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Department { get; set; } = null!;

    [InverseProperty("Manager")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
