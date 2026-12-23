using TheSingularityWorkshop.FSM_UserIO.WindowsAudio;
using Xunit;

namespace FSM_UserIO.WindowsAudio.Tests;

public sealed class WindowsAudioOutputFormatTests
{
    [Theory]
    [InlineData(48_000, 2, 16, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(96_000, 2, 32, WindowsAudioSampleEncoding.IeeeFloat)]
    [InlineData(44_100, 1, 24, WindowsAudioSampleEncoding.PcmInteger)]
    public void Accepts_supported_explicit_formats(
        int rate, int channels, int bits, WindowsAudioSampleEncoding encoding)
    {
        var format = new WindowsAudioOutputFormat(rate, channels, bits, encoding);
        Assert.Equal(channels * bits / 8, format.BlockAlign);
        Assert.Equal(rate * format.BlockAlign, format.BytesPerSecond);
    }

    [Theory]
    [InlineData(7_999, 2, 16, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(192_001, 2, 16, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(48_000, 0, 16, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(48_000, 9, 16, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(48_000, 2, 20, WindowsAudioSampleEncoding.PcmInteger)]
    [InlineData(48_000, 2, 16, WindowsAudioSampleEncoding.IeeeFloat)]
    [InlineData(48_000, 2, 64, WindowsAudioSampleEncoding.IeeeFloat)]
    public void Rejects_unsupported_formats(
        int rate, int channels, int bits, WindowsAudioSampleEncoding encoding)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new WindowsAudioOutputFormat(rate, channels, bits, encoding));
    }

    [Fact]
    public void Buffer_snapshots_samples_and_reports_complete_frames()
    {
        var samples = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        var buffer = new WindowsAudioOutputBuffer(
            new WindowsAudioOutputFormat(48_000, 2, 16, WindowsAudioSampleEncoding.PcmInteger), samples);

        samples[0] = 99;

        Assert.Equal(2, buffer.FrameCount);
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, buffer.Samples.ToArray());
    }

    [Fact]
    public void Rejects_empty_partial_frame_and_oversized_buffers()
    {
        var format = new WindowsAudioOutputFormat(48_000, 2, 16, WindowsAudioSampleEncoding.PcmInteger);
        Assert.Throws<ArgumentException>(() => format.ValidateBuffer(Array.Empty<byte>()));
        Assert.Throws<ArgumentException>(() => format.ValidateBuffer(new byte[3]));
        Assert.Throws<ArgumentException>(() => format.ValidateBuffer(new byte[8], maximumBytes: 4));
    }
}
