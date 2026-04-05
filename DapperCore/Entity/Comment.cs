using System;
using System.Collections.Generic;
using System.Text;

namespace EFP48.DapperCore.Entity
{
    public class Comment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PostId { get; set; }
        public string Comment_Text { get; set; }
        public int Like_Ammount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
     }
}
