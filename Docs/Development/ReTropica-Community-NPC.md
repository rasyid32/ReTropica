# ReTropica — Community NPC System

Phase 4A · 25 November 2026

## Menjalankan validasi

Buka [Community_Validation.unity](../../Assets/Scenes/Validation/Community_Validation.unity) dan masuk Play Mode. Dua warga sudah berada di sekitar bangku pertemuan desa. Arahkan player ke penanda lokasi rusak, tekan **E**, lalu klik **Repair** atau tekan **Enter** saat tombol berfokus. Tutup hasil scan dengan **Escape** untuk mengikuti warga. Warga berhenti di titik kerja masing-masing dengan status **Warga siap memulai restorasi**.

Scene validasi memuat satu tim dan satu penugasan aktif. Untuk mencoba worksite lain, mulai sesi Play Mode baru. Test Runner memuat salinan scene yang bersih untuk tiap skenario. Status ReadyToRestore mempertahankan reservasi tim hingga penerima kerja fase berikutnya melepasnya.

## Arsitektur dan state

| Komponen | Tanggung jawab |
| --- | --- |
| `VillagerController` | Rutinitas rumah–aktivitas, keadaan warga, putaran Visual Pivot, titik alat, urutan mendekat, berkumpul, dan pulang. |
| `VillagerNavigation` | NavMeshAgent, lintasan lengkap, status kedatangan, batas waktu berdasarkan panjang lintasan, deteksi tidak ada progres, dan satu percobaan perhitungan ulang tiap leg. |
| `CommunityWorksite` | Referensi ScanTarget dan ID, pendekatan utama/cadangan, titik dan orientasi individu, toleransi tiba 0,35 m, dan availability. |
| `CommunityTeam` | Dua anggota yang sudah ada, satu request aktif, preflight kedua rute, koordinasi status, pemulangan saat gagal, dan satu event ketika dua warga siap. |
| `CommunityRestorationReceiver` | Implementasi `IRestorationRequestReceiver` Phase 3C. Validasi ulang target, severity, estimasi, tim, worksite, dan jangkauan kedua warga. |
| `CommunityStatusFeedback` | Banner ringkas di kanvas Phase 3C. Judul mengikuti status aktual atau alasan penolakan/kegagalan terakhir. |

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> DailyActivity
    DailyActivity --> Returning
    Returning --> Idle
    Idle --> Assigned
    DailyActivity --> Assigned
    Returning --> Assigned: pulang dari rutinitas
    Assigned --> Traveling
    Traveling --> Gathering
    Gathering --> ReadyToRestore
    ReadyToRestore --> Returning: ReleaseReadyTeam
    Traveling --> NavigationFailed
    Gathering --> NavigationFailed
    NavigationFailed --> Assigned: pendekatan cadangan
    NavigationFailed --> Returning: pulang atau coba rute pulang lagi
