namespace Voyager
{
    partial class FormMain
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
            buttonGO = new Button();
            textBoxSearchBar = new TextBox();
            labelTitle = new Label();
            webView21Main = new Microsoft.Web.WebView2.WinForms.WebView2();
            buttonReset = new Button();
            webView212 = new Microsoft.Web.WebView2.WinForms.WebView2();
            textBoxSearchBar2 = new TextBox();
            buttonGo2 = new Button();
            buttonReset2 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)webView21Main).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webView212).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // buttonGO
            // 
            buttonGO.BackColor = Color.Bisque;
            buttonGO.Font = new Font("Stencil", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGO.ForeColor = Color.SaddleBrown;
            buttonGO.Location = new Point(21, 118);
            buttonGO.Margin = new Padding(5, 4, 5, 4);
            buttonGO.Name = "buttonGO";
            buttonGO.Size = new Size(218, 27);
            buttonGO.TabIndex = 0;
            buttonGO.Text = "Search";
            buttonGO.UseVisualStyleBackColor = false;
            buttonGO.Click += buttonGO_Click;
            // 
            // textBoxSearchBar
            // 
            textBoxSearchBar.BackColor = Color.Bisque;
            textBoxSearchBar.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSearchBar.ForeColor = Color.SaddleBrown;
            textBoxSearchBar.Location = new Point(21, 152);
            textBoxSearchBar.Margin = new Padding(5, 4, 5, 4);
            textBoxSearchBar.Name = "textBoxSearchBar";
            textBoxSearchBar.Size = new Size(658, 27);
            textBoxSearchBar.TabIndex = 1;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Stencil", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.SaddleBrown;
            labelTitle.Location = new Point(511, 9);
            labelTitle.Margin = new Padding(5, 0, 5, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(397, 95);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Voyager";
            // 
            // webView21Main
            // 
            webView21Main.AllowExternalDrop = true;
            webView21Main.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView21Main.CreationProperties = null;
            webView21Main.DefaultBackgroundColor = Color.White;
            webView21Main.Location = new Point(21, 187);
            webView21Main.Margin = new Padding(5, 4, 5, 4);
            webView21Main.Name = "webView21Main";
            webView21Main.Size = new Size(681, 356);
            webView21Main.Source = new Uri("http://www.google.com", UriKind.Absolute);
            webView21Main.TabIndex = 3;
            webView21Main.ZoomFactor = 1D;
            // 
            // buttonReset
            // 
            buttonReset.BackColor = Color.Bisque;
            buttonReset.Font = new Font("Stencil", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonReset.ForeColor = Color.SaddleBrown;
            buttonReset.Location = new Point(249, 118);
            buttonReset.Margin = new Padding(5, 4, 5, 4);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(198, 27);
            buttonReset.TabIndex = 4;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = false;
            buttonReset.Click += buttonReset_Click;
            // 
            // webView212
            // 
            webView212.AllowExternalDrop = true;
            webView212.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView212.CreationProperties = null;
            webView212.DefaultBackgroundColor = Color.White;
            webView212.Location = new Point(791, 187);
            webView212.Name = "webView212";
            webView212.Size = new Size(647, 357);
            webView212.Source = new Uri("http://google.com", UriKind.Absolute);
            webView212.TabIndex = 5;
            webView212.ZoomFactor = 1D;
            // 
            // textBoxSearchBar2
            // 
            textBoxSearchBar2.BackColor = Color.Bisque;
            textBoxSearchBar2.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSearchBar2.ForeColor = Color.SaddleBrown;
            textBoxSearchBar2.Location = new Point(791, 153);
            textBoxSearchBar2.Margin = new Padding(5, 4, 5, 4);
            textBoxSearchBar2.Name = "textBoxSearchBar2";
            textBoxSearchBar2.Size = new Size(647, 27);
            textBoxSearchBar2.TabIndex = 6;
            // 
            // buttonGo2
            // 
            buttonGo2.BackColor = Color.Bisque;
            buttonGo2.Font = new Font("Stencil", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGo2.ForeColor = Color.SaddleBrown;
            buttonGo2.Location = new Point(1220, 118);
            buttonGo2.Margin = new Padding(5, 4, 5, 4);
            buttonGo2.Name = "buttonGo2";
            buttonGo2.Size = new Size(218, 27);
            buttonGo2.TabIndex = 7;
            buttonGo2.Text = "Search";
            buttonGo2.UseVisualStyleBackColor = false;
            buttonGo2.Click += buttonGo2_Click;
            // 
            // buttonReset2
            // 
            buttonReset2.BackColor = Color.Bisque;
            buttonReset2.Font = new Font("Stencil", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonReset2.ForeColor = Color.SaddleBrown;
            buttonReset2.Location = new Point(1017, 118);
            buttonReset2.Margin = new Padding(5, 4, 5, 4);
            buttonReset2.Name = "buttonReset2";
            buttonReset2.Size = new Size(198, 27);
            buttonReset2.TabIndex = 8;
            buttonReset2.Text = "Reset";
            buttonReset2.UseVisualStyleBackColor = false;
            buttonReset2.Click += buttonReset2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = Properties.Resources.suitcase4;
            pictureBox1.Location = new Point(199, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(122, 95);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = Properties.Resources.worldmap2;
            pictureBox2.Location = new Point(1153, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(132, 95);
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkKhaki;
            ClientSize = new Size(1457, 556);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(buttonReset2);
            Controls.Add(buttonGo2);
            Controls.Add(textBoxSearchBar2);
            Controls.Add(webView212);
            Controls.Add(buttonReset);
            Controls.Add(webView21Main);
            Controls.Add(labelTitle);
            Controls.Add(textBoxSearchBar);
            Controls.Add(buttonGO);
            Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.SaddleBrown;
            Margin = new Padding(5, 4, 5, 4);
            Name = "FormMain";
            Text = "Voyager";
            ((System.ComponentModel.ISupportInitialize)webView21Main).EndInit();
            ((System.ComponentModel.ISupportInitialize)webView212).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonGO;
        private TextBox textBoxSearchBar;
        private Label labelTitle;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21Main;
        private Button buttonReset;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView212;
        private TextBox textBoxSearchBar2;
        private Button buttonGo2;
        private Button buttonReset2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}
