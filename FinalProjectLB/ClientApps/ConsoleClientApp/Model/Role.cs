using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Role : BaseEntity
    {
        private string roleName;

        public string RoleName
        {
            get { return roleName; }
            set { roleName = value; }
        }

        public Role() { }
    }
}
