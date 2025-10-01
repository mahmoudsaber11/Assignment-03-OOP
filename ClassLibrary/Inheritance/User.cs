using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Inheritance
{
    public class User
    {
        public int ID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public Guid? SecurityStamp { get; set; }

        public UserDTO ToDTO()
        {
            return new UserDTO { ID = this.ID, FullName = this.FullName, Email = this.Email, };
        }

        public class UserDTO
        {
            public int ID { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }

            public User ToUser()
            {
                return new User { ID = this.ID, Email = this.Email, FullName = this.FullName , Password =null , SecurityStamp = null };
            }
        }
    }
}
