using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public static class SpeechTherapyMetricEnums
    {
        public enum Fluency { 
            Normal,
            MildDisfluency, //disfluencia leve
            Stuttering, //tartamudez
            Repetitive //Repetitivo
        }

        public enum VocalPitch { //tono vocal
            Normal,
            HighPitched, //Agudo
            LowPitched, //grave
            Monotone, //monotono
            Fluctuating //fluctuante
        }

        public enum SpeechRate { //ritmo
            Normal,
            Tachylalia, //habla rapida
            Bradylalia, //habla lenta
            Asshythmic //Arritmico
        }

        public enum AuditoryComprehencion {
            SevereImpairment, //alteracion severa
            ModerateImpairment, //alteracion moderada
            MildImpairment, //alteracion leve
            Preserved
        }
    }
}
