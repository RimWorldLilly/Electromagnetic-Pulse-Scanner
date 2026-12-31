using UnityEngine;
using Verse;

namespace ElectromagneticPulseGenerator
{
    public class EPGMod : Mod
    {
        public static EPGSettings Settings { get; private set; }

        private string meanTimeBetweenFindsBuffer;
        private string maxScanTimeBuffer;
        private string rescanIntervalBuffer;
        private string scanPollIntervalBuffer;
        private string manualScanProgressBuffer;
        private string manualScanDurationBuffer;
        private string intellectualExperienceBuffer;
        private string comfortGainBuffer;

        public EPGMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<EPGSettings>();
            meanTimeBetweenFindsBuffer = Mathf.RoundToInt(
                Settings.meanTimeBetweenFindsDays * EPGSettings.TicksPerDay).ToString();
            maxScanTimeBuffer = Settings.maxScanTimeTicks.ToString();
            rescanIntervalBuffer = Settings.rescanIntervalTicks.ToString();
            scanPollIntervalBuffer = Settings.scanPollIntervalTicks.ToString();
            manualScanProgressBuffer = Settings.manualScanProgressPerWorkTick.ToString();
            manualScanDurationBuffer = Settings.manualScanDurationTicks.ToString();
            intellectualExperienceBuffer = Settings.intellectualExperiencePerWorkTick.ToString("0.##");
            comfortGainBuffer = Settings.comfortGainPerWorkTick.ToString("0.##");
        }

        public override string SettingsCategory()
        {
            return "EPG_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            int meanTimeBetweenFindsTicks = Mathf.RoundToInt(
                Settings.meanTimeBetweenFindsDays * EPGSettings.TicksPerDay);
            DrawTimeSetting(
                listing,
                "EPG_MeanTimeLabel",
                "EPG_MeanTimeTooltip",
                ref meanTimeBetweenFindsTicks,
                ref meanTimeBetweenFindsBuffer);
            Settings.meanTimeBetweenFindsDays =
                (float)meanTimeBetweenFindsTicks / EPGSettings.TicksPerDay;
            listing.Gap();

            DrawTimeSetting(
                listing,
                "EPG_MaxScanTimeLabel",
                "EPG_MaxScanTimeTooltip",
                ref Settings.maxScanTimeTicks,
                ref maxScanTimeBuffer);
            listing.Gap();

            listing.Label("EPG_RescanIntervalLabel".Translate(Settings.rescanIntervalTicks));
            DrawIntSetting(listing, ref Settings.rescanIntervalTicks, ref rescanIntervalBuffer,
                EPGSettings.MinTicks, EPGSettings.MaxTicks);
            listing.Label("EPG_ScanPollIntervalLabel".Translate(Settings.scanPollIntervalTicks));
            DrawIntSetting(listing, ref Settings.scanPollIntervalTicks, ref scanPollIntervalBuffer,
                1, EPGSettings.MaxTicks);

            listing.GapLine();
            listing.Label("EPG_ManualScanSection".Translate());
            listing.Label("EPG_ManualScanProgressLabel".Translate(Settings.manualScanProgressPerWorkTick));
            DrawIntSetting(listing, ref Settings.manualScanProgressPerWorkTick, ref manualScanProgressBuffer, 0, 100);
            listing.Label("EPG_ManualScanDurationLabel".Translate(Settings.manualScanDurationTicks));
            DrawIntSetting(listing, ref Settings.manualScanDurationTicks, ref manualScanDurationBuffer,
                EPGSettings.MinTicks, EPGSettings.MaxTicks);
            listing.Label("EPG_IntellectualExperienceLabel".Translate(Settings.intellectualExperiencePerWorkTick));
            DrawFloatSetting(listing, ref Settings.intellectualExperiencePerWorkTick,
                ref intellectualExperienceBuffer, 0f, 1f);
            listing.Label("EPG_ComfortGainLabel".Translate(Settings.comfortGainPerWorkTick));
            DrawFloatSetting(listing, ref Settings.comfortGainPerWorkTick, ref comfortGainBuffer, 0f, 10f);

            listing.GapLine();
            listing.CheckboxLabeled(
                "EPG_ShowDiscoveryMessages".Translate(),
                ref Settings.showDiscoveryMessages,
                "EPG_ShowDiscoveryMessagesTooltip".Translate());

