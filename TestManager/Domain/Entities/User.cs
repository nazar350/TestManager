using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class User
    {
        private Guid Id { get; set; }
        private string Name { get; set; }
        private UserRole Role { get; set; }
    }
}
