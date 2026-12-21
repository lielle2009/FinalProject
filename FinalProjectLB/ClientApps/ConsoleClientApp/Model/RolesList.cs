using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class RolesList : List<Role>
    {
        public RolesList() { }
        public RolesList(IEnumerable<Role> list) : base(list) { }
        public RolesList(IEnumerable<BaseEntity> list) : base(list.Cast<Role>().ToList()) { }
    }
}
