using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class mcutrack:BaseEntity
    {
        public DateTime Created { get; set; }

        public DateTime? Updated { get; set; }

        public long Createdby { get; set; }

        public long Updatedby { get; set; }

        public string ColumnName { get; set; } = string.Empty;

        public long PdtId { get; set; }

        [ForeignKey(nameof(PdtId))]
        public product product { get; set; }

    }
}
