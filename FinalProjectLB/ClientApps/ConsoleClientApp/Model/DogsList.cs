using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class DogsList : List<Dog>
    {
        public DogsList() { }
        public DogsList(IEnumerable<Dog> list) : base(list) { }
        public DogsList(IEnumerable<BaseEntity> list) : base(list.Cast<Dog>().ToList()) { }

        public DogsList GetAvailable() => new DogsList(this.Where(d => d.IsAvailable));
        public DogsList GetByBreed(Breed breed) => new DogsList(this.Where(d => d.Breed.Id == breed.Id));
        public DogsList GetBySize(string size) => new DogsList(this.Where(d => d.Size == size));
        public DogsList GetByGender(string gender) => new DogsList(this.Where(d => d.Gender == gender));
        public DogsList GetByOrganization(Organization org) => new DogsList(this.Where(d => d.Organization.Id == org.Id));
        public DogsList OrderByAge() => new DogsList(this.OrderByDescending(d => d.BirthDate));   // הצעירים קודם
    }
}
