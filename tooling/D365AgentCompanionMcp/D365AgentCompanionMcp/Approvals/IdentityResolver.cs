// <copyright file="IdentityResolver.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Approvals
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Chooses a connection's tenant and environment IDs from the sources that report them (SPEC 6a.6, Part 2). The
    /// first valid source wins, separately for each ID: a tenant ID counts when it parses as a non-empty GUID, an
    /// environment ID when it is not blank.
    /// </summary>
    internal static class IdentityResolver
    {
        /// <summary>Resolves the IDs.</summary>
        /// <param name="candidates">The sources, in order: the organization's answer first.</param>
        /// <returns>The tenant ID, or <see cref="Guid.Empty"/>; and the normalized environment ID, or an empty string.</returns>
        public static (Guid TenantId, string EnvironmentId) Resolve(IEnumerable<IdentityCandidate> candidates)
        {
            var tenantId = Guid.Empty;
            var environmentId = string.Empty;
            foreach (var candidate in candidates)
            {
                if (tenantId == Guid.Empty && Guid.TryParse(candidate.TenantId?.Trim(), out var tenant))
                {
                    tenantId = tenant;
                }

                if (environmentId.Length == 0)
                {
                    environmentId = ConnectionIdentity.NormalizeEnvironmentId(candidate.EnvironmentId);
                }

                if (tenantId != Guid.Empty && environmentId.Length > 0)
                {
                    break;
                }
            }

            return (tenantId, environmentId);
        }
    }
}
