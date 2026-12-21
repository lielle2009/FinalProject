using System;

namespace Model
{
    // תגובה או שאלה על כלב
    public class Comment : BaseEntity
    {
        private User user;
        private Dog dog;
        private string content;
        private DateTime commentDate;
        private bool isQuestion;
        private bool isHidden;   // הוסתרה ע"י מנהל המערכת
        public User User { get => user; set => user = value; }
        public Dog Dog { get => dog; set => dog = value; }
        public string Content { get => content; set => content = value; }
        public DateTime CommentDate { get => commentDate; set => commentDate = value; }
        public bool IsQuestion { get => isQuestion; set => isQuestion = value; }
        public bool IsHidden { get => isHidden; set => isHidden = value; }
    }
}
