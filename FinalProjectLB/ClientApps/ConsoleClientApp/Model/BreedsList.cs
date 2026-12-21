using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class BreedsList : List<Breed>
    {
        public BreedsList() { }
        public BreedsList(IEnumerable<Breed> list) : base(list) { }
        public BreedsList(IEnumerable<BaseEntity> list) : base(list.Cast<Breed>().ToList()) { }
    }
}
