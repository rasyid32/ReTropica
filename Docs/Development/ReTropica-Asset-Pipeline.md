# ReTropica - Asset Pipeline

**Phase 1D · 25 November 2026 · TropicalBroadleaf**

Transfer Blender → Unity dan reimport FBX pada path yang sama telah diuji. Pohon ini adalah satu kandidat aset final untuk kit vegetasi tropis. [Arsitektur proyek](ReTropica-Project-Architecture.md) menjelaskan folder dan audit Git.

## Hasil yang dapat dipakai ulang

| Hasil | Lokasi |
| --- | --- |
| Source Blender dengan atlas packed | [TropicalBroadleaf.blend](../../ArtSource/Blender/Vegetation/TropicalBroadleaf.blend) |
| Model runtime FBX | [TropicalBroadleaf.fbx](../../Assets/Models/Vegetation/TropicalBroadleaf.fbx) |
| Atlas albedo | [TropicalBroadleaf_Albedo.png](../../Assets/Textures/Vegetation/TropicalBroadleaf_Albedo.png) |
| Material batang dan kanopi | [TropicalBroadleaf_Bark.mat](../../Assets/Materials/Vegetation/TropicalBroadleaf_Bark.mat) · [TropicalBroadleaf_Leaves.mat](../../Assets/Materials/Vegetation/TropicalBroadleaf_Leaves.mat) |
| Prefab runtime | [TropicalBroadleaf.prefab](../../Assets/Prefabs/Vegetation/TropicalBroadleaf.prefab) |
| Scene terisolasi | [TropicalBroadleaf_Validation.unity](../../Assets/Scenes/Validation/TropicalBroadleaf_Validation.unity) |

## Jalur yang dijalankan

1. Pastikan instance ReTropica dan editor Blender merespons. Pencarian Unity Asset Database menemukan 0 model sebelum produksi.
2. Di Blender MCP, bentuk batang bercabang, akar yang menyentuh bidang tanah, sembilan volume tajuk berlapis, dan 108 bilah daun lebar. Gunakan asimetri dan gradasi hijau zaitun dari palet Phase 1B. Periksa depan, kanan, tiga-perempat, dan atas. Lapisi daun di tepi untuk membentuk siluet. Simpan satu scene aset ke source `.blend` terpisah dengan atlas packed.
3. Ekspor seleksi FBX melalui Blender Python. Opsi yang teruji adalah unit meter, skala 1, **-Z Forward / Y Up**, smoothing face, triangulate aktif, dan animasi nonaktif. Gunakan staging di Library, sehingga ekspor yang belum selesai tidak masuk AssetDatabase.
4. Di Unity MCP, salin FBX dan atlas dari staging ke path runtime, lalu impor sinkron. Pertahankan skala file dan global scale 1 serta Bake Axis Conversion aktif. Impor normal, hitung tangent MikkTSpace, dan siapkan URP Lit eksplisit untuk batang dan kanopi. Read/Write mesh nonaktif.
5. Buat prefab dengan model instance, dua renderer, dan capsule collider Y pada root. Muat prefab tiga kali di scene validasi terpisah. Kamera perspektif memakai FOV vertikal 34°, pitch 47°, yaw 32°, dan jarak 18,5 m dari pivot. Ambil tangkapan Game View 1920 × 1080 sebelum dan sesudah revisi dari kamera, cahaya, dan penempatan yang sama.
6. Dudukkan pangkal bilah daun pada volume tajuk dan geser rumpun puncak 0,12 m ke kiri serta naik 0,14 m di Blender. Simpan revisi source dan ekspor FBX lagi ke staging. Ganti isi FBX runtime di path yang sama, pertahankan `.meta`, dan jalankan `AssetDatabase.ImportAsset` dengan `ForceUpdate | ForceSynchronousImport`. Bandingkan GUID, hashes, local file ID, binding, dan Game View.

## Data aset final

| Pemeriksaan | Batang | Kanopi | Total / hasil |
| --- | --- | --- | --- |
| Blender vertices | 507 | 1.494 | 2.001 |
| Unity vertices | 993 | 2.394 | 3.387 |
| Triangles LOD0 | 954 | 2.520 | **3.474** pada kedua editor |
| Mesh / submesh / material | 1 / 1 / URP Lit | 1 / 1 / URP Lit | 2 mesh dan 2 material pohon. Material lantai fixture terpisah. |
| UV dan topologi | UV0 | UV0 | 0 tepi non-manifold dan 0 polygon degenerat pada mesh sumber. Tile atlas sengaja digunakan ulang. Mesh berisi shell tertutup untuk cabang, akar, volume tajuk, dan bilah daun yang saling bertemu. |
| Shading | Smoothing dan normal impor | Smoothing dan normal impor | Unity mesh memiliki UV0, normal, dan tangent. Atlas sRGB 512 × 512 dengan 10 mip dan BC7 di Unity. |
| Dimensi final | — | — | Blender X/Y/Z **5,838 × 4,631 × 5,552 m**. Unity X/Y/Z **5,838 × 5,552 × 4,631 m**. |
| Origin dan orientation | Pivot dasar | Origin sama dengan batang | Root Unity di (0, 0, 0), rotasi (0°, 0°, 0°), dan skala (1, 1, 1). Blender Z-up beralih ke Unity Y-up. |

