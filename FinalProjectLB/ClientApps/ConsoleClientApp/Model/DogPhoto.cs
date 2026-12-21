namespace Model
{
    public class DogPhoto : BaseEntity
    {
        private Dog dog;
        private string url;
        private bool isMain;
        public Dog Dog { get => dog; set => dog = value; }
        public string Url { get => url; set => url = value; }
        public bool IsMain { get => isMain; set => isMain = value; }
    }
}
