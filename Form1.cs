using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

namespace Embers
{
    public partial class Form1 : Form
    {
        private bool isInitialized = false;
        private const string ModernUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36";

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            PopulateMenus();
        }
        private void SetupUI()
        {
            webView21.Dock = DockStyle.Fill;
            webView21.Visible = false;
        }
        private void PopulateMenus()
        {
            var models = new List<AIModel>
            {
                new AIModel("Gemini", "https://gemini.google.com"),
                new AIModel("ChatGPT", "https://chatgpt.com"),
                new AIModel("Claude", "https://claude.ai"),
                new AIModel("Copilot", "https://copilot.microsoft.com"),
                new AIModel("Perplexity", "https://perplexity.ai"),
                new AIModel("DuckAI", "https://duck.ai"),
                new AIModel("Mistral", "https://chat.mistral.ai"),
                new AIModel("HuggingChat", "https://huggingface.co/chat"),
                new AIModel("DeepAI", "https://deepai.org/chat"),
                new AIModel("DeepSeek", "https://deep-seek.ai/chat"),
                new AIModel("Venice", "https://venice.ai/"),
                new AIModel("Arena", "https://arena.ai"),
                new AIModel("OpenRouter", "https://openrouter.ai/chat"),
                new AIModel("Lumo", "https://lumo.proton.me/guest")
            };

            foreach (var model in models)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(model.Name);
                item.Click += async (s, e) => await NavigateTo(model.Url);
                btnAI.DropDownItems.Add(item);
            }

            ToolStripMenuItem flushItem = new ToolStripMenuItem("Flush History");
            flushItem.Click += async (s, e) => await FlushData();
            btnOptions.DropDownItems.Add(flushItem);

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => Application.Exit();
            btnOptions.DropDownItems.Add(exitItem);
        }
        private async System.Threading.Tasks.Task NavigateTo(string url)
        {
            try
            {
                if (!isInitialized)
                {
                    await webView21.EnsureCoreWebView2Async();
                    webView21.CoreWebView2.Settings.UserAgent = ModernUserAgent;
                    isInitialized = true;
                }
                webView21.Visible = true;
                webView21.CoreWebView2.Navigate(url);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
        private async System.Threading.Tasks.Task FlushData()
        {
            if (webView21.CoreWebView2 != null)
            {
                await webView21.CoreWebView2.Profile.ClearBrowsingDataAsync();
                webView21.CoreWebView2.Navigate("about:blank");
                webView21.Visible = false;
                MessageBox.Show("Browsing data cleared.");
            }
        }
    public class AIModel
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public AIModel(string name, string url) { Name = name; Url = url; }
    }
    }
}