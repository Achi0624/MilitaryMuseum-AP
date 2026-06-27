using Serilog.Sinks.File.Archive ;
using System.IO.Compression;

namespace SimplCommerce.WebHost.LogServices
{
    public class SerilogHooks
    {
        public static ArchiveHooks archiveHooks => new ArchiveHooks(CompressionLevel.Fastest, "Logs");
    }
}
