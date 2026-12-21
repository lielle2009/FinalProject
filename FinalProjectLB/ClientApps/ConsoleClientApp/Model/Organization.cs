namespace Model
{
    // עמותה / כלבייה עירונית / בית אומנה
    public class Organization : BaseEntity
    {
        private string name;
        private OrgType orgType;
        private string phone;
        private string email;
        private string city;
        private string address;
        private bool isApproved;   // אישור מנהל המערכת
        private User manager;      // המשתמש שמנהל את הארגון
        public string Name { get => name; set => name = value; }
        public OrgType OrgType { get => orgType; set => orgType = value; }
        public string Phone { get => phone; set => phone = value; }
        public string Email { get => email; set => email = value; }
        public string City { get => city; set => city = value; }
        public string Address { get => address; set => address = value; }
        public bool IsApproved { get => isApproved; set => isApproved = value; }
        public User Manager { get => manager; set => manager = value; }
    }
}
