namespace DevToolkit
{
    /// <summary>
    /// Standard easing functions for normalised time.
    /// Each function takes <c>t</c> as normalised progress in the range [0, 1],
    /// where 0 is the start of the transition and 1 is the end. Values outside
    /// [0, 1] are clamped before evaluation. Every function returns exactly 0 at
    /// <c>t = 0</c> and exactly 1 at <c>t = 1</c>.
    /// </summary>
    public static class Easing
    {
        private const float Pi = 3.14159265358979323846f;
        private const float HalfPi = Pi * 0.5f;
        private const float BackC1 = 1.70158f;
        private const float BackC3 = BackC1 + 1f;
        private const float ElasticC4 = (2f * Pi) / 3f;
        private const float BounceN1 = 7.5625f;
        private const float BounceD1 = 2.75f;

        private static float Clamp01(float t)
        {
            if (t <= 0f)
            {
                return 0f;
            }

            if (t >= 1f)
            {
                return 1f;
            }

            return t;
        }

        public static float Linear(float t)
        {
            return Clamp01(t);
        }

        public static float QuadIn(float t)
        {
            t = Clamp01(t);
            return t * t;
        }

        public static float QuadOut(float t)
        {
            t = Clamp01(t);
            return t * (2f - t);
        }

        public static float QuadInOut(float t)
        {
            t = Clamp01(t);
            if (t < 0.5f)
            {
                return 2f * t * t;
            }

            float u = -2f * t + 2f;
            return 1f - (u * u) * 0.5f;
        }

        public static float CubicIn(float t)
        {
            t = Clamp01(t);
            return t * t * t;
        }

        public static float CubicOut(float t)
        {
            t = Clamp01(t);
            float u = 1f - t;
            return 1f - u * u * u;
        }

        public static float CubicInOut(float t)
        {
            t = Clamp01(t);
            if (t < 0.5f)
            {
                return 4f * t * t * t;
            }

            float u = -2f * t + 2f;
            return 1f - (u * u * u) * 0.5f;
        }

        public static float SineIn(float t)
        {
            t = Clamp01(t);
            return 1f - (float)System.Math.Cos(t * HalfPi);
        }

        public static float SineOut(float t)
        {
            t = Clamp01(t);
            return (float)System.Math.Sin(t * HalfPi);
        }

        public static float SineInOut(float t)
        {
            t = Clamp01(t);
            return -((float)System.Math.Cos(Pi * t) - 1f) * 0.5f;
        }

        public static float ExpoIn(float t)
        {
            t = Clamp01(t);
            if (t == 0f)
            {
                return 0f;
            }

            return (float)System.Math.Pow(2d, 10d * t - 10d);
        }

        public static float ExpoOut(float t)
        {
            t = Clamp01(t);
            if (t == 1f)
            {
                return 1f;
            }

            return 1f - (float)System.Math.Pow(2d, -10d * t);
        }

        public static float ExpoInOut(float t)
        {
            t = Clamp01(t);
            if (t == 0f)
            {
                return 0f;
            }

            if (t == 1f)
            {
                return 1f;
            }

            if (t < 0.5f)
            {
                return (float)System.Math.Pow(2d, 20d * t - 10d) * 0.5f;
            }

            return (2f - (float)System.Math.Pow(2d, -20d * t + 10d)) * 0.5f;
        }

        public static float BackOut(float t)
        {
            t = Clamp01(t);
            float u = t - 1f;
            return 1f + BackC3 * u * u * u + BackC1 * u * u;
        }

        public static float ElasticOut(float t)
        {
            t = Clamp01(t);
            if (t == 0f)
            {
                return 0f;
            }

            if (t == 1f)
            {
                return 1f;
            }

            return (float)System.Math.Pow(2d, -10d * t) * (float)System.Math.Sin((t * 10d - 0.75d) * ElasticC4) + 1f;
        }

        public static float BounceOut(float t)
        {
            t = Clamp01(t);
            if (t < 1f / BounceD1)
            {
                return BounceN1 * t * t;
            }

            if (t < 2f / BounceD1)
            {
                t -= 1.5f / BounceD1;
                return BounceN1 * t * t + 0.75f;
            }

            if (t < 2.5f / BounceD1)
            {
                t -= 2.25f / BounceD1;
                return BounceN1 * t * t + 0.9375f;
            }

            t -= 2.625f / BounceD1;
            return BounceN1 * t * t + 0.984375f;
        }
    }
}
