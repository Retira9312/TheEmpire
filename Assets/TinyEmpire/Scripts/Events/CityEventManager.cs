using System;
using System.Collections;
using UnityEngine;

namespace TinyEmpire
{
    public sealed class CityEventManager : MonoBehaviour
    {
        public EconomySystem economy;
        public ReplayRecorder replayRecorder;
        [Min(5f)] public float firstEventDelay = 30f;
        [Min(5f)] public float eventDuration = 20f;
        [Min(0)] public int touristBonus = 75;

        public bool EventActive { get; private set; }
        public event Action<string, float> EventStarted;
        public event Action EventEnded;

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(firstEventDelay);
            StartTouristRush();
        }

        public void StartTouristRush()
        {
            if (EventActive) return;
            StartCoroutine(TouristRushRoutine());
        }

        private IEnumerator TouristRushRoutine()
        {
            EventActive = true;
            EventStarted?.Invoke("Tourist Rush!", eventDuration);
            replayRecorder?.Record("event_started", "tourist_rush");
            yield return new WaitForSeconds(eventDuration);
            economy?.AddCoins(touristBonus);
            replayRecorder?.Record("event_ended", "tourist_rush");
            EventActive = false;
            EventEnded?.Invoke();
        }
    }
}
