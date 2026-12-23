namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Sample encoding accepted by the native Windows playback boundary.</summary>
public enum WindowsAudioSampleEncoding
{
    /// <summary>Integer pulse-code modulation samples.</summary>
    /// <summary>Signed or unsigned integer PCM sample encoding.</summary>
    PcmInteger,
    /// <summary>IEEE 754 floating-point samples.</summary>
    /// <summary>IEEE 754 floating-point sample encoding.</summary>
    IeeeFloat
}

/// <summary>
/// Explicit interleaved audio format for finite local playback. This type performs
/// validation only; it never resamples, downmixes, normalizes, or clips samples.
/// </summary>
public sealed record WindowsAudioOutputFormat
{
    /// <summary>Lowest supported sample rate, in hertz.</summary>
    /// <summary>Lowest accepted sample rate in hertz.</summary>
    public const int MinimumSampleRateHz = 8_000;
    /// <summary>Highest supported sample rate, in hertz.</summary>
    /// <summary>Highest accepted sample rate in hertz.</summary>
    public const int MaximumSampleRateHz = 192_000;
    /// <summary>Maximum number of interleaved audio channels.</summary>
    /// <summary>Highest accepted interleaved channel count.</summary>
    public const int MaximumChannels = 8;

    /// <summary>Creates and validates an explicit PCM or IEEE-float playback format.</summary>
    /// <param name="sampleRateHz">Samples per second for each channel.</param>
    /// <param name="channels">Number of interleaved channels.</param>
    /// <param name="bitsPerSample">Bits in each individual sample.</param>
    /// <param name="encoding">Integer PCM or IEEE floating-point encoding.</param>
    /// <exception cref="ArgumentOutOfRangeException">A format value is outside the supported range.</exception>
    /// <summary>Creates an explicitly validated output sample format.</summary>
    /// <param name="sampleRateHz">Samples per second per channel.</param>
    /// <param name="channels">Interleaved channel count.</param>
    /// <param name="bitsPerSample">Bit depth of each sample.</param>
    /// <param name="encoding">Integer PCM or IEEE floating-point encoding.</param>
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

    /// <summary>Gets the sample rate in hertz.</summary>
    /// <summary>Gets the sample rate in hertz.</summary>
    public int SampleRateHz { get; }
    /// <summary>Gets the number of interleaved channels.</summary>
    /// <summary>Gets the number of interleaved channels.</summary>
    public int Channels { get; }
    /// <summary>Gets the number of bits in each sample.</summary>
    /// <summary>Gets the number of bits per individual sample.</summary>
    public int BitsPerSample { get; }
    /// <summary>Gets the sample encoding.</summary>
    /// <summary>Gets the explicit sample encoding.</summary>
    public WindowsAudioSampleEncoding Encoding { get; }
    /// <summary>Gets the number of bytes in one complete interleaved frame.</summary>
    /// <summary>Gets the byte count in one complete interleaved frame.</summary>
    public int BlockAlign => checked(Channels * (BitsPerSample / 8));
    /// <summary>Gets the byte rate for the complete interleaved stream.</summary>
    /// <summary>Gets the byte rate of the complete interleaved stream.</summary>
    public int BytesPerSecond => checked(SampleRateHz * BlockAlign);

    /// <summary>Rejects empty, partial-frame, or over-limit interleaved buffers.</summary>
    /// <param name="interleavedSamples">The interleaved sample bytes to validate.</param>
    /// <param name="maximumBytes">Maximum accepted buffer size in bytes.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maximumBytes"/> is not positive.</exception>
    /// <exception cref="ArgumentException">The buffer is empty, oversized, or does not contain complete frames.</exception>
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

    /// <summary>Copies and validates one finite interleaved playback buffer.</summary>
    /// <param name="format">The explicit format describing the samples.</param>
    /// <param name="interleavedSamples">The interleaved sample bytes to copy.</param>
    /// <exception cref="ArgumentNullException"><paramref name="format"/> is null.</exception>
    /// <exception cref="ArgumentException">The sample buffer is invalid for <paramref name="format"/>.</exception>
    /// <summary>Copies and validates a finite interleaved output buffer.</summary>
    /// <param name="format">The exact sample format for the buffer.</param>
    /// <param name="interleavedSamples">Interleaved sample bytes to snapshot.</param>
    public WindowsAudioOutputBuffer(WindowsAudioOutputFormat format, ReadOnlySpan<byte> interleavedSamples)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        Format.ValidateBuffer(interleavedSamples);
        _samples = interleavedSamples.ToArray();
    }

    /// <summary>Gets the validated format associated with this buffer.</summary>
    /// <summary>Gets the exact validated output format.</summary>
    public WindowsAudioOutputFormat Format { get; }
    /// <summary>Gets the number of complete interleaved sample frames.</summary>
    /// <summary>Gets the number of complete interleaved frames.</summary>
    public int FrameCount => _samples.Length / Format.BlockAlign;
    /// <summary>Gets read-only access to the copied interleaved sample bytes.</summary>
    /// <summary>Gets read-only access to the defensive sample snapshot.</summary>
    public ReadOnlyMemory<byte> Samples => _samples;
}
