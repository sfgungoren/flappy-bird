namespace FlappyBird;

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
        this.components = new System.ComponentModel.Container();
        this.gameTimer = new System.Windows.Forms.Timer(this.components);
        this.bird = new System.Windows.Forms.PictureBox();
        this.pipeTop = new System.Windows.Forms.PictureBox();
        this.pipeBottom = new System.Windows.Forms.PictureBox();
        this.ground = new System.Windows.Forms.PictureBox();
        this.scoreText = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.bird)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.ground)).BeginInit();
        this.SuspendLayout();
        // 
        // gameTimer
        // 
        this.gameTimer.Enabled = true;
        this.gameTimer.Interval = 16;
        this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
        // 
        // bird
        // 
        this.bird.BackColor = System.Drawing.Color.Gold;
        this.bird.Location = new System.Drawing.Point(80, 150);
        this.bird.Name = "bird";
        this.bird.Size = new System.Drawing.Size(40, 30);
        this.bird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.bird.TabIndex = 0;
        this.bird.TabStop = false;
        // 
        // pipeTop
        // 
        this.pipeTop.BackColor = System.Drawing.Color.ForestGreen;
        this.pipeTop.Location = new System.Drawing.Point(400, 0);
        this.pipeTop.Name = "pipeTop";
        this.pipeTop.Size = new System.Drawing.Size(70, 150);
        this.pipeTop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.pipeTop.TabIndex = 1;
        this.pipeTop.TabStop = false;
        // 
        // pipeBottom
        // 
        this.pipeBottom.BackColor = System.Drawing.Color.ForestGreen;
        this.pipeBottom.Location = new System.Drawing.Point(400, 280);
        this.pipeBottom.Name = "pipeBottom";
        this.pipeBottom.Size = new System.Drawing.Size(70, 200);
        this.pipeBottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.pipeBottom.TabIndex = 2;
        this.pipeBottom.TabStop = false;
        // 
        // ground
        // 
        this.ground.BackColor = System.Drawing.Color.SaddleBrown;
        this.ground.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.ground.Location = new System.Drawing.Point(0, 430);
        this.ground.Name = "ground";
        this.ground.Size = new System.Drawing.Size(420, 70);
        this.ground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.ground.TabIndex = 3;
        this.ground.TabStop = false;
        // 
        // scoreText
        // 
        this.scoreText.AutoSize = true;
        this.scoreText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.scoreText.ForeColor = System.Drawing.Color.White;
        this.scoreText.BackColor = System.Drawing.Color.Transparent;
        this.scoreText.Location = new System.Drawing.Point(12, 9);
        this.scoreText.Name = "scoreText";
        this.scoreText.Size = new System.Drawing.Size(99, 25);
        this.scoreText.TabIndex = 4;
        this.scoreText.Text = "Skor: 0";
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.SkyBlue;
        this.ClientSize = new System.Drawing.Size(420, 500);
        this.Controls.Add(this.scoreText);
        this.Controls.Add(this.ground);
        this.Controls.Add(this.pipeBottom);
        this.Controls.Add(this.pipeTop);
        this.Controls.Add(this.bird);
        this.Name = "Form1";
        this.Text = "Flappy Bird";
        this.KeyPreview = true;
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
        this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
        this.Resize += new System.EventHandler(this.Form1_Resize);
        this.pipeTop.SizeChanged += new System.EventHandler(this.pipe_SizeChanged);
        this.pipeBottom.SizeChanged += new System.EventHandler(this.pipe_SizeChanged);
        this.ground.SizeChanged += new System.EventHandler(this.ground_SizeChanged);
        ((System.ComponentModel.ISupportInitialize)(this.bird)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.ground)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Timer gameTimer;
    private System.Windows.Forms.PictureBox bird;
    private System.Windows.Forms.PictureBox pipeTop;
    private System.Windows.Forms.PictureBox pipeBottom;
    private System.Windows.Forms.PictureBox ground;
    private System.Windows.Forms.Label scoreText;
}
