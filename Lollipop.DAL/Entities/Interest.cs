using System;
using System.Collections.Generic;
using System.Text;

namespace Lollipop.DAL.Entities
{
    public class Interest
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int UserProfileId { get; set; }

        // Navigation Property for the Many-to-1 relationship
        public ICollection<UserProfile> UserProfile { get; set; } = null!;
    }
}
