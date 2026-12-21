using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class DogPhotosList : List<DogPhoto>
    {
        public DogPhotosList() { }
        public DogPhotosList(IEnumerable<DogPhoto> list) : base(list) { }
        public DogPhotosList(IEnumerable<BaseEntity> list) : base(list.Cast<DogPhoto>().ToList()) { }

        public DogPhoto GetMain() => this.FirstOrDefault(p => p.IsMain) ?? this.FirstOrDefault();
    }
}
