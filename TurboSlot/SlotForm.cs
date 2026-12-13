using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace TurboSlot;

public sealed class SlotForm : Form
{
    private readonly string[] symbols = { "🍒", "🍋", "🍊", "🍇", "🔔", "💎", "7️⃣" };
    private readonly Random rng = new();
    private readonly Label[] reels = new Label[3];
    private readonly Label creditsLabel = new(), betLabel = new(), winLabel = new(), message = new();
    private readonly NumericUpDown bet = new();
    private readonly Button spin = new();
    private readonly System.Windows.Forms.Timer animation = new();
    private int credits = 100, ticks, betValue, lastWin;
    private bool spinning;

    public SlotForm()
    {
        Text = "TURBOSLOT"; StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(760, 590); MinimumSize = new Size(650, 540);
        BackColor = Color.FromArgb(17, 20, 31); ForeColor = Color.White;
        Font = new Font("Segoe UI", 10); DoubleBuffered = true;

        Controls.Add(new Label { Text = "★  TURBOSLOT  ★", Dock = DockStyle.Top, Height = 82,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 211, 87), BackColor = Color.FromArgb(29, 34, 51) });

        var stats = new TableLayoutPanel { Dock = DockStyle.Top, Height = 86, ColumnCount = 3,
            RowCount = 1, Padding = new Padding(18, 12, 18, 8), BackColor = Color.FromArgb(23, 27, 41) };
        for (int i = 0; i < 3; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
        ConfigureStat(creditsLabel, stats, 0); ConfigureStat(betLabel, stats, 1); ConfigureStat(winLabel, stats, 2);
        Controls.Add(stats);

        var reelPanel = new TableLayoutPanel { Dock = DockStyle.Top, Height = 190, ColumnCount = 3,
            RowCount = 1, Padding = new Padding(34, 22, 34, 22), BackColor = Color.FromArgb(10, 12, 19) };
        for (int i = 0; i < 3; i++) {
            reelPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            reels[i] = new Label { Text = symbols[i], Dock = DockStyle.Fill, Margin = new Padding(8),
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Emoji", 52),
                BackColor = Color.White, ForeColor = Color.FromArgb(25, 27, 35) };
            reelPanel.Controls.Add(reels[i], i, 0);
        }
        Controls.Add(reelPanel);

        var controls = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 90, FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false, Padding = new Padding(0, 20, 0, 0), BackColor = Color.FromArgb(17, 20, 31) };
        controls.Controls.Add(new Label { Text = "APUESTA", AutoSize = true, Margin = new Padding(20, 12, 8, 0), ForeColor = Color.Gainsboro });
        bet.Minimum = 1; bet.Maximum = 100; bet.Value = 5; bet.Width = 90; bet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        bet.BackColor = Color.FromArgb(36, 42, 59); bet.ForeColor = Color.White; bet.Margin = new Padding(0, 4, 18, 0);
        bet.ValueChanged += (_, _) => UpdateStats(); controls.Controls.Add(bet);
        spin.Text = "GIRAR"; spin.Width = 190; spin.Height = 48; spin.FlatStyle = FlatStyle.Flat;
        spin.FlatAppearance.BorderSize = 0; spin.BackColor = Color.FromArgb(255, 202, 73);
        spin.ForeColor = Color.FromArgb(54, 35, 4); spin.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        spin.Cursor = Cursors.Hand; spin.Click += (_, _) => StartSpin(); controls.Controls.Add(spin);
        Controls.Add(controls);

        message.Dock = DockStyle.Top; message.Height = 62; message.Text = "Pulsa GIRAR para empezar";
        message.TextAlign = ContentAlignment.MiddleCenter; message.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        Controls.Add(message);
        Controls.Add(new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Text = "TABLA DE PREMIOS\n3 iguales: x10     ·     2 iguales: x2     ·     TRES SIETES: x20\nCréditos virtuales. No se utiliza dinero real.",
            ForeColor = Color.FromArgb(197, 204, 220), BackColor = Color.FromArgb(23, 27, 41), Font = new Font("Segoe UI", 11) });
        animation.Interval = 85; animation.Tick += AnimationTick; UpdateStats();
    }

    private void ConfigureStat(Label target, TableLayoutPanel panel, int column)
    {
        target.Dock = DockStyle.Fill; target.TextAlign = ContentAlignment.MiddleCenter;
        target.Font = new Font("Segoe UI", 16, FontStyle.Bold); target.ForeColor = Color.FromArgb(255, 211, 87);
        panel.Controls.Add(target, column, 0);
    }
    private void UpdateStats()
    {
        creditsLabel.Text = "CRÉDITOS\n" + credits; betLabel.Text = "APUESTA\n" + bet.Value;
        winLabel.Text = "ÚLTIMO PREMIO\n" + lastWin;
    }
    private void StartSpin()
    {
        if (spinning) return; betValue = Decimal.ToInt32(bet.Value);
        if (credits < betValue) { message.Text = "No tienes créditos suficientes. Reinicia la partida."; return; }
        credits -= betValue; lastWin = 0; ticks = 0; spinning = true; spin.Enabled = false; bet.Enabled = false;
        message.Text = "¡Mucha suerte!"; UpdateStats(); animation.Start();
    }
    private void AnimationTick(object? sender, EventArgs e)
    {
        ticks++; foreach (var reel in reels) reel.Text = symbols[rng.Next(symbols.Length)];
        if (ticks < 18) return; animation.Stop();
        string[] result = new string[3];
        for (int i = 0; i < 3; i++) { result[i] = symbols[rng.Next(symbols.Length)]; reels[i].Text = result[i]; }
        int multiplier = 0; string outcome = "Esta vez no ha habido premio.";
        if (result[0] == "7️⃣" && result[1] == "7️⃣" && result[2] == "7️⃣") { multiplier = 20; outcome = "¡¡¡ JACKPOT: TRES SIETES !!!"; }
        else if (result[0] == result[1] && result[1] == result[2]) { multiplier = 10; outcome = "¡¡¡ TRES IGUALES !!!"; }
        else if (result[0] == result[1] || result[1] == result[2] || result[0] == result[2]) { multiplier = 2; outcome = "¡DOS IGUALES!"; }
        lastWin = betValue * multiplier; credits += lastWin;
        message.Text = lastWin > 0 ? outcome + "   +" + lastWin + " créditos" : outcome;
        if (lastWin > 0) SystemSounds.Asterisk.Play();
        spinning = false; spin.Enabled = true; bet.Enabled = true; UpdateStats();
    }
}
