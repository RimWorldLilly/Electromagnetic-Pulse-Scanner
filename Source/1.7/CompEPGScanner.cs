using RimWorld;
using Verse;
using Verse.AI;
using System.Collections.Generic;
using UnityEngine;

namespace ElectromagneticPulseGenerator
{
    public class CompEPGScanner : ThingComp
    {
        public CompProperties_EPGScanner Props => (CompProperties_EPGScanner)props;
        public int MaxScanTimeTicks => EPGMod.Settings.maxScanTimeTicks;
        private int EffectiveTickInterval => Mathf.Min(
            EPGMod.Settings.scanPollIntervalTicks,
            Mathf.Min(MaxScanTimeTicks, EPGMod.Settings.MeanTimeBetweenFindsTicks));
        private int scanTicks = 0;
        private Building_ElectromagneticPulseGenerator EPG => parent as Building_ElectromagneticPulseGenerator;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref scanTicks, "scanTicks", 0);
        }

        public float GetScanProgress()
        {
            return (float)scanTicks / MaxScanTimeTicks;
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Spawned) return;
            // Run at a rare cadence to keep perf low
            int tickInterval = EffectiveTickInterval;
            if (!parent.IsHashIntervalTick(tickInterval)) return;
            // Only add automatic progress if powered
            var power = parent.TryGetComp<CompPowerTrader>();
            if (power != null && power.PowerOn)
            {
                AddProgress(tickInterval);
            }
        }

        public void AddProgress(int amount)
        {
            scanTicks += amount;
            // MTB logic: chance to find each call
            float mtb = EPGMod.Settings.meanTimeBetweenFindsDays * EPGSettings.TicksPerDay;
            if (Rand.MTBEventOccurs(mtb, EPGSettings.TicksPerDay, amount) || scanTicks >= MaxScanTimeTicks)
            {
                scanTicks = 0;
                EPG?.RevealRandomOreDeposit(EPG.Map);
            }
        }

        public override string CompInspectStringExtra()
        {
            var power = parent.TryGetComp<CompPowerTrader>();
            if (power != null && !power.PowerOn)
            {
                return "Scanner: Unpowered";
            }
            float progress = Mathf.Clamp01((float)scanTicks / MaxScanTimeTicks);
            int remainingTicks = Mathf.Max(MaxScanTimeTicks - scanTicks, 0);
            float remainingDays = remainingTicks / (float)EPGSettings.TicksPerDay;
            return $"Next guaranteed find: {progress:P0} ({remainingDays:0.0} days)";
        }
    }
}
