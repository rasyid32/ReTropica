# ReTropica — AI Restoration Scan

Phase 3A · 25 November 2026 · Fondasi deteksi berbasis aturan

## Menjalankan scene

Buka [`Scan_Validation.unity`](../../Assets/Scenes/Validation/Scan_Validation.unity) dan masuk Play Mode. Berjalan dengan WASD atau tombol panah. Arahkan karakter ke penanda hingga kurung mint muncul, lalu tekan **E**. Saat mendekati saluran dari balik bongkah batu, baca kondisi sinyal lalu berjalan ke cabang selatan untuk mencari garis pandang lain.

Scene menyalin layout `Exploration_Validation`. Komponen scan ditambahkan pada instance `ReTropicaPlayer.prefab` di salinan. Kamera tetap memakai `FixedAngleCameraRig.prefab` dengan Perspective 34°. Aksi `Scanner/Scan` pada [`ReTropicaScan.inputactions`](../../Assets/Input/ReTropicaScan.inputactions) mengikat `<Keyboard>/e` melalui interaksi Press Only. Aksi input movement Phase 2A tetap memakai referensinya sendiri.

## Alur dan tanggung jawab

| Komponen | Tanggung jawab |
| --- | --- |
| [`ScanInput`](../../Assets/Scripts/Scan/ScanInput.cs) | Mengaktifkan salinan aksi `Scanner/Scan`. Menampung satu event per penekanan dan melepas aksi saat komponen dinonaktifkan. |
| [`ScanTarget`](../../Assets/Scripts/Scan/ScanTarget.cs) | Menyimpan ID, nama tampilan, anchor, dan root objek yang terkait. Komponen aktif terdaftar untuk deteksi. Gunakan ID unik untuk tiap sasaran. |
| [`ScanTargetSelector`](../../Assets/Scripts/Scan/ScanTargetSelector.cs) | Memilih satu sasaran dari cone fokus horizontal dan jarak 3D. Arah hadap menjadi bobot utama. Jarak ikut menentukan skor dan ID ordinal menyelesaikan seri. Margin pergantian mempertahankan target saat perbedaan skor kecil. |
| [`ScanController`](../../Assets/Scripts/Scan/ScanController.cs) | Membaca anchor setelah visual player berputar. Pada tiap event input, memvalidasi target, radius, lalu penghalang. Mengirim `Completed` dengan `ScanResult`. |
| [`ScanObstruction`](../../Assets/Scripts/Scan/ScanObstruction.cs) | Menguji kontak dekat origin dan ray hingga anchor sasaran. Memilih collider penghalang terdekat dari layer mask, sambil melewati trigger serta collider milik player dan target. Buffer hasil dapat bertambah bila penuh. |
| [`ScanResult`](../../Assets/Scripts/Scan/ScanResult.cs) | Snapshot status, referensi target, jarak 3D, dan collider yang memblokir bila ada. Event ini menjadi titik integrasi untuk diagnosis Phase 3B. |
| [`ScanFeedback`](../../Assets/Scripts/Scan/ScanFeedback.cs) · [`ScanPulse`](../../Assets/Scripts/Scan/ScanPulse.cs) | Menampilkan fokus, petunjuk E, hasil, dan pulsa sementara. Visual menerima hasil scan dari event yang sama dengan calon sistem diagnosis. |

Urutan evaluasi adalah `NoTarget` bila sasaran tidak tersedia di fokus, `OutOfRange` bila anchor di luar radius gameplay, `Blocked` bila ada penghalang yang valid, lalu `Scanned` bila sinyal mencapai sasaran. `Scanned` menyatakan pembacaan berhasil. Lima jenis kasus lingkungan dari GDD direpresentasikan oleh lokasi dan ID. Tahap diagnosis lingkungan dimulai pada Phase 3B.

## Parameter Inspector

| Kontrol | Baseline |
| --- | --- |
| Origin | `Visual Pivot/Scanner Anchor` pada player Phase 2A |
| Target | `Target` pada masing-masing lokasi `Future Scan Sites` |
| Radius gameplay | 6,00 m inklusif. Toleransi perbandingan floating-point 0,0001 m. |
| Jarak fokus | 8 m. Sasaran di antara radius dan batas fokus dapat dipilih dan menampilkan `OutOfRange`. |
| Cone fokus | 62° ke kiri dan kanan dari arah hadap horizontal |
| Seleksi | Skor `1 − dot + 0,12 × jarak/jarakFokus`. Skor lebih kecil diprioritaskan. Margin pergantian 0,045. |
| Penghalang | LayerMask `ScanObstruction` pada layer pengguna 8. Kontak origin diuji dengan toleransi 2 cm. |
| Pulsa | 0,40 detik, mint, 64 sektor, garis 0,075 m. Radius penuh pada `Scanned`, respons lokal maksimal 1,40 m untuk status lainnya. |
| Kartu hasil | 2,80 detik. Kurung fokus mengikuti proyeksi anchor target ke Game View. |

