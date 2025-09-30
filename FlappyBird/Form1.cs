using System.Drawing.Drawing2D;
namespace FlappyBird;

public partial class Form1 : Form
{
    private int gravity = 2;
    private int velocity = 0;
    private int pipeSpeed = 5;
    private int score = 0;
    private bool isGameOver = false;
    private Bitmap? birdTexture;
    private Bitmap? pipeTexture;
    private Bitmap? groundTexture;
    private LinearGradientBrush? skyBrush;
	private int flapStrength = 9;
	private float birdAngle = 0f;
	private int wingFrame = 1;
	private int wingTick = 0;

    public Form1()
    {
        InitializeComponent();
        ResetGame();
        EnableDoubleBuffering();
        LoadDefaultTextures();
        this.Paint += Form1_Paint;
    }

    private void ResetGame()
    {
        isGameOver = false;
        score = 0;
        velocity = 0;
        gravity = 2;
        pipeSpeed = 5;
		birdAngle = 0f;
		wingFrame = 1;
		wingTick = 0;

        bird.Location = new Point(80, 150);

        // Rasgele aralik acikligi icin borulari ayarla
        var rnd = new Random();
        int gapTopHeight = rnd.Next(80, 200);
        int gapSize = 120; // borular arasindaki aciklik
        pipeTop.Location = new Point(400, 0);
        pipeTop.Size = new Size(70, gapTopHeight);
        pipeBottom.Location = new Point(400, gapTopHeight + gapSize);
        pipeBottom.Size = new Size(70, 500 - (gapTopHeight + gapSize));

        scoreText.Text = $"Skor: {score}";
        gameTimer.Start();
    }

    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        if (isGameOver) return;

        // Kus fizik
        velocity += gravity;
        bird.Top += velocity;

		// Kus acisi
		birdAngle = Math.Clamp(birdAngle + 0.04f, -0.7f, 1.0f);
		if (velocity < 0) birdAngle = -0.6f;

        // Borulari sola hareket ettir
        pipeTop.Left -= pipeSpeed;
        pipeBottom.Left -= pipeSpeed;

        // Borular ekranin solundan cikarsa saga resetle ve skor arttir
        if (pipeTop.Right < 0)
        {
            var rnd = new Random();
            int gapTopHeight = rnd.Next(80, 220);
            int gapSize = 120;
            int startX = this.ClientSize.Width + 50;

            pipeTop.Left = startX;
            pipeTop.Size = new Size(70, gapTopHeight);
            pipeBottom.Left = startX;
            pipeBottom.Top = gapTopHeight + gapSize;
            pipeBottom.Size = new Size(70, Math.Max(0, this.ClientSize.Height - pipeBottom.Top - ground.Height));

            score++;
            scoreText.Text = $"Skor: {score}";
            if (score % 5 == 0) pipeSpeed++; // zorluk artisi
        }

        // Zemin ve ekran disi carpismasi
        if (bird.Bounds.IntersectsWith(ground.Bounds) || bird.Top < 0)
        {
            EndGame();
            return;
        }

        // Borularla carpismasi
        if (bird.Bounds.IntersectsWith(pipeTop.Bounds) || bird.Bounds.IntersectsWith(pipeBottom.Bounds))
        {
            EndGame();
            return;
        }

		// Kanat animasyonu
		wingTick++;
		if (wingTick % 5 == 0)
		{
			wingFrame = (wingFrame + 1) % 3;
		}
		UpdateBirdSprite();

