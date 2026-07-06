namespace Domain.Enums
{
    public static class KinesiologyMetricEnums
    {
        public enum Gait {
            NonFunctional,
            Spastic,
            Limping,
            WalkerAssisted,
            CaneAssisted,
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
            TimedUpAndGo,
            SixMinutesWalkTest,
            DynamicGaitIndex,
            BergBalanceScale,
        }
    }
}
