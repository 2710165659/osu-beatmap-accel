using System;
using osu.Game.Beatmaps;
using osu.Game.Online.API;
using osu.Game.Overlays;
using osu.Game.Overlays.Notifications;

namespace osu.Game.Rulesets.BeatmapAccel.Features.Download;

public static class BeatmapAccelDownloadRuntime
{
    private static readonly object sync = new();

    public static BeatmapAccelBeatmapModelDownloader? Downloader { get; private set; }

    public static DisabledBeatmapModelDownloader? DisabledDownloader { get; private set; }

    public static void EnsureInitialized(BeatmapManager beatmapManager, IAPIProvider api, Action<Notification>? postNotification = null, IDialogOverlay? dialogOverlay = null)
    {
        lock (sync)
        {
            Downloader ??= new BeatmapAccelBeatmapModelDownloader(beatmapManager, api, dialogOverlay);
            DisabledDownloader ??= new DisabledBeatmapModelDownloader(beatmapManager);
            Downloader.SetPostNotification(postNotification);
        }
    }

    public static void UpdateNotificationPoster(Action<Notification>? postNotification)
    {
        lock (sync)
            Downloader?.SetPostNotification(postNotification);
    }

    public static void Shutdown()
    {
        lock (sync)
            Downloader?.CancelAllDownloads();
    }
}

public sealed class DisabledBeatmapModelDownloader : BeatmapModelDownloader
{
    public DisabledBeatmapModelDownloader(BeatmapManager beatmapManager)
        : base(beatmapManager, null!)
    {
    }

    public override void Download(IBeatmapSetInfo model, bool isAutomaticDownload = false, bool? noVideoOverride = null)
    {
    }

    public override ArchiveDownloadRequest<IBeatmapSetInfo>? GetExistingDownload(IBeatmapSetInfo model)
        => null;
}
