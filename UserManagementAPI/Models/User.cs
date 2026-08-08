using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int ID {get; set;}
        public string Name {get; set;}
        public string Email {get; set;}
        
        public static List<User> SampleUsers = new()
        {
            new User {ID=1, Name="alice", Email="alice@a.com"},
            new User {ID=2, Name="bob", Email="bob@b.org"},
            new User {ID=3, Name="carmen", Email="carmen@c.edu"}
        };

        public override string ToString()
        {
            return $"{ID}: {Name}, {Email}";
        }
    }
}