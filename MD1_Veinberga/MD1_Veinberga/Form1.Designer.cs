namespace MD1_Veinberga
{
    partial class Form1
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
            this.openGLControl1 = new SharpGL.OpenGLControl();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Yellow_button = new System.Windows.Forms.Button();
            this.Blue_button = new System.Windows.Forms.Button();
            this.Green_button = new System.Windows.Forms.Button();
            this.Red_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.openGLControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // openGLControl1
            // 
            this.openGLControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.openGLControl1.DrawFPS = true;
            this.openGLControl1.FrameRate = 35;
            this.openGLControl1.Location = new System.Drawing.Point(0, 0);
            this.openGLControl1.Name = "openGLControl1";
            this.openGLControl1.OpenGLVersion = SharpGL.Version.OpenGLVersion.OpenGL2_1;
            this.openGLControl1.RenderContextType = SharpGL.RenderContextType.DIBSection;
            this.openGLControl1.RenderTrigger = SharpGL.RenderTrigger.TimerBased;
            this.openGLControl1.Size = new System.Drawing.Size(1202, 620);
            this.openGLControl1.TabIndex = 0;
            this.openGLControl1.OpenGLInitialized += new System.EventHandler(this.openGLControl1_OpenGLInitialized);
            this.openGLControl1.OpenGLDraw += new SharpGL.RenderEventHandler(this.openGLControl1_OpenGLDraw);
            this.openGLControl1.Load += new System.EventHandler(this.openGLControl1_Load);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Yellow_button
            // 
            this.Yellow_button.BackColor = System.Drawing.Color.Yellow;
            this.Yellow_button.Location = new System.Drawing.Point(529, 535);
            this.Yellow_button.Name = "Yellow_button";
            this.Yellow_button.Size = new System.Drawing.Size(80, 30);
            this.Yellow_button.TabIndex = 1;
            this.Yellow_button.Text = "yellow";
            this.Yellow_button.UseVisualStyleBackColor = false;
            this.Yellow_button.Click += new System.EventHandler(this.Yellow_button_Click);
            // 
            // Blue_button
            // 
            this.Blue_button.BackColor = System.Drawing.Color.Blue;
            this.Blue_button.Location = new System.Drawing.Point(615, 535);
            this.Blue_button.Name = "Blue_button";
            this.Blue_button.Size = new System.Drawing.Size(80, 30);
            this.Blue_button.TabIndex = 2;
            this.Blue_button.Text = "blue";
            this.Blue_button.UseVisualStyleBackColor = false;
            this.Blue_button.Click += new System.EventHandler(this.Blue_button_Click);
            // 
            // Green_button
            // 
            this.Green_button.BackColor = System.Drawing.Color.Lime;
            this.Green_button.Location = new System.Drawing.Point(529, 571);
            this.Green_button.Name = "Green_button";
            this.Green_button.Size = new System.Drawing.Size(80, 30);
            this.Green_button.TabIndex = 3;
            this.Green_button.Text = "green";
            this.Green_button.UseVisualStyleBackColor = false;
            this.Green_button.Click += new System.EventHandler(this.Green_button_Click);
            // 
            // Red_button
            // 
            this.Red_button.BackColor = System.Drawing.Color.Red;
            this.Red_button.Location = new System.Drawing.Point(615, 571);
            this.Red_button.Name = "Red_button";
            this.Red_button.Size = new System.Drawing.Size(80, 30);
            this.Red_button.TabIndex = 4;
            this.Red_button.Text = "red";
            this.Red_button.UseVisualStyleBackColor = false;
            this.Red_button.Click += new System.EventHandler(this.Red_button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 620);
            this.Controls.Add(this.Red_button);
            this.Controls.Add(this.Green_button);
            this.Controls.Add(this.Blue_button);
            this.Controls.Add(this.Yellow_button);
            this.Controls.Add(this.openGLControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.openGLControl1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private SharpGL.OpenGLControl openGLControl1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button Yellow_button;
        private System.Windows.Forms.Button Blue_button;
        private System.Windows.Forms.Button Green_button;
        private System.Windows.Forms.Button Red_button;
    }
}

