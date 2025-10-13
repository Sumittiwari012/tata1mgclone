using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class UserRole : BaseEntity
    {
        public long UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public MUser MUser { get; set; }

        public long RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Utype Utype { get; set; }
    }
}
