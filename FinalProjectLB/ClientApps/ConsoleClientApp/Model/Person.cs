using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class Person : BaseEntity
    {
        private string firstName;
        private string lastName;
        private City city; 
        private string phone;
        private DateTime birthday = new DateTime(2000, 1, 1);
        private DateTime createAt = DateTime.Now;
        private string photoFileName = "DefaultImg.png";
        private string street;
        private int houseNumber;
        private string zipCode;

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public City City
        { get; set; }
        public string Phone
        { get; set; }
        public DateTime Birthday
        { get; set; }
        public DateTime CreateAt
        { get; set; }
        public string PhotoFileName
        { get; set; }

        public string Street
        { get; set; }

        public int HouseNumber
        { get; set; }

        public string ZipCode
        { get; set; }
        // --- שדות מחושבים (אינם קיימים כעמודות במסד הנתונים) ---

        // שדה מחושב: שם מלא של האדם
        public string FullName
        {
            get { return $"{FirstName} {LastName}".Trim(); }
        }

        // שדה מחושב: חישוב גיל מדויק לפי תאריך הלידה והתאריך הנוכחי
        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }

        // שדה מחושב: כתובת מגורים מלאה
        public string FullAddress
        {
            get
            {
                string cityStr = City != null ? City.CityName : "";
                string zipStr = !string.IsNullOrEmpty(ZipCode) ? $", מיקוד {ZipCode}" : "";
                return $"{Street} {HouseNumber}, {cityStr}{zipStr}".Trim();
            }
        }
    }
}
   
