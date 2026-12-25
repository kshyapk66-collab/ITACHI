using System.Numerics;

namespace OneEyeGod.Spatial;

public enum State { Ambient, Listening, Thinking, Speaking }

/// <summary>
/// ONE EYE GOD's eye: the golden GOD EYE inside rings of light. It is small while you work and turns to you when you speak. Only while long
/// reasoning is really running does it transform into the red DEVIL EYE, gain its three marks and spin them into the three-bladed wheel. It never decides any of that itself.
/// </summary>
public sealed class Oculus(Engine e)
{
    static readonly (float A, float B)[] Parts = [(-20, 88), (100, 172), (184, 328)]; static readonly float[] DeepTurn = [38, -318, 41];
    public Spring X = new(0, 7.5f, .92f), Y = new(0, 7.5f, .92f), R = new(26, 8.5f, .9f); Spring _pupil = new(.36f, 13, .7f), _voice = new(0, 10, .9f), _ign = new(0, 9, 1), _work = new(0, 5, 1), _look = new(0, 5, .9f), _lookY = new(0, 5, .9f);
    public State State { get; private set; } = State.Ambient; public bool Deep { get; private set; } public bool Built { get; private set; } public bool Still, Parked;   // Parked: nothing is happening, so the changed eye holds still too
    float _boot = -1, _deep = -1, _relax = -1, _turn, _run; public float Level; public bool Mine;   // Mine: the level is ONE EYE GOD's voice rather than the owner's
    /// <summary>Set by whoever plays the sound; motion takes its time from what has been heard.</summary>
    public Func<double>? BootClock, DeepClock; public event Action<string>? Reached; readonly HashSet<string> _sent = [];
    void Fire(string s) { if (_sent.Add(s)) Reached?.Invoke(s); }

    public void Boot(Func<double>? clock) { BootClock = clock; _boot = 0; Built = false; Deep = false; _deep = _relax = -1; _sent.Clear(); _ign.Jump(0); if (Still) { _boot = -1; Built = true; _ign.Jump(1); Fire("ignite"); Fire("travel"); Fire("ready"); } }
    public void Skip() { if (_boot >= 0) { _boot = -1; Built = true; _ign.Jump(1); Fire("ignite"); Fire("travel"); Fire("ready"); } }
    public void Set(State s) { State = s; _pupil.To = s switch { State.Listening => .44f, State.Thinking => .28f, State.Speaking => .34f, _ => .36f }; _voice.To = s is State.Listening or State.Speaking ? 1 : 0; _work.To = s == State.Thinking ? 1 : 0; Mine = s == State.Speaking; }
    public void Deepen(Func<double>? clock) { if (Deep) return; Skip(); Deep = true; DeepClock = clock; _deep = Still ? Cue.DeepEnd : 0; _relax = -1; _sent.Remove("deep"); _sent.Remove("set"); }
    public void Relax() { if (!Deep) return; Deep = false; _deep = -1; _relax = Still ? Cue.RelaxEnd : 0; }
    public bool Hud; public void Look(float x, float y) { _look.To = Math.Clamp(x, -1, 1); _lookY.To = Math.Clamp(y, -1, 1); }
    public bool Booting => _boot >= 0; public bool Changing => Deep && _deep < Cue.DeepEnd; public float Flash { get; private set; } public float Red { get; private set; }

