using ReTropica.Diagnosis;
using ReTropica.Scanning;
using ReTropica.Transformation;
using UnityEngine;

namespace ReTropica.Island
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnvironmentalCondition))]
    public sealed class IslandDamageSite : MonoBehaviour
    {
        public enum Habitat { Bridge, Drainage, Mangrove, Riverbank, ForestLitter, Vegetation, Erosion }

        [SerializeField] private EnvironmentalTransformation transformation;
        [SerializeField] private Habitat habitat;
        [SerializeField] private string area;
        [SerializeField] private GameObject mediumDetails;
        [SerializeField] private GameObject severeDetails;
        [SerializeField] private GameObject disasterDetails;

        public ScanTarget Target { get; private set; }
        public EnvironmentalCondition Condition { get; private set; }
        public double DamageAge { get; set; }
        public double SafeUntil { get; set; }
        public int RestorationCount { get; private set; }
        public string Area => area;
        public Habitat Environment => habitat;
        public string Risk => habitat switch
        {
            Habitat.Bridge => "Risiko kerusakan jembatan",
            Habitat.Drainage => "Risiko banjir lokal",
            Habitat.Mangrove => "Risiko genangan pesisir",
            Habitat.Riverbank => "Risiko luapan sungai",
            Habitat.ForestLitter => "Risiko pencemaran hutan",
            Habitat.Vegetation => "Risiko degradasi vegetasi",
            _ => "Risiko erosi lereng"
        };
        public (string Title, string Cause) Failure => habitat switch
        {
            Habitat.Bridge => ("Kerusakan struktur jembatan", "Sambungan dan papan yang rusak mengganggu akses warga."),
            Habitat.Drainage => ("Banjir lokal", "Sumbatan parah menahan aliran saluran hingga air meluap."),
            Habitat.Mangrove => ("Genangan pesisir", "Tumpukan sampah menghambat aliran pasang surut."),
            Habitat.Riverbank => ("Luapan sungai", "Sumbatan pada aliran menyebabkan sungai meluap ke tepian."),
            Habitat.ForestLitter => ("Pencemaran hutan kritis", "Sampah menumpuk dan mencemari lantai hutan setempat."),
            Habitat.Vegetation => ("Degradasi vegetasi kritis", "Kerusakan meluas hingga vegetasi lokal kehilangan tutupannya."),
            _ => ("Erosi lereng kritis", "Tanah terbuka dan berkurangnya vegetasi pelindung memperparah erosi.")
        };
        public bool IsHealthy => Condition.CurrentSeverity == DamageSeverity.Healthy;
        public int Health => Condition.IsDisaster ? 0 : Condition.CurrentSeverity switch
        {
            DamageSeverity.Light => 75,
            DamageSeverity.Medium => 50,
            DamageSeverity.Severe => 25,
            _ => 100
        };

        public void Initialize()
        {
            Target = GetComponent<ScanTarget>();
            Condition = GetComponent<EnvironmentalCondition>();
            if (IsHealthy)
            {
                transformation.InitializeHealthy();
            }
            RefreshDetails();
        }

        public void AddDamage()
        {
            if (!IsHealthy) return;
            transformation.BeginDamageCycle();
            Condition.SetSeverity(DamageSeverity.Light);
            DamageAge = 0;
            RefreshDetails();
        }

        public bool Escalate(float lightSeconds, float mediumSeconds, float severeSeconds)
        {
            if (Condition.IsDisaster) return false;
            switch (Condition.CurrentSeverity)
            {
                case DamageSeverity.Light when DamageAge >= lightSeconds:
                    Condition.SetSeverity(DamageSeverity.Medium);
                    break;
                case DamageSeverity.Medium when DamageAge >= mediumSeconds:
                    Condition.SetSeverity(DamageSeverity.Severe);
                    break;
                case DamageSeverity.Severe when DamageAge >= severeSeconds:
                    Condition.MarkDisaster();
                    break;
                default:
                    return false;
            }
            DamageAge = 0;
            RefreshDetails();
            return true;
        }

        public void RecordRestoration(double safeUntil)
        {
            RestorationCount++;
            SafeUntil = safeUntil;
            DamageAge = 0;
            RefreshDetails();
        }

        public string Notice => Condition.IsDisaster ? habitat switch
        {
            Habitat.Bridge => $"Kerusakan struktur meningkat di {area}.",
            Habitat.Drainage => $"Genangan muncul di {area}. Pindai saluran air.",
            Habitat.Mangrove => $"Alur pasang meluap di {area}.",
            Habitat.Riverbank => $"Sungai meluap di {area}.",
            _ => $"{Failure.Title} di {area}."
        } : Condition.CurrentSeverity == DamageSeverity.Severe ? $"Kerusakan parah di {area}." : habitat switch
        {
            Habitat.Bridge => $"Ada gangguan jalur di {area}.",
            Habitat.Drainage => $"Ada risiko genangan di {area}.",
            Habitat.Mangrove => $"Terdeteksi gangguan pesisir di {area}.",
            Habitat.Riverbank => $"Terdeteksi gangguan sungai di {area}.",
            _ => $"{Risk} di {area}."
        };

        private void RefreshDetails()
        {
            if (mediumDetails != null) mediumDetails.SetActive(Condition.CurrentSeverity >= DamageSeverity.Medium);
            if (severeDetails != null) severeDetails.SetActive(Condition.CurrentSeverity >= DamageSeverity.Severe);
            if (disasterDetails != null) disasterDetails.SetActive(Condition.IsDisaster);
        }
    }
}
