using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public static class KinesiologyMetricEnums
    {
        public enum Gait { //Marcha / caminata
            NonFunctional,
            Spastic, //epastica
            Limping, //cojeante 
            WalkerAssisted, //asistida con andador 
            CaneAssisted, //asistida con baston 
            Independent
        }

        public enum Edema {
            Grade4,
            Grade3,
            Grade2,
            Grade1,
            None
        }

        public enum FunctionalTests {
            TimedUpAndGo, //Temporizado arriba y abajo
            SixMinutesWalkTest, //Test 6 min de caminata
            DynamicGaitIndex, //Indice de marcha dinamica
            BergBalanceScale, //Escala de equilibrio de Berg
        }
    }
}
