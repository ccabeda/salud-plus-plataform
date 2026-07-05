using Microsoft.Extensions.Configuration;
using System.Net.Http;
using Application.DTOs;
using Application.Interfaces.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Infrastructure.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string? _callMeBotUrl;
        private readonly string? _apiKey;
        private readonly string? _phoneNumber;

        public WhatsAppService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _callMeBotUrl = configuration["CallMeBotSettings:url"];
            _apiKey = configuration["CallMeBotSettings:apiKey"];
            _phoneNumber = configuration["CallMeBotSettings:phoneNumber"];
        }

        public async Task SendWhatsAppAsync(string message) 
        {
            
            if (string.IsNullOrWhiteSpace(_callMeBotUrl))
            {
                throw new InvalidOperationException("La URL base de CallMeBot no está configurada.");
            }

            var baseUrl = _callMeBotUrl.TrimEnd('/');

            var urlEncodedMessage = System.Web.HttpUtility.UrlEncode(message);

            var requestUri = $"{_callMeBotUrl}?phone={_phoneNumber}&text={urlEncodedMessage}&apikey={_apiKey}";

            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

            var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorContent = await httpResponse.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Error al enviar notificación por WhatsApp a través de CallMeBot: {errorContent}");
            }
        }
    }
}
