namespace Physics_Simulation
{
    partial class refractionQuestions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(refractionQuestions));
            bArrow = new System.Windows.Forms.PictureBox();
            fadeIn = new System.Windows.Forms.Timer(components);
            fadeOut = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            fParameter1 = new System.Windows.Forms.Label();
            fParameter2 = new System.Windows.Forms.Label();
            fParameter3 = new System.Windows.Forms.Label();
            promptText = new System.Windows.Forms.Label();
            mParameter = new System.Windows.Forms.TextBox();
            stats = new System.Windows.Forms.Label();
            generateQuestion = new System.Windows.Forms.Button();
            glossary = new System.Windows.Forms.LinkLabel();
            result = new System.Windows.Forms.Label();
            linesAnimate = new System.Windows.Forms.Timer(components);
            resetResult = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)bArrow).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // bArrow
            // 
            bArrow.BackColor = System.Drawing.Color.Transparent;
            bArrow.BackgroundImage = (System.Drawing.Image)resources.GetObject("bArrow.BackgroundImage");
            bArrow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            bArrow.Cursor = System.Windows.Forms.Cursors.Hand;
            bArrow.Location = new System.Drawing.Point(18, 56);
            bArrow.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            bArrow.Name = "bArrow";
            bArrow.Size = new System.Drawing.Size(77, 97);
            bArrow.TabIndex = 7;
            bArrow.TabStop = false;
            bArrow.Click += bArrow_Click;
            bArrow.MouseEnter += bArrow_MouseEnter;
            bArrow.MouseLeave += bArrow_MouseLeave;
            // 
            // fadeIn
            // 
            fadeIn.Enabled = true;
            fadeIn.Interval = 1;
            fadeIn.Tick += fadeIn_Tick;
            // 
            // fadeOut
            // 
            fadeOut.Interval = 1;
            fadeOut.Tick += fadeOut_Tick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            tableLayoutPanel1.BackgroundImage = (System.Drawing.Image)resources.GetObject("tableLayoutPanel1.BackgroundImage");
            tableLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.73421F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.78085F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.48494F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 3);
            tableLayoutPanel1.Controls.Add(stats, 3, 1);
            tableLayoutPanel1.Controls.Add(bArrow, 1, 1);
            tableLayoutPanel1.Controls.Add(generateQuestion, 1, 2);
            tableLayoutPanel1.Controls.Add(glossary, 3, 3);
            tableLayoutPanel1.Controls.Add(result, 2, 3);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.48152F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.98002F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.53846F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1200, 844);
            tableLayoutPanel1.TabIndex = 8;
            tableLayoutPanel1.CellPaint += tableLayoutPanel1_CellPaint;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = System.Drawing.Color.Black;
            flowLayoutPanel1.Controls.Add(fParameter1);
            flowLayoutPanel1.Controls.Add(fParameter2);
            flowLayoutPanel1.Controls.Add(fParameter3);
            flowLayoutPanel1.Controls.Add(promptText);
            flowLayoutPanel1.Controls.Add(mParameter);
            flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flowLayoutPanel1.Location = new System.Drawing.Point(18, 586);
            flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(356, 237);
            flowLayoutPanel1.TabIndex = 9;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // fParameter1
            // 
            fParameter1.AutoSize = true;
            fParameter1.Location = new System.Drawing.Point(4, 0);
            fParameter1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            fParameter1.Name = "fParameter1";
            fParameter1.Size = new System.Drawing.Size(125, 30);
            fParameter1.TabIndex = 0;
            fParameter1.Text = "fParameter1";
            // 
            // fParameter2
            // 
            fParameter2.AutoSize = true;
            fParameter2.Location = new System.Drawing.Point(4, 30);
            fParameter2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            fParameter2.Name = "fParameter2";
            fParameter2.Size = new System.Drawing.Size(125, 30);
            fParameter2.TabIndex = 1;
            fParameter2.Text = "fParameter2";
            // 
            // fParameter3
            // 
            fParameter3.AutoSize = true;
            fParameter3.Location = new System.Drawing.Point(4, 60);
            fParameter3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            fParameter3.Name = "fParameter3";
            fParameter3.Size = new System.Drawing.Size(125, 30);
            fParameter3.TabIndex = 11;
            fParameter3.Text = "fParameter3";
            // 
            // promptText
            // 
            promptText.AutoSize = true;
            promptText.ForeColor = System.Drawing.Color.Red;
            promptText.Location = new System.Drawing.Point(4, 90);
            promptText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            promptText.Name = "promptText";
            promptText.Size = new System.Drawing.Size(304, 30);
            promptText.TabIndex = 10;
            promptText.Text = "Enter missing parameter below:";
            // 
            // mParameter
            // 
            mParameter.Location = new System.Drawing.Point(4, 124);
            mParameter.Margin = new System.Windows.Forms.Padding(4);
            mParameter.Name = "mParameter";
            mParameter.Size = new System.Drawing.Size(132, 35);
            mParameter.TabIndex = 10;
            mParameter.TextChanged += mParameter_TextChanged;
            mParameter.KeyPress += mParameter_KeyPress;
            // 
            // stats
            // 
            stats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            stats.AutoSize = true;
            stats.Location = new System.Drawing.Point(961, 50);
            stats.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            stats.Name = "stats";
            stats.Size = new System.Drawing.Size(235, 90);
            stats.TabIndex = 11;
            stats.Text = "Percentage correct: N/A\r\nQuestions answered: 0\r\n\r\n";
            // 
            // generateQuestion
            // 
            generateQuestion.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            generateQuestion.AutoSize = true;
            generateQuestion.Cursor = System.Windows.Forms.Cursors.Hand;
            generateQuestion.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            generateQuestion.Location = new System.Drawing.Point(18, 431);
            generateQuestion.Margin = new System.Windows.Forms.Padding(4);
            generateQuestion.Name = "generateQuestion";
            generateQuestion.Size = new System.Drawing.Size(356, 147);
            generateQuestion.TabIndex = 8;
            generateQuestion.Text = "Generate Question";
            generateQuestion.UseVisualStyleBackColor = true;
            generateQuestion.Click += Test_Click;
            // 
            // glossary
            // 
            glossary.ActiveLinkColor = System.Drawing.Color.Navy;
            glossary.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            glossary.AutoSize = true;
            glossary.BackColor = System.Drawing.Color.Transparent;
            glossary.ForeColor = System.Drawing.Color.White;
            glossary.LinkColor = System.Drawing.Color.White;
            glossary.Location = new System.Drawing.Point(1088, 797);
            glossary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            glossary.Name = "glossary";
            glossary.Size = new System.Drawing.Size(108, 30);
            glossary.TabIndex = 12;
            glossary.TabStop = true;
            glossary.Text = "Extra Help";
            glossary.VisitedLinkColor = System.Drawing.Color.White;
            glossary.LinkClicked += glossary_LinkClicked;
            // 
            // result
            // 
            result.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            result.AutoSize = true;
            result.Location = new System.Drawing.Point(382, 797);
            result.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            result.Name = "result";
            result.Size = new System.Drawing.Size(0, 30);
            result.TabIndex = 10;
            result.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // linesAnimate
            // 
            linesAnimate.Interval = 1;
            linesAnimate.Tick += linesAnimate_Tick;
            // 
            // resetResult
            // 
            resetResult.Interval = 1000;
            resetResult.Tick += resetResult_Tick;
            // 
            // refractionQuestions
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(12F, 30F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ControlText;
            ClientSize = new System.Drawing.Size(1200, 844);
            Controls.Add(tableLayoutPanel1);
            ForeColor = System.Drawing.SystemColors.ControlLightLight;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4);
            Name = "refractionQuestions";
            Opacity = 0D;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "refractionQQuestions";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += refractionQQuestions_Load;
            ((System.ComponentModel.ISupportInitialize)bArrow).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox bArrow;
        private System.Windows.Forms.Timer fadeIn;
        private System.Windows.Forms.Timer fadeOut;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button generateQuestion;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label fParameter1;
        private System.Windows.Forms.Label fParameter2;
        private System.Windows.Forms.TextBox mParameter;
        private System.Windows.Forms.Label promptText;
        private System.Windows.Forms.Label fParameter3;
        private System.Windows.Forms.Timer linesAnimate;
        private System.Windows.Forms.Label result;
        private System.Windows.Forms.Label stats;
        private System.Windows.Forms.Timer resetResult;
        private System.Windows.Forms.LinkLabel glossary;
    }
}