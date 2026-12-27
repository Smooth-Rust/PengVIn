namespace PengVIn.Runtime;

public sealed record CachePlan(
    string Version,
    string RenderBackend,
    int AsyncCompileThreads,
    int PagefileMinimumGb,
    string[] WarmupBuckets
)
{
    public static CachePlan ForSystem(string api, int logicalCores)
    {
        var workers = Math.Clamp(logicalCores / 2, 2, 8);
        return new CachePlan(
            Version: "v0.3.1",
            RenderBackend: api,
            AsyncCompileThreads: workers,
            PagefileMinimumGb: 32,
            WarmupBuckets: new[] { "world_terrain", "water_fft", "crowd_skinning", "post_hdr" }
        );
    }
}
