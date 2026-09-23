using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Attachment
    {
        private Guid Id { get; set; }
        private AttachmentType Type { get; set; }
        private string Data { get; set; }

        public Attachment(AttachmentType type, string data)
        {
            Id = Guid.NewGuid();
            Type = type;
            Data = data;
        }
    }
}
