using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Xunit.Abstractions;

namespace TaskFlow.Tests
{
    public class JWTDemoTests
    {
        private const string SecretKey = "this-is-a-demo-key-at-least-32-bytes-long!!"; // HS256 needs 32+ bytes
        private const string WrongSecretKey = "this-is-a-wrong-key-at-least-32-bytes-long!!"; // HS256 needs 32+ bytes
        private readonly JsonWebTokenHandler _handler = new();
        private readonly ITestOutputHelper _output;
        public JWTDemoTests(ITestOutputHelper output)
        {
            _output = output;
        }
        private string CreateToken(string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, "1"),
                new Claim(JwtRegisteredClaimNames.Email, "niba@test.com"),
                new Claim("role", role)
            }),
                Issuer = "TaskFlow",
                Audience = "TaskFlow.Client",
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };
            return _handler.CreateToken(descriptor);
        }
        private static TokenValidationParameters GetValidationParameters(string secretKey) => new()
        {
            ValidIssuer = "TaskFlow",
            ValidAudience = "TaskFlow.Client",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
        [Fact]
        public async Task ValidateToken_UntouchedToken_IsValid()
        {
            var token = CreateToken("Member");
            _output.WriteLine(token);

            var result = await _handler.ValidateTokenAsync(token, GetValidationParameters(SecretKey));

            Assert.True(result.IsValid);
        }
        [Fact]
        public async Task ValidateToken_PayloadChangedtoAdmin_IsInvalid()
        {
            var parts = token_Split(CreateToken("Member"));
            var payloadJson = Base64UrlEncoder.Decode(parts[1]);       // readable JSON!
            _output.WriteLine($"Original payload: {payloadJson}");

            var fakePayload = Base64UrlEncoder.Encode(payloadJson.Replace("Member", "Admin"));
            var tamperedToken = $"{parts[0]}.{fakePayload}.{parts[2]}"; // old signature kept

            var result = await _handler.ValidateTokenAsync(tamperedToken, GetValidationParameters(SecretKey));

            Assert.False(result.IsValid);
            _output.WriteLine($"Rejected because: {result.Exception?.GetType().Name}");
        }
        [Fact]
        public async Task ValidateToken_WrongSecretKey_IsInvalid()
        {
            var token = CreateToken("Member");
            var result= await _handler.ValidateTokenAsync(token, GetValidationParameters(WrongSecretKey));

            Assert.False(result.IsValid);
            _output.WriteLine($"Rejected because: {result.Exception?.GetType().Name}");

        }
        private static string[] token_Split(string token) => token.Split('.');
    }
}