```

Tim bergerak melalui Available, Assigned, Traveling, Gathering, dan ReadyToRestore. Tim menggunakan Unavailable selama pulang dari penugasan atau saat anggotanya tidak siap. `ReadyToRestore(RestorationRequest, CommunityWorksite)` terbit setelah kedua warga berada di posisi masing-masing dan telah menghadap titik pekerjaan. Phase 4B dapat berlangganan event itu dan memanggil `ReleaseReadyTeam()` setelah menangani pekerjaan. Nilai 10/20/30 detik diteruskan sebagai estimasi yang melekat pada permintaan.

Klik ganda dan Enter berulang memakai gate yang sudah ada. Receiver mengembalikan `AlreadyAccepted` untuk ID yang sedang ditangani, `Unavailable` saat tim sibuk atau validasi gagal, serta `Accepted` hanya setelah kedua lintasan layak. Target hilang atau rute gagal saat berangkat membatalkan penugasan dan memulai perjalanan pulang. Pemain dapat memindai ulang setelah tim tersedia. Receiver uji Phase 3C tetap ada di scene asal dan dinonaktifkan di salinannya.

## Ruang kerja dan navigasi

| Worksite | Ruang kerja Phase 2C | Jarak antartitik | Rute awal dari desa |
| --- | --- | ---: | --- |
| `bridge-03` | Landing selatan di sisi timur dek, 4 × 4 m | 1,63 m | Jalur desa menuju tepi landing. |
| `culvert-04` | Bukaan di balik belokan luar, 4,5 × 4 m | 1,35 m | Jembatan utama, tepian utara, lalu sisi luar batu saluran. |
| `mangrove-05` | Bukaan di sisi barat laut alur, 4 × 4 m | 1,56 m | Titian timur dan jalur pesisir. |

Bake memakai AI Navigation 2.0.16, NavMeshSurface dengan Physics Colliders, voxel 0,13 m, dan height mesh. Bake membaca collider tanah, dek/ramp, bangunan, batang, bebatuan, dan batas. Modifier Not Walkable menandai kelompok penghalang. Tool bake memotong salinan geometri tanah pada clearance 0,15 m di atas permukaan air. Collider tanah asli tetap dipakai player. Kedua dek tetap menjadi sumber lintasan. NavMesh Agent memakai radius 0,31 m, tinggi 1,5 m, akselerasi 8,5 m/s², dan kecepatan 2,28 atau 2,42 m/s sesuai warga. Capsule NavMeshObstacle pada player menggunakan local avoidance tanpa carving.

Untuk bake ulang di scene validasi, gunakan **Tools → ReTropica → Bake Community NavMesh**. [CommunityNavMesh.asset](../../Assets/Scenes/Validation/Community/CommunityNavMesh.asset) disimpan bersama scene. Tool mempertahankan GUID aset dan menyingkirkan geometri sementara sebelum menyimpan scene. SamplePosition hanya dapat menggeser marker maksimal 0,55 m. Jalur parsial atau invalid ditolak. Jika tidak ada progres selama 2,8 detik, warga mencoba menghitung ulang leg sekali. Tim dapat mencoba pendekatan cadangan sebelum membatalkan tugas. Warga kembali berjalan ke rumah dan mengulang rute pulang jika agen belum siap.

[Villager.prefab](../../Assets/Prefabs/Community/Villager.prefab) memuat dua variasi placeholder melalui Visual Pivot. Satu warga memakai topi jerami, tunik hijau, dan apron linen. Warga lain memakai ikat kepala, pakaian tanah liat, dan rompi hijau. Dua instance memakai aset yang sama dan memiliki prioritas avoidance berbeda. Socket peralatan tersedia untuk fase karakter berikutnya.

## Validasi Unity

**63/63 Play Mode Tests lulus dalam 107,12 detik**, terdiri dari 50 tes regresi dan 13 tes komunitas. Suite memastikan warga bergerak pada permukaan bake, kedua penyeberangan memakai dek, pemain masih dapat bergerak dan memindai selama penugasan, nilai severity bertahan, dan event siap terbit setelah kedua pekerja sampai dan menghadap sasaran. Cakupan kegagalan meliputi titik di luar NavMesh, pulau NavMesh terpisah dengan path parsial, agen dinonaktifkan, agen macet, target nonaktif, serta percobaan ulang setelah tim pulang.

| Rute Play Mode | Sampai siap | Bukti rute |
| --- | ---: | --- |
| Jembatan desa | 6,78 detik simulasi | Dua posisi di luar lajur utama. |
| Saluran air | 18,58 detik simulasi | Kedua warga melintasi dek utama. Jarak minimum sampel dari badan warga ke collider batu 1,20 m. |
| Alur pasang mangrove | 18,98 detik simulasi | Kedua warga melintasi titian timur. |

Bake yang dimuat mencatat **830 segitiga** dan 1.900 entri vertex triangulasi runtime. Elevasi terendahnya −0,060 m dibanding muka air −0,650 m. Tiga sampel air terbuka menolak pencarian NavMesh. Jalur area kering di luar pagar dapat muncul sebagai bagian terpisah pada overlay. Dua lintasan air yang dipakai warga melewati dek hasil bake.

Console akhir mencatat 0 error dan 0 warning. Warning WebSocket dari Unity MCP sempat muncul saat refresh. Inisialisasi `NavMeshPath` dipindahkan ke `Awake` setelah Unity menolak konstruksi path pada field initializer. Seluruh suite dijalankan setelah koreksi.

Audit SHA-256 cocok untuk seluruh **1.047 file lama** di Assets, Packages, dan ProjectSettings. Scene, prefab, dan tes fase sebelumnya termasuk dalam baseline itu. Git HEAD berada di `6ce6ddb`.

## Profil awal navigasi

Sampel diambil dari penerimaan Repair sampai kedua warga siap di jembatan, tanpa pengambilan gambar, pada Game View 1920 × 1080. Pengukuran menggunakan AMD Ryzen 5 5600H, AMD Radeon Graphics, dan Direct3D11. Perjalanan selesai dalam 6,245 detik pada sesi profil.

| Marker CPU | Sampel / panggilan | Rata-rata sampel | p95 |
| --- | ---: | ---: | ---: |
| PlanPath | 4 / 6 | 896,48 µs | 2.096,40 µs |
| TrackNavigation | 326 / 603 | 15,04 µs | 18,50 µs |
| TeamTick | 328 / 328 | 32,79 µs | 30,10 µs |

Sampel Profiler dapat menjumlahkan beberapa panggilan dalam satu frame. TeamTick mencakup dispatch yang memanggil PlanPath, sehingga angkanya tidak dijumlahkan. Pengukuran mencakup dua agen di Unity Editor. Animasi berjalan, crowd yang lebih besar, dan build mandiri belum diuji pada phase ini.

## Bukti asli Game View

- [Warga di desa](Evidence/Phase4A/Unity_01_Villagers_Village_1080p.png) · [Repair dari saluran](Evidence/Phase4A/Unity_02_Repair_1080p.png) · [Berangkat](Evidence/Phase4A/Unity_03_Villagers_Departure_1080p.png).
- [Menyeberangi jembatan](Evidence/Phase4A/Unity_04_Main_Bridge_Crossing_1080p.png) · [Memutari batu](Evidence/Phase4A/Unity_05_Boulder_Detour_1080p.png) · [Berkumpul](Evidence/Phase4A/Unity_06_Villagers_Gathering_1080p.png).
- ReadyToRestore di [Saluran](Evidence/Phase4A/Unity_07_Culvert_Ready_1080p.png), [Jembatan](Evidence/Phase4A/Unity_08_Bridge_Ready_1080p.png), dan [Mangrove](Evidence/Phase4A/Unity_09_Mangrove_Ready_1080p.png).
- [Overlay NavMesh runtime](Evidence/Phase4A/Unity_10_NavMesh_Overlay_1080p.png) · [GIF dari Repair sampai siap](Evidence/Phase4A/Unity_Repair_to_Ready.gif). GIF memakai 63 tangkapan asli, simulasi 2,35×, dan kamera validasi sementara yang mengikuti titik tengah tim.
- [Transkrip pengujian](Evidence/Phase4A/Unity_PlayMode_Results.txt) · [Laporan Phase 4A](ReTropica-Laporan-Phase-4A.pdf).
