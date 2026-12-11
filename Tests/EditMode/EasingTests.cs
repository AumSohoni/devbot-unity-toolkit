using System;
using DevToolkit;
using NUnit.Framework;

namespace DevToolkit.Tests
{
    public class EasingTests
    {
        private delegate float EaseFunc(float t);

        private static readonly EaseFunc[] All =
        {
            Easing.Linear,
            Easing.QuadIn,
            Easing.QuadOut,
            Easing.QuadInOut,
            Easing.CubicIn,
            Easing.CubicOut,
            Easing.CubicInOut,
            Easing.SineIn,
            Easing.SineOut,
            Easing.SineInOut,
            Easing.ExpoIn,
            Easing.ExpoOut,
            Easing.ExpoInOut,
            Easing.BackOut,
            Easing.ElasticOut,
            Easing.BounceOut
        };

        private static readonly string[] Names =
        {
            "Linear",
            "QuadIn",
            "QuadOut",
            "QuadInOut",
            "CubicIn",
            "CubicOut",
            "CubicInOut",
            "SineIn",
            "SineOut",
            "SineInOut",
            "ExpoIn",
            "ExpoOut",
            "ExpoInOut",
            "BackOut",
            "ElasticOut",
            "BounceOut"
        };

        private static readonly EaseFunc[] Monotonic =
        {
            Easing.Linear,
            Easing.QuadIn,
            Easing.QuadOut,
            Easing.QuadInOut,
            Easing.CubicIn,
            Easing.CubicOut,
            Easing.CubicInOut,
            Easing.SineIn,
            Easing.SineOut,
            Easing.SineInOut,
            Easing.ExpoIn,
            Easing.ExpoOut,
            Easing.ExpoInOut
        };

        private static readonly string[] MonotonicNames =
        {
            "Linear",
            "QuadIn",
            "QuadOut",
            "QuadInOut",
            "CubicIn",
            "CubicOut",
            "CubicInOut",
            "SineIn",
            "SineOut",
            "SineInOut",
            "ExpoIn",
            "ExpoOut",
            "ExpoInOut"
        };

        [Test]
        public void All_ReturnZeroAtZero()
        {
            for (int i = 0; i < All.Length; i++)
            {
                float value = All[i](0f);
                Assert.That(value, Is.EqualTo(0f), Names[i] + " should return 0 at t=0");
            }
        }

        [Test]
        public void All_ReturnOneAtOne()
        {
            for (int i = 0; i < All.Length; i++)
            {
                float value = All[i](1f);
                Assert.That(value, Is.EqualTo(1f), Names[i] + " should return 1 at t=1");
            }
        }

        [Test]
        public void All_ClampBelowZero()
        {
            for (int i = 0; i < All.Length; i++)
            {
                float atZero = All[i](0f);
                float belowZero = All[i](-0.25f);
                Assert.That(belowZero, Is.EqualTo(atZero), Names[i] + " should clamp t below 0");
            }
        }

        [Test]
        public void All_ClampAboveOne()
        {
            for (int i = 0; i < All.Length; i++)
            {
                float atOne = All[i](1f);
                float aboveOne = All[i](1.25f);
                Assert.That(aboveOne, Is.EqualTo(atOne), Names[i] + " should clamp t above 1");
            }
        }

        [Test]
        public void NonOvershooting_AreMonotonic()
        {
            const int steps = 1000;
            for (int i = 0; i < Monotonic.Length; i++)
            {
                float prev = Monotonic[i](0f);
                for (int step = 1; step <= steps; step++)
                {
                    float t = step / (float)steps;
                    float value = Monotonic[i](t);
                    Assert.That(value, Is.GreaterThanOrEqualTo(prev - 0.0001f),
                        MonotonicNames[i] + " should be monotonic at t=" + t);
                    prev = value;
                }
            }
        }

        [Test]
        public void Linear_ReturnsInput()
        {
            Assert.That(Easing.Linear(0.25f), Is.EqualTo(0.25f).Within(0.00001f));
            Assert.That(Easing.Linear(0.5f), Is.EqualTo(0.5f).Within(0.00001f));
            Assert.That(Easing.Linear(0.75f), Is.EqualTo(0.75f).Within(0.00001f));
        }

        [Test]
        public void Expo_EndpointsAreExact()
        {
            // Explicitly guards the edge-case handling mentioned in the task.
            Assert.That(Easing.ExpoIn(0f), Is.EqualTo(0f));
            Assert.That(Easing.ExpoIn(1f), Is.EqualTo(1f));
            Assert.That(Easing.ExpoOut(0f), Is.EqualTo(0f));
            Assert.That(Easing.ExpoOut(1f), Is.EqualTo(1f));
            Assert.That(Easing.ExpoInOut(0f), Is.EqualTo(0f));
            Assert.That(Easing.ExpoInOut(1f), Is.EqualTo(1f));
        }

        [Test]
        public void ElasticOut_EndpointsAreExact()
        {
            Assert.That(Easing.ElasticOut(0f), Is.EqualTo(0f));
            Assert.That(Easing.ElasticOut(1f), Is.EqualTo(1f));
        }

        [Test]
        public void BounceOut_EndpointsAreExact()
        {
            Assert.That(Easing.BounceOut(0f), Is.EqualTo(0f));
            Assert.That(Easing.BounceOut(1f), Is.EqualTo(1f));
        }
    }
}
