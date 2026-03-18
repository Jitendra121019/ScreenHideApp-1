namespace WinFormsApp1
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
            btn_enableExclusion = new Button();
            btn_disableExclusion = new Button();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            txt_search = new TextBox();
            btn_search = new Button();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // btn_enableExclusion
            // 
            btn_enableExclusion.Location = new Point(851, 517);
            btn_enableExclusion.Name = "btn_enableExclusion";
            btn_enableExclusion.Size = new Size(152, 34);
            btn_enableExclusion.TabIndex = 0;
            btn_enableExclusion.Text = "Enable Exclusion";
            btn_enableExclusion.UseVisualStyleBackColor = true;
            btn_enableExclusion.Visible = false;
            btn_enableExclusion.Click += btn_enableExclusion_Click;
            // 
            // btn_disableExclusion
            // 
            btn_disableExclusion.Location = new Point(1009, 517);
            btn_disableExclusion.Name = "btn_disableExclusion";
            btn_disableExclusion.Size = new Size(178, 34);
            btn_disableExclusion.TabIndex = 1;
            btn_disableExclusion.Text = "Disable Exclusion";
            btn_disableExclusion.UseVisualStyleBackColor = true;
            btn_disableExclusion.Visible = false;
            btn_disableExclusion.Click += btn_disableExclusion_Click;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(12, 12);
            webView21.Name = "webView21";
            webView21.Size = new Size(1098, 873);
            webView21.TabIndex = 2;
            webView21.ZoomFactor = 1D;
            // 
            // txt_search
            // 
            txt_search.Location = new Point(30, 769);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(831, 31);
            txt_search.TabIndex = 3;
            txt_search.Visible = false;
            // 
            // btn_search
            // 
            btn_search.Location = new Point(631, 806);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(216, 34);
            btn_search.TabIndex = 4;
            btn_search.Text = "Search";
            btn_search.UseVisualStyleBackColor = true;
            btn_search.Visible = false;
            btn_search.Click += btn_search_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 887);
            Controls.Add(webView21);
            Controls.Add(btn_search);
            Controls.Add(txt_search);
            Controls.Add(btn_disableExclusion);
            Controls.Add(btn_enableExclusion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Location = new Point(750, 200);
            MinimizeBox = false;
            Name = "Form1";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.Manual;
            Text = "Form1";
            TopMost = true;
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_enableExclusion;
        private Button btn_disableExclusion;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private TextBox txt_search;
        private Button btn_search;
    }
}
