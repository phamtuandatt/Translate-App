using System.Speech.Synthesis;

namespace TranslateApp.Services
{
    public static class TextToSpeechService
    {
        private static SpeechSynthesizer _synthesizer;

        private static SpeechSynthesizer GetSynthesizer()
        {
            if (_synthesizer == null)
            {
                _synthesizer = new SpeechSynthesizer();
                _synthesizer.Rate = 0; // Tốc độ bình thường (-10 đến 10)
                _synthesizer.Volume = 100; // Âm lượng tối đa (0-100)
            }
            return _synthesizer;
        }

        /// <summary>
        /// Phát âm văn bản
        /// </summary>
        public static void Speak(string text, string language = "en")
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var synth = GetSynthesizer();
            synth.SpeakAsyncCancelAll();

            // Cố gắng chọn giọng phù hợp với ngôn ngữ
            try
            {
                if (language == "vi")
                {
                    // Thử tìm giọng tiếng Việt, nếu không có thì dùng mặc định
                    foreach (var voice in synth.GetInstalledVoices())
                    {
                        if (voice.VoiceInfo.Culture.Name.StartsWith("vi"))
                        {
                            synth.SelectVoice(voice.VoiceInfo.Name);
                            break;
                        }
                    }
                }
                else
                {
                    // Chọn giọng tiếng Anh
                    foreach (var voice in synth.GetInstalledVoices())
                    {
                        if (voice.VoiceInfo.Culture.Name.StartsWith("en"))
                        {
                            synth.SelectVoice(voice.VoiceInfo.Name);
                            break;
                        }
                    }
                }
            }
            catch
            {
                // Dùng giọng mặc định nếu không tìm được
            }

            synth.SpeakAsync(text);
        }

        /// <summary>
        /// Dừng phát âm
        /// </summary>
        public static void Stop()
        {
            if (_synthesizer != null)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }
        }

        /// <summary>
        /// Đặt tốc độ phát âm (-10 đến 10)
        /// </summary>
        public static void SetRate(int rate)
        {
            GetSynthesizer().Rate = rate;
        }

        /// <summary>
        /// Đặt âm lượng (0-100)
        /// </summary>
        public static void SetVolume(int volume)
        {
            GetSynthesizer().Volume = volume;
        }
    }
}