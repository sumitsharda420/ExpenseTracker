using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Core.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public int UserId { get; set; }
    public User User { get; set; } = default!;
}
