namespace Model
{
    // טבלת קישור: כלב <-> תכונת אופי
    public class DogTemperament : BaseEntity
    {
        private Dog dog;
        private Temperament temperament;
        public Dog Dog { get => dog; set => dog = value; }
        public Temperament Temperament { get => temperament; set => temperament = value; }
    }
}
