# ReTropica — Diagnosis Kondisi Lingkungan

Phase 3B · 25 November 2026

## Menjalankan scene

Buka [Diagnosis_Validation.unity](../../Assets/Scenes/Validation/Diagnosis_Validation.unity) di Unity dan masuk Play Mode. Berjalan dengan WASD atau tombol panah, arahkan karakter ke penanda, lalu tekan **E**. Lima pendekatan berada di cabang petak bibit desa, tepian di dekat titian timur, ujung selatan jembatan, jalur alternatif di bawah batu saluran, dan tepi alur pasang. Dari sisi batu, scan saluran menampilkan **Sinyal terhalang**. Coba lagi dari jalur di bawah batu.

Scene ini merupakan salinan `Scan_Validation` dengan data dan feedback diagnosis. Scene memakai rig kamera, player, input E, radius inklusif 6 m, seleksi, penghalang, dan pulse Phase 3A.

## Alur

```mermaid
flowchart TD
    E["E · ScanController.Completed(ScanResult)"] --> S{"Status Scanned?"}
    S -->|Tidak| F["Diagnosis kosong"]
    S -->|Ya| R["Baca target dari ScanResult dan kondisi runtime"]
    R --> P{"Target aktif dan entri profil lengkap?"}
    P -->|Tidak| N["Scanned dengan diagnosis kosong"]
    P -->|Ya| D["Ambil estimasi kerja dari RestorationDuration"]
    D --> O["Buat snapshot diagnosis"]
    F --> C["Ganti LatestDiagnosis · Completed(scan, diagnosis?)"]
    N --> C
    O --> C
    C --> U["Kartu diagnosis sementara atau status sinyal Phase 3A"]
```

| Komponen | Tanggung jawab |
| --- | --- |
| [EnvironmentalCondition](../../Assets/Scripts/Diagnosis/EnvironmentalCondition.cs) | Kondisi per instance. `Awake` memuat `initialSeverity`; `SetSeverity` mengubah nilai runtime tanpa menulis ke profil. |
| [DiagnosisProfile](../../Assets/Scripts/Diagnosis/DiagnosisProfile.cs) | Kategori lingkungan dan entri authored per severity. Setiap entri menyimpan penilaian, dampak, dan rekomendasi. |
| [EnvironmentalDiagnosis](../../Assets/Scripts/Diagnosis/EnvironmentalDiagnosis.cs) | Evaluasi deterministik dan snapshot nilai. Membaca identitas dari target yang dikirim `ScanResult`. `Condition` menunjukkan Healthy atau Damaged, sementara `Severity` membedakan keempat tingkat. |
| [RestorationDuration](../../Assets/Scripts/Diagnosis/RestorationDuration.cs) | Satu sumber aturan 0 / 10 / 20 / 30 detik. Eligibility hasil mengikuti estimasi kerja yang positif. |
| [DiagnosisController](../../Assets/Scripts/Diagnosis/DiagnosisController.cs) | Mendengarkan `ScanController.Completed`, mengganti `LatestDiagnosis`, dan menerbitkan `Completed(ScanResult, EnvironmentalDiagnosis?)` sekali per percobaan. |
| [DiagnosisFeedback](../../Assets/Scripts/Diagnosis/DiagnosisFeedback.cs) | Kartu sementara selama 8 detik. Warna, teks, dan simbol membedakan tingkat. Kartu sinyal Phase 3A menangani NoTarget, OutOfRange, dan Blocked. |

Nilai `EnvironmentalDiagnosis` menyimpan ID dan nama, kategori, kondisi, severity, deskripsi, dampak, rekomendasi, estimasi detik, dan eligibility. Perpindahan fokus dan perubahan kondisi setelah scan mempertahankan snapshot yang sudah diterbitkan. Scan berikutnya membaca kondisi saat itu dan mengganti snapshot. Hasil gagal, profil kosong, entri severity yang tidak lengkap atau ganda, dan target yang sudah tidak aktif saat evaluasi menghasilkan `null`. Ketiadaan data setelah sinyal diterima ditampilkan sebagai **Data belum tersedia**.

Untuk UI Phase 3C, gunakan event diagnosis dan identitas snapshot. Untuk pekerjaan Phase 4, gunakan ID tersebut untuk menemukan kembali target aktif dan validasi ulang geometri scan, prasyarat, kondisi, serta ketersediaan warga pada saat konfirmasi. Eligibility pada Phase 3B menyatakan bahwa diagnosis memiliki rekomendasi pekerjaan. Durasi merupakan estimasi pekerjaan warga yang kelak mulai dihitung setelah warga tiba dan mulai bekerja. Simulasi diagnosis memakai aturan lokal dan data yang dirancang sebelumnya.

## Data awal

