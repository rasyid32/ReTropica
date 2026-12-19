# ReTropica — Environmental Transformation

Phase 4C · 26 November 2026

## Menjalankan validasi

Buka [EnvironmentalTransformation_Validation.unity](../../Assets/Scenes/Validation/EnvironmentalTransformation_Validation.unity) dalam Play Mode. Dekati saluran, jembatan, atau alur pasang mangrove, tekan **E**, lalu pilih **Repair**. Kerusakan terlihat sebelum scan. Setelah kedua warga siap, amati lokasi pada tiga tonggak kerja. Tunggu notifikasi selesai dan pindai kembali untuk membaca kondisi terbaru. Tim kembali ke desa sebelum menerima pekerjaan berikutnya.

## State, durasi, dan integrasi

| State | Sumber dan tindakan |
| --- | --- |
| **Damaged** | Kondisi awal dari `EnvironmentalCondition`. Geometri sumbatan, papan, dan pagar tampil selama tim berangkat dan berkumpul. |
| **Restoring** | `EnvironmentalTransformation` mengikuti `RestorationJobState.Working` untuk worksite yang sama. Tiga pasangan objek mengambil sampel `RestorationTimer.Progress` pada 25%, 50%, dan 75%. UI, gerak warga, dan visual pekerjaan membaca job yang sama. |
| **Restored** | Efek completion mengaktifkan geometri dan collider hasil kerja, menonaktifkan visual sementara, lalu menetapkan instance `EnvironmentalCondition` menjadi `Healthy`. ID, anchor, dan aset diagnosis tetap. |

`RestorationCoordinator` menyiapkan payload `RestorationCompletion` setelah timer mencapai durasi Phase 3B. Ia memanggil efek opsional `IRestorationCompletionEffect` pada worksite. Efek memeriksa identitas target, referensi site, kondisi dan profil Healthy, serta pasangan geometri sebelum mengubah apa pun. Setelah hasil diterapkan, coordinator menyimpan ledger, menerbitkan `WorkCompleted`, lalu memanggil `ReleaseReadyTeam`. Listener completion memunculkan delapan partikel kecil. Banner yang sudah ada menampilkan **Pekerjaan selesai** dan **0 dtk**. Pemanggilan ulang dengan payload yang sama tidak menambah perubahan, partikel, atau entri ledger. Payload dari worksite lain ditolak.

Jika warga atau target menjadi tidak valid saat kerja, atau geometri akhir belum siap saat completion, job masuk `Failed`. Pasangan objek kembali ke susunan rusak, tim pulang, dan target dapat dikerjakan lagi setelah penyebab kegagalan diperbaiki. Kegagalan sebelum commit tidak mengisi ledger. Memuat ulang scene mengawali sesi baru dengan kerusakan awal. Nilai severity disimpan pada komponen runtime setiap target. Tiga profil Phase 4C menyimpan teks authored untuk setiap kondisi tanpa menulis balik state sesi.

## Tiga lokasi

| Lokasi | Kerusakan yang terlihat | Perubahan bertahap dan akhir |
| --- | --- | --- |
| **Saluran air** (`culvert-04`, 10 dtk) | Ranting dan endapan menutupi mulut saluran. Air tertahan di ujung saluran. | Warga membersihkan jalur keluar menuju mulut saluran. Bidang air dan riak muncul berurutan. Aliran keluar terlihat setelah pekerjaan selesai. |
| **Jembatan desa** (`bridge-03`, 20 dtk) | Tiga ujung papan pecah memperlihatkan alas kayu. Bagian pagar miring dan satu tiang pendek. | Papan utuh menggantikan ujung pecah per tahap. Tiang dan segmen pagar kembali terpasang, lalu pagar tersambung saat selesai. |
| **Alur pasang mangrove** (`mangrove-05`, 30 dtk) | Peti hanyut, botol, bungkus, dan sampah terlilit menumpuk di sekitar alur. | Sampah berkurang dari bagian dekat pekerja menuju tepi air. Riak memperlihatkan aliran kembali. Pekerjaan 30 detik merepresentasikan pembersihan fisik di sekitar akar mangrove. |

