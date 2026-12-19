# ReTropica — Community Restoration System

Phase 4B · 26 November 2026

## Menjalankan validasi

Buka [Restoration_Validation.unity](../../Assets/Scenes/Validation/Restoration_Validation.unity) dan masuk Play Mode. Pindai sasaran rusak dengan **E**, lalu konfirmasi **Repair**. Banner kiri atas mengikuti perjalanan, berkumpul, pekerjaan, penyelesaian, dan kepulangan. Pemain dapat bergerak, menutup panel dengan **Escape**, serta memindai sasaran lain selama satu pekerjaan berlangsung.

Setelah tim tersedia, pindai sasaran rusak lain. Ketiga pekerjaan dapat diselesaikan berurutan oleh dua warga yang sama. Pindai lokasi yang sudah dikerjakan untuk melihat status **Pekerjaan selesai**. Status itu mencatat pekerjaan dalam sesi scene. Perubahan kondisi lingkungan merupakan cakupan Phase 4C.

## Lifecycle dan kontrak

```mermaid
stateDiagram-v2
    [*] --> Requested
    Requested --> Traveling: tim berangkat
    Traveling --> Gathering: tiba di pendekatan
    Gathering --> Working: ReadyToRestore dan kedua slot valid
    Working --> Completed: waktu kerja terpenuhi
    Completed --> Returning: WorkCompleted lalu ReleaseReadyTeam
    Returning --> [*]: tim Available
    Requested --> Failed
    Traveling --> Failed
    Gathering --> Failed
    Working --> Failed
    Failed --> [*]: tim kembali tersedia
```

| Komponen | Peran |
| --- | --- |
| `RestorationCoordinator` | Satu controller sesi yang menyambungkan receiver komunitas, event Phase 4A, job aktif, dan ledger completion per ID. |
| `RestorationJob` | Satu snapshot request, worksite, lifecycle, timer, serta timestamp diterima, mulai, selesai, dan kembali. |
| `RestorationTimer` | Delta dari `Time.timeAsDouble` sejak mulai kerja. Durasi membaca `RestorationDuration.SecondsFor`. Nilai tersisa dijepit ke 0 dan progress ke 100%. |
| `RestorationWorksite` dan `WorkActivityProfile` | Menautkan ruang kerja Phase 4A dengan aktivitas, tool, dan kecepatan siklus pose. |
| `RestorationWorkMotion` | Pose sementara pada Visual Pivot, lengan, dan Tool Anchor kedua warga. Parameter fase berbeda tiap warga. Animator Phase 6 dapat mengambil alih komponen presentasi ini. |
| `RestorationProgressFeedback` | Memakai bidang banner Phase 4A. Sisa detik, progress, dan jumlah pekerja dibaca dari job/anggota tim. |
| `IScanJobFeedback` | Memberi panel Phase 3C status untuk sasaran aktif atau selesai serta alasan saat receiver menolak permintaan. |

CommunityTeam tetap menentukan kapan tiap warga berangkat, mencapai slot, dan pulang. Job baru diberi timer setelah event `ReadyToRestore` dan pemeriksaan ulang terhadap ID, severity, worksite, dua agen aktif, dan jarak dari slot. Callback berulang tidak membuat timer baru. Waktu mengikuti skala waktu permainan. Saat `Time.timeScale = 0`, timer dan pose berhenti pada sampel terakhir. Kamera, panel, dan jarak pemain tidak ikut menentukan waktu kerja.

Phase 4C dapat berlangganan `RestorationCoordinator.WorkCompleted(RestorationCompletion)`. Payload memuat ID, referensi sasaran, diagnosis request, worksite, durasi, dan timestamp. Ledger sudah berisi hasil ketika event terbit. Event berjalan saat state Completed, sebelum fase Returning dan sebelum tim menerima pekerjaan lagi. Data ledger tersedia melalui `TryGetCompletion`.

## Pose kerja dan penempatan

| Lokasi | Aktivitas | Jarak antarslot | Jarak ke anchor scan |
| --- | --- | ---: | ---: |
| Saluran air | Garuk tarik, tray ranting | 1,66 m | 1,61 / 1,85 m |
| Jembatan desa | Pukulan mallet, papan pada penyangga di landing | 1,73 m | 3,70 / 5,37 m |
| Alur pasang mangrove | Gerak ambil dan angkat, penjepit dan keranjang | 1,68 m | 3,72 / 2,28 m |

Anchor scan jembatan berada di dek. Slot kerja jembatan berada di sisi landing untuk membenahi papan tanpa memenuhi lajur tengah. Slot mangrove memakai bukaan kering di sisi alur agar tajuk tidak menutup warga dari titik scan. Semua slot menghadap kit sementara sekitar 0,76 m di depannya. Kedua pendekatan dan posisi kerja diuji pada NavMesh yang dipakai Phase 4A. Kit dan tool merupakan visual kerja tanpa collider. Collider, akses, severity, dan model lokasi fase sebelumnya tetap dipakai. Perlengkapan tersebut disembunyikan saat selesai atau gagal.

## Kegagalan dan retry

