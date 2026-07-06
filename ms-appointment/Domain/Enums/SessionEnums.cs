namespace Domain.Enums
{
    public static class SessionEnums
    {
        public enum Result {
            Failure,
            Continue,
            Success
        }
        public enum GeneralEvolution {
            Worsens, 
            Stable,
            Improves
        }
        public enum Disciplines
        {
            Kinesiology,
            OccupationalTherapy,
            SpeechTherapy,
            Psychology,
        }
    }
}
