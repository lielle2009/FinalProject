using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }
        public UsersList(IEnumerable<User> list) : base(list) { }
        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }

        public User GetByEmail(string email) => this.FirstOrDefault(u => u.Email == email);
        public UsersList GetByRole(Role role) => new UsersList(this.Where(u => u.Role.Id == role.Id));
    }
}
