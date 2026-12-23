using System;
using NAudio.Wave;

namespace ROBRUNRedux
{
    public class AudioShotDetector : IDisposable
    {
        public event Action ShotDetected;
        private WasapiLoopbackCapture _capture;
        private bool _running;
        private DateTime _lastShot = DateTime.MinValue;

        public float Threshold { get; set; } = 0.35f;
        public int CooldownMs { get; set; } = 80;
        public bool IsRunning => _running;

        public void Start()
        {
            if (_running) return;
            try
            {
                _capture = new WasapiLoopbackCapture();
                _capture.DataAvailable += OnDataAvailable;
                _capture.StartRecording();
                _running = true;
            }
            catch { _running = false; }
        }

        public void Stop()
        {
            if (!_running) return;
            try
            {
                if (_capture != null)
                {
                    _capture.DataAvailable -= OnDataAvailable;
                    _capture.StopRecording();
                    _capture.Dispose();
                }
            }
            catch { }
            _capture = null;
            _running = false;
        }

        private void OnDataAvailable(object sender, WaveInEventArgs e)
        {
            if (e.Buffer == null || e.BytesRecorded < 4) return;
            float maxPeak = 0;
            var format = _capture?.WaveFormat;
            if (format != null && format.Encoding == WaveFormatEncoding.IeeeFloat && format.BitsPerSample == 32)
            {
                for (int i = 0; i + 3 < e.BytesRecorded; i += 4)
                {
                    float abs = Math.Abs(BitConverter.ToSingle(e.Buffer, i));
                    if (abs > maxPeak) maxPeak = abs;
                }
            }
            else if (format != null && format.BitsPerSample == 16)
            {
                for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
                {
                    float abs = Math.Abs(BitConverter.ToInt16(e.Buffer, i) / 32768f);
                    if (abs > maxPeak) maxPeak = abs;
                }
            }
            if (maxPeak >= Threshold)
            {
                var now = DateTime.UtcNow;
                if ((now - _lastShot).TotalMilliseconds >= CooldownMs)
                {
                    _lastShot = now;
                    ShotDetected?.Invoke();
                }
            }
        }

        public void Dispose() => Stop();
    }
}
