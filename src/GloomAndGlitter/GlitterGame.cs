using GloomAndGlitter.Audio;
using GloomAndGlitter.Core;
using GloomAndGlitter.Save;
using GloomAndGlitter.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GloomAndGlitter;

/// <summary>
/// Game host: owns the device, the 480x270 virtual screen, input, audio and the active scene.
/// Command line: <c>--capture &lt;dir&gt;</c> plays a scripted tour and saves screenshots;
/// <c>--frames &lt;n&gt;</c> exits after n frames (smoke testing).
/// </summary>
public sealed class GlitterGame : Game
{
    public const int VirtualWidth = 480, VirtualHeight = 270;

    private readonly GraphicsDeviceManager _gdm;
    private SpriteBatch _sb = null!;
    private Scene _scene = null!;
    private Scene? _next;
    private readonly string[] _args;
    private int _frame, _maxFrames = -1;
    private AutoPilot? _autopilot;

    public GlitterGame(string[] args)
    {
        _args = args;
        Settings = SaveSystem.LoadSettings();
        _gdm = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = VirtualWidth * Math.Clamp(Settings.WindowScale, 1, 6),
            PreferredBackBufferHeight = VirtualHeight * Math.Clamp(Settings.WindowScale, 1, 6),
            SynchronizeWithVerticalRetrace = true,
            IsFullScreen = Settings.Fullscreen,
            HardwareModeSwitch = false,
        };
        Window.AllowUserResizing = true;
        Window.Title = "Gloom & Glitter";
        IsMouseVisible = false;
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1 / 60.0);
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "--frames" && int.TryParse(args[i + 1], out var n)) _maxFrames = n;
    }

    public Assets Assets { get; private set; } = null!;
    public AudioManager Audio { get; } = new();
    public Input Input { get; } = new();
    public SettingsData Settings { get; }
    public RenderTarget2D Final { get; private set; } = null!;
    public float TotalTime { get; private set; }

    protected override void LoadContent()
    {
        _sb = new SpriteBatch(GraphicsDevice);
        Final = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);
        Assets = new Assets(GraphicsDevice);
        Audio.Initialize();
        ApplySettings();
        var captureIdx = Array.IndexOf(_args, "--capture");
        var rushIdx = Array.IndexOf(_args, "--bossrush");
        if (captureIdx >= 0 && captureIdx + 1 < _args.Length)
            _autopilot = new AutoPilot(this, _args[captureIdx + 1], bossRush: false);
        else if (rushIdx >= 0 && rushIdx + 1 < _args.Length)
        {
            _autopilot = new AutoPilot(this, _args[rushIdx + 1], bossRush: true);
            IsFixedTimeStep = false; // simulate as fast as the machine allows
        }
        if (_autopilot != null) Input.Override = _autopilot.Held;
        _scene = new TitleScene(this);
    }

    public void ApplySettings()
    {
        Audio.MusicVolume = Settings.MusicVolume;
        Audio.SfxVolume = Settings.SfxVolume;
        if (_gdm.IsFullScreen != Settings.Fullscreen)
        {
            _gdm.IsFullScreen = Settings.Fullscreen;
            if (!Settings.Fullscreen)
            {
                _gdm.PreferredBackBufferWidth = VirtualWidth * Settings.WindowScale;
                _gdm.PreferredBackBufferHeight = VirtualHeight * Settings.WindowScale;
            }
            else
            {
                _gdm.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                _gdm.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            }
            _gdm.ApplyChanges();
        }
    }

    public void SetWindowScale(int scale)
    {
        Settings.WindowScale = Math.Clamp(scale, 1, 6);
        if (_gdm.IsFullScreen) return;
        _gdm.PreferredBackBufferWidth = VirtualWidth * Settings.WindowScale;
        _gdm.PreferredBackBufferHeight = VirtualHeight * Settings.WindowScale;
        _gdm.ApplyChanges();
    }

    public void ChangeScene(Scene next) => _next = next;

    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        dt = MathF.Min(dt, 1 / 20f);
        if (_autopilot is { BossRush: true }) dt = 1 / 60f;
        TotalTime += dt;
        _autopilot?.Update(dt, _scene);
        Input.Update(IsActive || _autopilot != null);
        if (Input.KeyPressed(Keys.F11) || (Input.KeyHeld(Keys.LeftAlt) && Input.KeyPressed(Keys.Enter)))
        {
            Settings.Fullscreen = !Settings.Fullscreen;
            ApplySettings();
            SaveSystem.SaveSettings(Settings);
        }
        _scene.Update(dt);
        if (_next != null)
        {
            (_scene as IDisposable)?.Dispose();
            _scene = _next;
            _next = null;
            Input.Consume();
        }
        Audio.Update(dt);
        _frame++;
        if (_maxFrames > 0 && _frame >= _maxFrames) Exit();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_autopilot is { BossRush: true, WantsFrame: false }) return;
        GraphicsDevice.SetRenderTarget(Final);
        GraphicsDevice.Clear(Color.Black);
        _scene.Draw(_sb);
        _autopilot?.AfterDraw(_scene);

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        var pp = GraphicsDevice.PresentationParameters;
        float scale = MathF.Min(pp.BackBufferWidth / (float)VirtualWidth, pp.BackBufferHeight / (float)VirtualHeight);
        if (scale >= 1) scale = MathF.Floor(scale);
        int w = (int)(VirtualWidth * scale), h = (int)(VirtualHeight * scale);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(Final, new Rectangle((pp.BackBufferWidth - w) / 2, (pp.BackBufferHeight - h) / 2, w, h), Color.White);
        _sb.End();
        base.Draw(gameTime);
    }

    /// <summary>Copies the current virtual screen into a <see cref="Canvas"/> (for screenshots).</summary>
    public Canvas GrabFrame()
    {
        var c = new Canvas(VirtualWidth, VirtualHeight);
        Final.GetData(c.Pixels);
        for (int i = 0; i < c.Pixels.Length; i++) c.Pixels[i].A = 255;
        return c;
    }

    protected override void UnloadContent()
    {
        (_scene as IDisposable)?.Dispose();
        Audio.Dispose();
        Assets.Dispose();
        Final.Dispose();
        base.UnloadContent();
    }
}
