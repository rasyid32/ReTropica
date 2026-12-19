# ReTropica — Scan Result UI & Repair Confirmation

Phase 3C · 25 November 2026

## Menjalankan validasi

Buka [ScanUI_Validation.unity](../../Assets/Scenes/Validation/ScanUI_Validation.unity) dan masuk Play Mode. Arahkan karakter ke penanda lalu tekan **E**. Hasil rusak memberi fokus pada **Repair**. Klik tombol atau tekan **Enter** untuk mengonfirmasi. Klik **× Esc** atau tekan **Escape** untuk menutup panel. WASD dan tombol panah tetap menggerakkan pemain.

Scene berasal dari `Diagnosis_Validation`. Petak bibit dan tepian sungai menampilkan Healthy. Saluran air memberi Light dari pendekatan alternatif dan Blocked dari balik batu. Jembatan memberi Medium, sedangkan alur pasang mangrove memberi Severe. Receiver di scene validasi hanya mencatat konfirmasi.

## State dan presentasi

| Keadaan | Tampilan dan aksi |
| --- | --- |
| Healthy | Label dan tanda centang hijau, nama, kategori, penilaian, dampak dan “Tidak diperlukan restorasi.” Ditutup oleh Escape, tombol tutup, atau setelah 8 detik. |
| Light / Medium / Severe | Satu hingga tiga batang, tanda seru, label dan warna severity. Tampilkan deskripsi, dampak, rekomendasi, estimasi dari snapshot, serta Repair. Panel terbuka selama pemain menjelajah. |
| NoTarget / OutOfRange / Blocked | Notifikasi “Tidak ada sasaran”, “Target terlalu jauh”, atau “Sinyal terhalang” selama 3,5 detik. Pada Blocked, pemain diarahkan untuk mencoba sudut lain. |
| Scanned tanpa data diagnosis | “Data belum tersedia”. Detail diagnosis dan Repair disembunyikan. |
| Hasil rusak kehilangan validitas | Repair nonaktif dengan alasan. Jarak dan garis pandang yang kembali valid mengaktifkan pilihan lagi. Perubahan isi diagnosis atau identitas sasaran perlu scan ulang. |
| Permintaan dikonfirmasi | “Permintaan diterima” dan nama lokasi selama 4,5 detik. Penerima uji menyimpan ID dan konteks konfirmasi. |

Prefab [ScanResultHUD](../../Assets/UI/Scan/ScanResultHUD.prefab) memakai uGUI, sudut dengan sprite 9-slice buatan lokal, panel gading `#F5EBDD`, teks `#20382C`, indikator sehat `#4C785A`, serta aksen `#87CBB4` dan `#D1ECE1`. Ukuran panel kanan bawah mengikuti 32% lebar kanvas dalam rentang lebar logis 500–664, dibatasi ruang yang tersedia. `CanvasScaler` mengikuti tinggi viewport. Teks membungkus, isi panjang dapat digulir dengan roda mouse, dan area tutup/Repair tetap di luar bidang gulir. Transisi opacity berlangsung 0,14 detik.

## Alur konfirmasi dan kontrak Phase 4

```mermaid
flowchart LR
    S["ScanController.Completed"] --> D["DiagnosisController.Completed"]
    D --> P["Presenter menyimpan hasil yang ditampilkan"]
    P --> V["ScanResultView: panel atau notifikasi"]
    V --> R["Klik Repair atau Submit Enter"]
    R --> C["Validasi ulang target, ID, radius, penghalang, dan diagnosis"]
    C -->|Valid| I["IRestorationRequestReceiver.TryAccept"]
    C -->|Gagal| X["Repair nonaktif dan alasan ditampilkan"]
    I --> A["Receipt dan snapshot konfirmasi"]
```

- `ScanResultPresenter` menerima hasil dan mengatur fokus. Klik dan Enter memakai jalur konfirmasi yang sama. Enter diterima saat fokus ada pada tombol Repair. Konfirmasi diproses setelah scan di akhir frame, sehingga scan baru mengganti hasil dan membatalkan konfirmasi yang masih tertunda untuk hasil lama.
- `RepairConfirmation` menyimpan referensi dan ID dari scan yang ditampilkan. `ScanController.EvaluateTarget` memeriksa radius dan penghalang untuk referensi tersebut tanpa memilih fokus baru atau menerbitkan event. Penilaian runtime harus masih cocok dengan rekomendasi yang sedang dibaca. Pemeriksaan ringan berjalan tiap 0,15 detik saat panel rusak terbuka dan diulang secara sinkron saat konfirmasi.
- `RestorationRequest` membawa ID, referensi target, kondisi, severity, estimasi kerja, snapshot diagnosis tervalidasi dan `ScanResult` yang digunakan saat validasi. `IRestorationRequestReceiver` mengembalikan `Accepted`, `AlreadyAccepted`, atau `Unavailable`. Pada Phase 4, receiver scene dapat diganti dengan komponen yang menerapkan kontrak ini dan memeriksa prasyarat serta ketersediaan tim.
- `ValidationRestorationReceiver` mencatat jumlah pengiriman dan menerima setiap ID sekali selama scene validasi dimuat. Setelah diterima, presenter menutup aksi Repair untuk pembacaan itu. Pembacaan baru tetap tersedia dan receiver uji menolak penerimaan kedua untuk ID yang sama.
- Input `ScanPanel` ada di [ReTropicaScanUI.inputactions](../../Assets/Input/ReTropicaScanUI.inputactions). EventSystem menangani posisi, klik, dan roda gulir mouse. Presenter membaca Enter dan Escape dari clone aksi Submit dan Close. Tombol panah tetap menjadi input gerak. Input E memakai aksi Phase 3A.

