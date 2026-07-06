using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Persistence.Seeds;

public static class OccupationalTherapyMetricSeedData
{
    public static readonly OccupationalTherapyMetric[] Items =
    [
new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000001"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000001"), 
                    IndependenceScale = 3, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Nonfunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Disoriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000002"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000002"), 
                    IndependenceScale = 5, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000003"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000003"), 
                    IndependenceScale = 5, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional,
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000004"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000004"), 
                    IndependenceScale = 3, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Nonfunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Disoriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000005"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000005"), 
                    IndependenceScale = 7, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000006"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000006"), 
                    IndependenceScale = 8, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented,
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved }
    ];
}
