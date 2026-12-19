// <copyright file="IdentityReader.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Hosting
{
    using System;
    using System.Collections.Generic;
    using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;
    using Microsoft.Crm.Sdk.Messages;
    using Microsoft.Xrm.Sdk;
    using Microsoft.Xrm.Sdk.Organization;
    using Microsoft.Xrm.Tooling.Connector;

    /// <summary>
    /// Identifies a connection at bind, on the binding's background task (SPEC §5, §7 Identity): the service calls
    /// run on, the organization and user from <c>WhoAmI</c>, and the tenant and environment IDs from the sources in
    /// SPEC 6a.6, Part 2. Nothing here is an agent call, so nothing is approved, logged or reported.
    /// </summary>
    internal static class IdentityReader
    {
        /// <summary>Identifies a connection.</summary>
        /// <param name="service">The tab's service, as XrmToolBox gives it.</param>
        /// <param name="connection">The tenant and environment IDs saved with the XrmToolBox connection — the last source.</param>
        /// <returns>The identity.</returns>
        public static BindingIdentity Read(IOrganizationService service, IdentityCandidate connection)
        {
            // Calls run on a clone of the tab's service where XrmToolBox allows it (SPEC §5 Threading).
            var callService = service;
            var impersonating = false;
            var client = service as CrmServiceClient;
            if (client != null)
            {
                impersonating = client.CallerId != Guid.Empty;
                try
                {
                    var clone = client.Clone();
                    if (clone != null && clone.IsReady)
                    {
                        clone.CallerId = client.CallerId;
                        callService = clone;
                    }
                }
                catch (Exception)
                {
                    // Some authentication types cannot be cloned; calls are serialized per connection anyway.
                }
            }

            var who = (WhoAmIResponse)callService.Execute(new WhoAmIRequest());

            // The first valid source wins, separately for each ID (SPEC 6a.6, Part 2).
            var candidates = new List<IdentityCandidate> { FromOrganization(callService) };
            if (client != null)
            {
                candidates.AddRange(FromClient(client));
            }

            candidates.Add(connection);
            var (tenantId, environmentId) = IdentityResolver.Resolve(candidates);
            return new BindingIdentity(callService, who.OrganizationId, who.UserId, impersonating, environmentId, tenantId);
        }

        /// <summary>Asks the organization for its own tenant and environment IDs; a refusal or failure gives neither.</summary>
        /// <param name="service">The service calls run on.</param>
        /// <returns>The organization's answer.</returns>
        private static IdentityCandidate FromOrganization(IOrganizationService service)
        {
            try
            {
                // Read from the results, so an untyped response gives the same answer as a typed one.
                var response = service.Execute(new RetrieveCurrentOrganizationRequest { AccessType = EndpointAccessType.Default });
                var detail = response != null && response.Results.TryGetValue("Detail", out var value) ? value as OrganizationDetail : null;
                return new IdentityCandidate(detail?.TenantId, detail?.EnvironmentId);
            }
            catch (Exception)
            {
                // A binding never fails because of it: the next source is used.
                return new IdentityCandidate((string?)null, null);
            }
        }

        /// <summary>The IDs the connection itself reports: from its authentication, then from discovery.</summary>
        /// <param name="client">The XrmToolBox connection's client.</param>
        /// <returns>The sources, in order; none when reading them fails.</returns>
        private static IEnumerable<IdentityCandidate> FromClient(CrmServiceClient client)
        {
            var found = new List<IdentityCandidate>();
            try
            {
                found.Add(new IdentityCandidate(client.TenantId, client.EnvironmentId));
                var discovered = client.OrganizationDetail;
                if (discovered != null)
                {
                    found.Add(new IdentityCandidate(discovered.TenantId, discovered.EnvironmentId));
                }
            }
            catch (Exception)
            {
                // A binding never fails because of it: the sources read so far are kept.
            }

            return found;
        }
    }
}
