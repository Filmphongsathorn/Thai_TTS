using System;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Streams;

class Program {
    static async Task Main() {
        var bytes = new byte[1024]; // dummy
        var memStream = new InMemoryRandomAccessStream();
        using (var writer = new DataWriter(memStream.GetOutputStreamAt(0))) {
            writer.WriteBytes(bytes);
            await writer.StoreAsync();
            writer.DetachStream();
        }
        memStream.Seek(0);
        var player = new MediaPlayer();
        var tcs = new TaskCompletionSource<bool>();
        player.MediaEnded += (s, e) => { Console.WriteLine("ENDED"); tcs.TrySetResult(true); };
        player.MediaFailed += (s, e) => { Console.WriteLine("FAILED: " + e.ErrorMessage); tcs.TrySetResult(false); };
        player.Source = MediaSource.CreateFromStream(memStream, "audio/mpeg");
        player.Play();
        await Task.Delay(2000);
        Console.WriteLine("DONE");
    }
}
