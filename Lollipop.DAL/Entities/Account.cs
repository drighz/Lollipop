using System;
using System.Collections.Generic;
using System.Text;

namespace Lollipop.DAL.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public int SiteRoleId { get; set; }

        public required SiteRole SiteRole { get; set; }
        public required UserProfile UserProfile { get; set; }
    }
}
