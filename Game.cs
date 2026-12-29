using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

class Game : Form
{
    const int N = 14, B = 200, W = N * B;
    float x = 1000, y = 1000, angle, speed;
    int money, gx, gy;
    readonly HashSet<Keys> keys = new HashSet<Keys>();
    readonly Random rnd = new Random();
    readonly Timer timer = new Timer();
    readonly Brush[] houses = { Brushes.SandyBrown, Brushes.IndianRed, Brushes.SteelBlue, Brushes.Gainsboro, Brushes.DarkSeaGreen };
    readonly Font font = new Font("Arial", 16, FontStyle.Bold);
    DateTime last = DateTime.Now;

    Game()
    {
        Text = "Город доставки";
        ClientSize = new Size(960, 540);
        DoubleBuffered = true;
        NewGoal();
        timer.Interval = 15;
        timer.Tick += delegate { Step(); Invalidate(); };
        timer.Start();
    }

    protected override bool IsInputKey(Keys k) { return true; }
    protected override void OnKeyDown(KeyEventArgs e) { keys.Add(e.KeyCode); }
    protected override void OnKeyUp(KeyEventArgs e) { keys.Remove(e.KeyCode); }
    protected override void OnDeactivate(EventArgs e) { keys.Clear(); base.OnDeactivate(e); }
    bool Down(Keys a, Keys b) { return keys.Contains(a) || keys.Contains(b); }

    void NewGoal()
    {
        do { gx = rnd.Next(1, N) * B; gy = rnd.Next(1, N) * B; }
        while (Math.Abs(gx - x) + Math.Abs(gy - y) < 600);
    }

    bool Blocked(float px, float py)
    {
        if (px < 0 || py < 0 || px >= W || py >= W) return true;
        float lx = px % B, ly = py % B;
        return lx > 40 && lx < 160 && ly > 40 && ly < 160;
    }

    void Step()
    {
        float d = (float)Math.Min((DateTime.Now - last).TotalSeconds, 0.05);
        last = DateTime.Now;
        bool nitro = keys.Contains(Keys.Space) || keys.Contains(Keys.ShiftKey);
        if (Down(Keys.Up, Keys.W) || nitro) speed += (nitro ? 500 : 250) * d;
