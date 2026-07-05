using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agenda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfessionalId = table.Column<int>(type: "int", nullable: false),
                    StartHour = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndHour = table.Column<TimeOnly>(type: "time", nullable: false),
                    WeekDay = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agenda", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    ProfessionalId = table.Column<int>(type: "int", nullable: false),
                    StartAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Asistence = table.Column<bool>(type: "bit", nullable: false),
                    PatientLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Free = table.Column<bool>(type: "bit", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsSpecialAppointment = table.Column<bool>(type: "bit", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Checked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Session",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    AppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Observations = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    GeneralEvolution = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Discipline = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MotivationalMessage = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Session", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Session_Appointment_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttachedFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Bytes = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttachedFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttachedFiles_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KinesiologyMetric",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PainScale = table.Column<int>(type: "int", nullable: false),
                    RangeOfMotion = table.Column<double>(type: "float", nullable: false),
                    MuscleStrength = table.Column<int>(type: "int", nullable: false),
                    Gait = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Edema = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FunctionalTest = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FunctionalTestResult = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KinesiologyMetric", x => x.Id);
                    table.CheckConstraint("CK_Kinesiology_Motion", "[RangeOfMotion] >= 0 AND [RangeOfMotion] <= 100");
                    table.CheckConstraint("CK_Kinesiology_Pain", "[PainScale] >= 1 AND [PainScale] <= 10");
                    table.CheckConstraint("CK_Kinesiology_Strength", "[MuscleStrength] >= 1 AND [MuscleStrength] <= 5");
                    table.ForeignKey(
                        name: "FK_KinesiologyMetric_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OccupationalTherapyMetric",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IndependenceScale = table.Column<int>(type: "int", nullable: false),
                    FineMotorSkills = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GrossMotorSkills = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Orientation = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Attention = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Memory = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationalTherapyMetric", x => x.Id);
                    table.CheckConstraint("CK_Occupational_Independence", "[IndependenceScale] >= 1 AND [IndependenceScale] <= 10");
                    table.ForeignKey(
                        name: "FK_OccupationalTherapyMetric_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PsychologyMetric",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoodScale = table.Column<int>(type: "int", nullable: false),
                    AnxietyLevel = table.Column<int>(type: "int", nullable: false),
                    TaskCompletion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PsychologyMetric", x => x.Id);
                    table.CheckConstraint("CK_Psychology_Anxyety", "[AnxietyLevel] >= 1 AND [AnxietyLevel] <= 10");
                    table.CheckConstraint("CK_Psychology_Mood", "[MoodScale] >= 1 AND [MoodScale] <= 10");
                    table.ForeignKey(
                        name: "FK_PsychologyMetric_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpeechTherapyMetric",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpeechIntelligibility = table.Column<double>(type: "float", nullable: false),
                    Fluency = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    VocalPitch = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SpeechRate = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    AuditoryComprehencion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeechTherapyMetric", x => x.Id);
                    table.CheckConstraint("CK_Speech_Intelligibility", "[SpeechIntelligibility] >= 0 AND [SpeechIntelligibility] <= 100");
                    table.ForeignKey(
                        name: "FK_SpeechTherapyMetric_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Agenda",
                columns: new[] { "Id", "EndHour", "ProfessionalId", "StartHour", "WeekDay" },
                values: new object[,]
                {
                    { 1, new TimeOnly(16, 0, 0), 1, new TimeOnly(8, 0, 0), "Monday" },
                    { 2, new TimeOnly(22, 0, 0), 1, new TimeOnly(17, 0, 0), "Friday" },
                    { 3, new TimeOnly(16, 0, 0), 2, new TimeOnly(8, 0, 0), "Thursday" },
                    { 4, new TimeOnly(22, 0, 0), 2, new TimeOnly(17, 0, 0), "Thursday" },
                    { 5, new TimeOnly(22, 0, 0), 3, new TimeOnly(17, 0, 0), "Wednesday" },
                    { 6, new TimeOnly(16, 0, 0), 3, new TimeOnly(8, 0, 0), "Friday" },
                    { 7, new TimeOnly(22, 0, 0), 4, new TimeOnly(17, 0, 0), "Monday" },
                    { 8, new TimeOnly(16, 0, 0), 4, new TimeOnly(8, 0, 0), "Wednesday" },
                    { 1009, new TimeOnly(13, 0, 0), 5, new TimeOnly(9, 0, 0), "Monday" },
                    { 1010, new TimeOnly(13, 0, 0), 5, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1011, new TimeOnly(13, 0, 0), 5, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1012, new TimeOnly(13, 0, 0), 5, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1013, new TimeOnly(13, 0, 0), 5, new TimeOnly(9, 0, 0), "Friday" },
                    { 1014, new TimeOnly(13, 0, 0), 6, new TimeOnly(9, 0, 0), "Monday" },
                    { 1015, new TimeOnly(13, 0, 0), 6, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1016, new TimeOnly(13, 0, 0), 6, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1017, new TimeOnly(13, 0, 0), 6, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1018, new TimeOnly(13, 0, 0), 6, new TimeOnly(9, 0, 0), "Friday" },
                    { 1019, new TimeOnly(13, 0, 0), 7, new TimeOnly(9, 0, 0), "Monday" },
                    { 1020, new TimeOnly(13, 0, 0), 7, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1021, new TimeOnly(13, 0, 0), 7, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1022, new TimeOnly(13, 0, 0), 7, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1023, new TimeOnly(13, 0, 0), 7, new TimeOnly(9, 0, 0), "Friday" },
                    { 1024, new TimeOnly(13, 0, 0), 8, new TimeOnly(9, 0, 0), "Monday" },
                    { 1025, new TimeOnly(13, 0, 0), 8, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1026, new TimeOnly(13, 0, 0), 8, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1027, new TimeOnly(13, 0, 0), 8, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1028, new TimeOnly(13, 0, 0), 8, new TimeOnly(9, 0, 0), "Friday" },
                    { 1029, new TimeOnly(13, 0, 0), 9, new TimeOnly(9, 0, 0), "Monday" },
                    { 1030, new TimeOnly(13, 0, 0), 9, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1031, new TimeOnly(13, 0, 0), 9, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1032, new TimeOnly(13, 0, 0), 9, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1033, new TimeOnly(13, 0, 0), 9, new TimeOnly(9, 0, 0), "Friday" },
                    { 1034, new TimeOnly(13, 0, 0), 10, new TimeOnly(9, 0, 0), "Monday" },
                    { 1035, new TimeOnly(13, 0, 0), 10, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1036, new TimeOnly(13, 0, 0), 10, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1037, new TimeOnly(13, 0, 0), 10, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1038, new TimeOnly(13, 0, 0), 10, new TimeOnly(9, 0, 0), "Friday" },
                    { 1039, new TimeOnly(13, 0, 0), 11, new TimeOnly(9, 0, 0), "Monday" },
                    { 1040, new TimeOnly(13, 0, 0), 11, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1041, new TimeOnly(13, 0, 0), 11, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1042, new TimeOnly(13, 0, 0), 11, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1043, new TimeOnly(13, 0, 0), 11, new TimeOnly(9, 0, 0), "Friday" },
                    { 1044, new TimeOnly(13, 0, 0), 12, new TimeOnly(9, 0, 0), "Monday" },
                    { 1045, new TimeOnly(13, 0, 0), 12, new TimeOnly(9, 0, 0), "Tuesday" },
                    { 1046, new TimeOnly(13, 0, 0), 12, new TimeOnly(9, 0, 0), "Wednesday" },
                    { 1047, new TimeOnly(13, 0, 0), 12, new TimeOnly(9, 0, 0), "Thursday" },
                    { 1048, new TimeOnly(13, 0, 0), 12, new TimeOnly(9, 0, 0), "Friday" }
                });

            migrationBuilder.InsertData(
                table: "Appointment",
                columns: new[] { "Id", "Asistence", "Checked", "EndAt", "Free", "IsPaid", "IsSpecialAppointment", "PaidAt", "PatientId", "PatientLevel", "ProfessionalId", "Reason", "StartAt" },
                values: new object[,]
                {
                    { new Guid("00000001-0000-0000-0000-000000000001"), true, true, new DateTime(2026, 4, 6, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 4, 6, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000002"), true, true, new DateTime(2026, 4, 13, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 4, 13, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000003"), true, true, new DateTime(2026, 4, 20, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 4, 20, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000004"), true, true, new DateTime(2026, 4, 27, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 4, 27, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000005"), true, true, new DateTime(2026, 5, 4, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 5, 4, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000006"), true, true, new DateTime(2026, 5, 11, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 5, 11, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000007"), true, true, new DateTime(2026, 6, 19, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 19, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000008"), true, true, new DateTime(2026, 7, 3, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 7, 3, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000009"), true, true, new DateTime(2026, 6, 19, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 6, 19, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000010"), true, true, new DateTime(2026, 6, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 6, 19, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000011"), true, true, new DateTime(2026, 6, 19, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 19, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000012"), true, true, new DateTime(2026, 6, 22, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 22, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000013"), true, true, new DateTime(2026, 6, 22, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 22, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000014"), true, true, new DateTime(2026, 6, 22, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 22, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000015"), true, true, new DateTime(2026, 6, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 22, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000016"), true, true, new DateTime(2026, 6, 24, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 24, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000017"), true, true, new DateTime(2026, 6, 24, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 24, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000018"), true, true, new DateTime(2026, 6, 24, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 6, 24, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000019"), true, true, new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 6, 24, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000020"), true, true, new DateTime(2026, 6, 25, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 6, 25, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000021"), true, true, new DateTime(2026, 6, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 6, 25, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000022"), true, true, new DateTime(2026, 6, 25, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 6, 25, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000023"), true, true, new DateTime(2026, 6, 25, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 6, 25, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000024"), true, true, new DateTime(2026, 6, 29, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 29, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000025"), true, true, new DateTime(2026, 6, 29, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 1, "", new DateTime(2026, 6, 29, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000026"), true, true, new DateTime(2026, 6, 29, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 29, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000027"), true, true, new DateTime(2026, 6, 29, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 6, 29, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000028"), true, true, new DateTime(2026, 7, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 7, 1, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000029"), true, true, new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 4, "", new DateTime(2026, 7, 1, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000030"), true, true, new DateTime(2026, 7, 1, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 7, 1, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000031"), true, true, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 7, 1, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000032"), true, true, new DateTime(2026, 7, 2, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 7, 2, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000033"), true, true, new DateTime(2026, 7, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 7, 2, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000034"), true, true, new DateTime(2026, 7, 2, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 7, 2, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000035"), true, true, new DateTime(2026, 7, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 2, "", new DateTime(2026, 7, 2, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000036"), true, true, new DateTime(2026, 7, 3, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 1, "Bronze", 3, "", new DateTime(2026, 7, 3, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000001-0000-0000-0000-000000000037"), false, true, new DateTime(2026, 7, 3, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 7, 3, 17, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000001"), true, true, new DateTime(2026, 4, 9, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 4, 9, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000002"), true, true, new DateTime(2026, 4, 16, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 4, 16, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000003"), true, true, new DateTime(2026, 4, 23, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 4, 23, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000004"), true, true, new DateTime(2026, 4, 30, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 4, 30, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000005"), true, true, new DateTime(2026, 5, 7, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 5, 7, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000006"), true, true, new DateTime(2026, 5, 14, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 5, 14, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000007"), true, true, new DateTime(2026, 6, 18, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 6, 18, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000008"), true, true, new DateTime(2026, 7, 2, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 7, 2, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000009"), true, true, new DateTime(2026, 6, 19, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 6, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000010"), true, true, new DateTime(2026, 6, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 6, 19, 17, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000011"), true, true, new DateTime(2026, 6, 22, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 6, 22, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000012"), true, true, new DateTime(2026, 6, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 6, 22, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000013"), true, true, new DateTime(2026, 6, 22, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 22, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000014"), true, true, new DateTime(2026, 6, 22, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 22, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000015"), true, true, new DateTime(2026, 6, 24, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 24, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000016"), true, true, new DateTime(2026, 6, 24, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 24, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000017"), true, true, new DateTime(2026, 6, 24, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000018"), true, true, new DateTime(2026, 6, 24, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 6, 24, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000019"), true, true, new DateTime(2026, 6, 25, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 6, 25, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000020"), true, true, new DateTime(2026, 6, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 6, 25, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000021"), true, true, new DateTime(2026, 6, 25, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 6, 25, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000022"), true, true, new DateTime(2026, 6, 25, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 6, 25, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000023"), true, true, new DateTime(2026, 6, 29, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 6, 29, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000024"), true, true, new DateTime(2026, 6, 29, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 6, 29, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000025"), true, true, new DateTime(2026, 6, 29, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 29, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000026"), true, true, new DateTime(2026, 6, 29, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 6, 29, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000027"), true, true, new DateTime(2026, 7, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000028"), true, true, new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 4, "", new DateTime(2026, 7, 1, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000029"), true, true, new DateTime(2026, 7, 1, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000030"), true, true, new DateTime(2026, 7, 1, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 7, 1, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000031"), true, true, new DateTime(2026, 7, 2, 9, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 7, 2, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000032"), true, true, new DateTime(2026, 7, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 7, 2, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000033"), true, true, new DateTime(2026, 7, 2, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 7, 2, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000034"), true, true, new DateTime(2026, 7, 2, 19, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 2, "", new DateTime(2026, 7, 2, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000035"), true, true, new DateTime(2026, 7, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Silver", 3, "", new DateTime(2026, 7, 3, 8, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000036"), false, true, new DateTime(2026, 7, 3, 18, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Silver", 1, "", new DateTime(2026, 7, 3, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000037"), false, true, new DateTime(2026, 7, 10, 8, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 3, "", new DateTime(2026, 7, 10, 8, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("00000002-0000-0000-0000-000000000038"), false, true, new DateTime(2026, 7, 10, 17, 30, 0, 0, DateTimeKind.Unspecified), false, false, false, null, 2, "Bronze", 1, "", new DateTime(2026, 7, 10, 17, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Session",
                columns: new[] { "Id", "AppointmentId", "Discipline", "GeneralEvolution", "MotivationalMessage", "Observations", "Result" },
                values: new object[,]
                {
                    { new Guid("a0000001-0000-0000-0000-000000000001"), new Guid("00000001-0000-0000-0000-000000000001"), "Kinesiology", "Improves", true, "Buena respuesta al tratamiento inicial.", "Continue" },
                    { new Guid("a0000001-0000-0000-0000-000000000002"), new Guid("00000001-0000-0000-0000-000000000002"), "Kinesiology", "Improves", true, "Continúa mejorando el rango de movimiento.", "Continue" },
                    { new Guid("a0000001-0000-0000-0000-000000000003"), new Guid("00000001-0000-0000-0000-000000000003"), "Kinesiology", "Stable", true, "Evolucion estable, mantiene logros.", "Continue" },
                    { new Guid("a0000001-0000-0000-0000-000000000004"), new Guid("00000001-0000-0000-0000-000000000004"), "Kinesiology", "Worsens", false, "Leve regresion, posible sobrecarga muscular.", "Continue" },
                    { new Guid("a0000001-0000-0000-0000-000000000005"), new Guid("00000001-0000-0000-0000-000000000005"), "Kinesiology", "Improves", true, "Recuperacion notoria tras ajuste de carga.", "Continue" },
                    { new Guid("a0000001-0000-0000-0000-000000000006"), new Guid("00000001-0000-0000-0000-000000000006"), "Kinesiology", "Stable", true, "Paciente estabilizado, objetivos encaminados.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000001"), new Guid("00000002-0000-0000-0000-000000000001"), "OccupationalTherapy", "Improves", true, "Mejora en actividades de vida diaria.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000002"), new Guid("00000002-0000-0000-0000-000000000002"), "OccupationalTherapy", "Improves", true, "Progreso en motricidad fina.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000003"), new Guid("00000002-0000-0000-0000-000000000003"), "OccupationalTherapy", "Stable", true, "Mantenimiento de habilidades adquiridas.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000004"), new Guid("00000002-0000-0000-0000-000000000004"), "OccupationalTherapy", "Worsens", true, "Dificultad aumentada en tareas cognitivas.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000005"), new Guid("00000002-0000-0000-0000-000000000005"), "OccupationalTherapy", "Improves", false, "Retoma la mejora tras refuerzo de estrategias.", "Continue" },
                    { new Guid("a0000002-0000-0000-0000-000000000006"), new Guid("00000002-0000-0000-0000-000000000006"), "OccupationalTherapy", "Stable", true, "Independencia funcional consolidada.", "Continue" }
                });

            migrationBuilder.InsertData(
                table: "KinesiologyMetric",
                columns: new[] { "Id", "Edema", "FunctionalTest", "FunctionalTestResult", "Gait", "MuscleStrength", "PainScale", "RangeOfMotion", "SessionId" },
                values: new object[,]
                {
                    { new Guid("b0000001-0000-0000-0000-000000000001"), "Grade3", "TimedUpAndGo", "28 segundos", "NonFunctional", 2, 8, 40.0, new Guid("a0000001-0000-0000-0000-000000000001") },
                    { new Guid("b0000001-0000-0000-0000-000000000002"), "Grade2", "TimedUpAndGo", "22 segundos", "WalkerAssisted", 3, 6, 55.0, new Guid("a0000001-0000-0000-0000-000000000002") },
                    { new Guid("b0000001-0000-0000-0000-000000000003"), "Grade2", "SixMinutesWalkTest", "180 metros", "WalkerAssisted", 3, 5, 60.0, new Guid("a0000001-0000-0000-0000-000000000003") },
                    { new Guid("b0000001-0000-0000-0000-000000000004"), "Grade3", "SixMinutesWalkTest", "140 metros", "Limping", 2, 7, 50.0, new Guid("a0000001-0000-0000-0000-000000000004") },
                    { new Guid("b0000001-0000-0000-0000-000000000005"), "Grade1", "BergBalanceScale", "42/56 puntos", "CaneAssisted", 4, 4, 70.0, new Guid("a0000001-0000-0000-0000-000000000005") },
                    { new Guid("b0000001-0000-0000-0000-000000000006"), "None", "BergBalanceScale", "48/56 puntos", "CaneAssisted", 4, 3, 75.0, new Guid("a0000001-0000-0000-0000-000000000006") }
                });

            migrationBuilder.InsertData(
                table: "OccupationalTherapyMetric",
                columns: new[] { "Id", "Attention", "FineMotorSkills", "GrossMotorSkills", "IndependenceScale", "Memory", "Orientation", "SessionId" },
                values: new object[,]
                {
                    { new Guid("b0000002-0000-0000-0000-000000000001"), "Altered", "Nonfunctional", "Semifunctional", 3, "Altered", "Disoriented", new Guid("a0000002-0000-0000-0000-000000000001") },
                    { new Guid("b0000002-0000-0000-0000-000000000002"), "Altered", "Semifunctional", "Semifunctional", 5, "Altered", "Oriented", new Guid("a0000002-0000-0000-0000-000000000002") },
                    { new Guid("b0000002-0000-0000-0000-000000000003"), "Preserved", "Semifunctional", "Functional", 5, "Altered", "Oriented", new Guid("a0000002-0000-0000-0000-000000000003") },
                    { new Guid("b0000002-0000-0000-0000-000000000004"), "Altered", "Nonfunctional", "Semifunctional", 3, "Altered", "Disoriented", new Guid("a0000002-0000-0000-0000-000000000004") },
                    { new Guid("b0000002-0000-0000-0000-000000000005"), "Preserved", "Functional", "Functional", 7, "Preserved", "Oriented", new Guid("a0000002-0000-0000-0000-000000000005") },
                    { new Guid("b0000002-0000-0000-0000-000000000006"), "Preserved", "Functional", "Functional", 8, "Preserved", "Oriented", new Guid("a0000002-0000-0000-0000-000000000006") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agenda_ProfessionalId",
                table: "Agenda",
                column: "ProfessionalId");

            migrationBuilder.CreateIndex(
                name: "IX_Agenda_WeekDay",
                table: "Agenda",
                column: "WeekDay");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_PatientId",
                table: "Appointment",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_PatientId_ProfessionalId",
                table: "Appointment",
                columns: new[] { "PatientId", "ProfessionalId" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_ProfessionalId",
                table: "Appointment",
                column: "ProfessionalId");

            migrationBuilder.CreateIndex(
                name: "IX_AttachedFiles_SessionId",
                table: "AttachedFiles",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_KinesiologyMetric_SessionId",
                table: "KinesiologyMetric",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OccupationalTherapyMetric_SessionId",
                table: "OccupationalTherapyMetric",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PsychologyMetric_SessionId",
                table: "PsychologyMetric",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Session_AppointmentId",
                table: "Session",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpeechTherapyMetric_SessionId",
                table: "SpeechTherapyMetric",
                column: "SessionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agenda");

            migrationBuilder.DropTable(
                name: "AttachedFiles");

            migrationBuilder.DropTable(
                name: "KinesiologyMetric");

            migrationBuilder.DropTable(
                name: "OccupationalTherapyMetric");

            migrationBuilder.DropTable(
                name: "PsychologyMetric");

            migrationBuilder.DropTable(
                name: "SpeechTherapyMetric");

            migrationBuilder.DropTable(
                name: "Session");

            migrationBuilder.DropTable(
                name: "Appointment");
        }
    }
}
