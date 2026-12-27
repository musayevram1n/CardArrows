using System;
using System.Collections;
using System.Collections.Generic;
using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// Confetti that bursts like fireworks. Some bursts follow each other when a page opens, then one at a time as long as it is open:
    /// the pieces fly apart, flutter down and fade out, so nothing ever stands still. The places are different every time.
    /// </summary>
    public sealed class Fireworks
    {
        public const int PerBurst = 22, Sparks = 5, MaxPieces = 6 * PerBurst;
        /// <summary>Seconds between the first bursts, and later.</summary>
        const float QuickPause = 0.3f, SlowPause = 1.3f;
        const int QuickBursts = 6;
        /// <summary>The air stops the flight and lets the paper sink slowly (points and seconds).</summary>
        const float Drag = 3.4f, Gravity = 140f;

        sealed class Piece
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 At, Speed;
            public float Age, Life, Turn, Spin, Flutter;
            public bool Spark, Flash;
        }

        readonly RectTransform _layer;
        readonly IList<Rect> _areas, _keepOut;
        readonly Prng _rng;
        readonly List<Piece> _alive = new List<Piece>();
        readonly Stack<Piece> _free = new Stack<Piece>();
        float _untilNext;
        int _bursts;

        /// <param name="layer">Its size is its own coordinate system: x to the right, y down.</param>
        /// <param name="areas">Where bursts happen, one area after the other.</param>
        /// <param name="keepOut">Places with words: a piece is invisible there.</param>
        /// <param name="volley">True: several bursts quickly one after another at the start.</param>
        public Fireworks(RectTransform layer, IList<Rect> areas, IList<Rect> keepOut, uint seed, bool volley)
        {
            _layer = layer; _areas = areas; _keepOut = keepOut;
            _rng = new Prng(seed);
            _bursts = volley ? 0 : QuickBursts;
        }

        /// <summary>Pieces in the air now.</summary>
        public int Alive { get { return _alive.Count; } }

        /// <summary>Starts them on a layer. They end when the layer is removed or another screen opens.</summary>
        public static void Start(App app, RectTransform layer, IList<Rect> areas, IList<Rect> keepOut, bool volley)
        {
            layer.gameObject.AddComponent<Canvas>();   // moving pieces do not make the rest of the interface be built again
            app.Play(new Fireworks(layer, areas, keepOut, (uint)Environment.TickCount, volley).Run());
        }

        IEnumerator Run()
        {
            while (_layer != null)
            {
                Step(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
                yield return null;
            }
        }

        /// <summary>Moves everything on by some seconds.</summary>
        public void Step(float seconds)
        {
            _untilNext -= seconds;
            while (_untilNext <= 0)
            {
                Burst(PointIn(_areas[_bursts % _areas.Count]));
                _bursts++;
                if (_bursts > 1) _untilNext = (_bursts < QuickBursts ? QuickPause : SlowPause) * Between(0.8f, 1.2f);   // the first two at once
            }
            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                var p = _alive[i];
                p.Age += seconds;
                if (p.Age >= p.Life)
                {
                    p.Image.enabled = false;
                    _free.Push(p);
                    _alive.RemoveAt(i);
                    continue;
                }
                float left = Mathf.Exp(-Drag * seconds);
                p.Speed = new Vector2(p.Speed.x * left, p.Speed.y * left + (p.Spark ? 0.3f : 1) * Gravity * seconds);
                p.At += p.Speed * seconds;
                Draw(p);
            }
        }

        void Burst(Vector2 at)
        {
            for (int i = 0; i <= PerBurst && _alive.Count < MaxPieces; i++)
            {
                bool flash = i == 0, spark = i <= Sparks;
                var p = _free.Count > 0 ? _free.Pop() : New();
                p.Flash = flash; p.Spark = spark;
                p.Image.sprite = Art.Get(spark ? "FX/fx_sparkle_" + _rng.Next(1, Art.SparkleCount).ToString("00") : "FX/fx_confetti_" + _rng.Next(1, Art.ConfettiCount).ToString("00"));
                p.Image.enabled = true;
                p.Rect.sizeDelta = Vector2.one * (flash ? 64 : spark ? Between(16, 22) : Between(9, 13));
                // evenly over a circle; the first one stays in the middle and is the flash
                float angle = Between(0, 2 * Mathf.PI), far = flash ? 0 : Mathf.Lerp(30, 150, Mathf.Sqrt((float)_rng.NextDouble()));
                p.At = at;
                p.Speed = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * far * Drag;
                p.Age = 0;
                p.Life = flash ? 0.35f : spark ? Between(1.4f, 2.2f) : Between(2.8f, 4.2f);
                p.Turn = spark ? 0 : Between(0, 360);
                p.Spin = spark ? 0 : Between(-160, 160);
                p.Flutter = Between(3, 7);
                _alive.Add(p);
                Draw(p);
            }
        }

        Piece New()
        {
            var img = Kit.Pic(_layer, "Piece", null, 0, 0, 10, 10);
            img.preserveAspect = true;
            return new Piece { Image = img, Rect = img.rectTransform };
        }

        void Draw(Piece p)
        {
            p.Rect.anchoredPosition = new Vector2(p.At.x, -p.At.y);
            p.Rect.localRotation = Quaternion.Euler(0, 0, p.Turn + p.Spin * p.Age);
            float grown = Mathf.Clamp01(p.Age / 0.12f), wave = p.Age * p.Flutter;
            p.Rect.localScale = p.Flash ? Vector3.one * (0.4f + 0.6f * grown)
                : p.Spark ? Vector3.one * grown * (1 + 0.25f * Mathf.Sin(2 * wave))
                : new Vector3(grown, grown * (0.45f + 0.55f * Mathf.Abs(Mathf.Cos(wave))), 1);   // paper turning over
            float fade = Mathf.Clamp01((p.Life - p.Age) / (p.Flash ? 0.25f : 0.8f));
            p.Image.canvasRenderer.SetAlpha(fade * Seen(p.At, p.Rect.sizeDelta.x / 2));
        }

        /// <summary>0 where a piece would touch words, 1 a little away from them.</summary>
        float Seen(Vector2 at, float radius)
        {
            float seen = 1;
            foreach (var r in _keepOut)
            {
                float dx = Mathf.Max(r.xMin - at.x, at.x - r.xMax), dy = Mathf.Max(r.yMin - at.y, at.y - r.yMax);
                seen = Mathf.Min(seen, Mathf.Clamp01((Mathf.Max(dx, dy) - radius) / 10));
            }
            return seen;
        }

        Vector2 PointIn(Rect r) { return new Vector2(Between(r.xMin, r.xMax), Between(r.yMin, r.yMax)); }
        float Between(float a, float b) { return a + (b - a) * (float)_rng.NextDouble(); }
    }
}
