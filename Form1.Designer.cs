namespace Embers
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            statusStrip1 = new StatusStrip();
            btnAI = new ToolStripDropDownButton();
            btnOptions = new ToolStripDropDownButton();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(0, 1);
            webView21.Name = "webView21";
            webView21.Size = new Size(1165, 689);
            webView21.TabIndex = 0;
            webView21.ZoomFactor = 1D;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { btnAI, btnOptions });
            statusStrip1.Location = new Point(0, 693);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1165, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // btnAI
            // 
            btnAI.Image = (Image)resources.GetObject("btnAI.Image");
            btnAI.ImageTransparentColor = Color.Magenta;
            btnAI.Name = "btnAI";
            btnAI.Size = new Size(92, 20);
            btnAI.Text = "&Ai Services";
            // 
            // btnOptions
            // 
            btnOptions.Image = (Image)resources.GetObject("btnOptions.Image");
            btnOptions.ImageTransparentColor = Color.Magenta;
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new Size(78, 20);
            btnOptions.Text = "&Options";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1165, 715);
            Controls.Add(webView21);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Embers";
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private StatusStrip statusStrip1;
        private ToolStripDropDownButton btnOptions;
        private ToolStripDropDownButton btnAI;
    }
}
