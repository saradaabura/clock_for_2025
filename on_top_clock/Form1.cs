using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace on_top_clock
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private ContextMenuStrip menu;

        // --- Win32 API（タスクマネージャー級の最前面） ---
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_SHOWWINDOW = 0x0040;

        public Form1()
        {
            InitializeComponent();

            // --- ウィンドウ設定 ---
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.BackColor = Color.Black;
            this.Opacity = 0.6;
            this.DoubleBuffered = true;

            // --- タイマー ---
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            // --- 右クリックメニュー ---
            menu = new ContextMenuStrip();
            menu.Items.Add("終了", null, (s, e) => Application.Exit());
            this.ContextMenuStrip = menu;

            // --- ドラッグ移動 ---
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    this.Capture = false;
                    Message m = Message.Create(this.Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
                    this.WndProc(ref m);
                }
            };
        }

        // --- 毎秒呼ばれる：時計更新 + サイズ調整 ---
        private void Timer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();

            using Font font = new Font("Segoe UI", 48, FontStyle.Bold);
            using Font fontSmall = new Font("Segoe UI", 20, FontStyle.Bold);

            string timeText = DateTime.Now.ToString("HH:mm:ss");

            DateTime target = new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59);
            TimeSpan span = target - DateTime.Now;

            string countdownText =
                $"12/31 まであと {span.Days}日 {span.Hours}時間 {span.Minutes}分 {span.Seconds}秒";

            SizeF size1, size2;

            using (Graphics g = this.CreateGraphics())
            {
                size1 = g.MeasureString(timeText, font);
                size2 = g.MeasureString(countdownText, fontSmall);
            }

            int padX = 20;
            int padY = 10;

            this.Size = new Size(
                (int)Math.Max(size1.Width, size2.Width) + padX * 2,
                (int)(size1.Height + size2.Height) + padY * 2
            );
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTopMost();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            ApplyTopMost();
        }

        private void ApplyTopMost()
        {
            SetWindowPos(
                this.Handle,
                HWND_TOPMOST,
                0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            string timeText = DateTime.Now.ToString("HH:mm:ss");

            DateTime target = new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59);
            TimeSpan span = target - DateTime.Now;

            // 修正：DateTime.Now.Year を使って現在の年を動的に反映させる
            string countdownText =
                $"{DateTime.Now.Year}年が終わるまであと {span.Days}日 {span.Hours}時間 {span.Minutes}分 {span.Seconds}秒";

            using Font font = new Font("Segoe UI", 48, FontStyle.Bold);
            using Font fontSmall = new Font("Segoe UI", 16, FontStyle.Bold);
            using Brush brush = new SolidBrush(Color.White);

            int padX = 20;
            int padY = 10;

            // 時計
            e.Graphics.DrawString(timeText, font, brush, padX, padY);

            // カウントダウン
            float timeHeight = e.Graphics.MeasureString(timeText, font).Height;
            e.Graphics.DrawString(countdownText, fontSmall, brush, padX, padY + timeHeight);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var screen = Screen.PrimaryScreen.Bounds;
            double win_x = (0.72 * screen.Width);
            int window_x = (int)win_x;
            double win_y = (0.825 * screen.Height);
            int window_y = (int)win_y;

            this.Location = new Point(window_x, window_y);
        }
    }
}