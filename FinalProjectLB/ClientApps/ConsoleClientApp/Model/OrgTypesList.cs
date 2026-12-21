using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class OrgTypesList : List<OrgType>
    {
        public OrgTypesList() { }
        public OrgTypesList(IEnumerable<OrgType> list) : base(list) { }
        public OrgTypesList(IEnumerable<BaseEntity> list) : base(list.Cast<OrgType>().ToList()) { }
    }
}