Scan selama **Working** menampilkan status gotong royong dan progress aktual di banner. Scan ulang setelah pekerjaan selesai memakai diagnosis lokasi dengan 0 detik kerja dan panel tanpa tombol Repair. Petak bibit yang sehat dari awal tetap memakai diagnosis semula. Pemain dapat berjalan serta melakukan scan terhadap sasaran lain ketika warga bekerja di luar frame.

## Collider, NavMesh, dan kaitan ke fase berikutnya

Dek penopang `Continuous Walk Surface` dipertahankan di semua tahap. Pagar sementara dan collider pagar pulih mempunyai layer, ukuran, orientasi, serta posisi yang sama. Collider hasil kerja diaktifkan sebelum pembatas sementara dinonaktifkan. NavMesh, jalur titian timur, dan slot warga memakai baseline Phase 4B. Bidang dan riak air bersifat visual. Bukaan yang terlihat di saluran dan alur pasang mengikuti hasil kerja, sementara lintasan kaki tetap mengikuti geometri darat.

Untuk Phase 5, pembatas progres dapat dipasang di pendekatan pemain di luar dek penopang. Verifikasi rute pergi dan pulang kedua pekerja sebelum mengunci lintasan. Gunakan titian timur atau titik kerja di sisi desa jika rute utama tidak dapat dilalui. Konfigurasi Phase 4C memakai ruang kerja dan NavMesh yang sama di ketiga tahap.

## File dan peralatan

| Lokasi | Isi |
| --- | --- |
| [Transformation](../../Assets/Scripts/Transformation/EnvironmentalTransformation.cs) | State visual, pemetaan milestone, validasi commit dan feedback. `WaterCurrentVisual.cs` menggerakkan riak lokal. |
| [Coordinator](../../Assets/Scripts/Restoration/RestorationCoordinator.cs) | Integrasi commit opsional melalui `RestorationWorksite.cs` dan kontrak `RestorationJob.cs`. |
| [Diagnosis](../../Assets/Scripts/Diagnosis/EnvironmentalDiagnosis.cs) | Label kondisi dari `DiagnosisProfile.cs`, dirender oleh `ScanResultView.cs`. |
| [Data Transformation](../../Assets/Data/Transformation/SaluranCulvert_Diagnosis.asset) | Tiga profil scan dengan entri Healthy spesifik dan tiga mesh permukaan alur dangkal dari bentuk lahan validasi. |
| [Material Transformation](../../Assets/Materials/Validation/Transformation/ShallowFlow.mat) | Lima material URP untuk air dan sampah, serta satu material partikel URP. Semua placeholder. |
| [Play Mode Tests](../../Assets/Tests/PlayMode/Transformation/EnvironmentalTransformationPlayModeTests.cs) | Lima kasus tambahan untuk integrasi tiga lokasi, navigasi, rescan, reset sesi, dan percobaan ulang. |