Unity memisahkan vertex saat UV dan normal yang diimpor memerlukannya. Jumlah triangle tetap sama. Batang dan kanopi memiliki renderer terpisah untuk kemungkinan oklusi pada fase berikutnya. Capsule collider non-trigger setinggi **1,40 m** dengan radius **0,34 m** berada pada tengah batang bawah, dengan pusat Y **0,70 m**. Akar visual, cabang, dan kanopi tidak menambah collider.

## Reimport dan bukti referensi

| Pemeriksaan | Hasil setelah reimport |
| --- | --- |
| FBX bytes | SHA-256 berubah dari `6ba48f01710ac4f5e280af2f1289332a9bd6ade47717b6af9a40fc9393e7fa4f` ke `b1677bb4184a05dafa4289ea46f8eb2ae6c3ea29534010fcd88fa4ba43fbd31d`. |
| GUID FBX dan .meta | GUID `321edea40db88f549be2fa52f795acac` sama. `.meta` byte-identik dengan SHA-256 `97eef680e89f1901191b5bcf89fad4beb7d006f1959de992d4dd4398e99245ce`. |
| Subasset dan prefab | Local file ID kedua mesh sama. GUID prefab `3b091847ff8593d408b7472025460839` sama. Prefab, prefab .meta, kedua material, atlas, dan scene validasi tetap byte-identik. |
| Instance dan perubahan bentuk | 3/3 instance berstatus Connected dan masing-masing tetap merujuk pada kedua mesh FBX. Tinggi aset naik **5,478 → 5,552 m**. Bounds kanopi berubah pada ketiga instance, dan perubahan terlihat pada Game View. |
| Collider dan material | Raycast setinggi 0,70 m mengenai batang pada 3/3 instance di Play Mode. Raycast pembanding setinggi 3,20 m tidak mengenai capsule. Keenam renderer memiliki URP Lit dan atlas yang valid. |

**Tangkapan asli.** [Viewport Blender 1440 × 864](Evidence/Phase1D/Blender_Viewport.png) · [Unity Game View sebelum reimport](Evidence/Phase1D/Unity_GameView_Before.png) · [Unity Game View setelah reimport](Evidence/Phase1D/Unity_GameView_Reimport.png).

## Sampel performa dan keterbatasan

Unity Editor Play Mode, URP, 1920 × 1080, Ryzen 5 5600H, AMD Radeon Graphics, dan Direct3D11. Ambil 60 frame per konfigurasi setelah 20 frame pemanasan. Counter lintas pass dikumpulkan melalui `ProfilerRecorder` untuk triangles, draw calls, dan SetPass.

| Instance aktif | Titik ukur triangles render | Draw calls | SetPass | Median frame | P95 frame |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 18.576 | 22 | 12 | 13,26 ms | 25,72 ms |
| 3 | 53.316 | 42 | 12 | 12,34 ms | 18,84 ms |

Ada **10.422 triangle sumber** pada tiga instance. Counter triangles render mencakup pekerjaan render scene dan pass tambahan. Waktu antarframe dari Unity Editor berfluktuasi pada sampel pendek, sehingga angka tidak menetapkan performa build. **0 error dan 0 warning** teramati pada pemeriksaan Unity Console. Aset siap dipertimbangkan untuk reuse. Kebutuhan LOD, wind, penanganan fade, dan performa populasi pohon di map perlu dievaluasi pada fase yang relevan.

## Skill dan alat yang digunakan

Lima skill terverifikasi enabled melalui `skills/list` pada workspace dengan 0 error loader. `unity-mcp-orchestrator` memandu pemeriksaan live, aset, scene, dan Console. `retropica-art-direction` mengarahkan siluet, warna, dan review kamera. `blender-game-asset-modeling` memandu geometri, UV, pivot, dan anggaran. `tropical-environment-design` memandu bentuk tajuk tropis serta ritme dan jarak tiga instance. `blender-unity-pipeline` memandu handoff, material, collider, dan reimport.

Blender MCP menggunakan `get_addon_status`, `get_scene_info`, `execute_blender_code`, dan `look`. Unity MCP menggunakan resource editor, `manage_asset`, `manage_scene`, `execute_code`, `manage_editor`, `manage_camera`, `read_console`, `manage_graphics`, dan `blender_bridge` untuk tangkapan viewport. Eksekusi C# dilakukan melalui MCP untuk validasi editor tanpa menambahkan skrip gameplay ke Assets.
