# ReTropica — 2.5D Camera System

Phase 2B · 25 November 2026 · Baseline untuk tinjauan

## Memasang rig

1. Tambahkan [`FixedAngleCameraRig.prefab`](../../Assets/Prefabs/Camera/FixedAngleCameraRig.prefab) ke scene.
2. Isi `Target` komponen `Fixed Angle Camera Follow` dengan `Camera Follow Anchor` milik prefab player. Anchor Phase 2A berada 0,65 m di atas pijakan dan tetap pada root ketika visual berputar.
3. Gunakan kamera rig pada `Movement Camera` di instance player. Prefab player juga mendukung `MainCamera` sebagai fallback, jadi pertahankan satu kamera aktif bertag ini pada scene gameplay.
4. Posisikan player sebelum kamera diaktifkan. Untuk spawn dinamis, panggil `SetTarget(anchor)`. Panggil `SnapToTarget()` secara eksplisit setelah teleport yang memang dimaksudkan.

[`FixedAngleCameraFollow.cs`](../../Assets/Scripts/Camera/FixedAngleCameraFollow.cs) menginisialisasi pose langsung ketika aktif. Pada `LateUpdate`, rig membaca posisi anchor setelah `PlayerMovement.Update`. Posisi disaring oleh spring critically damped dengan langkah analitik untuk target tetap selama tiap sampel. Sumbu X/Z berbagi *smooth time* horizontal dan Y memakai *smooth time* vertikal. Pitch, yaw, roll, FOV, dan framing berasal dari inspector. Rig memakai yaw kamera untuk offset maju, sehingga balik arah player tidak memutar rig atau membalik framing. [Unity `LateUpdate`](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/lateupdate)

## Nilai Inspector

| Parameter | Baseline Phase 2B |
| --- | --- |
| Proyeksi rig | Perspective, FOV vertikal 34°. Orthographic tersedia sebagai opsi pembanding. |
| Rotasi dunia | Pitch 47°, yaw 32°, roll 0° |
| Jarak | 18,5 m dari titik bidik |
| Pivot | `Camera Follow Anchor`, Y lokal 0,65 m pada instance player |
| Forward Offset | 0,9 m sepanjang arah yaw di bidang XZ dunia |
| Horizontal / Vertical Smooth Time | 0,25 / 0,35 detik |
| Orthographic Size | 5,70 m pada prefab. Scene validasi menyimpan override 5,56 m untuk perbandingan. Properti ini adalah setengah tinggi bidang pandang orthographic. [API Unity](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/camera/orthographicsize) |
| Near / far clip | 0,20 / 95 m |

## Scene dan referensi

[`Camera_Validation.unity`](../../Assets/Scenes/Validation/Camera_Validation.unity) terpisah dari `SampleScene` dan scene validasi Phase 1D/2A. Bukaan di tengah, warna oker pada jalur berkelok, serta tajuk tropis di tepi menerapkan hierarki komposisi dari tangkapan referensi pengguna. Foreground membingkai, midground memberi ruang pada siluet player, dan rumpun jauh menandai elevasi setelah ramp. Tangkapan asli memperlihatkan karakter kira-kira 8–9% tinggi layar dan vegetasi depan yang tampak lebih besar. Jenis proyeksi kamera referensi masih merupakan inferensi dari satu gambar. [Camera Reference Analysis Phase 1B](../Art/ReTropica-Camera-Reference-Analysis.md)

Fixture berisi player Phase 2A, 13 instance pohon `TropicalBroadleaf` Phase 1D, jalur oker, ramp 12°, batu, semak greybox, dan posisi pengecekan di `Course Frame/Camera Checkpoints`. `Open Trail` dipakai untuk A/B. `Canopy Overlap` sengaja meletakkan player di balik tajuk. `Clear Corridor` memberi pembanding di celah pandang sekitarnya. Kamera scene tetap menggunakan rig yang sama saat menukar proyeksi.

## Perbandingan dan rekomendasi

Pemain berada di posisi dunia `(0.00000, 0.03500, 0.00000)` dan kamera berada di `(-6.20905, 14.21504, -9.93655)` untuk kedua tangkapan A/B. Lighting, aset, rotasi, dan resolusi sama. Tinggi siluet dihitung dari vertex proyeksi mesh placeholder tanpa bayangan.

| Aspek | Perspective 34° | Orthographic Size 5,56 m |
| --- | --- | --- |
| Tinggi dan pusat siluet | 9,89%. X 50,00%, Y 55,35% dari atas. | 9,90%. X 50,00%, Y 55,33% dari atas. Pada Size 5,70 m, tinggi awal 9,66%. |
| Foreground dan background | Tajuk dekat membesar dan terpotong oleh bingkai. Pohon jauh mengecil dan jalur menuju ramp menyempit secara visual. | Skala objek lebih seragam sepanjang kedalaman. Lebih banyak batang di tepi frame tampil utuh dan perubahan ukuran saat melintas lebih kecil. |
| Keterbacaan dan kenyamanan | Jalur dan karakter terbaca pada 1080p serta 720p. Play-through memperlihatkan perubahan ukuran foreground yang lebih terasa. | Jalur dan karakter juga terbaca pada kedua resolusi. Follow dan input yang sama memberi ritme pergerakan yang sebanding, dengan perubahan skala lebih tenang. |

**Pertahankan Perspective 34° sebagai baseline**, karena skala dekat–jauh dan bukaan di sekitar karakter mendekati referensi asli. Tes siluet awal sudah mencapai rentang 7–10%, sehingga perbandingan ini memakai FOV awal. Pada gerak delapan arah, anchor dapat keluar dari pita vertikal Proposed 52–58% sementara kamera menyusul. Tinjau kembali offset dan damping pada rute produksi dengan karakter final.

