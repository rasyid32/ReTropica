# ReTropica - Project Architecture

**Phase 1D · 25 November 2026 · Unity 6.3 LTS (6000.3.29f1) dan URP 17.3.0**

Folder ini memisahkan aset runtime, source produksi, dan bukti validasi. Gunakan [AGENTS.md](../../AGENTS.md), [GDD](../Design/ReTropica-GDD.md), dan [Agent Workflow](ReTropica-Agent-Workflow.md) untuk keputusan dan alur kerja. Phase 1D menyiapkan struktur serta satu scene validasi aset.

## Struktur folder

| Lokasi | Tanggung jawab |
| --- | --- |
| `Assets/Scripts/` | Cadangan skrip gameplay saat fase terkait disetujui. Pisahkan per fitur bila ada kebutuhan nyata. |
| `Assets/Scenes/` | Scene yang sudah ada dan scene produksi berikutnya. `Validation/` menampung scene pengujian aset terisolasi. |
| `Assets/Prefabs/` | Prefab yang dapat dipakai ulang. `Vegetation/` menyimpan prefab pohon. |
| `Assets/Models/` | Mesh runtime yang diimpor. `Vegetation/` menyimpan FBX pohon dan metadata Unity. |
| `Assets/Materials/` | Material URP runtime. `Vegetation/` memuat dua material pohon. `Validation/` memuat material lantai fixture. |
| `Assets/Textures/` | Tekstur runtime dan atlas. `Vegetation/` memuat satu atlas albedo pohon. |
| `Assets/Animations/` | Cadangan klip dan animator produksi. |
| `Assets/Audio/` | Cadangan musik dan audio permainan. |
| `Assets/UI/` | Cadangan aset antarmuka runtime. |
| `Assets/VFX/` | Cadangan efek visual runtime. |
| `Assets/Tests/` | Cadangan Unity Test Framework dan fixture pengujian yang kelak dibutuhkan. |
| `ArtSource/Blender/Vegetation/` | Source Blender berpivot di dasar aset. File source berada di luar impor Unity. |
| `Docs/Development/Evidence/Phase1D/` | Tangkapan asli Blender dan Unity untuk uji ini. |
| `Library/ReTropicaPhase1D/` | Staging FBX, salinan v1, dan data audit lokal. Directory diabaikan Git dan dapat dibuat ulang. |

Folder cadangan berisi `.gitkeep` agar dapat tercatat bersama struktur proyek bila pengguna menyetujui commit kemudian. Unity membuat `.meta` folder dan aset. Saat aset menjadi bagian repo, lacak file runtime bersama `.meta`-nya agar identitas dan pengaturan importer ikut tersalin.

## Isolasi scene dan konfigurasi

- [TropicalBroadleaf_Validation.unity](../../Assets/Scenes/Validation/TropicalBroadleaf_Validation.unity) berisi satu kamera validasi, satu lampu, satu lantai, dan tiga instance prefab yang sama.
- Build Settings masih mencantumkan [SampleScene.unity](../../Assets/Scenes/SampleScene.unity) sebagai satu-satunya scene. Hash SampleScene, metadata, Build Settings, Graphics/Quality, aset URP PC, manifest, dan lock file sama dengan baseline sebelum Phase 1D.
- Kamera fixture memakai perspektif 34° vertikal, pitch 47°, yaw 32°, roll 0°, dan jarak bidik 18,5 m. Uji dilakukan pada Game View 1920 × 1080. Lantai, material, serta posisi instance adalah fixture validasi.

## Audit Git dan reproducibility

| Temuan | Dampak dan rekomendasi |
| --- | --- |
| Git berada pada `main` dengan HEAD `6ce6ddb`. Ada perubahan dan file untracked yang berasal dari fase sebelumnya. | Audit membandingkan hash baseline dan tidak menyentuh staging atau membuat commit. Review perubahan lama dan deliverable Phase 1D secara terpisah saat pengguna meminta commit. |
| `.gitignore` mengabaikan `Library/`, cache, hasil build, `UserSettings/`, dan `*.blend1`. Source `.blend`, `.fbx`, dan `.meta` aset tetap dapat dilacak. | Pertahankan staging di lokasi yang diabaikan dan simpan source tunggal untuk aset. Hindari menyimpan backup dan file sementara ke Assets. |
| `.gitattributes` memasang Git LFS untuk `.blend`, `.fbx`, `.png`, dan `.pdf`. Git LFS 3.7.1 tersedia secara lokal. | Saat jalur berbagi proyek disetujui, pastikan penyimpanan LFS remote tersedia lalu validasi fresh clone dengan file LFS asli, bukan pointer saja. |
| Unity Package Manager melaporkan `com.coplaydev.unity-mcp` **10.3.0**, sumber **Embedded**, dari `Packages/com.coplaydev.unity-mcp/`. Folder saat ini untracked. | Paket embedded lokal mengungguli entri manifest ketika folder itu ada. Rekomendasi utama bila versi ini disengaja adalah audit asal, lisensi, serta patch lokal, lalu lacak paket embedded yang persis sama bersama manifest/lock setelah persetujuan. Ini menjaga sumber yang benar-benar dipakai pada checkout bersih. [Unity Manual — Embedded dependencies](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/dependencies-lp/upm-embed) |
| `Packages/manifest.json` merujuk Git `#main`. `Packages/packages-lock.json` mengunci sumber embedded lokal, sehingga keadaan saat checkout tanpa folder ini dapat berbeda. | Alternatif setelah persetujuan adalah memakai satu sumber Git dengan commit yang telah diuji, menuntaskan migrasi dari copy embedded secara eksplisit, dan lacak lock hasil resolusi ulang. Uji koneksi Unity MCP serta reimport FBX dari fresh clone tanpa Library. [Unity Manual — Git URLs](https://docs.unity3d.com/6000.3/Documentation/Manual/upm-git.html) |

File dependency, konfigurasi MCP, keputusan GDD, dan Git HEAD dipertahankan dalam Phase 1D. Rincian transfer, collider, dan hasil reimport ada di [Asset Pipeline](ReTropica-Asset-Pipeline.md).
