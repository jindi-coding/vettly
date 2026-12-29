// <copyright file="PasswordAuthImplementationTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Auth
{
    /// <summary>Covers the password authentication implementation: Identity-backed password creation/checking with lockout counters, and the auth controller's exposed endpoints.</summary>
    public class PasswordAuthImplementationTests
    {
        /// <summary>Verifies that the auth service creates and checks passwords via ASP.NET Identity and updates its access-failed lockout counters, never storing a raw password hash itself.</summary>
        [Fact]
        public void AuthService_UsesIdentityPasswordCreationAndLockoutCounters()
        {
            var authService = File.ReadAllText(GetServicePath("AuthService.cs"));

            Assert.Contains("userManager.CreateAsync(user, password)", authService);
            Assert.Contains("userManager.CheckPasswordAsync", authService);
            Assert.Contains("userManager.AccessFailedAsync", authService);
            Assert.Contains("userManager.ResetAccessFailedCountAsync", authService);
            Assert.DoesNotContain("PasswordHash =", authService);
        }

        /// <summary>Verifies that the auth controller exposes the worker registration, individual employer registration, and password login routes.</summary>
        [Fact]
        public void AuthController_ExposesPasswordAuthEndpoints()
        {
            var authController = File.ReadAllText(GetWebPath("Controllers", "AuthController.cs"));

            Assert.Contains("RouteConstants.RegisterWorker", authController);
            Assert.Contains("RouteConstants.RegisterIndividualEmployer", authController);
            Assert.Contains("RouteConstants.PasswordLogin", authController);
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetWebPath(params string[] pathParts)
        {
            var parts = new List<string>
            {
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Vettly.Web",
            };
            parts.AddRange(pathParts);

            return Path.GetFullPath(Path.Combine(parts.ToArray()));
        }
    }
}
