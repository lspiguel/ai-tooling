// <copyright file="BindingIdentity.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Hosting
{
    using System;
    using Microsoft.Xrm.Sdk;

    /// <summary>What <see cref="IdentityReader"/> found about a connection, for completing its binding.</summary>
    internal sealed class BindingIdentity
    {
        /// <summary>Initializes a new instance of the <see cref="BindingIdentity"/> class.</summary>
        /// <param name="service">The service calls run on.</param>
        /// <param name="organizationId">The organization ID.</param>
        /// <param name="userId">The user ID.</param>
        /// <param name="impersonating">Whether the connection impersonates another user.</param>
        /// <param name="environmentId">The environment ID, normalized; empty when no source gave one.</param>
        /// <param name="tenantId">The tenant ID; <see cref="Guid.Empty"/> when no source gave one.</param>
        public BindingIdentity(IOrganizationService service, Guid organizationId, Guid userId, bool impersonating, string environmentId, Guid tenantId)
        {
            this.Service = service;
            this.OrganizationId = organizationId;
            this.UserId = userId;
            this.Impersonating = impersonating;
            this.EnvironmentId = environmentId;
            this.TenantId = tenantId;
        }

        /// <summary>Gets the service calls run on.</summary>
        public IOrganizationService Service { get; }

        /// <summary>Gets the organization ID.</summary>
        public Guid OrganizationId { get; }

        /// <summary>Gets the user ID.</summary>
        public Guid UserId { get; }

        /// <summary>Gets a value indicating whether the connection impersonates another user.</summary>
        public bool Impersonating { get; }

        /// <summary>Gets the environment ID; empty when unknown.</summary>
        public string EnvironmentId { get; }

        /// <summary>Gets the tenant ID; <see cref="Guid.Empty"/> when unknown.</summary>
        public Guid TenantId { get; }
    }
}