Layer `ScanObstruction` dipakai di scene uji pada bentuk medan, permukaan penyeberangan, dinding utama, dan batu yang relevan. Batas tak terlihat serta dekorasi memakai layer sebelumnya. Root objek yang terkait dengan sasaran dipakai untuk mengecualikan collider sasaran itu sendiri. Pada pulsa, sinar per sektor mengambil jarak penghalang sekali saat aktivasi. Gelombang dirender pada bidang datar dekat permukaan di lokasi pemain.

## Lima lokasi Phase 2C

| ID | Nama tampilan | Objek yang terkait |
| --- | --- | --- |
| `seedbed-01` | Petak bibit | Tiga baris petak bibit. Hasil `Scanned` pada 1,816 m. |
| `riverbank-02` | Tepian sungai | Permukaan air yang mewakili aliran sungai. `Scanned` pada 3,165 m. |
| `bridge-03` | Jembatan desa | Root jembatan utama dengan dek dan pagar. `Scanned` pada 3,971 m. |
| `culvert-04` | Saluran air | Mulut saluran dan sumbatan placeholder. `Scanned` dari titik alternatif pada 2,999 m. |
| `mangrove-05` | Alur pasang mangrove | Rumpun kayu hanyut placeholder. `Scanned` pada 2,603 m. |

## Mengulang tes

Pada **Unity Test Runner → PlayMode**, pilih assembly `ReTropica.Scan.PlayModeTests`. Untuk regresi, jalankan juga `ReTropica.Player.PlayModeTests`, `ReTropica.Camera.PlayModeTests`, dan `ReTropica.Exploration.PlayModeTests`. Tes scan memuat scene tersendiri dan mengirim event keyboard sintetis melalui Unity Input System.

## Hasil pengujian

**27/27 lulus** dalam 70,98 detik, meliputi 19 tes regresi dari Phase 2A–2C dengan assertion asli dan delapan tes scan. Satu run gabungan yang kehilangan fokus Game View diulang tanpa mengubah assertion. [Transkrip Play Mode dan metadata bukti](Evidence/Phase3A/Unity_PlayMode_Results.txt)

| Skenario | Hasil |
| --- | --- |
| Tanpa target | `NoTarget` meskipun ada collider di depan yang tidak mempunyai `ScanTarget`. |
| Batas radius | 5,95 m dan 6,00 m memberi `Scanned`. 6,01 m dan 7,50 m memberi `OutOfRange`. Pada 8,10 m fokus kosong. |
| Saluran terhalang | `Blocked` pada 5,260 m dari `Scanner Anchor`, dengan `Signal Obstruction Boulder` sebagai penghalang. Phase 2C memakai titik mata uji dan mengukur sekitar 5,47 m dari posisi pendekatan yang sama. |
| Berjalan ke sudut alternatif | Player menempuh 6,492 m dengan input keyboard sebelum pembacaan berhasil pada 3,204 m. |
| Target berdekatan | Target terarah menang atas target dekat yang menyimpang. Pergeseran kecil mempertahankan fokus. Jarak berkontribusi pada skor dan ID menyelesaikan seri. |
| Trigger dan kepemilikan | Pemain, trigger, dekorasi layer Default, dan 18 collider milik target dilewati. Collider valid terdekat dan origin yang berada di dalam collider penghalang tetap terdeteksi. |
| Menahan E sambil bergerak | Satu hasil selama E ditahan 0,65 detik dan player bergerak 2,107 m. Dua penekanan baru menghasilkan dua hasil tambahan. Sudut kamera tetap. |
| Feedback | Kurung fokus dan kartu muncul. Mesh 130 vertex dan 128 triangle mengembang dan berhenti setelah 0,40 detik. |

## Bukti Game View