| ID · nama | Kategori | Kondisi | Penilaian atau dampak | Rekomendasi |
| --- | --- | --- | --- | --- |
| `seedbed-01` · Petak bibit | Persemaian | Healthy · 0 dtk | Bibit tumbuh dengan baik. Petak menyediakan bibit untuk warga. | Tidak diperlukan restorasi. |
| `riverbank-02` · Tepian sungai | Tepian sungai | Healthy · 0 dtk | Tepian stabil. Vegetasi membantu menjaga tanah di tepi aliran. | Tidak diperlukan restorasi. |
| `bridge-03` · Jembatan desa | Infrastruktur desa | Medium · 20 dtk | Sebagian papan dan pagar rusak. Akses warga untuk menyeberang terganggu. | Warga memperbaiki bagian jembatan yang rusak. |
| `culvert-04` · Saluran air | Saluran sungai | Light · 10 dtk | Ranting dan endapan menghambat aliran air. Jalur tepi lebih mudah tergenang. | Warga membersihkan sumbatan saluran. |
| `mangrove-05` · Alur pasang mangrove | Habitat mangrove | Severe · 30 dtk | Sampah hanyut menyumbat alur pasang dan mengganggu pertukaran air. | Warga membersihkan sampah dan membuka kembali alur. Estimasi mengacu pada pekerjaan pembersihan. |

Profil disimpan di [Assets/Data/Diagnosis](../../Assets/Data/Diagnosis/). Gunakan satu entri lengkap untuk setiap severity yang bisa dicapai target. Tiga profil kerusakan sudah memuat entri Healthy untuk pengujian perubahan kondisi runtime. Komponen memakai ID yang sudah dimiliki `ScanTarget`.

## Mengulang pengujian

Di Unity Test Runner, jalankan Play Mode dengan assembly `ReTropica.Diagnosis.PlayModeTests` serta assembly `ReTropica.Player.PlayModeTests`, `ReTropica.Camera.PlayModeTests`, `ReTropica.Exploration.PlayModeTests`, dan `ReTropica.Scan.PlayModeTests`. Tes diagnosis memuat scene validasi dan mengirim event keyboard sintetis melalui Unity Input System. Pastikan Unity dan Game View berfokus agar uji input di editor menerima event.

Hasil Unity 6000.3.29f1 pada 25 November 2026 menunjukkan **35/35 tes lulus** dalam **79,82 detik**, terdiri dari 27 tes regresi dan 8 tes diagnosis. Uji mencakup empat tingkat dan lima target, diagnosis kosong pada tiga status scan gagal, satu event saat E ditahan, perubahan kondisi runtime, perpindahan fokus, dan data atau target yang tidak tersedia. Console setelah pengujian berisi **0 error dan 0 warning**. Pada pemeriksaan akhir Unity MCP masih merespons, dengan **0 error dan 1 warning** WebSocket dari paket MCP.

Audit SHA-256 mencakup 985 file yang sudah ada di Assets, Packages, dan ProjectSettings. Perubahan pada file lama terbatas pada satu opsi di `ScanFeedback.cs` untuk menyerahkan kartu sinyal sukses kepada presenter diagnosis di scene baru. Default Phase 3A tetap aktif. Scene, prefab, assertion lama, dependency, konfigurasi proyek, dan Git HEAD cocok dengan baseline.

## Performa evaluator

Di Unity Play Mode pada AMD Ryzen 5 5600H, evaluator dipanggil terhadap hasil scan yang sudah ditangkap. Setelah 1.000 pemanasan, sembilan batch masing-masing berisi 20.000 evaluasi untuk tiap kasus. Median di bawah merupakan median rata-rata batch.

| Input evaluator | Median µs/panggilan | Rata-rata batch tertinggi | Alokasi maksimum per batch |
| --- | ---: | ---: | ---: |
| Scanned · petak bibit | 0,534 µs | 0,622 µs | 0 B |
| Scanned · alur pasang mangrove | 0,513 µs | 0,527 µs | 0 B |
| Blocked · saluran air | 0,068 µs | 0,069 µs | 0 B |

Pengukuran ini mencakup evaluator kondisi dan data. Fisika scan, render, format teks kartu, dan build Windows mandiri berada di luar pengukuran. Kartu memakai ukuran untuk lima profil greybox dan ditinjau pada 1920 × 1080. Copy yang lebih panjang atau bahasa tambahan perlu uji layout pada UI Phase 3C.

## Bukti Game View

- Healthy · [Petak bibit](Evidence/Phase3B/Unity_01_Healthy_Seedbed_1080p.png) dan [Tepian sungai](Evidence/Phase3B/Unity_02_Healthy_Riverbank_1080p.png).
- Light · [Saluran air dari pendekatan alternatif](Evidence/Phase3B/Unity_03_Light_1080p.png).
- Medium · [Jembatan desa](Evidence/Phase3B/Unity_04_Medium_1080p.png).
- Severe · [Alur pasang mangrove](Evidence/Phase3B/Unity_05_Severe_1080p.png).
- Blocked · [Saluran air dari sisi bongkah batu](Evidence/Phase3B/Unity_06_Blocked_1080p.png), pada 5,260 m dengan blocker `Signal Obstruction Boulder`.

[Transkrip pengujian dan pengukuran](Evidence/Phase3B/Unity_PlayMode_Results.txt) · [Laporan Phase 3B](ReTropica-Laporan-Phase-3B.pdf)
