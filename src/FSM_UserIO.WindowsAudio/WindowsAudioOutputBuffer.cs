namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Sample encoding accepted by the native Windows playback boundary.</summary>
public enum WindowsAudioSampleEncoding
{
    PcmInteger,
    IeeeFloat
}

/// <summary>
/// Explicit interleaved audio format for finite local playback. This type performs
/// validation only; it never resamples, downmixes, normalizes, or clips samples.
/// </summary>
public sealed record WindowsAudioOutputFormat
{
    public const int MinimumSampleRateHz = 8_000;
    public const int MaximumSampleRateHz = 192_000;
    public const int MaximumChannels = 8;

    public WindowsAudioOutputFormat(
        int sampleRateHz,
        int channels,
        int bitsPerSample,
        WindowsAudioSampleEncoding encoding)
    {
        if (sampleRateHz is < MinimumSampleRateHz or > MaximumSampleRateHz)
            throw new ArgumentOutOfRangeException(nameof(sampleRateHz),
                $"Sample rate must be between {MinimumSampleRateHz} and {MaximumSampleRateHz} Hz.");
        if (channels is < 1 or > MaximumChannels)
            throw new ArgumentOutOfRangeException(nameof(channels),
                $"Channel count must be between 1 and {MaximumChannels}.");
        if (!Enum.IsDefined(encoding))
            throw new ArgumentOutOfRangeException(nameof(encoding));

        var supportedDepth = encoding switch
        {
            WindowsAudioSampleEncoding.PcmInteger => bitsPerSample is 8 or 16 or 24 or 32,
            WindowsAudioSampleEncoding.IeeeFloat => bitsPerSample is 32 or 64,
            _ => false
        };
        if (!supportedDepth)
            throw new ArgumentOutOfRangeException(nameof(bitsPerSample),
                "PCM supports 8/16/24/32-bit samples; IEEE float supports 32/64-bit samples.");

        SampleRateHz = sampleRateHz;
        Channels = channels;
        BitsPerSample = bitsPerSample;
        Encoding = encoding;
    }

    public int SampleRateHz { get; }
    public int Channels { get; }
    public int BitsPerSample { get; }
    public WindowsAudioSampleEncoding Encoding { get; }
    public int BlockAlign => checked(Channels * (BitsPerSample / 8));
    public int BytesPerSecond => checked(SampleRateHz * BlockAlign);

    /// <summary>Rejects empty, partial-frame, or over-limit interleaved buffers.</summary>
    public void ValidateBuffer(ReadOnlySpan<byte> interleavedSamples, int maximumBytes = 16 * 1024 * 1024)
    {
        if (maximumBytes <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        if (interleavedSamples.IsEmpty)
            throw new ArgumentException("Playback audio must contain at least one complete frame.", nameof(interleavedSamples));
        if (interleavedSamples.Length > maximumBytes)
            throw new ArgumentException($"Playback audio exceeds the {maximumBytes}-byte buffer limit.", nameof(interleavedSamples));
        if (interleavedSamples.Length % BlockAlign != 0)
            throw new ArgumentException("Interleaved audio length must contain complete sample frames.", nameof(interleavedSamples));
    }
}

/// <summary>An immutable snapshot of one finite, explicitly formatted playback buffer.</summary>
public sealed class WindowsAudioOutputBuffer
{
    private readonly byte[] _samples;

    public WindowsAudioOutputBuffer(WindowsAudioOutputFormat format, ReadOnlySpan<byte> interleavedSamples)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        Format.ValidateBuffer(interleavedSamples);
        _samples = interleavedSamples.ToArray();
    }

    public WindowsAudioOutputFormat Format { get; }
    public int FrameCount => _samples.Length / Format.BlockAlign;
    public ReadOnlyMemory<byte> Samples => _samples;
}
