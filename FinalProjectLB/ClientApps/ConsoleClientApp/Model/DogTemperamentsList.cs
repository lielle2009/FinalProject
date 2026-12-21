using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class DogTemperamentsList : List<DogTemperament>
    {
        public DogTemperamentsList() { }
        public DogTemperamentsList(IEnumerable<DogTemperament> list) : base(list) { }
        public DogTemperamentsList(IEnumerable<BaseEntity> list) : base(list.Cast<DogTemperament>().ToList()) { }

        public DogTemperamentsList GetByDog(Dog dog) =>
            new DogTemperamentsList(this.Where(dt => dt.Dog.Id == dog.Id));
    }
}
