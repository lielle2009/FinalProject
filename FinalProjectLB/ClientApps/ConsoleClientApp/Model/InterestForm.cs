using System;

namespace Model
{
    // טופס התעניינות ראשוני באימוץ כלב
    public class InterestForm : BaseEntity
    {
        private User user;
        private Dog dog;
        private DateTime formDate;
        private string message;
        private string phone;
        private bool hasExperience;   // ניסיון קודם עם כלבים
        private bool hasOtherPets;
        private InterestStatus status;
        public User User { get => user; set => user = value; }
        public Dog Dog { get => dog; set => dog = value; }
        public DateTime FormDate { get => formDate; set => formDate = value; }
        public string Message { get => message; set => message = value; }
        public string Phone { get => phone; set => phone = value; }
        public bool HasExperience { get => hasExperience; set => hasExperience = value; }
        public bool HasOtherPets { get => hasOtherPets; set => hasOtherPets = value; }
        public InterestStatus Status { get => status; set => status = value; }
    }
}
