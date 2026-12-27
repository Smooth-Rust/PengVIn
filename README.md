# PengVIn v0.3.1 — GTA 6 PC Port Runtime Launcher (.NET 8)

**PengVIn** (`v0.3.1`, GPL-3.0) provides a **C# (.NET 8)** desktop preflight and shader-cache planner for running the **GTA 6 (Grand Theft Auto VI) PC port** smoothly across modern AMD RDNA and NVIDIA RTX graphics cards on Win10/11 x64.

<img width="1280" height="640" alt="images1" src="https://github.com/user-attachments/assets/d91c6989-7e34-46f8-85f1-61e98d496a9f" />

## GPU Tiering & Cache Architecture

- **RDNA & RTX Auto-Budgets**: Maps 8 GB, 12 GB, 16 GB, and 24 GB VRAM tiers to balanced Vulkan 1.3 / DirectX 12 streaming pools and descriptor heap caps.
- **Shader Warmup Manifests**: Separates ray-traced reflection shaders from raster geometry caches so restarts skip full pipeline rebuilds.
- **Frame-Time Guardrails**: Recommends reflex/anti-lag sync intervals and pagefile headroom for dense Vice City streaming transitions.

<img width="738" height="415" alt="image" src="https://github.com/user-attachments/assets/7c282478-5aad-48c4-9272-cb799f4b6de9" />

<img width="738" height="415" alt="image" src="https://github.com/user-attachments/assets/801286f7-b942-4971-92cb-30fae5cac75c" />

## Building PengVIn Runtime CLI

Requires the **.NET 8 SDK**:

```bash
dotnet build PengVIn.Runtime.csproj -c Release
dotnet run --project PengVIn.Runtime.csproj -- --gpu rtx4080 --vram-gb 16 --api vulkan
```

Outputs a deterministic JSON profile ready to drop into `%LOCALAPPDATA%\PengVIn\runtime_profile.json`.

<img width="405" height="720" alt="image" src="https://github.com/user-attachments/assets/e8501f49-b2b3-4e59-b9e5-f02cfeb3bbd7" />

<img width="327" height="154" alt="image" src="https://github.com/user-attachments/assets/e38c0106-3973-472e-8571-30776497907a" />
