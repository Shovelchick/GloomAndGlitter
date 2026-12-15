using GloomAndGlitter.Art;
using GloomAndGlitter.Audio;
using GloomAndGlitter.Core;
using GloomAndGlitter.Save;
using GloomAndGlitter.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GloomAndGlitter.Scenes;

/// <summary>Title screen: a gloomy cathedral, one extremely well-lit hero.</summary>
public sealed class TitleScene : Scene
{
    private readonly string[] _rows = ["New Game", "Continue", "Settings", "Quit"];
    private readonly Particles _fx = new();
    private int _sel;
    private float _time;
    private bool _confirmOverwrite;
    private IOverlay? _overlay;
    private readonly bool _hasSave;

    public TitleScene(GlitterGame game) : base(game)
    {
        _hasSave = SaveSystem.HasSave;
        _sel = _hasSave ? 1 : 0;
        game.Audio.PlayMusic("title");
        game.Assets.SetPlayerLook(PlayerLook.Default);
    }

    public override void Update(float dt)
    {
        _time += dt;
        _fx.Update(dt);
        if (Random.Shared.Next(3) == 0)
            _fx.Spawn(new Vector2(392 + _fx.R(-30, 30), 210 + _fx.R(-30, 10)), new Vector2(_fx.R(-20, 20), _fx.R(-40, -10)), Color.White, 1.2f, ParticleKind.Sparkle, rainbow: true);
        if (Random.Shared.Next(10) == 0)
            _fx.Spawn(new Vector2(_fx.R(0, 480), 280), new Vector2(_fx.R(-5, 5), _fx.R(-30, -15)), new Color(255, 170, 90), 6, ParticleKind.Ember, 1, additive: true);

        if (_overlay != null)
        {
            if (!_overlay.Update(dt)) { _overlay = null; Game.Input.Consume(); }
            return;
        }
        var i = Game.Input;
        if (i.Pressed(GameAction.Up)) { Move(-1); }
        if (i.Pressed(GameAction.Down)) { Move(1); }
        if (i.Pressed(GameAction.Confirm))
        {
            Game.Audio.Play(Sfx.MenuSelect);
            switch (_sel)
            {
                case 0:
                    if (_hasSave && !_confirmOverwrite) { _confirmOverwrite = true; return; }
                    var state = GameState.NewGame();
                    SaveSystem.Save(state);
                    _fx.Fabulous(new Vector2(392, 206), 80, 200);
                    Game.Audio.Play(Sfx.Pose);
                    Game.ChangeScene(new GameplayScene(Game, state, WorldData.StartLevel, 'P', intro: true));
                    break;
                case 1:
                    var loaded = SaveSystem.Load();
                    if (loaded == null) { Game.Audio.Play(Sfx.Hurt, 0.4f); return; }
                    Game.ChangeScene(new GameplayScene(Game, loaded, loaded.SaveLevel, loaded.SaveMarker));
                    break;
                case 2:
                    _overlay = new SettingsMenu(Game);
                    break;
                case 3:
                    Game.Exit();
                    break;
            }
        }
    }

    private void Move(int d)
    {
        _confirmOverwrite = false;
        do _sel = (_sel + d + _rows.Length) % _rows.Length;
        while (_sel == 1 && !_hasSave);
        Game.Audio.Play(Sfx.MenuMove);
    }

    public override void Draw(SpriteBatch sb)
    {
        var a = Game.Assets;
        var f = a.Font;
        var (_, far, mid) = a.Area("cathedral");
        sb.Begin(samplerState: SamplerState.PointWrap);
        sb.Draw(far, new Rectangle(0, -10, 480, 288), new Rectangle((int)(_time * 4), 0, 480, 288), new Color(90, 80, 110));
        sb.Draw(mid, new Rectangle(0, -10, 480, 288), new Rectangle((int)(_time * 10), 0, 480, 288), new Color(110, 100, 130));
        sb.End();

        sb.Begin(blendState: BlendState.Additive, samplerState: SamplerState.LinearClamp);
        // spotlight on Lux, the only colourful thing for miles
        sb.Draw(a.Light, new Vector2(392, 206), null, ColorUtil.Rainbow(_time * 0.2f) * 0.35f, 0, new Vector2(64), 1.3f, SpriteEffects.None, 0);
        sb.Draw(a.Light, new Vector2(392, 206), null, new Color(255, 255, 255) * 0.25f, 0, new Vector2(64), 0.7f, SpriteEffects.None, 0);
        _fx.Draw(sb, a, _time, additivePass: true);
        sb.End();

        sb.Begin(samplerState: SamplerState.PointClamp);
        sb.Draw(a.Vignette, Vector2.Zero, Color.White);
        _fx.Draw(sb, a, _time, additivePass: false);
        var pose = a.Player[PlayerAnim.Pose];
        sb.Draw(pose[(int)(_time * 1.5f) % pose.Length], new Vector2(392, 238), null, Color.White, 0, new Vector2(16, 31), 2, SpriteEffects.None, 0);

        // title lockup
        string gloom = "GLOOM";
        var gs = f.Measure(gloom, 5);
        f.Draw(sb, gloom, new Vector2(240 - gs.X / 2 + 2, 30 + 2), new Color(90, 0, 20), 5);
        f.Draw(sb, gloom, new Vector2(240 - gs.X / 2, 30), Ui.Bone, 5);
        string glitter = "& GLITTER";
        var gl = f.Measure(glitter, 3);
        f.DrawRainbow(sb, glitter, new Vector2(240 - gl.X / 2, 76), _time, 3);
        f.DrawCentered(sb, "A gothic Metroidvania, served with a side of sequins", 240, 106, Ui.Dim);

        for (int n = 0; n < _rows.Length; n++)
        {
            bool disabled = n == 1 && !_hasSave;
            int y = 128 + n * 14;
            var label = _rows[n];
            if (n == 0 && _confirmOverwrite) label = "Overwrite save? Confirm again";
            var size = f.Measure(label);
            if (n == _sel)
            {
                f.DrawRainbow(sb, label, new Vector2(240 - size.X / 2, y), _time, 1, wave: false);
                sb.Draw(a.Heart, new Vector2(240 - size.X / 2 - 12, y + 1), ColorUtil.Rainbow(_time));
            }
            else f.DrawShadow(sb, label, new Vector2(240 - size.X / 2, y), disabled ? new Color(70, 60, 80) : Ui.Bone);
        }
        f.DrawShadow(sb, "Arrows move  Z jump  X attack  C dash  V bomb  T pose  Up interact  I wardrobe  M map", new Vector2(10, 258), Ui.Dim);
        f.DrawShadow(sb, "v0.0.1", new Vector2(444, 4), new Color(80, 70, 90));
        _overlay?.Draw(sb);
        sb.End();
    }
}

