using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Requirement
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        private Requirement() { }

        public Requirement(string title, string description)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
        }
        public Guid GetId() => Id;
        public string GetTitle() => Title;

        public void Update(string title, string description)
        {
            Title = title;
            Description = description;
        }
    }
}

