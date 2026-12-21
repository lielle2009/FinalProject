using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class TemperamentsList : List<Temperament>
    {
        public TemperamentsList() { }
        public TemperamentsList(IEnumerable<Temperament> list) : base(list) { }
        public TemperamentsList(IEnumerable<BaseEntity> list) : base(list.Cast<Temperament>().ToList()) { }
    }
}
