using System;
using System.Collections.Generic;
using UnityEngine;

namespace TinyEmpire
{
    [Serializable] public sealed class ReplayEvent
    {
        public float time;
        public string eventType;
        public string payload;
    }

    [Serializable] public sealed class ReplayData
    {
        public List<ReplayEvent> events = new List<ReplayEvent>();
    }

    public sealed class ReplayRecorder : MonoBehaviour
    {
        public ReplayData Current { get; private set; } = new ReplayData();
        private float startTime;

        private void Awake() => startTime = Time.time;

        public void Record(string eventType, string payload)
        {
            Current.events.Add(new ReplayEvent {
                time = Time.time - startTime,
                eventType = eventType,
                payload = payload
            });
        }

        public string ExportReplayJson() => JsonUtility.ToJson(Current, true);

        // Deliberately not an MP4 exporter. Runtime Android video capture needs a
        // native MediaCodec/MediaMuxer implementation or a maintained Unity plugin.
        // Keep this interface boundary so the capture implementation can be swapped.
    }
}
