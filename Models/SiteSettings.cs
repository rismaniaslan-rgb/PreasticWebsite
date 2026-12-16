using System;

namespace PreasticWeb.Models
{
    public class SiteSettings
    {
        public int Id { get; set; }

        // ===== PLA =====
        public int PLAPrice { get; set; } = 1200000;
        public int PLASetupFee { get; set; } = 80000;

        // ===== ABS =====
        public int ABSPrice { get; set; } = 1650000;
        public int ABSSetupFee { get; set; } = 100000;

        // ===== PETG =====
        public int PETGPrice { get; set; } = 1800000;
        public int PETGSetupFee { get; set; } = 100000;

        // ===== Nylon =====
        public int NylonPrice { get; set; } = 2500000;
        public int NylonSetupFee { get; set; } = 120000;

        // ===== Global Settings =====
        public int HourlyRate { get; set; } = 50000;
        public int FilamentMarkup { get; set; } = 20;

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}