Jika sasaran hilang, severity berubah, worksite tertutup, agen tidak aktif, atau pekerja keluar dari toleransi posisi, job masuk Failed. Timer berhenti, pose dan tool dilepas, serta job tidak masuk ledger selesai. Tim memulai kepulangan dan menerima request baru setelah Available. Untuk gangguan saat pulang, warga mencoba ulang NavMesh menuju rumah atau marker aktivitas di desa. Jika keduanya sulit dicapai, tim tetap Unavailable sambil mencoba ulang. Status menunjukkan jalur pulang terhalang. Penyelesaian yang sudah diterbitkan tetap tercatat.

Scene reload membuat sesi baru dan membersihkan job, ledger, dan instance tool bersama scene. Satu permintaan aktif mengunci kedua warga sampai mereka pulang. Scan terhadap lokasi lain tetap tersedia, dengan pesan **Tim sedang tidak tersedia** jika Repair diajukan saat tim masih bertugas.

## Pengujian Unity

**71/71 tes Play Mode lulus dalam 148,52 detik**, terdiri dari 63 tes regresi dan 8 tes restorasi. Setelah penyesuaian ruang kerja mangrove, suite restorasi kembali lulus 8/8. Jalankan assembly `ReTropica.Restoration.PlayModeTests` melalui Unity Test Runner dengan Game View berfokus. Sesi berurutan memindai, mengonfirmasi, lalu menyelesaikan tiga sasaran tanpa memuat ulang scene atau mengganti warga.

| Worksite | Perjalanan ke slot | Kerja aktual | Kepulangan |
| --- | ---: | ---: | ---: |
| Saluran air | 15,600 detik | 10,000 detik | 13,733 detik |
| Jembatan desa | 6,400 detik | 20,000 detik | 5,867 detik |
| Alur pasang mangrove | 19,600 detik | 30,000 detik | 19,000 detik |

Angka memakai detik permainan dari satu sesi pada suite setelah penyesuaian slot. Perjalanan berakhir saat dua warga mulai bekerja. Kepulangan berakhir saat tim kembali Available. Tes juga memeriksa pause, perubahan timestep, scan ketika bekerja, penolakan duplikasi, target dan agen tidak aktif, posisi pekerja yang berubah, jalur rumah yang buntu, serta scene reload.

Console akhir mencatat **0 error dan 0 warning**. Warning WebSocket dari Unity MCP sempat muncul saat refresh awal. Audit SHA-256 mencocokkan 1.088 dari 1.091 file lama di Assets, Packages, dan ProjectSettings. Tiga integrasi pada source lama ada di `CommunityTeam.cs`, `VillagerController.cs`, dan `ScanResultPresenter.cs`. Scene, prefab, aset data, tes, dependency, dan konfigurasi sebelumnya cocok dengan baseline.

## Profil awal

Profil diambil dari kerja saluran di Game View 1080p pada Unity Editor, AMD Ryzen 5 5600H dengan Radeon Graphics DX11. Sampel memakai dua warga, skala waktu 1, dan durasi kerja aktual 10,007 detik. Pekerjaan selesai pada frame pertama setelah timer mencapai batasnya.

| Marker CPU | Sampel | Rata-rata | p95 |
| --- | ---: | ---: | ---: |
| WorkTick | 537 | 63,19 µs | 78,60 µs |
| ProgressUI | 537 | 14,39 µs | 22,90 µs |

WorkTick mencakup pemeriksaan sasaran dan pekerja, timer, serta pose. ProgressUI mencakup pembaruan angka dan fill. Sampel hanya mencakup Unity Editor dan dua agen. Build mandiri, crowd lebih besar, dan klip produksi belum diukur.

## Bukti Game View

- [Perjalanan](Evidence/Phase4B/Unity_01_Villagers_Traveling_1080p.png) · [Awal kerja](Evidence/Phase4B/Unity_02_Work_Start_1080p.png).
- [Light · saluran](Evidence/Phase4B/Unity_03_Light_Work_1080p.png) · [Medium · jembatan](Evidence/Phase4B/Unity_04_Medium_Work_1080p.png) · [Severe · mangrove](Evidence/Phase4B/Unity_05_Severe_Work_1080p.png).
- [Progress dilihat dari desa](Evidence/Phase4B/Unity_06_Work_From_Village_1080p.png) · [Pekerjaan selesai](Evidence/Phase4B/Unity_07_Work_Completed_1080p.png) · [Warga pulang](Evidence/Phase4B/Unity_08_Villagers_Returning_1080p.png) · [Permintaan berikutnya](Evidence/Phase4B/Unity_09_Next_Repair_Accepted_1080p.png).
- [GIF Repair hingga warga pulang](Evidence/Phase4B/Unity_Repair_to_Return.gif) · [Transkrip Play Mode](Evidence/Phase4B/Unity_PlayMode_Results.txt) · [Laporan Phase 4B](ReTropica-Laporan-Phase-4B.pdf).

GIF berdurasi 11,55 detik dan memakai 101 frame Game View asli sebelum pengodean. Simulasi berjalan pada 3×, lalu 1,35× selama kepulangan dari jembatan. Kamera tetap mengikuti player. Tangkapan dari desa memeriksa bahwa kedua warga berada di luar frame ketika banner memperbarui pekerjaan jembatan.
