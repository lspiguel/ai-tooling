// <copyright file="CallDetailForm.cs" company="Luciano Spiguel">
// Copyright (c) Luciano Spiguel. All Rights Reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
// </copyright>

namespace Lspiguel.Xrm.D365AgentCompanionMcp.UI
{
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Lspiguel.Xrm.D365AgentCompanionMcp.Logging;

    /// <summary>
    /// One call in full (SPEC §8.4). Held in memory only; nothing here is ever saved. <b>Close</b> is in a footer
    /// docked to the bottom right, and the two text boxes share the height that is left, 2 : 3, so the window can be
    /// resized without losing either (SPEC 6a.6, Part 3).
    /// </summary>
    internal sealed class CallDetailForm : Form
    {
        /// <summary>The size the window opens at.</summary>
        internal static readonly Size OpeningClientSize = new Size(760, 560);

        /// <summary>The smallest window size, which keeps a few lines of each text box.</summary>
        internal static readonly Size Minimum = new Size(520, 400);

        /// <summary>Initializes a new instance of the <see cref="CallDetailForm"/> class.</summary>
        /// <param name="entry">The call.</param>
        public CallDetailForm(CallLogEntry entry)
        {
            this.Text = "Call detail";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = OpeningClientSize;
            this.MinimumSize = Minimum;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            this.Arguments = UiBuilder.ReadOnlyText(entry.ArgumentsJson, 0);
            this.Result = UiBuilder.ReadOnlyText(entry.ResultJson, 0);
            var size = string.Format(CultureInfo.InvariantCulture, "Response size {0:0.0} KB · 1 page", entry.ResultJson.Length / 1024.0);

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            void Add(Control control, RowStyle style)
            {
                table.RowStyles.Add(style);
                control.Dock = DockStyle.Fill;
                table.Controls.Add(control);
            }

            Add(UiBuilder.Text($"{entry.ReceivedLocal:HH:mm:ss}   {entry.Tool}   {entry.Tier}   {Describe(entry.Approval)}"), new RowStyle(SizeType.AutoSize));
            Add(UiBuilder.Row(UiBuilder.Text("Arguments (verbatim)"), UiBuilder.Button("Copy", (s, e) => Clipboard.SetText(entry.ArgumentsJson))), new RowStyle(SizeType.AutoSize));
            Add(this.Arguments, new RowStyle(SizeType.Percent, 40));
            Add(UiBuilder.Row(UiBuilder.Text("Result"), UiBuilder.Button("Copy", (s, e) => Clipboard.SetText(entry.ResultJson))), new RowStyle(SizeType.AutoSize));
            Add(this.Result, new RowStyle(SizeType.Percent, 60));
            Add(UiBuilder.Text(size), new RowStyle(SizeType.AutoSize));

            // Close stands alone at the right of a footer docked to the bottom, as in Active Approvals (SPEC §8.8); Esc presses it.
            this.CloseButton = UiBuilder.Button("Close", (s, e) => this.Close());
            this.CancelButton = this.CloseButton;
            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8),
            };
            footer.Controls.Add(this.CloseButton);

            this.Controls.Add(table);
            this.Controls.Add(footer);
        }

        /// <summary>Gets the arguments text box.</summary>
        internal TextBox Arguments { get; }

        /// <summary>Gets the result text box.</summary>
        internal TextBox Result { get; }

        /// <summary>Gets the Close button.</summary>
        internal Button CloseButton { get; }

        private static string Describe(string approval)
        {
            switch (approval)
            {
                case "once":
                    return "Allowed once";
                case "session":
                    return "Allowed for this session";
                case "environment":
                    return "Allowed for this environment";
                case "always":
                    return "Allowed always (settings)";
                case "none":
                    return "Host tool — logged, not approved";
                case "page":
                    return "Continuation page — under its first call's approval";
                default:
                    return "Did not run";
            }
        }
    }
}
