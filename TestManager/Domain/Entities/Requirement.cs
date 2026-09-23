using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Requirement
    {
        private Guid Id { get; set; }
        private string Title { get; set; }
        private string Description { get; set; }

        public Guid GetId() => Id;
        public string GetTitle() => Title;
    }
}