/// <summary>Ending: the sun rises in every colour, followed by credits and stats.</summary>
public sealed class CreditsScene : Scene
{
    private readonly GameState _state;
    private readonly Particles _fx = new();
    private float _time;

    private static readonly string[] Lines =
    [
        "GLOOM & GLITTER", "", "Starring", "LUX VALENTINE", "as herself", "",
        "With", "Vesper, Gargoyle of the Bell Tower", "Archdeacon Morrowgrave", "The Ossuary Warden", "Mother Marrow",
        "Blackfang", "Selenne, Widow of the Moon", "Sir Hollowmere", "Count Vauclair", "and Madame Hemlock as the shopkeeper", "",
        "All art and music generated procedurally", "Built with MonoGame", "", "Thank you for playing.", "Stay fabulous. Stay gothic. Stay you.",
    ];

    public CreditsScene(GlitterGame game, GameState state) : base(game)
    {
        _state = state;
        state.Flags.Add("game:complete");
        SaveSystem.Save(state);
        game.Audio.PlayMusic("title");
        game.Audio.Play(Sfx.Fanfare);
    }

    public override void Update(float dt)
    {
        _time += dt;
        _fx.Update(dt);
        if (Random.Shared.Next(2) == 0)
            _fx.Spawn(new Vector2(_fx.R(0, 480), -4), new Vector2(_fx.R(-20, 20), _fx.R(20, 50)), ColorUtil.Rainbow(_fx.R(0, 1)), 6, ParticleKind.Confetti, 1, 10);
        if (_time > 4 && (Game.Input.Pressed(GameAction.Confirm) || Game.Input.Pressed(GameAction.Pause)) || _time > 60)
            Game.ChangeScene(new TitleScene(Game));
    }

    public override void Draw(SpriteBatch sb)
    {
        var a = Game.Assets;
        var f = a.Font;
        sb.Begin(samplerState: SamplerState.PointClamp);
        for (int y = 0; y < 270; y += 2)
        {
            float t = y / 270f;
            var col = ColorUtil.Lerp(new Color(20, 10, 50), ColorUtil.Hsv(0.9f - t * 0.25f, 0.6f, 0.4f + t * 0.5f), MathF.Min(1, _time / 6));
            Ui.Rect(sb, a, new Rectangle(0, y, 480, 2), col);
        }
        // a rainbow sun cresting the hills
        float rise = MathF.Min(1, _time / 8);
        for (int i = 0; i < 6; i++)
            sb.Draw(a.Light, new Vector2(240, 300 - rise * 90), null, ColorUtil.Pride[i] * 0.5f, 0, new Vector2(64), 3.2f - i * 0.35f, SpriteEffects.None, 0);
        Ui.Rect(sb, a, new Rectangle(0, 240, 480, 30), new Color(20, 10, 30));
        _fx.Draw(sb, a, _time, false);
        var pose = a.Player[PlayerAnim.Pose];
        sb.Draw(pose[(int)(_time * 1.5f) % pose.Length], new Vector2(220, 240), null, Color.White, 0, new Vector2(16, 31), 2, SpriteEffects.None, 0);
        var count = a.Bosses["vauclair"];
        sb.Draw(count[(int)(_time * 3) % 4], new Vector2(270, 240), null, Color.White, 0, new Vector2(32, 64), 1, SpriteEffects.FlipHorizontally, 0);

        float scroll = _time * 16;
        for (int n = 0; n < Lines.Length; n++)
        {
            float y = 280 + n * 14 - scroll;
            if (y < -10 || y > 230) continue;
            if (n == 0 || Lines[n] == "LUX VALENTINE") f.DrawRainbow(sb, Lines[n], new Vector2(240 - f.Measure(Lines[n]).X / 2, y), _time);
            else f.DrawCentered(sb, Lines[n], 240, y, Ui.Bone);
        }
        if (scroll > Lines.Length * 14 + 60)
        {
            int items = _state.Inventory.Counts.Count;
            f.DrawCentered(sb, $"Time {TimeSpan.FromSeconds(_state.PlayTime):h\\:mm\\:ss}   Items {items}/{Items.ItemDatabase.All.Count}   Deaths {_state.Deaths}", 240, 100, Color.White);
            f.DrawCentered(sb, "Press Confirm", 240, 120, Ui.Dim);
        }
        sb.End();
    }
}
