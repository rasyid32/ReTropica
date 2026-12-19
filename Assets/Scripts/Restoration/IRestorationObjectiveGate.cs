using ReTropica.Scanning;
using ReTropica.ScanUI;

namespace ReTropica.Restoration
{
    public interface IRestorationObjectiveGate
    {
        bool TryDescribeLock(ScanTarget target, out ScanJobNotice notice);
    }
}
