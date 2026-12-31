using System;
using System.Collections.Generic;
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

    private WaveIn? _waveIn;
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

        _channel = Channel.CreateUnbounded<float[]>(
            new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });

        _waveIn = new WaveIn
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
    }

    /// <summary>
    /// Returns an asynchronous stream of mono float audio chunks.
    /// The stream completes when <see cref="Stop"/> or <see cref="DisposeAsync"/> is called.
    /// </summary>
    public async IAsyncEnumerable<ReadOnlyMemory<float>> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_channel is null)
        {
            yield break;
        }

        await foreach (var chunk in _channel.Reader.ReadAllAsync(cancellationToken))
        {
            yield return chunk;
        }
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
        catch
        {
            // Ignore errors during shutdown.
        }

        _channel?.Writer.TryComplete();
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

        // WaveIn is configured for 16 kHz mono, so resampling is typically not needed.
        if (_sourceSampleRate != TargetSampleRate)
        {
            mono = AudioFormatConverter.Resample(mono, _sourceSampleRate, TargetSampleRate);
        }

        _channel.Writer.TryWrite(mono);
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs e)
    {
        _channel?.Writer.TryComplete();
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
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
                // Ignore.
            }

            _waveIn.Dispose();
            _waveIn = null;
        }

        _channel?.Writer.TryComplete();
        _channel = null;

        return ValueTask.CompletedTask;
    }
}