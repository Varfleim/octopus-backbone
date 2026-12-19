
using System;

using UnityEngine;

namespace GBB
{
    public class TimeTickSystem : MonoBehaviour
    {
        public class OnTickEventArgs : EventArgs
        {
            public int tick;
        }
        public static event EventHandler<OnTickEventArgs> OnTick;

        public static double TickTimer
        {
            get
            {
                return TICK_TIMER_MAX;
            }
        }
        private const double TICK_TIMER_MAX = 2.0d;

        private static GameObject timeTickSystemObject;
        public static int Tick
        {
            get
            {
                return tick;
            }
        }
        private static int tick;

        public static void Create()
        {
            if (timeTickSystemObject == null)
            {
                timeTickSystemObject = new GameObject("TimeTickSystem");
                timeTickSystemObject.AddComponent<TimeTickSystemObject>();
            }
        }

        private class TimeTickSystemObject : MonoBehaviour
        {
            private double tickTimer;

            private void Awake()
            {
                tick = 0;
            }

            private void Update()
            {
                tickTimer += UnityEngine.Time.deltaTime;
                if (tickTimer >= TICK_TIMER_MAX)
                {
                    tickTimer -= TICK_TIMER_MAX;
                    tick++;

                    if (OnTick != null)
                    {
                        OnTick(this, new OnTickEventArgs { tick = tick });
                    }
                }
            }
        }
    }
}
