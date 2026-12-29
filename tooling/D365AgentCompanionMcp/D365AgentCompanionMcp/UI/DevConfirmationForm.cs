// <copyright file="DevConfirmationForm.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.UI
{
    using System.Drawing;
    using System.Windows.Forms;
    using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;

    /// <summary>
    /// Asks whether a newly bound connection is a development environment where the agent may shape solutions
    /// (SPEC §5 Environment guard, §7). Offers once, session and environment; <i>always</i> is set only in settings.
    /// <i>Not a development environment</i> is an answer of its own, remembered for the environment (SPEC 6a.6, Part 1);
    /// closing the prompt answers nothing.
    /// </summary>
    internal sealed class DevConfirmationForm : Form
    {
        /// <summary>The note that the <i>not development</i> answer is remembered, and where to change it.</summary>
        internal const string RememberedNote =
            "Not a development environment is remembered for this environment, so this prompt does not come back. Change it with Confirm… or Clear on the tab's Dev env line, or in Active Approvals.";

        /// <summary>Initializes a new instance of the <see cref="DevConfirmationForm"/> class.</summary>
        /// <param name="connectionName">The connection name.</param>
        /// <param name="organizationName">The organization's friendly name.</param>
        /// <param name="url">The organization URL.</param>
        public DevConfirmationForm(string connectionName, string organizationName, string url)
        {
            this.Text = $"Development environment? — {organizationName}";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.ClientSize = new Size(600, 250);
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowInTaskbar = false;

            var message = new Label
            {
                Text = $"Is {connectionName} ({organizationName}, {url}) a development environment where the agent may create solutions and add components to them?\r\n\r\n"
                    + "Write tools refuse on this connection until you confirm. Leave build, test and production environments unconfirmed: the agent can still read them, with your approval.\r\n\r\n"
                    + RememberedNote,
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
            };

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 76, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(8) };
            buttons.Controls.Add(UiBuilder.Button("Confirm for this tab's binding", (s, e) => this.Choose(ApprovalScope.Once)));
            buttons.Controls.Add(UiBuilder.Button("Confirm for this session", (s, e) => this.Choose(ApprovalScope.Session)));
            buttons.Controls.Add(UiBuilder.Button("Confirm and remember this environment", (s, e) => this.Choose(ApprovalScope.Environment)));
            buttons.Controls.Add(UiBuilder.Button("Not a development environment", (s, e) => this.ChooseNotDevelopment()));

            this.Controls.Add(message);
            this.Controls.Add(buttons);
        }

        /// <summary>Gets the confirmation scope chosen, or <c>null</c> when none was.</summary>
        public ApprovalScope? Choice { get; private set; }

        /// <summary>Gets a value indicating whether the person answered <i>Not a development environment</i>.</summary>
        public bool NotDevelopment { get; private set; }

        private void Choose(ApprovalScope scope)
        {
            this.Choice = scope;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ChooseNotDevelopment()
        {
            this.NotDevelopment = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
