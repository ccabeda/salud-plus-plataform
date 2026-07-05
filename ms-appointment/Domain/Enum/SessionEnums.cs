using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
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
