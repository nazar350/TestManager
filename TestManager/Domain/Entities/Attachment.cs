using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Attachment
    {
        public Guid Id { get; private set; }
        public AttachmentType Type { get; set; }
        public string Data { get; set; } = string.Empty;
        public Guid DefectId { get; private set; }

        private Attachment() { }

        public Attachment(AttachmentType type, string data)
        {
            Id = Guid.NewGuid();
            Type = type;
            Data = data;
        }
    }
}
