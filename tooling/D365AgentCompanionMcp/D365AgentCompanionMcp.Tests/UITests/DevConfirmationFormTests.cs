using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using Lspiguel.Xrm.D365AgentCompanionMcp.Approvals;
using Lspiguel.Xrm.D365AgentCompanionMcp.UI;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.UITests
{
    /// <summary>The bind prompt's answers: three confirmations, and "not development" as an answer of its own (SPEC 6a.6, Part 1).</summary>
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class DevConfirmationFormTests
    {
        [TestCase("Confirm for this tab's binding", "Once")]
        [TestCase("Confirm for this session", "Session")]
        [TestCase("Confirm and remember this environment", "Environment")]
        public void AConfirmation_IsItsScope(string caption, string scopeName)
        {
            var scope = (ApprovalScope)Enum.Parse(typeof(ApprovalScope), scopeName);
            using var form = Form();

            Click(form, caption);

            Assert.That(form.DialogResult, Is.EqualTo(DialogResult.OK));
            Assert.That(form.Choice, Is.EqualTo(scope));
            Assert.That(form.NotDevelopment, Is.False);
        }

        [Test]
        public void NotADevelopmentEnvironment_IsAnAnswer_NotTheSameAsClosing()
        {
            using var form = Form();

            Click(form, "Not a development environment");

            Assert.That(form.DialogResult, Is.EqualTo(DialogResult.OK));
            Assert.That(form.NotDevelopment, Is.True);
            Assert.That(form.Choice, Is.Null);

            using var closed = Form();
            Assert.That(closed.NotDevelopment, Is.False, "nothing is answered until a button is pressed");
            Assert.That(closed.Choice, Is.Null);
        }

        [Test]
        public void ThePrompt_SaysTheAnswerIsRemembered_AndWhereToChangeIt()
        {
            using var form = Form();

            var text = string.Join(" ", Walk<Label>(form).Select(l => l.Text));

            Assert.That(text, Does.Contain(DevConfirmationForm.RememberedNote));
            Assert.That(DevConfirmationForm.RememberedNote, Does.Contain("Confirm…").And.Contain("Clear").And.Contain("Active Approvals"));
        }

        private static DevConfirmationForm Form() => new DevConfirmationForm("Test A", "Test A org", "https://testa.example.invalid");

        private static IEnumerable<T> Walk<T>(Control root)
            where T : Control
        {
            foreach (Control child in root.Controls)
            {
                if (child is T match)
                {
                    yield return match;
                }

                foreach (var nested in Walk<T>(child))
                {
                    yield return nested;
                }
            }
        }

        private static void Click(Control root, string caption)
        {
            // PerformClick does nothing on a control that is not visible, and these forms are never shown.
            var button = Walk<Button>(root).Single(b => b.Text == caption);
            typeof(Control).GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(button, new object[] { EventArgs.Empty });
        }
    }
}
