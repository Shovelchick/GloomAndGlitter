using System.Collections.Concurrent;
using Microsoft.Xna.Framework.Audio;

namespace GloomAndGlitter.Audio;

/// <summary>
/// Owns all generated audio. Music is composed on a background thread so start-up stays snappy;
/// if the machine has no audio device the game simply runs silently.
/// </summary>
public sealed class AudioManager : IDisposable
{
    private readonly Dictionary<Sfx, SoundEffect> _sfx = new();
    private readonly ConcurrentDictionary<string, byte[]> _musicPcm = new();
    private readonly Dictionary<string, SoundEffect> _music = new();
    private SoundEffectInstance? _current, _fading;
    private string? _currentTrack, _wanted;
    private float _fade;
    private readonly Dictionary<Sfx, double> _lastPlayed = new();
    private double _clock;

    public bool Enabled { get; private set; }
    public float MusicVolume { get; set; } = 0.7f;
    public float SfxVolume { get; set; } = 0.8f;

    public void Initialize()
    {
        try
        {
            foreach (var s in Enum.GetValues<Sfx>())
                _sfx[s] = new SoundEffect(Synth.ToPcm16(SfxBank.Render(s), s is Sfx.BlipLux or Sfx.BlipVillain or Sfx.MenuMove ? 0.5f : 0.8f), Synth.Rate, AudioChannels.Mono);
            Enabled = true;
        }
        catch (Exception e) when (e is NoAudioHardwareException or InvalidOperationException or TypeInitializationException or DllNotFoundException or NotSupportedException)
        {
            Enabled = false;
            Console.WriteLine($"Audio disabled: {e.Message}");
            return;
        }
        // Compose the soundtrack in the background, title theme first.
        Task.Run(() =>
        {
            foreach (var track in MusicComposer.Tracks)
                _musicPcm[track] = Synth.ToPcm16(MusicComposer.Compose(track), 0.6f);
        });
    }

    public void Play(Sfx s, float volume = 1f, float pitch = 0f)
    {
        if (!Enabled || !_sfx.TryGetValue(s, out var e)) return;
        // avoid machine-gunning the same sound in a single frame
        if (_lastPlayed.TryGetValue(s, out var last) && _clock - last < 0.03) return;
        _lastPlayed[s] = _clock;
        try { e.Play(Math.Clamp(volume * SfxVolume, 0, 1), Math.Clamp(pitch, -1, 1), 0); } catch (InstancePlayLimitException) { }
    }

    /// <summary>Requests a music track; it starts (cross-fading) as soon as it has been composed.</summary>
    public void PlayMusic(string? track)
    {
        _wanted = track;
    }

    public void Update(float dt)
    {
        _clock += dt;
        if (!Enabled) return;
        if (_wanted != _currentTrack)
        {
            if (_wanted == null)
            {
                StartFade();
                _currentTrack = null;
            }
            else if (_musicPcm.TryGetValue(_wanted, out var pcm))
            {
                if (!_music.TryGetValue(_wanted, out var se))
                {
                    se = new SoundEffect(pcm, Synth.Rate, AudioChannels.Mono);
                    _music[_wanted] = se;
                }
                StartFade();
                _current = se.CreateInstance();
                _current.IsLooped = true;
                _current.Volume = 0;
                _current.Play();
                _currentTrack = _wanted;
            }
        }
        if (_fading != null)
        {
            _fade -= dt * 0.8f;
            if (_fade <= 0) { _fading.Stop(); _fading.Dispose(); _fading = null; }
            else _fading.Volume = Math.Clamp(_fade * MusicVolume, 0, 1);
        }
        if (_current != null) _current.Volume = Math.Clamp(MathF.Min(1, _current.Volume / Math.Max(0.001f, MusicVolume) + dt) * MusicVolume, 0, 1);
    }

    private void StartFade()
    {
        if (_current == null) return;
        _fading?.Stop();
        _fading?.Dispose();
        _fading = _current;
        _fade = MusicVolume > 0 ? _current.Volume / MusicVolume : 0;
        _current = null;
    }

    public void Dispose()
    {
        _current?.Dispose();
        _fading?.Dispose();
        foreach (var e in _sfx.Values) e.Dispose();
        foreach (var e in _music.Values) e.Dispose();
    }
}
