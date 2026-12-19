using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using Lspiguel.Xrm.D365AgentCompanionMcp.UI;

using NUnit.Framework;

namespace Lspiguel.Xrm.D365AgentCompanionMcp.Tests.UITests
{
    /// <summary>
    /// Panel groups are as tall as their rows (SPEC §8.1). An auto-sized table measured wrapping rows one control per
    /// line, which made the two top groups about twice the height of their content.
    /// </summary>
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class UiBuilderTests
    {
        [Test]
        public void Group_FitsItsRows_WideAndNarrow()
        {
            var group = UiBuilder.Group(
                "Host",
                UiBuilder.Row(UiBuilder.Caption("Server"), UiBuilder.Text("Listening"), UiBuilder.Button("Stop server — all connections", (s, e) => { })),
                UiBuilder.Row(
                    UiBuilder.Caption("Limits"),
                    UiBuilder.Text("Max page size"),
                    UiBuilder.Number(1, 5000),
                    UiBuilder.Text("Response cap"),
                    UiBuilder.Number(1000, 500000, 90),
                    UiBuilder.Text("Timeout (s)"),
                    UiBuilder.Number(10, 600, 60),
                    UiBuilder.Button("Apply", (s, e) => { }),
                    UiBuilder.Button("Always settings…", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Text(string.Empty)));

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            group.Dock = DockStyle.Fill;
            table.Controls.Add(group);
            table.Controls.Add(new TextBox { Multiline = true, Dock = DockStyle.Fill });

            using var form = new Form { Width = 1200, Height = 800, StartPosition = FormStartPosition.Manual, Left = -3000, ShowInTaskbar = false };
            form.Controls.Add(table);
            form.Show();
            Application.DoEvents();
            var wide = AssertFits(group);

            form.Width = 450;
            Application.DoEvents();
            var narrow = AssertFits(group);

            Assert.That(narrow, Is.GreaterThan(wide), "rows wrap when narrow, and the group grows with them");
        }

        [Test]
        public void RowWithTrailing_KeepsTheTrailingControlAtTheRightEnd_WideAndNarrow()
        {
            var accent = UiBuilder.AccentButton("Active Approvals…", (s, e) => { });
            var stop = UiBuilder.Button("Stop server — all connections", (s, e) => { });
            var row = UiBuilder.RowWithTrailing(accent, UiBuilder.Caption("Server"), UiBuilder.Text("● Running   http://127.0.0.1:47321/mcp"), stop);
            var group = UiBuilder.Group("Host", row, UiBuilder.Row(UiBuilder.Caption("Clients"), UiBuilder.Button("Copy client config", (s, e) => { })));

            using var form = new Form { Width = 1200, Height = 600, StartPosition = FormStartPosition.Manual, Left = -3000, ShowInTaskbar = false };
            form.Controls.Add(group);
            form.Show();
            Application.DoEvents();
            AssertAtRightEnd(row, accent);
            Assert.That(stop.Top, Is.LessThan(stop.Height), "wide, the row does not wrap");
            Assert.That(row.Height, Is.LessThanOrEqualTo(accent.Height + accent.Margin.Vertical), "wide, the row is one line tall");
            var wide = AssertFits(group);

            form.Width = 450;
            Application.DoEvents();
            AssertAtRightEnd(row, accent);
            Assert.That(stop.Right, Is.LessThanOrEqualTo(accent.Left), "the left controls wrap left of the trailing control");
            Assert.That(AssertFits(group), Is.GreaterThan(wide), "the left controls wrap when narrow, and the group grows with them");

            Assert.That(accent.Font.Bold, Is.True);
            Assert.That(accent.FlatStyle, Is.EqualTo(FlatStyle.Flat));
            Assert.That(accent.FlatAppearance.BorderColor, Is.EqualTo(UiBuilder.AccentColor));
        }

        [Test]
        public void APanelShownAfterBeingHidden_PlacesItsRowsBelowItsGroups()
        {
            // The main panel after the setup wizard (SPEC 6a.6, Part 4): hidden while the tab is sized, then shown and laid
            // out once. In 1.2026.11.2 the second group overlapped the fixed row and the fill row was 1 pixel tall.
            var first = UiBuilder.Group(
                "Host",
                UiBuilder.Row(UiBuilder.Caption("Server"), UiBuilder.Text("● Running   http://127.0.0.1:47321/mcp"), UiBuilder.Button("Stop server — all connections", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Port"), UiBuilder.Number(1024, 65535), UiBuilder.Button("Apply port — all clients", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Clients"), UiBuilder.Button("Copy client config", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Bound"), UiBuilder.Text("1 — Dev A (this tab)")),
                UiBuilder.Row(UiBuilder.Caption("Limits"), UiBuilder.Text("Max page size"), UiBuilder.Number(1, 5000), UiBuilder.Text("Response cap"), UiBuilder.Number(1000, 1000000, 90), UiBuilder.Text("Timeout (s)"), UiBuilder.Number(10, 3600, 60), UiBuilder.Button("Apply", (s, e) => { })));
            var second = UiBuilder.Group(
                "This tab",
                UiBuilder.Row(UiBuilder.Caption("This tab"), UiBuilder.Text("Dev A → Dev A org"), UiBuilder.Button("Connect…", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Dev env"), UiBuilder.Text("Not development — remembered for this environment"), UiBuilder.Button("Confirm…", (s, e) => { }), UiBuilder.Button("Clear", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Reads"), UiBuilder.Text("Approved — this environment, remembered"), UiBuilder.Button("Revoke", (s, e) => { })),
                UiBuilder.Row(UiBuilder.Caption("Writes"), UiBuilder.Text("Every Write call prompts")));
            var fill = new ListBox { IntegralHeight = false };
            var fixedRow = new ListBox { IntegralHeight = false };

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            void Add(Control control, RowStyle style)
            {
                table.RowStyles.Add(style);
                control.Dock = DockStyle.Fill;
                table.Controls.Add(control);
            }

            Add(first, new RowStyle(SizeType.AutoSize));
            Add(second, new RowStyle(SizeType.AutoSize));
            Add(UiBuilder.Text("Call log"), new RowStyle(SizeType.AutoSize));
            Add(fill, new RowStyle(SizeType.Percent, 100));
            Add(fixedRow, new RowStyle(SizeType.Absolute, 160));

            // The tab is built at its default size, with the panel hidden under the wizard, before it is docked and shown.
            var tab = new UserControl();
            table.Visible = false;
            tab.Controls.Add(table);
            var wizard = new Panel { Dock = DockStyle.Fill };
            tab.Controls.Add(wizard);
            wizard.BringToFront();
            tab.Dock = DockStyle.Fill;

            using var form = new Form { ClientSize = new System.Drawing.Size(1100, 820), StartPosition = FormStartPosition.Manual, Location = new System.Drawing.Point(-4000, -4000), ShowInTaskbar = false };
            form.Controls.Add(tab);
            form.Show();
            Application.DoEvents();

            // Finishing the wizard: it is removed and the panel shown, with no resize.
            tab.Controls.Remove(wizard);
            wizard.Dispose();
            table.Visible = true;
            Application.DoEvents();

            var rows = table.Controls.Cast<Control>().ToList();
            for (var i = 1; i < rows.Count; i++)
            {
                Assert.That(rows[i].Top, Is.GreaterThanOrEqualTo(rows[i - 1].Bottom), $"row {i} starts below row {i - 1}: {rows[i - 1].Bounds} then {rows[i].Bounds}");
            }

            Assert.That(fill.Height, Is.GreaterThan(1), "the fill row keeps the height that is left");
            Assert.That(fixedRow.Bottom, Is.LessThanOrEqualTo(table.ClientSize.Height), "the fixed row stays inside the panel");
            AssertFits(first);
            AssertFits(second);
        }

        [Test]
        public void CenteredOn_CentresOnTheOwner_AndKeepsTheWindowOnItsScreen()
        {
            var screen = new System.Drawing.Rectangle(0, 0, 1920, 1040);
            var size = new System.Drawing.Size(800, 600);

            Assert.That(UiBuilder.CenteredOn(new System.Drawing.Rectangle(100, 50, 1600, 900), size, screen), Is.EqualTo(new System.Drawing.Point(500, 200)));
            Assert.That(UiBuilder.CenteredOn(new System.Drawing.Rectangle(1500, 700, 400, 300), size, screen), Is.EqualTo(new System.Drawing.Point(1120, 440)), "clamped to the right and bottom");
            Assert.That(UiBuilder.CenteredOn(new System.Drawing.Rectangle(-100, -50, 300, 200), size, screen), Is.EqualTo(new System.Drawing.Point(0, 0)), "clamped to the left and top");
        }

        [Test]
        public void ShowCentered_OpensAModelessWindowCentredOnItsOwner()
        {
            var area = Screen.PrimaryScreen.WorkingArea;
            using var owner = new Form { StartPosition = FormStartPosition.Manual, Bounds = new System.Drawing.Rectangle(area.Left + 40, area.Top + 30, 1000, 700), ShowInTaskbar = false };
            owner.Show();
            using var dialog = new Form { StartPosition = FormStartPosition.CenterParent, ClientSize = new System.Drawing.Size(400, 300), ShowInTaskbar = false };

            dialog.ShowCentered(owner);
            Application.DoEvents();

            var ownerCentre = new System.Drawing.Point(owner.Left + (owner.Width / 2), owner.Top + (owner.Height / 2));
            var dialogCentre = new System.Drawing.Point(dialog.Left + (dialog.Width / 2), dialog.Top + (dialog.Height / 2));
            Assert.That(Math.Abs(dialogCentre.X - ownerCentre.X), Is.LessThanOrEqualTo(1), $"owner {owner.Bounds}, dialog {dialog.Bounds}");
            Assert.That(Math.Abs(dialogCentre.Y - ownerCentre.Y), Is.LessThanOrEqualTo(1), $"owner {owner.Bounds}, dialog {dialog.Bounds}");
            Assert.That(dialog.Owner, Is.SameAs(owner));
        }

        private static void AssertAtRightEnd(Control row, Control trailing)
        {
            Assert.That(row.Right, Is.EqualTo(row.Parent.ClientSize.Width), "the row spans its group");
            Assert.That(row.ClientSize.Width - trailing.Right - trailing.Margin.Right, Is.LessThanOrEqualTo(1), "the trailing control sits at the right end");
            Assert.That(trailing.Top, Is.LessThanOrEqualTo(trailing.Margin.Top), "on the row's first line");
        }

        private static int AssertFits(GroupBox group)
        {
            var stack = group.Controls[0];
            var rows = stack.Controls.Cast<Control>().ToList();
            var content = rows.Sum(r => r.Height + r.Margin.Vertical);

            Assert.That(rows.Last().Bottom, Is.LessThanOrEqualTo(stack.ClientSize.Height), "no row is clipped");
            Assert.That(stack.ClientSize.Height, Is.EqualTo(content), "no empty space below the rows");
            return group.Height;
        }
    }
}
