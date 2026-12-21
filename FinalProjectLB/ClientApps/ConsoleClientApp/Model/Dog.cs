using System;

namespace Model
{
    public class Dog : BaseEntity
    {
        private string name;
        private Breed breed;
        private DateTime birthDate;
        private string gender;      // Male / Female
        private string size;        // Small / Medium / Large
        private string story;       // סיפור הרקע
        private bool isVaccinated;
        private bool isNeutered;
        private AdoptionStatus status;
        private Organization organization;
        private DateTime dateAdded;
        public string Name { get => name; set => name = value; }
        public Breed Breed { get => breed; set => breed = value; }
        public DateTime BirthDate { get => birthDate; set => birthDate = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Size { get => size; set => size = value; }
        public string Story { get => story; set => story = value; }
        public bool IsVaccinated { get => isVaccinated; set => isVaccinated = value; }
        public bool IsNeutered { get => isNeutered; set => isNeutered = value; }
        public AdoptionStatus Status { get => status; set => status = value; }
        public Organization Organization { get => organization; set => organization = value; }
        public DateTime DateAdded { get => dateAdded; set => dateAdded = value; }

        // מאפיינים חישוביים (ללא עמודה בטבלה)
        public int AgeInYears
        {
            get
            {
                int age = DateTime.Now.Year - BirthDate.Year;
                if (BirthDate.Date > DateTime.Now.AddYears(-age).Date) age--;
                return age;
            }
        }
        public string AgeText
        {
            get
            {
                int months = (DateTime.Now.Year - BirthDate.Year) * 12 + DateTime.Now.Month - BirthDate.Month;
                if (DateTime.Now.Day < BirthDate.Day) months--;
                if (months < 0) months = 0;
                return months < 12 ? months + " months" : AgeInYears + " years";
            }
        }
        public bool IsAvailable => Status != null && Status.Name == "Available";
    }
}