        // Ekrani yeniden ciz
        this.Invalidate();
    }

    private void EndGame()
    {
        isGameOver = true;
        gameTimer.Stop();
        scoreText.Text = $"Oyun Bitti! Skor: {score}  - Yeniden baslatmak icin Space";
    }

    private void Flap()
    {
        if (isGameOver)
        {
            ResetGame();
            return;
        }
		// ani yukari hiz
		velocity = -flapStrength;
		birdAngle = -0.7f;
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            Flap();
        }
    }

    private void Form1_KeyUp(object? sender, KeyEventArgs e)
    {
        // istege bagli: basili iken farkli davranis istemiyoruz
    }

    private void EnableDoubleBuffering()
    {
        this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        this.UpdateStyles();
    }

    private void LoadDefaultTextures()
    {
        // Basit gradientli sema ve minimal doku olusturma (harici dosyaya gerek yok)
        skyBrush = new LinearGradientBrush(new Rectangle(Point.Empty, this.ClientSize), Color.SkyBlue, Color.LightCyan, LinearGradientMode.Vertical);

        // Boru dokusu
        pipeTexture = new Bitmap(70, 200);
        using (var g = Graphics.FromImage(pipeTexture))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var grad = new LinearGradientBrush(new Rectangle(0, 0, pipeTexture.Width, pipeTexture.Height), Color.FromArgb(40, 160, 60), Color.FromArgb(20, 100, 40), LinearGradientMode.Horizontal);
            g.FillRectangle(grad, 0, 0, pipeTexture.Width, pipeTexture.Height);
            using var pen = new Pen(Color.FromArgb(30, 80, 30), 3);
            for (int y = 10; y < pipeTexture.Height; y += 20) g.DrawLine(pen, 5, y, pipeTexture.Width - 5, y + 4);
        }

        // Zemin dokusu
        groundTexture = new Bitmap(400, 70);
        using (var g = Graphics.FromImage(groundTexture))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var grad = new LinearGradientBrush(new Rectangle(0, 0, groundTexture.Width, groundTexture.Height), Color.SandyBrown, Color.SaddleBrown, LinearGradientMode.Vertical);
            g.FillRectangle(grad, 0, 0, groundTexture.Width, groundTexture.Height);
            using var pen = new Pen(Color.FromArgb(120, 80, 40), 2);
            for (int x = 0; x < groundTexture.Width; x += 14) g.DrawArc(pen, x, 30, 14, 14, 0, 180);
        }

		// Kus icin 3 karelik sprite sheet
		birdTexture = new Bitmap(bird.Width * 3, bird.Height);
		using (var g = Graphics.FromImage(birdTexture))
		{
			g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			g.Clear(Color.Transparent);
			for (int frame = 0; frame < 3; frame++)
			{
				int ox = frame * bird.Width;
				using var body = new SolidBrush(Color.Gold);
				using var wing = new SolidBrush(Color.Orange);
				using var beak = new SolidBrush(Color.OrangeRed);
				using var eye = new SolidBrush(Color.White);
				using var pupil = new SolidBrush(Color.Black);
				g.FillEllipse(body, ox + 0, 5, bird.Width - 6, bird.Height - 6);
				int wy = 8 + (frame == 0 ? 6 : frame == 1 ? 3 : 0);
				g.FillEllipse(wing, ox + 8, wy, bird.Width / 2, bird.Height / 3);
				g.FillPolygon(beak, new[] { new Point(ox + bird.Width - 10, bird.Height / 2 - 3), new Point(ox + bird.Width, bird.Height / 2), new Point(ox + bird.Width - 10, bird.Height / 2 + 3) });
				g.FillEllipse(eye, ox + bird.Width - 18, 6, 10, 10);
				g.FillEllipse(pupil, ox + bird.Width - 15, 9, 4, 4);
			}
		}

		UpdateBirdSprite();
        pipeTop.Image = pipeTexture;
        pipeBottom.Image = pipeTexture;
        ground.Image = groundTexture;
    }

    private void Form1_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

        if (skyBrush == null || skyBrush.Rectangle.Size != this.ClientSize)
        {
            skyBrush?.Dispose();
            skyBrush = new LinearGradientBrush(new Rectangle(Point.Empty, this.ClientSize), Color.SkyBlue, Color.LightCyan, LinearGradientMode.Vertical);
        }

		g.FillRectangle(skyBrush, new Rectangle(Point.Empty, this.ClientSize));

		// Kusu aci ile donerek ciz (merkezi etrafinda)
		if (birdTexture != null && bird.Image is Bitmap)
		{
			var center = new PointF(bird.Left + bird.Width / 2f, bird.Top + bird.Height / 2f);
			g.TranslateTransform(center.X, center.Y);
			g.RotateTransform(birdAngle * 60f);
			g.TranslateTransform(-center.X, -center.Y);
			g.DrawImage(bird.Image, bird.Bounds);
			g.ResetTransform();
		}
    }

    private void Form1_Resize(object? sender, EventArgs e)
    {
        // Arka plan gradientini guncelle
        skyBrush?.Dispose();
        skyBrush = new LinearGradientBrush(new Rectangle(Point.Empty, this.ClientSize), Color.SkyBlue, Color.LightCyan, LinearGradientMode.Vertical);
        this.Invalidate();
    }

    private void pipe_SizeChanged(object? sender, EventArgs e)
    {
        // Boru dokusunu yeniden orantila
        if (pipeTexture != null)
        {
            (sender as PictureBox)!.Image = new Bitmap(pipeTexture, (sender as PictureBox)!.Size);
        }
    }

    private void ground_SizeChanged(object? sender, EventArgs e)
    {
        if (groundTexture != null)
        {
            ground.Image = new Bitmap(groundTexture, ground.Size);
        }
    }

    private void UpdateBirdSprite()
    {
        if (birdTexture == null) return;
        int srcX = wingFrame * bird.Width;
        var src = new Rectangle(srcX, 0, bird.Width, bird.Height);
        using var frame = birdTexture.Clone(src, birdTexture.PixelFormat);
        var old = bird.Image;
        bird.Image = new Bitmap(frame, bird.Size);
        old?.Dispose();
    }
}
