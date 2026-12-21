using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class InterestFormsList : List<InterestForm>
    {
        public InterestFormsList() { }
        public InterestFormsList(IEnumerable<InterestForm> list) : base(list) { }
        public InterestFormsList(IEnumerable<BaseEntity> list) : base(list.Cast<InterestForm>().ToList()) { }

        public InterestFormsList GetByDog(Dog dog) => new InterestFormsList(this.Where(f => f.Dog.Id == dog.Id));
        public InterestFormsList GetByUser(User user) => new InterestFormsList(this.Where(f => f.User.Id == user.Id));
        public InterestFormsList GetByStatus(InterestStatus status) => new InterestFormsList(this.Where(f => f.Status.Id == status.Id));
    }
}
