using System;
using System.Collections.Generic;
using System.Text;

namespace Lollipop.DAL.Entities
{
    public class SiteRole
    {
        public int Id { get; set; }
        public required string Rolename { get; set; }
        public required string Description { get; set; }


        public ICollection<Account> Accounts { get; set; } = null!;
    }
}
