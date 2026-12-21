using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class FavoritesList : List<Favorite>
    {
        public FavoritesList() { }
        public FavoritesList(IEnumerable<Favorite> list) : base(list) { }
        public FavoritesList(IEnumerable<BaseEntity> list) : base(list.Cast<Favorite>().ToList()) { }

        public FavoritesList GetByUser(User user) => new FavoritesList(this.Where(f => f.User.Id == user.Id));
        public bool Contains(User user, Dog dog) => this.Any(f => f.User.Id == user.Id && f.Dog.Id == dog.Id);
    }
}
