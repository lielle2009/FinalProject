using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class InterestStatusesList : List<InterestStatus>
    {
        public InterestStatusesList() { }
        public InterestStatusesList(IEnumerable<InterestStatus> list) : base(list) { }
        public InterestStatusesList(IEnumerable<BaseEntity> list) : base(list.Cast<InterestStatus>().ToList()) { }
    }
}
