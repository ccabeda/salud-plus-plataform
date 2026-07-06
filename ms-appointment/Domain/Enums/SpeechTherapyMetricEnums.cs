namespace Domain.Enums
{
    public static class SpeechTherapyMetricEnums
    {
        public enum Fluency { 
            Normal,
            MildDisfluency,
            Stuttering,
            Repetitive
        }

        public enum VocalPitch {
            Normal,
            HighPitched,
            LowPitched,
            Monotone,
            Fluctuating
        }

        public enum SpeechRate {
            Normal,
            Tachylalia,
            Bradylalia,
            Asshythmic
        }

        public enum AuditoryComprehension {
            SevereImpairment,
            ModerateImpairment,
            MildImpairment,
            Preserved
        }
    }
}