Skill yang digunakan mencakup `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `tropical-environment-design`, dan `pdf`. Unity MCP digunakan untuk verifikasi instance, authoring dan inspeksi scene, import/compile, Play Mode, Test Framework, dan Console. Bukti gambar diambil melalui `ScreenCapture` dari Game View. Greybox dirakit di Unity dari aset sebelumnya, primitive, dan sampel permukaan tanah lokal.

## Hasil Play Mode

**76/76 tes lulus** dalam 322,69 detik. Nama dan assertion 71 tes regresi Phase 4B tetap dipertahankan. Lima tes baru mencakup penyelesaian berurutan, milestone pada frame yang sama, diagnosis Healthy, penolakan payload lokasi lain, scan ketika bekerja, pekerjaan di luar kamera, collider dan navigasi jembatan, kegagalan warga/geometri, retry, serta reset sesi.

| Lokasi | Perjalanan | Waktu kerja | Kepulangan |
| --- | ---: | ---: | ---: |
| Saluran air | 15,600 dtk | 10,000 dtk | 13,733 dtk |
| Jembatan desa | 6,400 dtk | 20,000 dtk | 5,867 dtk |
| Alur pasang mangrove | 19,600 dtk | 30,000 dtk | 19,000 dtk |

Waktu diukur dari satu sesi Play Mode yang menyelesaikan ketiga pekerjaan dengan tim yang sama. Perjalanan berakhir saat kedua warga mulai kerja. Kepulangan berakhir saat tim Available. Di jembatan, pemain menyeberang dan berhenti pada collider pagar pulih. Uji NavMesh memastikan lintasan lengkap sebelum dan sesudah perubahan, dengan 830 segitiga pada kedua kondisi.

Unity Console akhir mencatat 0 error dan 0 warning. Audit SHA-256 mencocokkan **1.125 dari 1.131 file lama**. Enam perubahan source integrasi tercatat di transkrip. Baseline scene, prefab, tes, package dan konfigurasi sebelumnya cocok.

## Profil awal Unity Editor

Satu sesi saluran pada 1080p, skala waktu 1×, Ryzen 5 5600H dan Radeon DX11. Timer selesai dalam **10,007 detik**. Pengambilan gambar tidak aktif selama profiling.

| Marker CPU | Sampel | Waktu |
| --- | ---: | ---: |
| SampleVisuals | 603 | Rata-rata 3,55 µs · p95 0,70 µs |
| ApplyRestored | 1 | 0,971 ms saat completion |
| PlayFeedback | 1 | 1,056 ms saat completion |

Pengukuran mencakup marker CPU di Editor. GPU dan build Windows mandiri belum diprofilkan. Efek dan geometri masih pada tingkat greybox.

## Bukti Game View

| Lokasi | Sebelum | Sekitar 40% | Sekitar 75% | Selesai | Scan ulang |
| --- | --- | --- | --- | --- | --- |
| Saluran air | [PNG](Evidence/Phase4C/Unity_Culvert_01_Before.png) | [PNG](Evidence/Phase4C/Unity_Culvert_02_Progress40.png) | [PNG](Evidence/Phase4C/Unity_Culvert_03_Progress75.png) | [PNG](Evidence/Phase4C/Unity_Culvert_04_After.png) | [PNG](Evidence/Phase4C/Unity_Culvert_05_Rescan.png) |
| Jembatan desa | [PNG](Evidence/Phase4C/Unity_Bridge_01_Before.png) | [PNG](Evidence/Phase4C/Unity_Bridge_02_Progress40.png) | [PNG](Evidence/Phase4C/Unity_Bridge_03_Progress75.png) | [PNG](Evidence/Phase4C/Unity_Bridge_04_After.png) | [PNG](Evidence/Phase4C/Unity_Bridge_05_Rescan.png) |
| Alur pasang mangrove | [PNG](Evidence/Phase4C/Unity_Mangrove_01_Before.png) | [PNG](Evidence/Phase4C/Unity_Mangrove_02_Progress40.png) | [PNG](Evidence/Phase4C/Unity_Mangrove_03_Progress75.png) | [PNG](Evidence/Phase4C/Unity_Mangrove_04_After.png) | [PNG](Evidence/Phase4C/Unity_Mangrove_05_Rescan.png) |

Kelima tangkapan setiap lokasi memakai anchor yang sama pada Game View **1920 × 1080**. Nilai progress aktual per tangkapan dicatat di transkrip. GIF berdurasi 14,06 detik dan memakai 88 frame Game View plus enam still. Cuplikan memakai waktu permainan 3×.

- [GIF perubahan lingkungan](Evidence/Phase4C/Unity_Environmental_Transformation.gif)
- [Transkrip tes, profiling, dan daftar file](Evidence/Phase4C/Unity_PlayMode_Results.txt)
- [Laporan PDF Phase 4C](ReTropica-Laporan-Phase-4C.pdf)
