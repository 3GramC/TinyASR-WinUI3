using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using NAudio.Wave;

namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Captures microphone audio and exposes it as an asynchronous stream of
/// mono float PCM samples at 16 kHz, ready to be fed into TinyASR.
/// </summary>
public sealed class MicrophoneCapture : IAsyncDisposable
{
    private const int TargetSampleRate = 16000;
    private const int TargetChannels = 1;

    private WaveInEvent? _waveIn;
    private Channel<float[]>? _channel;
    private int _sourceSampleRate;
    private int _sourceChannels;

    /// <summary>
    /// Starts capturing audio from the default microphone.
    /// </summary>
    public void Start(int bufferMilliseconds = 100)
    {
        if (_waveIn is not null)
        {
            return;
        }

        Debug.WriteLine($"[Mic] DeviceCount={WaveIn.DeviceCount}");
        for (var i = 0; i < WaveIn.DeviceCount; i++)
        {
            var caps = WaveIn.GetCapabilities(i);
            Debug.WriteLine($"[Mic] Device {i}: {caps.ProductName}");
        }

        _channel = Channel.CreateUnbounded<float[]>(
            new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });

        _waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(TargetSampleRate, 16, TargetChannels),
            BufferMilliseconds = Math.Max(20, bufferMilliseconds),
            NumberOfBuffers = 3
        };

        _sourceSampleRate = _waveIn.WaveFormat.SampleRate;
        _sourceChannels = _waveIn.WaveFormat.Channels;

        _waveIn.DataAvailable += OnDataAvailable;
        _waveIn.RecordingStopped += OnRecordingStopped;
        _waveIn.StartRecording();

        Debug.WriteLine($"[Mic] Started: rate={_sourceSampleRate}, channels={_sourceChannels}");
    }

    /// <summary>
    /// Returns an asynchronous stream of mono float audio chunks.
    /// Completes naturally when the channel is completed by Stop/Reset.
    /// </summary>
    public async IAsyncEnumerable<ReadOnlyMemory<float>> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_channel is null)
        {
            Debug.WriteLine("[Mic] ReadAllAsync: channel is null");
            yield break;
        }

        Debug.WriteLine("[Mic] ReadAllAsync started");

        while (await _channel.Reader.WaitToReadAsync(cancellationToken))
        {
            while (_channel.Reader.TryRead(out var chunk))
            {
                yield return chunk;
            }
        }

        Debug.WriteLine("[Mic] ReadAllAsync completed");
    }

    /// <summary>
    /// Stops microphone capture.
    /// </summary>
    public void Stop()
    {
        if (_waveIn is null)
        {
            return;
        }

        try
        {
            _waveIn.StopRecording();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Mic] Stop error: {ex.Message}");
        }

        _channel?.Writer.TryComplete();
        Debug.WriteLine("[Mic] Stop called");
    }

    /// <summary>
    /// Releases the current recording device and channel so that
    /// the next <see cref="Start"/> creates a fresh session.
    /// </summary>
    public void Reset()
    {
        if (_waveIn is not null)
        {
            _waveIn.DataAvailable -= OnDataAvailable;
            _waveIn.RecordingStopped -= OnRecordingStopped;

            try
            {
                _waveIn.StopRecording();
            }
            catch
            {
                // Ignore errors during reset.
            }

            _waveIn.Dispose();
            _waveIn = null;
        }

        _channel?.Writer.TryComplete();
        _channel = null;

        Debug.WriteLine("[Mic] Reset called");
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (_channel is null || e.BytesRecorded <= 0)
        {
            return;
        }

        var sampleCount = e.BytesRecorded / 2;
        var pcm16 = new short[sampleCount];
        Buffer.BlockCopy(e.Buffer, 0, pcm16, 0, e.BytesRecorded);

        var mono = AudioFormatConverter.FromPcm16(pcm16, _sourceChannels);

        if (_sourceSampleRate != TargetSampleRate)
        {
            mono = AudioFormatConverter.Resample(mono, _sourceSampleRate, TargetSampleRate);
        }

        _channel.Writer.TryWrite(mono);
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs e)
    {
        if (e.Exception is not null)
        {
            Debug.WriteLine($"[Mic] RecordingStopped with error: {e.Exception}");
        }

        _channel?.Writer.TryComplete();
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        Reset();
        return ValueTask.CompletedTask;
    }
}