            listing.End();
        }

        private static void DrawIntSetting(
            Listing_Standard listing,
            ref int value,
            ref string editBuffer,
            int minimum,
            int maximum)
        {
            Rect row = listing.GetRect(30f);
            const float inputWidth = 90f;
            const float gap = 8f;
            Rect sliderRect = new Rect(row.x, row.y, row.width - inputWidth - gap, row.height);
            Rect inputRect = new Rect(row.xMax - inputWidth, row.y, inputWidth, row.height);

            int previous = value;
            value = Mathf.RoundToInt(Widgets.HorizontalSlider(sliderRect, value, minimum, maximum, roundTo: 1f));
            if (value != previous)
                editBuffer = value.ToString();

            Widgets.TextFieldNumeric<int>(inputRect, ref value, ref editBuffer, minimum, maximum);
            value = Mathf.Clamp(value, minimum, maximum);
        }

        private static void DrawFloatSetting(
            Listing_Standard listing,
            ref float value,
            ref string editBuffer,
            float minimum,
            float maximum)
        {
            Rect row = listing.GetRect(30f);
            const float inputWidth = 90f;
            const float gap = 8f;
            Rect sliderRect = new Rect(row.x, row.y, row.width - inputWidth - gap, row.height);
            Rect inputRect = new Rect(row.xMax - inputWidth, row.y, inputWidth, row.height);

            float previous = value;
            value = Widgets.HorizontalSlider(sliderRect, value, minimum, maximum, roundTo: 0.01f);
            if (!Mathf.Approximately(value, previous))
                editBuffer = value.ToString("0.##");

            Widgets.TextFieldNumeric<float>(inputRect, ref value, ref editBuffer, minimum, maximum);
            value = Mathf.Clamp(value, minimum, maximum);
        }

        private static void DrawTimeSetting(
            Listing_Standard listing,
            string labelKey,
            string tooltipKey,
            ref int ticks,
            ref string editBuffer)
        {
            ticks = Mathf.Clamp(ticks, EPGSettings.MinTicks, EPGSettings.MaxTicks);
            listing.Label(labelKey.Translate(FormatTime(ticks)), tipSignal: tooltipKey.Translate());

            Rect row = listing.GetRect(30f);
            const float inputWidth = 90f;
            const float gap = 8f;
            Rect sliderRect = new Rect(row.x, row.y, row.width - inputWidth - gap, row.height);
            Rect inputRect = new Rect(row.xMax - inputWidth, row.y, inputWidth, row.height);

            int previousTicks = ticks;
            ticks = Mathf.RoundToInt(Widgets.HorizontalSlider(
                sliderRect,
                ticks,
                EPGSettings.MinTicks,
                EPGSettings.MaxTicks,
                roundTo: 1f));
            if (ticks != previousTicks)
            {
                editBuffer = ticks.ToString();
            }

            Listing_Standard input = new Listing_Standard();
            input.Begin(inputRect);
            input.TextFieldNumeric(ref ticks, ref editBuffer, EPGSettings.MinTicks, EPGSettings.MaxTicks);
            input.End();
        }

        private static string FormatTime(int ticks)
        {
            if (ticks < EPGSettings.TicksPerDay)
            {
                return "EPG_TimeSeconds".Translate(ticks / (float)EPGSettings.TicksPerSecond, ticks);
            }

            return "EPG_TimeDays".Translate(ticks / (float)EPGSettings.TicksPerDay, ticks);
        }
    }

    public class EPGSettings : ModSettings
    {
        public const int TicksPerSecond = 60;
        public const int TicksPerDay = 60000;
        public const int MinTicks = TicksPerSecond;
        public const int MaxTicks = 10 * TicksPerDay;

        public float meanTimeBetweenFindsDays = 0.5f;
        public int maxScanTimeTicks = 45000;
        public bool showDiscoveryMessages = true;
        public int rescanIntervalTicks = 5000;
        public int scanPollIntervalTicks = 250;
        public int manualScanProgressPerWorkTick = 1;
        public int manualScanDurationTicks = 4000;
        public float intellectualExperiencePerWorkTick = 0.11f;
        public float comfortGainPerWorkTick = 1f;
        public int MeanTimeBetweenFindsTicks => Mathf.Clamp(
            Mathf.RoundToInt(meanTimeBetweenFindsDays * TicksPerDay),
            MinTicks,
            MaxTicks);

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref meanTimeBetweenFindsDays, "meanTimeBetweenFindsDays", 0.5f);
            Scribe_Values.Look(ref maxScanTimeTicks, "maxScanTimeTicks", 45000);
            Scribe_Values.Look(ref showDiscoveryMessages, "showDiscoveryMessages", true);
            Scribe_Values.Look(ref rescanIntervalTicks, "rescanIntervalTicks", 5000);
            Scribe_Values.Look(ref scanPollIntervalTicks, "scanPollIntervalTicks", 250);
            Scribe_Values.Look(ref manualScanProgressPerWorkTick, "manualScanProgressPerWorkTick", 1);
            Scribe_Values.Look(ref manualScanDurationTicks, "manualScanDurationTicks", 4000);
            Scribe_Values.Look(ref intellectualExperiencePerWorkTick, "intellectualExperiencePerWorkTick", 0.11f);
            Scribe_Values.Look(ref comfortGainPerWorkTick, "comfortGainPerWorkTick", 1f);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                int meanTimeBetweenFindsTicks = Mathf.Clamp(
                    Mathf.RoundToInt(meanTimeBetweenFindsDays * TicksPerDay),
                    MinTicks,
                    MaxTicks);
                meanTimeBetweenFindsDays = (float)meanTimeBetweenFindsTicks / TicksPerDay;
                maxScanTimeTicks = Mathf.Clamp(maxScanTimeTicks, MinTicks, MaxTicks);
                rescanIntervalTicks = Mathf.Clamp(rescanIntervalTicks, MinTicks, MaxTicks);
                scanPollIntervalTicks = Mathf.Clamp(scanPollIntervalTicks, 1, MaxTicks);
                manualScanProgressPerWorkTick = Mathf.Clamp(manualScanProgressPerWorkTick, 0, 100);
                manualScanDurationTicks = Mathf.Clamp(manualScanDurationTicks, MinTicks, MaxTicks);
                intellectualExperiencePerWorkTick = Mathf.Clamp(intellectualExperiencePerWorkTick, 0f, 1f);
                comfortGainPerWorkTick = Mathf.Clamp(comfortGainPerWorkTick, 0f, 10f);
            }
        }
    }
}
