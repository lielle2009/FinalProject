using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CommentsList : List<Comment>
    {
        public CommentsList() { }
        public CommentsList(IEnumerable<Comment> list) : base(list) { }
        public CommentsList(IEnumerable<BaseEntity> list) : base(list.Cast<Comment>().ToList()) { }

        public CommentsList GetVisible() => new CommentsList(this.Where(c => !c.IsHidden));
        public CommentsList GetQuestions() => new CommentsList(this.Where(c => c.IsQuestion));
        public CommentsList GetByDog(Dog dog) => new CommentsList(this.Where(c => c.Dog.Id == dog.Id));
    }
}
