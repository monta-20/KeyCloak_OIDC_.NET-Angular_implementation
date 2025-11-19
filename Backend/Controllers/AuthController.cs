using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly HttpClient httpClient = new HttpClient(); 
        private readonly string keycloakTokenUrl ;
        private readonly string clientId;
        private readonly string clientSecret; 
        public AuthController(IConfiguration configuration)
        {
            keycloakTokenUrl = configuration["Keycloak:TokenUrl"];
            clientId = configuration["Keycloak:ClientId"];
            clientSecret = configuration["Keycloak:ClientSecret"];
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
        {
            var parameters = new Dictionary<string, string>
    {
        { "grant_type", "password" },
        { "client_id", clientId },
        { "client_secret", clientSecret },
        { "username", username },
        { "password", password }
    };
            var content = new FormUrlEncodedContent(parameters);
            var response = await httpClient.PostAsync(keycloakTokenUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            return StatusCode((int)response.StatusCode, responseContent);
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromForm] string refreshToken)
        {
            var parameters = new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "refresh_token", refreshToken }
            };
            var content = new FormUrlEncodedContent(parameters);
            var response = await httpClient.PostAsync(keycloakTokenUrl.Replace("token", "logout"), content);
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }
            return Ok();
        }
    }
}
