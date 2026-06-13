namespace Game
{
    partial class FormXOXO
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormXOXO));
            this.BotTurn = new System.Windows.Forms.Timer(this.components);
            this.Check = new System.Windows.Forms.Timer(this.components);
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblongoing = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblbscore = new System.Windows.Forms.Label();
            this.lblpscore = new System.Windows.Forms.Label();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblBot = new System.Windows.Forms.Label();
            this.btnstart = new Bunifu.Framework.UI.BunifuThinButton2();
            this.label5 = new System.Windows.Forms.Label();
            this.lbldraw = new System.Windows.Forms.Label();
            this.lblPlayer = new System.Windows.Forms.Label();
            this.bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BotTurn
            // 
            this.BotTurn.Interval = 1000;
            this.BotTurn.Tick += new System.EventHandler(this.BotTurn_Tick);
            // 
            // Check
            // 
            this.Check.Enabled = true;
            this.Check.Interval = 1;
            this.Check.Tick += new System.EventHandler(this.Check_Tick);
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox3);
            this.bunifuGradientPanel1.Controls.Add(this.bunifuCustomLabel1);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox2);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox1);
            this.bunifuGradientPanel1.Controls.Add(this.lblongoing);
            this.bunifuGradientPanel1.Controls.Add(this.label4);
            this.bunifuGradientPanel1.Controls.Add(this.label3);
            this.bunifuGradientPanel1.Controls.Add(this.label2);
            this.bunifuGradientPanel1.Controls.Add(this.label1);
            this.bunifuGradientPanel1.Controls.Add(this.lblbscore);
            this.bunifuGradientPanel1.Controls.Add(this.lblpscore);
            this.bunifuGradientPanel1.Controls.Add(this.btn9);
            this.bunifuGradientPanel1.Controls.Add(this.btn8);
            this.bunifuGradientPanel1.Controls.Add(this.btn7);
            this.bunifuGradientPanel1.Controls.Add(this.btn6);
            this.bunifuGradientPanel1.Controls.Add(this.btn5);
            this.bunifuGradientPanel1.Controls.Add(this.btn4);
            this.bunifuGradientPanel1.Controls.Add(this.btn3);
            this.bunifuGradientPanel1.Controls.Add(this.btn2);
            this.bunifuGradientPanel1.Controls.Add(this.btn1);
            this.bunifuGradientPanel1.Controls.Add(this.txtA);
            this.bunifuGradientPanel1.Controls.Add(this.lblBot);
            this.bunifuGradientPanel1.Controls.Add(this.btnstart);
            this.bunifuGradientPanel1.Controls.Add(this.label5);
            this.bunifuGradientPanel1.Controls.Add(this.lbldraw);
            this.bunifuGradientPanel1.Controls.Add(this.lblPlayer);
            this.bunifuGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.DarkRed;
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.DarkGoldenrod;
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.Sienna;
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.DarkOrchid;
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(704, 611);
            this.bunifuGradientPanel1.TabIndex = 14;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImage = global::Game.Properties.Resources.watermark_large_v1;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(41, 584);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(30, 30);
            this.pictureBox3.TabIndex = 28;
            this.pictureBox3.TabStop = false;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 8F);
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(3, 592);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(187, 16);
            this.bunifuCustomLabel1.TabIndex = 27;
            this.bunifuCustomLabel1.Text = "© 2017         | Aldren Marc Hallare";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::Game.Properties.Resources.PicBot;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(552, 102);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(140, 140);
            this.pictureBox2.TabIndex = 26;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::Game.Properties.Resources.PicUser;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(10, 102);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(140, 140);
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // lblongoing
            // 
            this.lblongoing.AutoSize = true;
            this.lblongoing.BackColor = System.Drawing.Color.Crimson;
            this.lblongoing.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.lblongoing.Location = new System.Drawing.Point(311, 568);
            this.lblongoing.Name = "lblongoing";
            this.lblongoing.Size = new System.Drawing.Size(79, 21);
            this.lblongoing.TabIndex = 24;
            this.lblongoing.Text = "Ongoing";
            this.lblongoing.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(595, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 37);
            this.label4.TabIndex = 23;
            this.label4.Text = "Bot";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(35, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 37);
            this.label3.TabIndex = 22;
            this.label3.Text = "Player";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(585, 289);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 37);
            this.label2.TabIndex = 21;
            this.label2.Text = "Score";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(38, 289);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 37);
            this.label1.TabIndex = 20;
            this.label1.Text = "Score";
            // 
            // lblbscore
            // 
            this.lblbscore.AutoSize = true;
            this.lblbscore.BackColor = System.Drawing.Color.Transparent;
            this.lblbscore.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblbscore.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblbscore.Location = new System.Drawing.Point(609, 326);
            this.lblbscore.Name = "lblbscore";
            this.lblbscore.Size = new System.Drawing.Size(32, 37);
            this.lblbscore.TabIndex = 17;
            this.lblbscore.Text = "0";
            // 
            // lblpscore
            // 
            this.lblpscore.AutoSize = true;
            this.lblpscore.BackColor = System.Drawing.Color.Transparent;
            this.lblpscore.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lblpscore.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblpscore.Location = new System.Drawing.Point(58, 326);
            this.lblpscore.Name = "lblpscore";
            this.lblpscore.Size = new System.Drawing.Size(32, 37);
            this.lblpscore.TabIndex = 16;
            this.lblpscore.Text = "0";
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn9.Enabled = false;
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn9.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn9.Location = new System.Drawing.Point(416, 419);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(130, 130);
            this.btn9.TabIndex = 9;
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn8.Enabled = false;
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn8.Location = new System.Drawing.Point(286, 419);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(130, 130);
            this.btn8.TabIndex = 8;
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7.Enabled = false;
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn7.Location = new System.Drawing.Point(156, 419);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(130, 130);
            this.btn7.TabIndex = 7;
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn6.Enabled = false;
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn6.Location = new System.Drawing.Point(416, 289);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(130, 130);
            this.btn6.TabIndex = 6;
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn5.Enabled = false;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn5.Location = new System.Drawing.Point(286, 289);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(130, 130);
            this.btn5.TabIndex = 5;
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4.Enabled = false;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn4.Location = new System.Drawing.Point(156, 289);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(130, 130);
            this.btn4.TabIndex = 4;
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn3.Enabled = false;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn3.Location = new System.Drawing.Point(416, 159);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(130, 130);
            this.btn3.TabIndex = 3;
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.Enabled = false;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn2.Location = new System.Drawing.Point(286, 159);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(130, 130);
            this.btn2.TabIndex = 2;
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1.Enabled = false;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.btn1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn1.Location = new System.Drawing.Point(156, 159);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(130, 130);
            this.btn1.TabIndex = 1;
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // txtA
            // 
            this.txtA.BackColor = System.Drawing.Color.PaleVioletRed;
            this.txtA.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtA.Enabled = false;
            this.txtA.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.txtA.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtA.Location = new System.Drawing.Point(0, 0);
            this.txtA.MaximumSize = new System.Drawing.Size(705, 96);
            this.txtA.MinimumSize = new System.Drawing.Size(705, 96);
            this.txtA.Multiline = true;
            this.txtA.Name = "txtA";
            this.txtA.ReadOnly = true;
            this.txtA.Size = new System.Drawing.Size(705, 96);
            this.txtA.TabIndex = 10;
            this.txtA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblBot
            // 
            this.lblBot.AutoSize = true;
            this.lblBot.BackColor = System.Drawing.Color.Transparent;
            this.lblBot.Font = new System.Drawing.Font("Segoe UI", 30F);
            this.lblBot.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblBot.Location = new System.Drawing.Point(599, 378);
            this.lblBot.Name = "lblBot";
            this.lblBot.Size = new System.Drawing.Size(55, 54);
            this.lblBot.TabIndex = 11;
            this.lblBot.Text = "--";
            // 
            // btnstart
            // 
            this.btnstart.ActiveBorderThickness = 1;
            this.btnstart.ActiveCornerRadius = 20;
            this.btnstart.ActiveFillColor = System.Drawing.Color.DarkRed;
            this.btnstart.ActiveForecolor = System.Drawing.Color.Transparent;
            this.btnstart.ActiveLineColor = System.Drawing.Color.Transparent;
            this.btnstart.BackColor = System.Drawing.Color.Transparent;
            this.btnstart.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnstart.BackgroundImage")));
            this.btnstart.ButtonText = "Start";
            this.btnstart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnstart.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnstart.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnstart.IdleBorderThickness = 1;
            this.btnstart.IdleCornerRadius = 20;
            this.btnstart.IdleFillColor = System.Drawing.Color.Crimson;
            this.btnstart.IdleForecolor = System.Drawing.Color.Transparent;
            this.btnstart.IdleLineColor = System.Drawing.Color.Transparent;
            this.btnstart.Location = new System.Drawing.Point(238, 545);
            this.btnstart.Margin = new System.Windows.Forms.Padding(8);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(231, 64);
            this.btnstart.TabIndex = 0;
            this.btnstart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(311, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 37);
            this.label5.TabIndex = 18;
            this.label5.Text = "Draw";
            // 
            // lbldraw
            // 
            this.lbldraw.AutoSize = true;
            this.lbldraw.BackColor = System.Drawing.Color.Transparent;
            this.lbldraw.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lbldraw.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbldraw.Location = new System.Drawing.Point(331, 125);
            this.lbldraw.Name = "lbldraw";
            this.lbldraw.Size = new System.Drawing.Size(32, 37);
            this.lbldraw.TabIndex = 19;
            this.lbldraw.Text = "0";
            // 
            // lblPlayer
            // 
            this.lblPlayer.AutoSize = true;
            this.lblPlayer.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer.Font = new System.Drawing.Font("Segoe UI", 30F);
            this.lblPlayer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPlayer.Location = new System.Drawing.Point(46, 378);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(55, 54);
            this.lblPlayer.TabIndex = 10;
            this.lblPlayer.Text = "--";
            // 
            // FormXOXO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 611);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(721, 661);
            this.Name = "FormXOXO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XOXO";
            this.Load += new System.EventHandler(this.FormStage1_Load);
            this.bunifuGradientPanel1.ResumeLayout(false);
            this.bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txtA;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel1;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Timer BotTurn;
        private System.Windows.Forms.Timer Check;
        private Bunifu.Framework.UI.BunifuThinButton2 btnstart;
        private System.Windows.Forms.Label lbldraw;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblbscore;
        private System.Windows.Forms.Label lblpscore;
        private System.Windows.Forms.Label lblBot;
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuCustomLabel lblongoing;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel1;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}