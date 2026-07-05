using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public static class OccupationalTherapyMetricEnums
    {
        public enum MotorSkills {
            Nonfunctional,
            Semifunctional,
            Functional
        }

        public enum CognitiveProcess {
            Altered,
            Preserved
        }
        public enum Orientation {
            Disoriented,
            Oriented
        }
    }
}