| Bukti Game View | Perspective | Orthographic |
| --- | --- | --- |
| 1920 × 1080 | [Perspective 1080p](Evidence/Phase2B/Unity_Perspective_1080p.png) | [Orthographic 1080p](Evidence/Phase2B/Unity_Orthographic_1080p.png) |
| 1280 × 720 | [Perspective 720p](Evidence/Phase2B/Unity_Perspective_720p.png) | [Orthographic 720p](Evidence/Phase2B/Unity_Orthographic_720p.png) |

[Rekaman GIF A/B](Evidence/Phase2B/Unity_Camera_Movement_AB.gif) menyandingkan dua rekaman Game View asli dengan input dan lintasan yang sama. Jajaran frame menunjukkan awal bergerak diagonal, pendakian ramp, berhenti di landing, dan berbalik turun.

## Oklusi

Pada `Canopy Overlap`, tajuk menutupi seluruh pemain. Pemain muncul kembali di `Clear Corridor` sekitar 2,87 m dari probe. Di posisi `Boulder Edge`, badan dan kepala terbaca di balik tepi batu. Jalur utama pada rekaman tetap terbaca dengan kanopi opak. Batang, batu, dan ramp memakai collider. Untuk layout produksi, prioritaskan celah pandang dari kamera fixed-angle dan evaluasi fade lokal bila rute wajib tetap terhalang. [Probe kanopi](Evidence/Phase2B/Unity_Canopy_Occluded.png) · [Celah pandang](Evidence/Phase2B/Unity_Canopy_Clear_Corridor.png) · [Tepi batu](Evidence/Phase2B/Unity_Boulder_Edge.png)

## Menjalankan tes

Buka scene validasi lalu masuk Play Mode. Gunakan WASD atau tombol panah, ikuti jalur dari tengah ke kiri menuju ramp, dan kembali melewati tepi batu. Untuk tes otomatis pilih `ReTropica.Camera.PlayModeTests` dan `ReTropica.Player.PlayModeTests` di **Unity Test Runner → PlayMode**. Tes kamera memuat scene sendiri dan mendorong event keyboard sintetis melalui Input System. Suite lama memakai scene Phase 2A sendiri.

## Hasil pengujian

**15/15 lulus**, terdiri dari 6 tes kamera dan seluruh 9 tes Phase 2A. Suite selesai dalam 37,52 detik tanpa gagal atau skip. [Output Play Mode dan metadata tangkapan](Evidence/Phase2B/Unity_PlayMode_Results.txt)

| Pemeriksaan | Hasil |
| --- | --- |
| Inisialisasi | Pose kamera langsung mengikuti target saat diaktifkan. Pergeseran sesudahnya 0,0000 m. |
| Delapan arah, gerak relatif kamera | Dot product minimum arah kamera dan pemain terhadap basis uji 1,0000. Anchor X 45,8–54,2%, Y 50,5–61,8% dari atas ketika bergerak. |
| Balik arah, stop, dan idle | Perpindahan balik 0,575 m pada segmen uji, langkah maksimum 0,0533 m/frame, residual settle 0,0002 m, dan drift idle 0,0002 m. |
| Ramp 12° | Player serta kamera naik 1,013 m. Langkah vertikal maksimum 0,0123 m/frame pada timestep 60 Hz. Kamera kembali ke target saat menurun dan berhenti. |
| Timestep 30/60/120 Hz | Pada 0,30 detik, tiga timestep memberi perpindahan kamera yang sama sampai 4 desimal. X 1,9364 m, Y 0,6901 m, Z −1,1757 m. |
| Rotasi, skala, dan lensa | Pitch 47°, yaw 32°, roll 0° tetap selama skenario uji. Tinggi siluet sekitar 107 px pada 1080p dan 71 px pada 720p. |

Tes dan rekaman memakai Unity Editor serta input sintetis. Timestep kamera merupakan simulasi di Editor. Kenyamanan dinilai melalui review rekaman. Keyboard fisik, build Windows mandiri, aspect ratio lain, dan layout produksi masih terbuka.

## Unity MCP dan integritas proyek

Unity MCP merespons pada instance `ReTropica@d58038ec2569f5b0` melalui HTTP. Console awal dan akhir masing-masing mencatat 0 error dan 0 warning. Selama domain reload sempat muncul satu warning WebSocket dan koneksi dapat dipakai kembali. Pemeriksaan hash 59 file mencakup `SampleScene`, scene dan aset Phase 1D/2A, sumber seluruh tes Phase 2A, GDD, dan dependency. HEAD Git tetap sama. Scene validasi aktif dalam Edit Mode dengan build index `-1`.

Skill yang dipakai meliputi `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `tropical-environment-design`, `pdf:pdf`, dan `computer-use` untuk fokus Game View. Operasi MCP mencakup resource editor, `execute_code`, `refresh_unity`, `manage_scene`, `manage_editor`, `manage_camera`, `run_tests`, `get_test_job`, serta `read_console`.

## File fase ini

- `Assets/Scripts/Camera/` · `FixedAngleCameraFollow.cs` dan `ReTropica.Camera.asmdef`.
- `Assets/Prefabs/Camera/` · `FixedAngleCameraRig.prefab`.
- `Assets/Scenes/Validation/` · `Camera_Validation.unity` dan `CameraValidation_Path.asset` yang hanya dipakai oleh fixture.
- `Assets/Materials/Validation/Camera/` · tujuh material greybox.
- `Assets/Tests/PlayMode/Camera/` · `FixedAngleCameraPlayModeTests.cs` dan `ReTropica.Camera.PlayModeTests.asmdef`.
- Dokumen ini, `ReTropica-Laporan-Phase-2B.pdf`, dan isi `Evidence/Phase2B/`. Aset dan folder Unity baru disertai `.meta`.
