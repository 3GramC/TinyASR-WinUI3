using System;

namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Converts raw microphone audio into the PCM format required by TinyASR:
/// 16 kHz, mono, 32-bit float samples in the range [-1, 1].
/// </summary>
public static class AudioFormatConverter
{
    /// <summary>
    /// Converts interleaved 16-bit PCM samples to mono float samples in [-1, 1].
    /// </summary>
    /// <param name="samples">Interleaved 16-bit PCM samples.</param>
    /// <param name="channels">Number of channels in the input.</param>
    public static float[] FromPcm16(short[] samples, int channels)
    {
        if (samples is null || samples.Length == 0 || channels < 1)
        {
            return Array.Empty<float>();
        }

        var frameCount = samples.Length / channels;
        var result = new float[frameCount];

        for (var i = 0; i < frameCount; i++)
        {
            var sum = 0f;
            for (var ch = 0; ch < channels; ch++)
            {
                sum += samples[i * channels + ch] / 32768f;
            }
            result[i] = sum / channels;
        }

        return result;
    }

    /// <summary>
    /// Converts interleaved 32-bit float samples to mono float samples in [-1, 1].
    /// </summary>
    /// <param name="samples">Interleaved 32-bit float samples.</param>
    /// <param name="channels">Number of channels in the input.</param>
    public static float[] FromFloat32(float[] samples, int channels)
    {
        if (samples is null || samples.Length == 0 || channels < 1)
        {
            return Array.Empty<float>();
        }

        if (channels == 1)
        {
            return samples;
        }

        var frameCount = samples.Length / channels;
        var result = new float[frameCount];

        for (var i = 0; i < frameCount; i++)
        {
            var sum = 0f;
            for (var ch = 0; ch < channels; ch++)
            {
                sum += samples[i * channels + ch];
            }
            result[i] = sum / channels;
        }

        return result;
    }

    /// <summary>
    /// Resamples mono float audio from a source rate to a target rate using
    /// linear interpolation. Intended for small rate differences (e.g. 44.1 kHz to 16 kHz).
    /// </summary>
    public static float[] Resample(float[] source, int sourceRate, int targetRate)
    {
        if (source is null || source.Length == 0 || sourceRate <= 0 || targetRate <= 0)
        {
            return Array.Empty<float>();
        }

        if (sourceRate == targetRate)
        {
            return source;
        }

        var ratio = (double)sourceRate / targetRate;
        var outputLength = (int)Math.Floor(source.Length / ratio);
        var result = new float[outputLength];

        for (var i = 0; i < outputLength; i++)
        {
            var position = i * ratio;
            var index = (int)Math.Floor(position);
            var fraction = (float)(position - index);

            var a = source[index];
            var b = index + 1 < source.Length ? source[index + 1] : a;
            result[i] = a + (b - a) * fraction;
        }

        return result;
    }
}