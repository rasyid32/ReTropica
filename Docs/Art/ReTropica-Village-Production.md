# ReTropica — Village Architecture Production

Phase 6B · 26 November 2026

## Desain dan pilot

Ketiga gambar pengguna menunjukkan atap dan serambi yang menaungi aktivitas, konstruksi bangku dengan papan yang tidak seragam, serta papan arah bertingkat. Arah visual menggunakan massa kayu dan anyaman, variasi atap tropis, material matte, palet hangat, serta keluasan jalur pada kamera 2.5D. [Papan visual](References/Phase-6B/ReTropica-Phase-6B-Visual-Board.png) · [Catatan referensi](References/Phase-6B/Referensi-Visual.md).

Pilot mencakup rumah Serambi, rumah panggung Muara, Balai, pagar lurus, dan keranjang. Tampak luar dibaca dari empat sudut dan close-up. Putaran kedua memperjelas overlap atap, menipiskan bibir keranjang, serta menurunkan biaya cladding papan. Unity Game View 1080p memperlihatkan hubungan teras, jalan, dan vegetasi. Revisi akhir memisahkan tile kayu pada sisi dan belakang papan arah dari UV huruf muka.

## Source dan pipeline

- Working file **C:/gamedev/ReTropica/ArtSource/Blender/Architecture/Phase-6B/ReTropica_Village_6B.blend** memiliki 1.231.379 byte. Blender 5.3.0 membuka scene aktif **Village Architecture | Phase 6B** secara langsung dengan 17 koleksi yang dapat diedit dan 44 mesh termasuk LOD1. Atlas RT_Village_Atlas_6B terkemas dan dapat dibaca pada 2048 × 2048. Waktu tulis file 2026-11-26 14:16:31 UTC+07. [Working Blender](../../ArtSource/Blender/Architecture/Phase-6B/ReTropica_Village_6B.blend) · [Atlas sumber](../../ArtSource/Blender/Architecture/Phase-6B/Village_Atlas.png).
- FBX diekspor pada skala unit meter dengan -Z Forward, Y Up, dan skala 1. Prefab memakai struktur dan atap sebagai mesh terpisah dengan satu material bersama. UV0, normal, triangle count dan dimensi 44 mesh cocok setelah konversi sumbu. Semua polygon lolos pemeriksaan area, dan setiap edge source memiliki paling banyak dua face. [FBX contoh](../../Assets/Models/Architecture/Phase-6B/RT_Pavilion_Balai.fbx) · [Material URP](../../Assets/Materials/Architecture/Phase-6B/RT_Village_URP.mat).
- Pada reimport, lima FBX pilot berubah byte. GUID FBX, GUID prefab, file ID mesh, dan .meta dipertahankan. Prefab identik saat diuji sebelum penyetelan ambang LOD bangunan. Ambang LOD0 akhir 0,345, sehingga Balai memilih LOD0 di 13,8 m dan LOD1 di 84 m pada bias proyek 2. [Inspeksi dan hash reimport](Evidence/Phase-6B/Blender_Unity_Asset_Inspection.json).
- Unity menggunakan atlas produksi yang byte-identik dengan PNG sumber, mipmaps, satu material URP Lit opaque, serta instancing diaktifkan pada material. Kombinasi draw yang benar-benar dibatch perlu dilihat di Frame Debugger. Shadow caster LOD1 bangunan dan keranjang dinonaktifkan. Pagar memakai pivot modular pada ujung, dengan modul lurus 2 m, sudut, dan ujung.

## Inventaris

**Accepted Internally** untuk 16 P0 dan keranjang anyaman P1. Pemeriksaan internal menyelesaikan semua revisi Phase 6B. **Deferred** untuk sumur, peti lepas, guci, pot, lampu, dan jemuran P1. Persetujuan visual pengguna tetap menjadi batas sebelum Phase 6C.