- [Fokus siap 1080p](Evidence/Phase3A/Unity_Scan_Ready_1080p.png) · [Tanpa target](Evidence/Phase3A/Unity_Scan_NoTarget_1080p.png) · [Di luar radius](Evidence/Phase3A/Unity_Scan_OutOfRange_1080p.png)
- [Saluran terhalang](Evidence/Phase3A/Unity_Scan_Blocked_1080p.png) · [Saluran berhasil dipindai](Evidence/Phase3A/Unity_Scan_Scanned_1080p.png) · [Sinyal diterima pada 720p](Evidence/Phase3A/Unity_Scan_Scanned_720p.png)
- [GIF dari balik batu ke sudut alternatif](Evidence/Phase3A/Unity_Scan_Culvert.gif) dari Game View asli dengan dua penekanan E dan gerak player di antaranya.

## File fase ini

- `Assets/Scripts/Scan/` berisi delapan script runtime dan `ReTropica.Scan.asmdef`.
- `Assets/Input/ReTropicaScan.inputactions` mendefinisikan aksi baru untuk E.
- `Assets/Scenes/Validation/Scan_Validation.unity` memuat lima sasaran dan instance player dengan komponen scan. `Assets/VFX/Validation/ScanPulse.shader` dan `Assets/Materials/Validation/Scan/ScanPulseMint.mat` mendukung efek mint.
- `Assets/Tests/PlayMode/Scan/` memuat `ScanValidationPlayModeTests.cs` serta `ReTropica.Scan.PlayModeTests.asmdef`.
- `ProjectSettings/TagManager.asset` mencatat penamaan layer pengguna 8 sebagai `ScanObstruction`. Aset dan folder Unity baru disertai metadata `.meta`.
- `Docs/Development/Evidence/Phase3A/`, dokumen ini, dan `ReTropica-Laporan-Phase-3A.pdf` menyimpan bukti.

## Performa awal efek scan

Pose, kamera, dan resolusi **1920 × 1080** sama pada kedua sampel. Unity Editor memakai AMD Ryzen 5 5600H dan Radeon Graphics, Direct3D11. Cap FPS dan VSync dimatikan sementara. Setiap kondisi memakai sekitar 5 detik sampel setelah pemanasan 1,25 detik.

| Kondisi | Sampel frame | FPS rata-rata | Frame time rata-rata | P95 frame time |
| --- | ---: | ---: | ---: | ---: |
| Tanpa scan | 273 | 54,5 | 18,35 ms | 22,66 ms |
| Pulsa saat dua penekanan E per detik | 272 | 54,0 | 18,50 ms | 22,92 ms |

ProfilerRecorder mengukur aktivasi pulsa dan radial ray rata-rata **0,2211 ms** pada lima sampel, dengan P95 **0,2496 ms**. Pembaruan mesh rata-rata **0,0379 ms** pada 278 sampel, dengan P95 **0,0548 ms**. Sepuluh scan berhasil selama jendela pengukuran aktif. Perbandingan frame time bersifat deskriptif untuk satu pose di Editor.

Pemilihan dan visual diuji dengan keyboard sintetis. Jarak pada kartu dibulatkan ke 0,1 m, sedangkan validasi memakai jarak anchor 3D dengan toleransi yang tercatat di atas. Pulsa memakai bidang lokal untuk prototipe, sehingga relief bisa menutupi sebagian garis. Build Windows mandiri dan uji pemain baru masih terbuka.

## Editor dan integritas proyek

Unity MCP terverifikasi pada `ReTropica@d58038ec2569f5b0` dengan Unity 6000.3.29f1. Unity Console awal menunjukkan satu warning WebSocket MCP dan 0 error. Pembacaan akhir menunjukkan 0 error dan 0 warning. Hash 225 file lama dan Git HEAD cocok dengan baseline. Penamaan `ScanObstruction` adalah perubahan tunggal `ProjectSettings/TagManager.asset`. `Scan_Validation` aktif dalam Edit Mode dengan build index `-1`.

Skill yang dipakai adalah `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `tropical-environment-design`, `pdf:pdf`, dan `computer-use` untuk fokus Game View. Unity MCP digunakan untuk inspeksi scene dan Console, kompilasi, authoring scene, Play Mode, Unity Test Framework, tangkapan native Game View, dan profil pulsa.

## Rujukan API

- Perilaku input ditekan satu kali mengikuti interaksi tekan pada Input System. [Unity Input System Interactions](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/Interactions.html)
- Validasi garis memeriksa hasil raycast tanpa asumsi urutan dan mengulang query bila buffer penuh. [Unity Physics.RaycastNonAlloc](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics/raycastnonalloc)
