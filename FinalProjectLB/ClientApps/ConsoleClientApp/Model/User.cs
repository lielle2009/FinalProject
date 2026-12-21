using System;

namespace Model
{
    public class User : BaseEntity
    {
        private string fname;
        private string lname;
        private string email;
        private string password;
        private string phone;
        private Role role;   // הכלה של אובייקט במקום מפתח זר
        private DateTime registerDate;
        public string Fname { get => fname; set => fname = value; }
        public string Lname { get => lname; set => lname = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public string Phone { get => phone; set => phone = value; }
        public Role Role { get => role; set => role = value; }
        public DateTime RegisterDate { get => registerDate; set => registerDate = value; }

        // מאפיינים חישוביים (ללא עמודה בטבלה)
        public string FullName => $"{Fname} {Lname}";
        public bool IsAdmin => Role != null && Role.Name == "Admin";
        public bool IsOrganization => Role != null && Role.Name == "Organization";
    }
}
