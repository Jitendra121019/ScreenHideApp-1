using Microsoft.Web.WebView2.Core;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Display affinity constants (per Win32 docs)
        private const uint WDA_NONE = 0x00000000;
        private const uint WDA_MONITOR = 0x00000001;
        private const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;  // Windows 10 2004+

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        public Form1()
        {
            InitializeComponent();
            this.Load += async (s, e) => await InitWebViewAsync();
            // Ensure we have an HWND before calling the API
            this.HandleCreated += (s, e) => TrySetExcludeFromCapture();

            txt_search.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NavigateSearch(); }
            };

        }

        private void TrySetExcludeFromCapture()
        {
            //var hwnd = new WindowInteropHelper(this).Handle;
            IntPtr hwnd = this.Handle;
            if (hwnd == IntPtr.Zero) return;

            // First try the modern 'exclude from capture'
            if (!SetWindowDisplayAffinity(hwnd, WDA_EXCLUDEFROMCAPTURE))
            {
                // Fallback for older Windows builds
                SetWindowDisplayAffinity(hwnd, WDA_MONITOR);
            }
        }

        private void btn_enableExclusion_Click(object sender, EventArgs e)
        {
            //var hwnd = new WindowInteropHelper(this).Handle;
            IntPtr hwnd = this.Handle;
            if (hwnd == IntPtr.Zero) return;

            if (!SetWindowDisplayAffinity(hwnd, WDA_EXCLUDEFROMCAPTURE))
            {
                SetWindowDisplayAffinity(hwnd, WDA_MONITOR);
            }
        }

        private void btn_disableExclusion_Click(object sender, EventArgs e)
        {
            //var hwnd = new WindowInteropHelper(this).Handle;
            IntPtr hwnd = this.Handle;
            if (hwnd == IntPtr.Zero) return;

            // Remove restriction
            SetWindowDisplayAffinity(hwnd, WDA_NONE);
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            NavigateSearch();
        }


        private async Task InitWebViewAsync()
        {
            try
            {
                await webView21.EnsureCoreWebView2Async();
                // Start page (optional)
                webView21.Source = new Uri("https://www.google.com");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2 initialization failed: {ex.Message}");
            }
        }

        private void NavigateSearch()
        {
            var query = txt_search.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Please enter something to search.");
                return;
            }

            string encoded = Uri.EscapeDataString(query);
            string url = $"https://www.google.com/search?q={encoded}";
            webView21.Source = new Uri(url);
        }

    }
}
