using System;

using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;
using Lspiguel.Xrm.D365AgentCompanionMcp.Hosting;
using Lspiguel.Xrm.D365AgentCompanionMcp.Tests.Fakes;

using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Organization;

using Moq;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.HostingTests
{
    /// <summary>The identity read at bind: <c>WhoAmI</c>, then the organization's own tenant and environment IDs (SPEC 6a.6, Part 2).</summary>
    [TestFixture]
    public class IdentityReaderTests
    {
        private static readonly Guid Org = new Guid("aaaaaaaa-0000-0000-0000-000000000001");
        private static readonly Guid User = new Guid("bbbbbbbb-0000-0000-0000-000000000002");
        private static readonly Guid OrgTenant = new Guid("11111111-0000-0000-0000-000000000001");
        private static readonly Guid SavedTenant = new Guid("22222222-0000-0000-0000-000000000002");

        [TearDown]
        public void TearDown() => FakeServer.Taken.Clear();

        [Test]
        public void OrganizationsAnswer_Wins()
        {
            var service = Service(detail: new OrganizationDetail { TenantId = OrgTenant.ToString("D"), EnvironmentId = "{AAAA0000-0000-0000-0000-00000000000E}" });

            var identity = IdentityReader.Read(service.Object, new IdentityCandidate(SavedTenant, "env-saved"));

            Assert.That(identity.OrganizationId, Is.EqualTo(Org));
            Assert.That(identity.UserId, Is.EqualTo(User));
            Assert.That(identity.TenantId, Is.EqualTo(OrgTenant));
            Assert.That(identity.EnvironmentId, Is.EqualTo("aaaa0000-0000-0000-0000-00000000000e"));
            Assert.That(identity.Service, Is.SameAs(service.Object));
            service.Verify(s => s.Execute(It.Is<OrganizationRequest>(r => r is RetrieveCurrentOrganizationRequest && ((RetrieveCurrentOrganizationRequest)r).AccessType == EndpointAccessType.Default)), Times.Once);
        }

        [Test]
        public void RefusedRequest_FallsBackToTheSavedConnection()
        {
            var service = Service(throws: true);

            var identity = IdentityReader.Read(service.Object, new IdentityCandidate(SavedTenant, "env-saved"));

            Assert.That(identity.OrganizationId, Is.EqualTo(Org), "the binding still completes");
            Assert.That(identity.TenantId, Is.EqualTo(SavedTenant));
            Assert.That(identity.EnvironmentId, Is.EqualTo("env-saved"));
        }

        [Test]
        public void EmptyAnswer_FallsBack_ForEachIdSeparately()
        {
            var service = Service(detail: new OrganizationDetail { TenantId = string.Empty, EnvironmentId = "env-org" });

            var identity = IdentityReader.Read(service.Object, new IdentityCandidate(SavedTenant, "env-saved"));

            Assert.That(identity.TenantId, Is.EqualTo(SavedTenant));
            Assert.That(identity.EnvironmentId, Is.EqualTo("env-org"));
        }

        [Test]
        public void NothingReported_GivesNoIds_AndTheBindingCompletes()
        {
            var service = Service(throws: true);

            var identity = IdentityReader.Read(service.Object, new IdentityCandidate(Guid.Empty, null));

            Assert.That(identity.TenantId, Is.EqualTo(Guid.Empty));
            Assert.That(identity.EnvironmentId, Is.Empty);

            var host = TestHost.Create();
            var tab = new FakeInstance();
            host.Attach(tab);
            var binding = new BoundConnection(tab, "c1", false, "Dev A", "org", "Dev A", "https://deva.example.invalid");
            host.Registry.Claim(binding);
            var outcome = host.CompleteBinding(binding, identity.OrganizationId, identity.EnvironmentId, identity.TenantId, identity.UserId, identity.Impersonating, identity.Service, DateTime.UtcNow, out _);
            Assert.That(outcome, Is.EqualTo(BindOutcome.Bound));
            Assert.That(binding.Identity.TenantId, Is.EqualTo(Guid.Empty));
        }

        [Test]
        public void FailedWhoAmI_StillFailsTheBinding()
        {
            var service = new Mock<IOrganizationService>();
            service.Setup(s => s.Execute(It.IsAny<OrganizationRequest>())).Throws(new InvalidOperationException("no access"));

            Assert.That(() => IdentityReader.Read(service.Object, new IdentityCandidate(SavedTenant, null)), Throws.InvalidOperationException, "the identity call is what a binding needs");
        }

        private static Mock<IOrganizationService> Service(OrganizationDetail? detail = null, bool throws = false)
        {
            var service = new Mock<IOrganizationService>();
            var who = new WhoAmIResponse();
            who.Results["UserId"] = User;
            who.Results["OrganizationId"] = Org;
            who.Results["BusinessUnitId"] = Guid.NewGuid();
            service.Setup(s => s.Execute(It.Is<OrganizationRequest>(r => r is WhoAmIRequest))).Returns(who);

            var organization = service.Setup(s => s.Execute(It.Is<OrganizationRequest>(r => r is RetrieveCurrentOrganizationRequest)));
            if (throws)
            {
                organization.Throws(new InvalidOperationException("refused"));
            }
            else
            {
                var response = new RetrieveCurrentOrganizationResponse();
                response.Results["Detail"] = detail;
                organization.Returns(response);
            }

            return service;
        }
    }
}