| Aset | Tris LOD0 | Tris LOD1 | Mesh / material LOD0 | Collider | Dimensi m (X × Y × Z) |
| --- | ---: | ---: | ---: | ---: | --- |
| [House Small Serambi](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Small_Serambi.prefab) | 7.300 | 3.036 | 2 / 1 | 4 | 5,00 × 4,22 × 5,95 |
| [House Small Rumbia](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Small_Rumbia.prefab) | 7.092 | 3.224 | 2 / 1 | 4 | 4,68 × 4,27 × 6,00 |
| [House Stilt Muara](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Stilt_Muara.prefab) | 7.780 | 3.672 | 2 / 1 | 10 | 5,54 × 5,05 × 7,67 |
| [House Stilt Bantaran](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Stilt_Bantaran.prefab) | 12.768 | 5.172 | 2 / 1 | 11 | 6,45 × 5,28 × 7,43 |
| [House Medium Kebun](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Medium_Kebun.prefab) | 12.196 | 4.856 | 2 / 1 | 5 | 7,35 × 4,92 × 6,83 |
| [House Medium Saung](../../Assets/Prefabs/Architecture/Phase-6B/RT_House_Medium_Saung.prefab) | 12.164 | 4.724 | 2 / 1 | 5 | 7,78 × 5,18 × 8,04 |
| [Pavilion Balai](../../Assets/Prefabs/Architecture/Phase-6B/RT_Pavilion_Balai.prefab) | 7.404 | 2.416 | 2 / 1 | 9 | 7,55 × 5,70 × 5,86 |
| [Nursery Bibit](../../Assets/Prefabs/Architecture/Phase-6B/RT_Nursery_Bibit.prefab) | 2.700 | 1.668 | 2 / 1 | 6 | 5,27 × 2,84 × 4,63 |
| [Store Gudang](../../Assets/Prefabs/Architecture/Phase-6B/RT_Store_Gudang.prefab) | 6.616 | 2.740 | 2 / 1 | 2 | 4,08 × 3,50 × 4,04 |
| [Fence Straight](../../Assets/Prefabs/Architecture/Phase-6B/RT_Fence_Straight.prefab) | 252 | Cull | 1 / 1 | 1 | 2,17 × 0,99 × 0,20 |
| [Fence Corner](../../Assets/Prefabs/Architecture/Phase-6B/RT_Fence_Corner.prefab) | 420 | Cull | 1 / 1 | 2 | 1,32 × 0,99 × 1,31 |
| [Fence End](../../Assets/Prefabs/Architecture/Phase-6B/RT_Fence_End.prefab) | 252 | Cull | 1 / 1 | 1 | 1,42 × 0,99 × 0,20 |
| [Bench Serambi](../../Assets/Prefabs/Architecture/Phase-6B/RT_Bench_Serambi.prefab) | 420 | Cull | 1 / 1 | 1 | 2,00 × 1,12 × 0,88 |
| [Bench Rendah](../../Assets/Prefabs/Architecture/Phase-6B/RT_Bench_Rendah.prefab) | 224 | Cull | 1 / 1 | 1 | 1,96 × 0,63 × 0,76 |
| [Sign Balai](../../Assets/Prefabs/Architecture/Phase-6B/RT_Sign_Balai.prefab) | 172 | Cull | 1 / 1 | 0 | 1,58 × 2,18 × 0,37 |
| [Sign Jalur](../../Assets/Prefabs/Architecture/Phase-6B/RT_Sign_Jalur.prefab) | 172 | Cull | 1 / 1 | 0 | 1,58 × 1,91 × 0,37 |
| [Basket Anyam](../../Assets/Prefabs/Architecture/Phase-6B/RT_Basket_Anyam.prefab) | 1.540 | Cull | 1 / 1 | 0 | 1,03 × 0,54 × 0,90 |

Tiga rumah bersayap berada di 12.164–12.768 triangles LOD0 dan 4.724–5.172 LOD1. Tambahan massa serta garis atap mempertahankan variasi kedua keluarga. Batasi kepadatan rumah bersayap yang serentak mengambil LOD0 pada layout produksi.

## Showcase dan pengujian gameplay

[Village_Showcase.unity](../../Assets/Scenes/Validation/Village_Showcase.unity) memakai player dan rig kamera Phase 2B, 11 instance bangunan, 15 instance prop, serta 143 prefab vegetasi Phase 6A. Titik fokus bergeser dari serambi ke Muara, Balai terbuka, bedeng, dan gudang. Jalan utama serta jalur samping disusun dari akses teras dan halaman.

