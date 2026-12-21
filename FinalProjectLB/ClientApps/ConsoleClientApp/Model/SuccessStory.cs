using System;

namespace Model
{
    public class SuccessStory : BaseEntity
    {
        private User user;
        private Dog dog;
        private string title;
        private string content;
        private DateTime storyDate;
        private bool isApproved;   // אישור מנהל המערכת לפני פרסום
        public User User { get => user; set => user = value; }
        public Dog Dog { get => dog; set => dog = value; }
        public string Title { get => title; set => title = value; }
        public string Content { get => content; set => content = value; }
        public DateTime StoryDate { get => storyDate; set => storyDate = value; }
        public bool IsApproved { get => isApproved; set => isApproved = value; }
    }
}
