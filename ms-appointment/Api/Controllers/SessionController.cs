using Application.Interfaces.IHandler;
using Application.Interfaces.IService;
using Application.UseCases.AuditLogs.Commands;
using Application.UseCases.Sessions.Commands;




using Azure.Core;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Api.WebRequestDto;
using System.Text.Json;

namespace Api.Controllers
{
    [Route("api/v1/clinics/{clinicId:int}")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ICreateKinesiologySessionHandler _createKinesiologySessionHandler;
        private readonly ICreateOccupationalSessionHandler _createOccupationalSessionHandler;
        private readonly ICreateSpeechSessionHandler _createSpeechSessionHandler;
        private readonly ICreatePsychologySessionHandler _createPsychologySessionHandler;
        private readonly IGetSessionAndMetricsToChartHandler _getSessionAndMetricsToChartHandler;
        private readonly IGetAttachedFilesBySessionIdHandler _getAttachedFilesBySessionIdHandler;

        public SessionController(
            ICreateKinesiologySessionHandler createKinesiologySessionHandler,
            ICreateOccupationalSessionHandler createOccupationalSessionHandler,
            ICreateSpeechSessionHandler createSpeechSessionHandler,
            ICreatePsychologySessionHandler createPsychologySessionHandler,
            IGetSessionAndMetricsToChartHandler getSessionAndMetricsToChartHandler,
            IGetAttachedFilesBySessionIdHandler getAttachedFilesBySessionIdHandler)
        {
            _createKinesiologySessionHandler = createKinesiologySessionHandler;
            _createOccupationalSessionHandler = createOccupationalSessionHandler;
            _createSpeechSessionHandler = createSpeechSessionHandler;
            _createPsychologySessionHandler = createPsychologySessionHandler;
            _getSessionAndMetricsToChartHandler = getSessionAndMetricsToChartHandler;
            _getAttachedFilesBySessionIdHandler = getAttachedFilesBySessionIdHandler;
        }

        [HttpPost("appointments/{appointmentId}/sessions/kinesiology")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> CreateKinesiologySession(Guid appointmentId, [FromForm] CreateKinesiologySessionWebRequest request, CancellationToken ct = default)
        {
            string rawToken = HttpContext.Request.Headers["Authorization"].ToString();

            var command = new CreateKinesiologySessionCommand
            {
                Token = rawToken,
                Result = request.Result,
                Observations = request.Observations,
                GeneralEvolution = request.GeneralEvolution,
                PainScale = request.PainScale,
                RangeOfMotion = request.RangeOfMotion,
                MuscleStrength = request.MuscleStrength,
                Gait = request.Gait,
                Edema = request.Edema,
                FunctionalTest = request.FunctionalTest,
                FunctionalTestResult = request.FunctionalTestResult
            };

            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    using var memoryStream = new MemoryStream();
                    await file.CopyToAsync(memoryStream);

                    command.AttachedFiles.Add(new AttachedFileCommand
                    {
                        Bytes = memoryStream.ToArray(),
                        ContentType = file.ContentType
                    });
                }
            }

            var response = await _createKinesiologySessionHandler.HandleAsync(appointmentId, command, ct);
            return Created(nameof(GetSessionAndMetricsToChart), new { sessionId = response.Item1, KinesiologyMetricId = response.Item2 });
        }

        [HttpPost("appointments/{appointmentId}/sessions/speech-therapy")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> CreateSpeechSession(Guid appointmentId, [FromForm]CreateSpeechSessionWebRequest request, CancellationToken ct = default)
        {
            string rawToken = HttpContext.Request.Headers["Authorization"].ToString();
            var command = new CreateSpeechSessionCommand {
                Token = rawToken,
                Result = request.Result,
                Observations = request.Observations,
                GeneralEvolution = request.GeneralEvolution,
                SpeechIntelligibility = request.SpeechIntelligibility,
                Fluency = request.Fluency,
                VocalPitch = request.VocalPitch,
                SpeechRate = request.SpeechRate,
                AuditoryComprehension = request.AuditoryComprehension,
            };

            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    using var memoryStream = new MemoryStream();
                    await file.CopyToAsync(memoryStream);

                    command.AttachedFiles.Add(new AttachedFileCommand
                    {
                        Bytes = memoryStream.ToArray(),
                        ContentType = file.ContentType
                    });
                }
            }

            var response = await _createSpeechSessionHandler.HandleAsync(appointmentId, command, ct);
            return Created(nameof(GetSessionAndMetricsToChart), new { sessionId = response.Item1, SpeechMetricId = response.Item2 });
        }

        [HttpPost("appointments/{appointmentId}/sessions/occupational")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> CreateOccupationalSession(Guid appointmentId, [FromForm]CreateOccupationalSessionWebRequest request, CancellationToken ct = default)
        {
            string rawToken = HttpContext.Request.Headers["Authorization"].ToString();
            var command = new CreateOccupationalSessionCommand
            {
                Token = rawToken,
                Result = request.Result,
                Observations = request.Observations,
                GeneralEvolution = request.GeneralEvolution,
                IndependenceScale = request.IndependenceScale,
                FineMotorSkills = request.FineMotorSkills,
                GrossMotorSkills = request.GrossMotorSkills,
                Attention = request.Attention,
                Memory = request.Memory,
                Orientation = request.Orientation,
            };

            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    using var memoryStream = new MemoryStream();
                    await file.CopyToAsync(memoryStream);

                    command.AttachedFiles.Add(new AttachedFileCommand
                    {
                        Bytes = memoryStream.ToArray(),
                        ContentType = file.ContentType
                    });
                }
            }

            var response = await _createOccupationalSessionHandler.HandleAsync(appointmentId, command, ct);
            return Created(nameof(GetSessionAndMetricsToChart), new { sessionId = response.Item1, OccupationalMetricId = response.Item2 });
        }

        [HttpPost("appointments/{appointmentId}/sessions/psychology")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> CreatePsychologySession(Guid appointmentId, [FromForm] CreatePsychologySessionWebRequest request, CancellationToken ct = default)
        {
            string rawToken = HttpContext.Request.Headers["Authorization"].ToString();
            var command = new CreatePsychologySessionCommand
            {
                Token = rawToken,
                Result = request.Result,
                Observations = request.Observations,
                GeneralEvolution = request.GeneralEvolution,
                MoodScale = request.MoodScale,
                AnxietyLevel = request.AnxietyLevel,
                TaskCompletion = request.TaskCompletion
            };

            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    using var memoryStream = new MemoryStream();
                    await file.CopyToAsync(memoryStream);

                    command.AttachedFiles.Add(new AttachedFileCommand
                    {
                        Bytes = memoryStream.ToArray(),
                        ContentType = file.ContentType
                    });
                }
            }

            var response = await _createPsychologySessionHandler.HandleAsync(appointmentId, command, ct);
            return Created(nameof(GetSessionAndMetricsToChart), new { sessionId = response.Item1, PsychologyMetricId = response.Item2 });
        }

        [HttpGet("patients/{patientId}/sessions")]
        public async Task<IActionResult> GetSessionAndMetricsToChart(int patientId, int professionalId, CancellationToken ct)
        {
            var response = await _getSessionAndMetricsToChartHandler.HandleAsync(patientId, professionalId, ct);
            return Ok(response);
        }

        [HttpGet("patients/{patientId}/sessions/{sessionId}/attached-files")]
        public async Task<IActionResult> GetAttachedFilesBySessionId(Guid sessionId, int patientId, CancellationToken ct)
        {
            var response = await _getAttachedFilesBySessionIdHandler.HandleAsync(sessionId, ct);
            return Ok(response);
        }
    }
}