- Player bergerak **35,10 m** dengan Input System dan CharacterController. Pemain grounded dan terlihat pada enam tangkapan 1920 × 1080. Input maju tertahan dinding Serambi. Collider ramp membawa player **1,163 m** naik ke teras Muara.
- Scan seedbed-01 memperoleh Scanned dengan profil Seedbed. Dinding Serambi memberi Blocked. Keranjang tidak memiliki collider. Prefab bangku memiliki collider sederhana untuk movement pada layer Default. Pagar dan dinding utama memakai layer penghalang scan yang sudah ada.
- NavMesh sementara dari physics colliders menghasilkan PathComplete dari pintu masuk ke akses pembibitan. Path ini memverifikasi ruang lewat, dengan empat corner dalam uji. Validasi aktivitas NPC penuh tetap berada di scene gameplay yang sudah ada.
- **79/79 Play Mode Tests** lulus dalam satu suite, 0 gagal dan 0 dilewati. Durasi 349,64 detik, dengan 0 error dan 0 warning. Callback Phase 6A dan assertion lama tetap cocok SHA-256. Audit mencocokkan 1.304 file lama pada Assets, Packages, ProjectSettings, dan source vegetasi. [XML Play Mode](Evidence/Phase-6B/Unity_PlayMode_Regression.xml) · [Transkrip dan daftar file](Evidence/Phase-6B/Unity_Village_Validation.txt).

## Profil performa

| Skenario | Bangunan / prop / vegetasi | FPS | Frame ms | p95 ms | CPU main ms | GPU ms | Draw calls | Triangles | SetPass |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Showcase | 11 / 15 / 143 | 56,2 | 17,80 | 19,16 | 17,78 | 16,75 | 360 | 627.952 | 25 |
| 50 | 4 / 0 / 46 | 55,8 | 17,93 | 20,01 | 17,89 | 16,19 | 189 | 338.930 | 24 |
| 100 | 8 / 0 / 92 | 49,1 | 20,35 | 22,65 | 20,34 | 18,91 | 369 | 675.288 | 24 |
| 250 | 11 / 0 / 239 | 43,9 | 22,76 | 26,42 | 22,69 | 22,04 | 840 | 1.413.910 | 25 |

Setiap skenario memakai kamera, cahaya, resolusi, dan terrain yang sama. Data dikumpulkan di Unity Editor 1920 × 1080, Ryzen 5 5600H, Radeon Graphics DX11, 100 frame setelah 32 frame pemanasan. Counters menyertakan terrain dan pass bayangan. Shadow distance tetap 50 m. Performa build Windows dan overdraw per piksel belum diukur. [Skrip validasi Unity MCP](Evidence/Phase-6B/Unity_Village_Validation.cs.txt).

## Bukti visual

- **Game View 1080p** · [Serambi](Evidence/Phase-6B/Unity_01_Entrance_Serambi.png) · [Muara](Evidence/Phase-6B/Unity_02_Muara_Crossing.png) · [Balai](Evidence/Phase-6B/Unity_03_Balai_Square.png) · [Pembibitan](Evidence/Phase-6B/Unity_04_Bibit_Bend.png) · [Gudang](Evidence/Phase-6B/Unity_05_Gudang_Lane.png) · [Ujung desa](Evidence/Phase-6B/Unity_06_Upper_Hamlet.png).
- **Teras dan LOD** · [Teras Muara](Evidence/Phase-6B/Unity_07_Stilt_Terrace.png) · [LOD0](Evidence/Phase-6B/Unity_LOD_Near.png) · [LOD1](Evidence/Phase-6B/Unity_LOD_Far.png).
- **Tampak Blender** · [Muara depan](Evidence/Phase-6B/Blender_16_Muara_front.png) · [Samping](Evidence/Phase-6B/Blender_17_Muara_side.png) · [Belakang](Evidence/Phase-6B/Blender_18_Muara_rear.png) · [Atas](Evidence/Phase-6B/Blender_19_Muara_top.png).
- **Wireframe** · [Muara](Evidence/Phase-6B/Blender_20_Muara_wire.png) · [Serambi](Evidence/Phase-6B/Blender_21_Serambi_wire.png) · [Balai](Evidence/Phase-6B/Blender_22_Balai_wire.png).
- **Stress** · [50 instance](Evidence/Phase-6B/Unity_Profile_50.png) · [100 instance](Evidence/Phase-6B/Unity_Profile_100.png) · [250 instance](Evidence/Phase-6B/Unity_Profile_250.png).
- [GIF eksplorasi](Evidence/Phase-6B/Unity_Village_Exploration.gif) · 11,24 detik.
- [Laporan PDF Phase 6B](ReTropica-Laporan-Phase-6B.pdf).

Unity MCP digunakan untuk state, operasi Editor, prefab, scene, test dan Console. Blender MCP menjalankan modeling Python, inspeksi, ekspor FBX, dan render EEVEE. Skill yang digunakan adalah unity-mcp-orchestrator, retropica-art-direction, blender-game-asset-modeling, tropical-environment-design, blender-unity-pipeline, dan PDF.
