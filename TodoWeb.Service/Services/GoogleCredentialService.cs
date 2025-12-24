using Google.Apis.Auth;

namespace ToDoApp.Application.Services
{
    public interface IGoogleCredentialService
    {
        public Task<GoogleJsonWebSignature.Payload> VerifyCredential(string clientId, string credential);
    }

    public class GoogleCredentialService : IGoogleCredentialService
    {
        public async Task<GoogleJsonWebSignature.Payload> VerifyCredential(string clientId, string credential)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new[] { clientId }
            };

            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);
                return payload;
            }
            catch (Exception ex)
            {
                // Token invalid or verification failed
                Console.WriteLine($"Invalid ID token: {ex.Message}");
                return null;
            }
        }

    }
}
