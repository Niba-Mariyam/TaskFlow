using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Abstractions;

namespace TaskFlow.Tests
{
    public  class PasswordHashingDemoTest
    {
        private readonly PasswordHasher<object> _hasher = new();
        private readonly object _user = new();
        private readonly ITestOutputHelper _output;

        public PasswordHashingDemoTest(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void HashPassword_SamePasswordTwice_GivesDifferentHashes()
        {
            var hash1 = _hasher.HashPassword(_user, "Secret@123");
            var hash2 = _hasher.HashPassword(_user, "Secret@123");

            _output.WriteLine($"hash1:{hash1}");
            _output.WriteLine($"hash2:{hash2}");

            Assert.NotEqual(hash1, hash2);
            Assert.DoesNotContain("Secret@123", hash1);
        }

        [Fact]
        public void VerifyHashedPassword_CorrectPassword_ReturnSuccess()
        {
            var hash = _hasher.HashPassword(_user, "Secret@123");

            var result = _hasher.VerifyHashedPassword(_user, hash, "Secret@123");

            Assert.Equal(PasswordVerificationResult.Success, result);
        }

        [Fact]
        public void VerifyHashedPassword_WrongPassword_ReturnsFailed()
        {
            var hash = _hasher.HashPassword(_user, "Secret@123");

            var result = _hasher.VerifyHashedPassword(_user, hash, "Secret@321");

            Assert.Equal(PasswordVerificationResult.Failed, result);
        }
        [Fact]
        public void VerifyHashedPassword_OldIterationCount_ReturnsSuccessRehashNeeded()
        {
            // Arrange: an "old app" hasher using only 10,000 rounds
            var oldHasher = new PasswordHasher<object>(
                Options.Create(new PasswordHasherOptions { IterationCount = 10_000 }));
            var oldHash = oldHasher.HashPassword(_user, "Secret@123");

            // Act: today's hasher (default 100,000 rounds) checks it
            var result = _hasher.VerifyHashedPassword(_user, oldHash, "Secret@123");

            // Assert
            Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
        }
    }
}