    /// <returns>True while anything here is still moving.</returns>
    public bool Step(float dt)
    {
        e.GodMix += Math.Clamp((e.Original ? 1 : 0) - e.GodMix, -dt * 1.6f, dt * 1.6f); X.Step(dt); Y.Step(dt); R.Step(dt); _pupil.Step(dt); _voice.Step(dt); _ign.Step(dt); _work.Step(dt); _look.Step(dt); _lookY.Step(dt);
        if (_boot >= 0) { _boot = (float)(BootClock?.Invoke() ?? _boot + dt); if (_boot >= Cue.Ignite) { _ign.To = 1; Fire("ignite"); } if (_boot >= Cue.Travel) Fire("travel"); if (_boot >= Cue.Dock) { _boot = -1; Built = true; Fire("ready"); } }
        if (_deep >= 0) { _deep = (float)(DeepClock?.Invoke() ?? _deep + dt); if (_deep >= Cue.Peak) Fire("deep"); if (_deep >= Cue.DeepEnd) { _deep = Cue.DeepEnd; DeepClock = null; Fire("set"); } }
        if (_relax >= 0 && (_relax += dt) > Cue.RelaxEnd) _relax = -1;
        var live = State != State.Ambient || Deep && !Parked || Hud; var small = R.V < 40; // the resting eye in the corner keeps turning too, faster so the turn reads at that size
        if (!Still && (live || small && Built)) { _turn += dt * ((Deep ? .35f : .05f + .25f * _work.V) * (small ? 1.6f : 1) + Level * _voice.V * 1.5f); if (live) _run += dt * (.35f + .25f * _work.V); } // the wheel turns with the voice: louder, faster
        return Math.Abs((e.Original ? 1 : 0) - e.GodMix) > .001f || _boot >= 0 || Changing || _relax >= 0 || live && !Still || live || small && Built && !Still || !(X.Still && Y.Still && R.Still && _pupil.Still && _voice.Still && _ign.Still && _work.Still && _look.Still && _lookY.Still);
    }

