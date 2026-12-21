using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class SuccessStoriesList : List<SuccessStory>
    {
        public SuccessStoriesList() { }
        public SuccessStoriesList(IEnumerable<SuccessStory> list) : base(list) { }
        public SuccessStoriesList(IEnumerable<BaseEntity> list) : base(list.Cast<SuccessStory>().ToList()) { }

        public SuccessStoriesList GetApproved() => new SuccessStoriesList(this.Where(s => s.IsApproved));
    }
}
