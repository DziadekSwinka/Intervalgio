using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage;

namespace Intervalingo;

public class SimpleSoundPlayer
{
    private const int SampleRate = 44100;

    public async Task PlayTwoNotes(double firstFrequency, double secondFrequency)
    {
        byte[] wavFile = CreateWavFile(firstFrequency, secondFrequency);
        string path = Path.Combine(FileSystem.CacheDirectory, "notes.wav");

        await File.WriteAllBytesAsync(path, wavFile);

        StorageFile file = await StorageFile.GetFileFromPathAsync(path);
        MediaPlayer player = new MediaPlayer();
        player.Source = MediaSource.CreateFromStorageFile(file);
        player.Play();

        await Task.Delay(1700);
        player.Dispose();
    }

    private byte[] CreateWavFile(double firstFrequency, double secondFrequency)
    {
        short[] samples = CreateSamples(firstFrequency, secondFrequency);

        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream);

        writer.Write("RIFF"u8.ToArray());
        writer.Write(36 + samples.Length * 2);
        writer.Write("WAVE"u8.ToArray());
        writer.Write("fmt "u8.ToArray());
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(SampleRate);
        writer.Write(SampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write("data"u8.ToArray());
        writer.Write(samples.Length * 2);

        foreach (short sample in samples)
        {
            writer.Write(sample);
        }

        return stream.ToArray();
    }

    private short[] CreateSamples(double firstFrequency, double secondFrequency)
    {
        int noteLength = SampleRate / 2;
        int pauseLength = SampleRate / 5;
        short[] samples = new short[noteLength + pauseLength + noteLength];

        AddTone(samples, 0, noteLength, firstFrequency);
        AddTone(samples, noteLength + pauseLength, noteLength, secondFrequency);

        return samples;
    }

    private void AddTone(short[] samples, int start, int length, double frequency)
    {
        for (int i = 0; i < length; i++)
        {
            double angle = 2 * Math.PI * frequency * i / SampleRate;
            double volume = 0.25;
            samples[start + i] = (short)(Math.Sin(angle) * short.MaxValue * volume);
        }
    }
}
