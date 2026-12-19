using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;
using Lspiguel.Xrm.D365AgentCompanionMcp.Files;
using Lspiguel.Xrm.D365AgentCompanionMcp.Tools;
using Lspiguel.Xrm.D365AgentCompanionMcp.UI;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.UITests
{
    /// <summary>
    /// The other fixed-size dialogs stack their rows like Call detail did: at its opening size, each dialog's last row,
    /// the one with its buttons, ends inside the window (SPEC 6a.6, Part 3).
    /// </summary>
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class DialogFitTests
    {
        [Test]
        public void ApprovalDialog_ARead_WithoutASummary()
        {
            AssertButtonsInside(new ApprovalForm(Request(summary: false)));
        }

        [Test]
        public void ApprovalDialog_AWrite_WithASummary_AndEveryWarning()
        {
            AssertButtonsInside(new ApprovalForm(Request(summary: true, ToolTier.Write, touchesRecords: true, tenantDisabled: true)));
        }

        [Test]
        public void ApprovalDialog_ARead_WithoutASummary_AndEveryWarning()
        {
            AssertButtonsInside(new ApprovalForm(Request(summary: false, ToolTier.Read, touchesRecords: true, tenantDisabled: true, broad: true)));
        }

        [Test]
        public void ApprovalDialog_ARead_WithASummary_AndTheBroadScopeWarning()
        {
            AssertButtonsInside(new ApprovalForm(Request(summary: true, ToolTier.Read, touchesRecords: true, broad: true)));
        }

        [Test]
        public void PublisherCreation()
        {
            AssertButtonsInside(new ApprovalForm(Request(summary: true, ToolTier.Publisher, confirmation: "xyz")));
            AssertButtonsInside(new ApprovalForm(Request(summary: false, ToolTier.Publisher, confirmation: "xyz")));
        }

        [Test]
        public void FileRootPrompt_WithPaths_AndNoTenant()
        {
            AssertButtonsInside(new FileRootForm(new FileRootRequest
            {
                ConnectionName = "Dev A",
                OrganizationName = "Dev A org",
                TenantAvailable = false,
                PreselectedLevel = ApprovalScope.Environment,
                Paths = Enumerable.Range(1, 12).Select(i => $@"Webresources\scripts\file{i}.js").ToList(),
                DeadlineUtc = DateTime.UtcNow.AddMinutes(5),
            }));
        }

        [Test]
        public void CallLogFolderPrompt()
        {
            AssertButtonsInside(new CallLogFolderForm(@"C:\Logs"));
        }

        private static ApprovalRequest Request(bool summary, ToolTier tier = ToolTier.Read, bool touchesRecords = false, bool tenantDisabled = false, bool broad = false, string? confirmation = null)
        {
            var options = tier == ToolTier.Read
                ? broad
                    ? new[] { ApprovalDecision.AllowOnce, ApprovalDecision.AllowSession, ApprovalDecision.AllowEnvironment, ApprovalDecision.AllowTenant, ApprovalDecision.AllowGlobal }
                    : new[] { ApprovalDecision.AllowOnce, ApprovalDecision.AllowSession, ApprovalDecision.AllowEnvironment, ApprovalDecision.AllowGlobal }
                : confirmation != null
                    ? new[] { ApprovalDecision.AllowOnce }
                    : new[] { ApprovalDecision.AllowOnce, ApprovalDecision.AllowSession, ApprovalDecision.AllowEnvironment };
            return new ApprovalRequest
            {
                Tool = confirmation != null ? "create_publisher" : "add_solution_components",
                Tier = tier,
                ConnectionName = "Dev A",
                OrganizationName = "Dev A org",
                Arguments = "{ \"connection\": \"x\", \"solutionUniqueName\": \"xyz_WIP_1234_Base\" }",
                Summary = summary ? "Adds 3 components to xyz_WIP_1234_Base:\r\n  account form Information\r\n  view Active Accounts\r\n  web resource xyz_/scripts/account.js" : string.Empty,
                Confirmation = confirmation,
                Reason = tier == ToolTier.Read ? null : "Story 1234: the WIP for the Base transport group needs the form, the view and the script the story edits.",
                TouchesRecords = touchesRecords,
                TenantDisabledReason = tenantDisabled ? "this connection reports no tenant ID" : null,
                Recommendation = "Allow once unless more calls like this one are expected in this session.",
                Options = tenantDisabled ? options.Where(o => o != ApprovalDecision.AllowTenant).ToArray() : options,
                DeadlineUtc = DateTime.UtcNow.AddMinutes(5),
            };
        }

        private static void AssertButtonsInside(Form form)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-4000, -4000);
                var opening = form.ClientSize;
                form.Show();
                Application.DoEvents();

                Assert.That(form.ClientSize, Is.EqualTo(opening), "the dialog keeps its opening size");
                var stack = form.Controls.OfType<TableLayoutPanel>().Single();
                var last = stack.Controls.Cast<Control>().OrderBy(c => c.Bottom).Last();
                var bounds = form.RectangleToClient(last.RectangleToScreen(last.ClientRectangle));
                Assert.That(last.Controls.OfType<Button>().Any(), Is.True, "the last row holds the buttons");
                Assert.That(bounds.Bottom, Is.LessThanOrEqualTo(form.ClientSize.Height), $"{form.Text}: the buttons end at {bounds.Bottom} in a client area {form.ClientSize.Height} high");
                form.Close();
            }
        }
    }
}
