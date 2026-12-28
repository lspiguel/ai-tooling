using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using Lspiguel.Xrm.D365AgentCompanionMcp.Logging;
using Lspiguel.Xrm.D365AgentCompanionMcp.UI;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.UITests
{
    /// <summary>
    /// The Call detail window keeps Close inside it at every size, and its text boxes follow the window, 2 : 3
    /// (SPEC 6a.6, Part 3). In 1.2026.11.2 its rows needed 588 pixels in a 560-pixel window, so Close was cut off.
    /// </summary>
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class CallDetailFormTests
    {
        [Test]
        public void AtTheOpeningSize_CloseIsInsideTheWindow_AtTheBottomRight()
        {
            using var form = Show();

            Assert.That(form.ClientSize, Is.EqualTo(CallDetailForm.OpeningClientSize));
            AssertCloseAtBottomRight(form);
            AssertTwoToThree(form);
        }

        // Sizes must fit a 1024 x 768 screen, as on the CI runner: Windows caps a window at about the desktop size,
        // while ClientSize still reports the size asked for.
        [TestCase(960, 700)]
        [TestCase(980, 400)]
        [TestCase(600, 720)]
        [TestCase(560, 380)]
        public void AtAnotherSize_CloseStaysInside_AndTheTextBoxesFollow(int width, int height)
        {
            using var form = Show();
            var opening = (form.Arguments.Height, form.Result.Height);

            form.ClientSize = new Size(width, height);
            Application.DoEvents();

            AssertCloseAtBottomRight(form);
            AssertTwoToThree(form);
            Assert.That(form.Arguments.Width, Is.EqualTo(form.Result.Width).And.GreaterThan(form.ClientSize.Width - 20), "the text boxes fill the width");
            if (form.ClientSize.Height > CallDetailForm.OpeningClientSize.Height)
            {
                Assert.That(form.Result.Height, Is.GreaterThan(opening.Item2), "a taller window gives the text boxes more room");
            }
            else if (form.ClientSize.Height < CallDetailForm.OpeningClientSize.Height)
            {
                Assert.That(form.Result.Height, Is.LessThan(opening.Item2), "a shorter window takes room from the text boxes, not from Close");
            }
        }

        [Test]
        public void AtTheMinimum_EachTextBoxStillShowsAFewLines()
        {
            using var form = Show();

            form.Size = new Size(1, 1);
            Application.DoEvents();

            Assert.That(form.Size, Is.EqualTo(CallDetailForm.Minimum));
            AssertCloseAtBottomRight(form);
            var line = form.Arguments.Font.Height;
            var scrollBar = SystemInformation.HorizontalScrollBarHeight;
            Assert.That(form.Arguments.ClientSize.Height + scrollBar, Is.GreaterThanOrEqualTo(3 * line), "at least three lines of arguments");
            Assert.That(form.Result.ClientSize.Height + scrollBar, Is.GreaterThanOrEqualTo(4 * line), "at least four lines of result");
        }

        [Test]
        public void Esc_PressesClose()
        {
            using var form = new CallDetailForm(Entry());

            Assert.That(form.CancelButton, Is.SameAs(form.CloseButton));
        }

        private static CallDetailForm Show()
        {
            var form = new CallDetailForm(Entry()) { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
            form.Show();
            Application.DoEvents();
            return form;
        }

        private static CallLogEntry Entry()
        {
            var lines = string.Join("\r\n", Enumerable.Range(1, 200).Select(i => $"  \"row{i}\": \"value {i}\","));
            return new CallLogEntry(new DateTime(2026, 12, 18, 14, 3, 31), "add_solution_components", "WRITE", "once", "call", "outcome", Array.Empty<string>(), "{ \"connection\": \"x\" }", "{\r\n" + lines + "\r\n}");
        }

        private static void AssertCloseAtBottomRight(CallDetailForm form)
        {
            var close = form.RectangleToClient(form.CloseButton.RectangleToScreen(form.CloseButton.ClientRectangle));
            var client = new Rectangle(Point.Empty, form.ClientSize);
            Assert.That(client.Contains(close), Is.True, $"Close {close} inside the client area {client}");
            Assert.That(client.Right - close.Right, Is.LessThanOrEqualTo(24), "at the right");
            Assert.That(client.Bottom - close.Bottom, Is.LessThanOrEqualTo(24), "at the bottom");

            var result = form.RectangleToClient(form.Result.RectangleToScreen(form.Result.ClientRectangle));
            Assert.That(result.Bottom, Is.LessThanOrEqualTo(close.Top), "the result box ends above the footer");
        }

        private static void AssertTwoToThree(CallDetailForm form)
        {
            var expected = form.Result.Height * 2.0 / 3.0;
            Assert.That(form.Arguments.Height, Is.EqualTo(expected).Within(3), $"arguments {form.Arguments.Height}, result {form.Result.Height}");
        }
    }
}
