namespace PengVIn.Runtime;

public sealed record HardwareBudget(
    string GpuLabel,
    int VramGb,
    string GraphicsApi,
    int StreamingPoolMb,
    int ShaderCacheMb,
    int TextureAnisotropy,
    bool RayTracedReflections
)
{
    public static HardwareBudget Compute(string gpuLabel, int vramGb, string api)
    {
        var normalizedApi = api.Equals("dx12", StringComparison.OrdinalIgnoreCase)
            ? "DirectX12"
            : "Vulkan1.3";

        return vramGb switch
        {
            >= 20 => new HardwareBudget(gpuLabel, vramGb, normalizedApi, 12288, 3072, 16, true),
            >= 16 => new HardwareBudget(gpuLabel, vramGb, normalizedApi, 9216, 2048, 16, true),
            >= 12 => new HardwareBudget(gpuLabel, vramGb, normalizedApi, 6656, 1536, 16, false),
            _ => new HardwareBudget(gpuLabel, Math.Max(8, vramGb), normalizedApi, 4608, 1024, 8, false),
        };
    }
}
