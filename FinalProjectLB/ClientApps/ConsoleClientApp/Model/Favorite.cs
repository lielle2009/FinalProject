using System;

namespace Model
{
    public class Favorite : BaseEntity
    {
        private User user;
        private Dog dog;
        private DateTime addedDate;
        public User User { get => user; set => user = value; }
        public Dog Dog { get => dog; set => dog = value; }
        public DateTime AddedDate { get => addedDate; set => addedDate = value; }
    }
}
