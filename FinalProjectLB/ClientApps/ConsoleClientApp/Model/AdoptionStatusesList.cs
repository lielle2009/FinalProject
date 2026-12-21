using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class AdoptionStatusesList : List<AdoptionStatus>
    {
        public AdoptionStatusesList() { }
        public AdoptionStatusesList(IEnumerable<AdoptionStatus> list) : base(list) { }
        public AdoptionStatusesList(IEnumerable<BaseEntity> list) : base(list.Cast<AdoptionStatus>().ToList()) { }
    }
}
