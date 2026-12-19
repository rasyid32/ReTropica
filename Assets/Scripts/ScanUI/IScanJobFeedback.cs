using ReTropica.Scanning;

namespace ReTropica.ScanUI
{
    public readonly struct ScanJobNotice
    {
        public ScanJobNotice(string title, string detail)
        {
            Title = title;
            Detail = detail;
        }

        public string Title { get; }
        public string Detail { get; }
    }

    public interface IScanJobFeedback
    {
        ScanJobNotice? LastRejection { get; }
        bool TryDescribe(ScanResult scan, out ScanJobNotice notice);
    }

    public interface IScanResultContext
    {
        string Describe(string scannedTargetId);
    }
}
