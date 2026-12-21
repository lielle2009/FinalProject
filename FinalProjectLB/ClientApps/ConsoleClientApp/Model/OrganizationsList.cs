using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class OrganizationsList : List<Organization>
    {
        public OrganizationsList() { }
        public OrganizationsList(IEnumerable<Organization> list) : base(list) { }
        public OrganizationsList(IEnumerable<BaseEntity> list) : base(list.Cast<Organization>().ToList()) { }

        public OrganizationsList GetApproved() => new OrganizationsList(this.Where(o => o.IsApproved));
        public OrganizationsList GetPending() => new OrganizationsList(this.Where(o => !o.IsApproved));
        public OrganizationsList GetByType(OrgType type) => new OrganizationsList(this.Where(o => o.OrgType.Id == type.Id));
    }
}
