using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : BaseEntity
    {
        private string username;
        private string passwordHash;
        private Role role;   
        private Person person; 
        private bool isActive = true;

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string PasswordHash
        {
            get { return passwordHash; }
            set { passwordHash = value; }
        }

        public Role Role
        {
            get { return role; }
            set { role = value; }
        }

        public Person Person
        {
            get { return person; }
            set { person = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        public User() { }
    }
}