    public (float X, float Y) Gaze => (_look.V * .36f, _lookY.V * .30f); public float Turn => _turn;
    public void Draw()
    {
        float r = R.V, t = _boot; if (t >= 0 && t < .02f) return; bool boot = t >= 0, small = r < 40; float s = r / 100;
        // Where each part of the change has got to. Going back is the same path, faster.
        float back = _relax < 0 ? 0 : 1 - Mo.Ease(_relax / Cue.RelaxLock), d = _deep, flood = d >= 0 ? Mo.Sat((d - Cue.Unlock) / .62f) : Mo.Sat(back * 1.6f), open = d >= 0 ? Mo.Out((d - Cue.Unlock) / .5f) : back; float hue = flood * (1 - e.GodMix); Red = hue;
        float Mark(int i) => d >= 0 ? Mo.Out((d - Cue.DeepCage[i] + .20f) / .30f) : Mo.Sat(back * 2.2f - i * .25f);
        float run = Mo.Sat((d - Cue.Spin) / (Cue.Peak - Cue.Spin)), melt = d >= 0 ? Mo.Ease((d - Cue.Spin - .38f) / (Cue.Peak - Cue.Spin - .38f)) : Mo.Sat(back * 2 - 1), turn = d >= 0 ? 7 / 3f * MathF.Pow(run, 2.2f) : 1 - back, blur = d >= 0 && run < 1 ? 7 / 3f * 2.2f * MathF.Pow(run, 1.2f) / (Cue.Peak - Cue.Spin) * .011f * MathF.Tau : 0;
        float flash = d >= Cue.Peak ? MathF.Exp(-(d - Cue.Peak) / .22f) : d > Cue.Spin ? .30f * run * run : 0; if (d >= 0) foreach (var k in Cue.DeepCage) if (d > k) flash = MathF.Max(flash, .28f * MathF.Exp(-(d - k) / .10f)); if (boot && t >= Cue.Ignite) flash = MathF.Max(flash, MathF.Exp(-(t - Cue.Ignite) / .16f)); Flash = flash;
        float knock = 0; if (boot) foreach (var (k, i) in Cue.Cage.Concat(Cue.Gimbal).Append(Cue.Lens).Select((k, i) => (k, i))) knock += Mo.Knock(t, k) * (i % 2 == 0 ? 1 : -1);
        if (d >= 0) { foreach (var k in Cue.DeepCage.Append(Cue.Unlock)) knock += Mo.Knock(d, k) * .7f; knock += Mo.Knock(d, Cue.Peak) * 1.8f; } if (_relax >= 0) knock += Mo.Knock(_relax, Cue.RelaxLock);
        e.Sweep = 9; e.Crimson = hue; if (Still) knock = 0;

        var sway = Still ? 0 : MathF.Sin(_turn * 2.2f) * .07f * (State != State.Ambient || Deep ? 1 : 0); var tone = Vector4.Lerp(new(1, .72f, .18f, 1), Tone.Crimson, hue); var pale = Vector4.Lerp(new(1, .88f, .55f, 1), new(1, .62f, .56f, 1), hue);
        float gx = _look.V * .36f + sway * .5f, gy = _lookY.V * .30f; var pose = Matrix4x4.CreateScale(s) * Matrix4x4.CreateRotationY(-gx * .85f + knock * .05f) * Matrix4x4.CreateRotationX(gy * .85f + knock * .035f) * Matrix4x4.CreateTranslation(X.V + knock * 1.2f * s * 2, Y.V, knock * 14 * s);
        e.Layer(); float lit = _ign.V, presence = boot ? Mo.Sat(t / .35f) : 1;
        // Something for light to sit against when the desktop behind is white.
        e.Quad(Fx.Disc, X.V - r * 2.1f, Y.V - r * 2.1f, r * 4.2f, r * 4.2f, Vector4.Lerp(Hud ? new(.070f, .045f, .006f, 1) : Tone.Black, new(.22f, .008f, .020f, 1), hue).Al((small ? .85f : .96f) * presence), new(r * 2.05f, 1, 0, 0), new(r * 4.2f, 0, 0, 0));
        e.Quad(Fx.Glow, X.V - r * 2.6f, Y.V - r * 2.6f, r * 5.2f, r * 5.2f, tone.Al(.16f * lit * presence + .22f * hue));
        if (flash > .004f) e.Quad(Fx.Glow, X.V - r * 4.2f, Y.V - r * 4.2f, r * 8.4f, r * 8.4f, tone.Al(flash * .55f));

        void Ring(float rad, float w, float start, float sweepT, Vector4 c, float glow, float z, Matrix4x4 m, float tail = 0, float ticks = 0) { if (c.W < .003f) return; float q = (rad + w + 12) * 2; e.Put(Fx.Arc, e.Shape("unit", () => [new(new(-.5f, -.5f, 0), -Vector3.UnitZ, new(0, 0)), new(new(.5f, -.5f, 0), -Vector3.UnitZ, new(1, 0)), new(new(-.5f, .5f, 0), -Vector3.UnitZ, new(0, 1)), new(new(-.5f, .5f, 0), -Vector3.UnitZ, new(0, 1)), new(new(.5f, -.5f, 0), -Vector3.UnitZ, new(1, 0)), new(new(.5f, .5f, 0), -Vector3.UnitZ, new(1, 1))]), Matrix4x4.CreateScale(q, q, 1) * Matrix4x4.CreateTranslation(0, 0, z) * m * pose, c, new(rad, w, start, sweepT), new(q, glow, tail, 0), new(ticks, 0, 0, 0)); }
        Matrix4x4 I = Matrix4x4.Identity; float thin = small ? 3.2f : MathF.Max(1.1f, 1.25f / s), drift = _turn * .10f;

        void Solid(string key, Func<Vtx[]> make, Matrix4x4 m, float al = 1, float glow = 0) { if (al > .01f) e.Put(Fx.Metal, e.Shape(key, make), m * pose, Vector4.Lerp(new(.120f, .082f, .020f, 1), new(.100f, .018f, .026f, 1), hue).Al(al), new(1, .62f, glow, 0)); }
        // Side-rotation orbit rings around the eye, always turning like the reference: each ring has its own radius,
        // speed, direction and 3D tilt. The far half of each is drawn now and the near half after the ball, so they
        // really go around it. Colour follows the mode through tone: golden in GOD EYE, red in DEVIL EYE, melting
        // between them during the transformation. The small corner eye keeps two thicker rings so the turn still reads.
        float swing = d >= 0 ? Mo.Ease((d - .3f) / 1.2f) : back;
        float ringIn = presence * lit, voiceGlow = Level * _voice.V;
        (float Rad, float Speed, float Tilt, float Phase, float Ticks)[] orbits = small
            ? [(97, .34f, .92f, .60f, 48), (105, -.22f, .70f, -.35f, 64)]
            : [(99, .30f, .98f, .60f, 72), (107, -.18f, .74f, -.35f, 96), (115, .12f, 1.14f, 1.10f, 120)];
        void Orbits(bool near)
        {
            if (ringIn < .01f) return;
            float tiltBoost = .62f + .38f * MathF.Max(swing, hue);
            for (int i = 0; i < orbits.Length; i++)
            {
                var (rad, speed, tilt, phase, ticks) = orbits[i];
                var m = Matrix4x4.CreateRotationX(tilt * tiltBoost + sway) * Matrix4x4.CreateRotationZ(phase + _turn * speed * MathF.Tau + turn * .35f * MathF.Sign(speed));
                float o = near ? .25f : -.25f;
                float alpha = (near ? .92f : .34f) * ringIn * (i == 2 ? .72f : 1);
                float glow = near ? .30f + voiceGlow * .85f + flash * .6f : voiceGlow * .25f;
                Ring(rad, thin * (small ? 1.15f : 1.35f), o, .5f, tone.Al(alpha), glow, 0, m, 0, ticks);
                Ring(rad - 3.2f, thin * .75f, o + _turn * speed * .5f, .5f, pale.Al(alpha * .55f), glow * .5f, 0, m);
                float at = ((_turn * MathF.Abs(speed) * 1.6f + run * 2.5f + i * .37f) % 1 + 1) % 1;
                if ((at is > .25f and < .75f) == near)
                {
                    var v = Vector3.Transform(new(MathF.Sin(at * MathF.Tau) * rad, -MathF.Cos(at * MathF.Tau) * rad, 0), m * pose);
                    float q = s * (near ? 7 : 4) * (1 + voiceGlow * .7f);
                    e.Quad(Fx.Disc, v.X - q, v.Y - q, q * 2, q * 2, pale.Al(ringIn), new(q * .8f, .6f, 0, 0), new(q * 2, 0, 0, 0), z: v.Z);
                    e.Quad(Fx.Glow, v.X - q * 5, v.Y - q * 5, q * 10, q * 10, tone.Al((.55f + voiceGlow * .45f) * ringIn), z: v.Z);
                }
            }
        }
        Orbits(false);
        // DEVIL EYE ornaments from the owner's picture: horns behind the ball now, claw blades in front after it.
        // They grow with hue, so the transformation melts the GOD EYE into this design and back.
        void Devil(float front)
        {
            if (hue < .01f) return;
            float ds = r * 1.55f * (small ? 1.12f : 1);
            e.Quad(Fx.Devil, X.V - ds, Y.V - ds, ds * 2, ds * 2, Tone.Ice.Al(presence * lit), new(hue, front, Level * _voice.V, _turn), z: front > .5f ? -18 * s : 6 * s);
        }
        Devil(0);

        // A fine dial, then a broad band in three unequal pieces. Each piece arrives from its own depth and is heard when it seats.
        float ga = boot ? Mo.Seat(t, Cue.Gimbal[0], .36f) : 1, gb = boot ? Mo.Seat(t, Cue.Gimbal[1], .36f) : 1;
        if (!small && ga > 0) { var m = Matrix4x4.CreateRotationZ((1 - ga) * 2) * Matrix4x4.CreateTranslation(0, 0, (1 - ga) * 500 - 6 * ga); Solid("seat", () => Forge.Arc(68, 76, -9, 14, 0, 360, 2.4f), m, ga); Ring(72, 3.4f, 0, 1, pale.Al(.75f * ga), 0, -9.6f, m, 0, 72); Ring(68.4f, thin, 0, 1, pale.Al(.9f * ga), .30f + .35f * flash, -8, m); }
        for (int i = 0; i < 3; i++)
        {
            var (a0, a1) = Parts[i]; float q = boot ? Mo.Seat(t, Cue.Cage[i], .40f) : 1; if (q <= 0) continue; float away = 1 - q, st = (a0 + 5) / 360, sw = (a1 - a0 - 10) / 360;
            var hot = boot && t > Cue.Cage[i] ? MathF.Exp(-(t - Cue.Cage[i]) / .16f) : 0; if (d > Cue.DeepCage[i]) hot = MathF.Max(hot, MathF.Exp(-(d - Cue.DeepCage[i]) / .16f));
            var m = Matrix4x4.CreateRotationY(away * (i % 2 == 0 ? 1.9f : -1.9f)) * Matrix4x4.CreateTranslation(0, 0, away * (i == 1 ? 900 : -760)) * Matrix4x4.CreateRotationZ((open * DeepTurn[i] + away * 60) * MathF.PI / 180 + drift * MathF.Tau * (i == 1 ? -1 : 1) * .5f); float rad = 86 + open * (3 + i * 3);
            if (small) Ring(rad, 11, st, sw, tone.Al(q * .85f), .1f + .9f * hot, -2, m); else { Solid("seg" + i, () => Forge.Arc(81, 94, -5, 8, a0 + 5, a1 - 5, 2.2f), Matrix4x4.CreateScale(rad / 86, rad / 86, 1) * Matrix4x4.CreateTranslation(0, 0, 10 + i * 8 + open * (i - 1) * 16) * m, q, .25f * hot); float zz = 4.4f + i * 8 + open * (i - 1) * 16; Ring(rad + 2, 3.4f, st + .012f, sw - .024f, tone.Al(q * (.85f + .15f * hot)), .45f + .9f * hot, zz, m); Ring(rad - 4, thin, st + .012f, sw - .024f, pale.Al(q * .7f), 0, zz, m); }
        }
        // The ball itself faces you; only what is inside it turns.
        float lens = boot ? Mo.Seat(t, Cue.Lens, .34f) : 1;
        if (lens > 0)
        {
            e.Layer(); var pupil = _pupil.V + Level * .05f * _voice.V - (d >= 0 ? .10f * Mo.Ease(d / .5f) : 0); float er = r * .90f * (1 + (1 - lens) * 2.2f);
            e.Quad(Fx.Iris, X.V - er + knock * 1.6f * s, Y.V - er, er * 2, er * 2, new((turn * MathF.Tau + _turn * .8f) % MathF.Tau, gx, gy, lens), new(lit, pupil, flood, Level * _voice.V), new(_turn, flash, lens, blur), new(Mark(0), Mark(1), Mark(2), melt));
        }
        if (small) { if (_work.V > .01f) Ring(86, 6, _run % 1, -.2f, tone.Al(_work.V), .9f, -4, I, 1); Devil(1); Orbits(true); return; }
        // Outside: one full hairline, a scale on part of it, and two lights that travel only while something is happening.
        if (gb > 0)
        {
            var m = Matrix4x4.CreateRotationX((1 - gb) * 2) * Matrix4x4.CreateTranslation(0, 0, (1 - gb) * 500); float o = open * 12; Ring(94 + o, thin * .8f, 0, 1, tone.Al(.50f * gb), 0, 2, m); Ring(97.5f + o, 4.5f, .06f + drift, .30f, pale.Al(.65f * gb), 0, 2, m, 0, 120); Ring(97.5f + o, 3, .62f + drift, .045f, pale.Al(.95f * gb), .35f, 2, m); Ring(97.5f + o, 3, .68f + drift, .015f, pale.Al(.95f * gb), .35f, 2, m);
        }
        if (_work.V > .01f) { Ring(94 + open * 12, 2.6f, _run % 1, -.24f, pale.Al(_work.V), .9f, -7, I, 1); Ring(94 + open * 12, 2.6f, (_run + .5f) % 1, -.14f, pale.Al(_work.V * .8f), .9f, -7, I, 1); }
        if (d > Cue.Peak && d < Cue.Peak + .7f && !Still) { var u = (d - Cue.Peak) / .7f; Ring(100 + 90 * Mo.Out(u), 3 * (1 - u) + .6f, 0, 1, tone.Al((1 - u) * (1 - u)), .5f, -10, I); }
        // Light leaves the eye in a streak when a mark lands and when the wheel locks.
        if (flood > .2f && d >= 0) { float st = MathF.Max(flash, .13f * flood); e.Quad(Fx.Flare, X.V - r * 3.6f, Y.V - r * .62f, r * 7.2f, r * .9f, Vector4.Lerp(new(1, .72f, .18f, 1), Tone.Crimson, hue).Al(Mo.Sat(st * 1.1f)), new(.16f + .22f * flash, -.9f, 0, 0), z: -30 * s); }
        Devil(1);
        Orbits(true);
        if (_voice.V > .01f) { float sz = r * 4.4f; e.Quad(Fx.Voice, X.V - sz / 2, Y.V - sz / 2, sz, sz, Tone.Ice, new(r * (1.15f + open * .14f), r * .62f, Mine ? 0 : 1, _voice.V), new(sz, 0, 0, 0), z: 8 * s); }
    }
}
