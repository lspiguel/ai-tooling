using System;

using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.ApprovalsTests
{
    /// <summary>The tenant and environment IDs come from the first valid source, separately for each (SPEC 6a.6, Part 2).</summary>
    [TestFixture]
    public class IdentityResolverTests
    {
        private const string TenantText = "11111111-2222-3333-4444-555555555555";
        private const string OtherTenantText = "99999999-8888-7777-6666-555555555555";
        private const string EnvironmentText = "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";

        private static readonly Guid Tenant = new Guid(TenantText);

        [Test]
        public void FirstSource_Wins_ForEachId()
        {
            var resolved = IdentityResolver.Resolve(new[]
            {
                new IdentityCandidate(TenantText, EnvironmentText),
                new IdentityCandidate(OtherTenantText, "env-other"),
            });

            Assert.That(resolved.TenantId, Is.EqualTo(Tenant));
            Assert.That(resolved.EnvironmentId, Is.EqualTo(EnvironmentText));
        }

        [Test]
        public void EachId_IsTakenFromItsOwnFirstValidSource()
        {
            var resolved = IdentityResolver.Resolve(new[]
            {
                new IdentityCandidate((string?)null, EnvironmentText),
                new IdentityCandidate(TenantText, "env-other"),
            });

            Assert.That(resolved.TenantId, Is.EqualTo(Tenant), "the tenant comes from the second source");
            Assert.That(resolved.EnvironmentId, Is.EqualTo(EnvironmentText), "the environment stays with the first");
        }

        [Test]
        public void EmptyGuid_IsSkipped()
        {
            var resolved = IdentityResolver.Resolve(new[]
            {
                new IdentityCandidate(Guid.Empty, null),
                new IdentityCandidate(Guid.Empty.ToString("D"), "  "),
                new IdentityCandidate(Tenant, "env-b"),
            });

            Assert.That(resolved.TenantId, Is.EqualTo(Tenant));
            Assert.That(resolved.EnvironmentId, Is.EqualTo("env-b"), "a blank environment ID is skipped");
        }

        [Test]
        public void UnparseableTenant_IsSkipped()
        {
            var resolved = IdentityResolver.Resolve(new[]
            {
                new IdentityCandidate("organizations", null),
                new IdentityCandidate(TenantText, null),
            });

            Assert.That(resolved.TenantId, Is.EqualTo(Tenant));
        }

        [Test]
        public void DefaultEnvironmentId_IsKept_Lowercased()
        {
            var resolved = IdentityResolver.Resolve(new[] { new IdentityCandidate((string?)null, $"  Default-{TenantText.ToUpperInvariant()} ") });

            Assert.That(resolved.EnvironmentId, Is.EqualTo($"default-{TenantText}"));
        }

        [Test]
        public void GuidEnvironmentId_IsWrittenLowercase_WithoutBraces()
        {
            var resolved = IdentityResolver.Resolve(new[] { new IdentityCandidate((string?)null, "{" + EnvironmentText.ToUpperInvariant() + "}") });

            Assert.That(resolved.EnvironmentId, Is.EqualTo(EnvironmentText));
        }

        [TestCase(EnvironmentText)]
        [TestCase("default-11111111-2222-3333-4444-555555555555")]
        [TestCase("env-a")]
        public void IdInThe1_2026_11_2Format_IsUnchanged(string saved)
        {
            // 1.2026.11.2 saved environment IDs trimmed and lowercased; a change of format would make every saved grant Stale.
            Assert.That(ConnectionIdentity.NormalizeEnvironmentId(saved), Is.EqualTo(saved));
        }

        [Test]
        public void NoSource_GivesNeither()
        {
            var resolved = IdentityResolver.Resolve(new[] { new IdentityCandidate((string?)null, null), new IdentityCandidate(Guid.Empty, string.Empty) });

            Assert.That(resolved.TenantId, Is.EqualTo(Guid.Empty));
            Assert.That(resolved.EnvironmentId, Is.Empty);
        }
    }
}
