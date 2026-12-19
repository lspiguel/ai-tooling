// <copyright file="IdentityCandidate.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Approvals
{
    using System;

    /// <summary>The tenant and environment IDs one source reports, as it reports them; either may be missing.</summary>
    internal sealed class IdentityCandidate
    {
        /// <summary>Initializes a new instance of the <see cref="IdentityCandidate"/> class.</summary>
        /// <param name="tenantId">The tenant ID as text, or <c>null</c>.</param>
        /// <param name="environmentId">The environment ID, or <c>null</c>.</param>
        public IdentityCandidate(string? tenantId, string? environmentId)
        {
            this.TenantId = tenantId;
            this.EnvironmentId = environmentId;
        }

        /// <summary>Initializes a new instance of the <see cref="IdentityCandidate"/> class.</summary>
        /// <param name="tenantId">The tenant ID; <see cref="Guid.Empty"/> when the source has none.</param>
        /// <param name="environmentId">The environment ID, or <c>null</c>.</param>
        public IdentityCandidate(Guid tenantId, string? environmentId)
            : this(tenantId == Guid.Empty ? null : tenantId.ToString("D"), environmentId)
        {
        }

        /// <summary>Gets the tenant ID as the source reports it, or <c>null</c>.</summary>
        public string? TenantId { get; }

        /// <summary>Gets the environment ID as the source reports it, or <c>null</c>.</summary>
        public string? EnvironmentId { get; }
    }
}
