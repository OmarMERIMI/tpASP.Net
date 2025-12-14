// Services/SessionService.cs
using System.Text.Json;
using tpASP.Net.Services.Interfaces;

namespace tpASP.Net.Services
{
    public class SessionService : ISessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        public void Set<T>(string key, T value)
        {
            if (Session == null)
            {
                throw new InvalidOperationException("La session n'est pas disponible");
            }

            try
            {
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                Session.SetString(key, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erreur lors de la sérialisation de l'objet: {ex.Message}", ex);
            }
        }

        public T? Get<T>(string key)
        {
            if (Session == null)
            {
                return default;
            }

            try
            {
                var json = Session.GetString(key);

                if (string.IsNullOrEmpty(json))
                {
                    return default;
                }

                return JsonSerializer.Deserialize<T>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erreur lors de la désérialisation de l'objet: {ex.Message}", ex);
            }
        }

        public void Remove(string key)
        {
            Session?.Remove(key);
        }

        public void Clear()
        {
            Session?.Clear();
        }

        public bool Exists(string key)
        {
            if (Session == null)
            {
                return false;
            }

            var value = Session.GetString(key);
            return !string.IsNullOrEmpty(value);
        }
    }
}