## Responsive layout dan bukti

Kelima frame perbandingan memakai posisi pemain, kamera, dan target Severe yang sama. Dalam pemeriksaan bounds, panel berada di area kanan bawah dengan karakter dan titik penanda sasaran di luarnya.

| Game View | Ukuran panel Severe | Sasaran dan framing |
| --- | ---: | --- |
| [1280 × 720 · 16:9](Evidence/Phase3C/Unity_08_Severe_720p.png) | 410 × 302 px | Isi, estimasi, dan tombol terbaca pada 720p. |
| [1920 × 1080 · 16:9](Evidence/Phase3C/Unity_04_Severe_1080p.png) | 614 × 452 px | Ukuran acuan. |
| [2560 × 1440 · 16:9](Evidence/Phase3C/Unity_09_Severe_1440p.png) | 819 × 601 px | Teks dan kontrol ikut diskalakan. |
| [1920 × 1200 · 16:10](Evidence/Phase3C/Unity_10_Severe_16x10.png) | 614 × 502 px | Lebar relatif menyesuaikan aspek. |
| [2520 × 1080 · 21:9](Evidence/Phase3C/Unity_11_Severe_21x9.png) | 664 × 452 px | Lebar mencapai batas 664 unit logis. |

Kontras berdasarkan warna RGB authored adalah 10,71:1 untuk teks hijau hutan pada panel gading, 6,49:1 untuk label Repair saat fokus, serta 5,67–6,21:1 untuk label severity pada panel. Tes Play Mode mengisi diagnosis dengan paragraf panjang, lalu memastikan roda mouse menggulir isi dan tombol tetap berada di bidangnya.

[Healthy](Evidence/Phase3C/Unity_01_Healthy_1080p.png) · [Light](Evidence/Phase3C/Unity_02_Light_1080p.png) · [Medium](Evidence/Phase3C/Unity_03_Medium_1080p.png) · [Blocked](Evidence/Phase3C/Unity_05_Blocked_1080p.png) · [OutOfRange](Evidence/Phase3C/Unity_06_OutOfRange_1080p.png) · [Konfirmasi Repair](Evidence/Phase3C/Unity_07_Repair_Confirmed_1080p.png) · [GIF scan hingga konfirmasi](Evidence/Phase3C/Unity_Scan_Repair.gif).

## Pengujian dan pengukuran

Unity 6000.3.29f1 mencatat **50/50 tes Play Mode lulus dalam 88,31 detik**. Suite mencakup Player (9), Camera (6), Exploration (4), Scan (8), Diagnosis (8), dan Scan UI (15). Jalankan ulang assembly Play Mode `ReTropica.ScanUI.PlayModeTests` dengan Unity dan Game View berfokus. Fixture memakai scene terpisah dan mengirim input sintetis melalui Input System. Assertion lama tetap dipakai.

Kelima belas tes UI juga lulus setelah penyesuaian warna indikator pemindai di scene baru. Console akhir memuat 0 error dan 0 warning. Warning WebSocket dari paket Unity MCP sempat muncul saat refresh awal. Audit SHA-256 mencocokkan 1.017 dari 1.019 file lama. Dua perubahan ada di `ScanController.cs` dan `ScanFeedback.cs`. Scene, prefab, pengujian, dependensi, dan ProjectSettings lama cocok dengan baseline.

| Pengukuran Unity Profiler · 1080p | Hasil |
| --- | --- |
| Panel diam dan terbuka | 165 frame, 0 sampel marker layout panel. |
| Pemeriksaan validitas selama panel diam | 19 sampel, p95 88,10 µs. |
| Layout saat hasil scan diganti | 13 sampel dari 13 scan, p95 586,40 µs. |
| Alokasi gate validasi | 0 B pada tiap batch, 5 × 10.000 panggilan setelah pemanasan. |

Pengukuran dilakukan di Ryzen 5 5600H dari Unity Editor. Marker layout mencakup pekerjaan layout milik panel. Waktu render keseluruhan, build Windows mandiri, dan input gamepad berada di luar pengujian.

## File yang dipakai

- `Assets/Scripts/ScanUI/` memuat `ScanResultPresenter`, `ScanResultView`, `RepairConfirmation`, `RestorationRequest`, assembly, dan `ValidationRestorationReceiver`.
- `Assets/UI/Scan/` memuat prefab dan sprite sudut. `Assets/Tests/PlayMode/ScanUI/` memuat suite Play Mode dan assembly pengujiannya.
- `ScanController.cs` mengekspos pengecekan sasaran eksplisit. `ScanFeedback.cs` memiliki opsi kartu lama yang dimatikan dari scene baru sementara marker dan pulse tetap digunakan.
- [Transkrip pengujian dan pengukuran](Evidence/Phase3C/Unity_PlayMode_Results.txt) serta [Laporan Phase 3C](ReTropica-Laporan-Phase-3C.pdf).
