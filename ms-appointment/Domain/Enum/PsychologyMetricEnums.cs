using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public static class PsychologyMetricEnums
    {
        public enum TaskCompletion { 
            None, //0%
            Few, //20%
            Some, //50%
            Most, //80%
            All, //100%
        }
    }
}
