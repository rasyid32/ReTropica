# ReTropica · Final test report WebGL

27 November 2026 · Emergency Sprint 6 · IT RUSH 2026

## Paket dan build

| Pemeriksaan | Hasil |
| --- | --- |
| Unity MCP dan Editor | Respons langsung dari Unity 6000.3.29f1 melalui `127.0.0.1:8080/mcp`. Editor pada MainMenu, Edit Mode. |
| BuildPipeline | Berhasil dalam 474,01 detik. 0 error dan 0 warning pada BuildReport. Unity Console akhir mengembalikan 0 entri error atau warning. |
| Profil dan scene | `ReTropica Web`, opsi rilis `None`. Hanya MainMenu lalu ReTropica_Island. Development Build, debugging, autoconnect profiler, fallback decompression, dan threads nonaktif. |
| Konfigurasi | Runtime Speed, Gzip, memori 256–1536 MiB, skala render 0,8, resolusi bayangan 1024, satu cascade, jarak 34 m. Template responsif 16:9 dengan fullscreen. |
| ZIP | 33.259.365 byte. SHA-256 `7f27bec80b465722db1abec9641f835db9e386a7dbc183b9512f77a267280377`. |
| Ekstraksi | 33.278.910 byte, 5 file, terbesar 20.240.264 byte, path terpanjang 27 karakter. CRC valid dan SHA-256 setiap file cocok dengan output build. |
| Isi | `index.html` di root. Folder `Build/` berisi loader JavaScript, framework Gzip, data Gzip, dan Wasm Gzip. Aset template yang diperlukan sudah disertakan. |
| Cadangan Sprint 1–3 | 381/381 hash SHA-256 cocok pada awal dan akhir. Lima berkas produksi yang diberi hash awal juga cocok. Unity membuang penambahan sementara daftar preload Input System di memori. Salinan di disk dikembalikan persis ke baseline. |

[ZIP final](../ReTropica-WebGL-Final.zip) · [Output Unity](../WebGL/) · [Batas resmi HTML5 itch.io](https://itch.io/docs/creators/html5)

## Uji paket hasil ekstraksi

Chrome 158 dan Edge 158 dijalankan di Windows, WebGL2 dengan AMD Radeon melalui ANGLE D3D11. File berasal dari ekstraksi ZIP final dan dilayani lewat HTTP lokal di dalam iframe. Permintaan awal untuk setiap aset runtime mengembalikan HTTP 200. Satu permintaan ulang data pada reload mengembalikan HTTP 304 dan browser tetap memuat game. Loader/framework bertipe JavaScript, Wasm bertipe `application/wasm`, dan data bertipe `application/octet-stream`. Aset terkompresi mengirim header `Content-Encoding: gzip`.

| Pemeriksaan | Bukti |
| --- | --- |
| Pemuatan dan menu | Chrome menghasilkan frame awal pada 2,04 dtk dan tangkapan menu pada 4,06 dtk. Edge pada 2,62 dan 4,72 dtk, lalu menerima gerak keyboard. Judul tab ReTropica. Menu browser tidak memuat Keluar versi desktop. |
| Iframe dan fullscreen | Fullscreen masuk dan keluar melalui kontrol template. Resize dari 1280 × 720 menjadi 1024 × 576 CSS mempertahankan rasio 16:9 dan buffer 1280 × 720. |
| Input dan tutorial | WASD, panah, E, Esc, M, Enter, serta konfirmasi klik diuji. Tutorial menanggapi gerak, scan sehat, penugasan, pemulihan jembatan dan peta. Tutorial dapat diputar ulang dan dilewati. |
| Desa dan pemindai | Jalan desa dan pembibitan hasil Sprint 5D terlihat. Bracket cyan terlihat dengan satu fokus terang. Laporan Petak bibit sehat tanpa tombol pemulihan. Laporan rusak terbaca, tombol fokus merespons, dan prompt pemindai hilang ketika diagnosis terbuka. Pemindaian jembatan di luar jangkauan menampilkan Target terlalu jauh. Pindai ulang dari sisi yang lebih dekat membuka laporan yang benar. |
| Diagnosis dan pekerjaan | Jembatan 20 detik dikonfirmasi lewat Enter. Saluran air 10 detik dikonfirmasi lewat mouse. Alur pasang mangrove 30 detik dikonfirmasi lewat Enter. Status perjalanan, pekerjaan, dan selesai terlihat. Jalur jembatan dapat diseberangi setelah pulih, dan hasil scan mangrove sesudah pemulihan menyatakan lokasi sudah direstorasi. |
| Kerja dua tim | Sampel Chrome 1× mengejar dua insiden pada satu sesi. Tim A menerima permintaan sah dan memulihkan Tepian sungai. Rute melalui tepi selatan dan pepohonan memperlambat pendekatan ke Bakau selatan hingga tenggat habis. Penugasan simultan serta pengukuran FPS saat dua tim bekerja belum terkonfirmasi di browser. Screenshot gotong royong menunjukkan satu tim dengan dua warga. |
| Jelajah dan mini-map | Sampel browser mencakup desa, pembibitan, jembatan, sungai, hutan, saluran, mangrove, pesisir, dan dermaga. Peta kecil dan peta luas menampilkan posisi pemain serta risiko baru. |
| Fokus dan jeda | Klik di luar canvas dan perpindahan tab menahan jam aktif di 00:51. Klik kembali dan Esc mengembalikan kontrol. Waktu pemulihan jembatan tetap 11 dtk selama jeda 4,77 dtk. HUD tenggat kritis tetap menampilkan 00:02 selama jeda 3,2 dtk. |
| Kerusakan berulang dan Game Over | Insiden baru muncul alami, lalu memburuk menjadi Peringatan Kritis. Luapan sungai di Bantaran hulu memicu Game Over pada 07:35, tingkat I · Santai, 3 lokasi pulih, kesehatan 88%. **Coba Lagi** memulai sesi baru dan gerak kembali berfungsi. Pause → **Kembali ke Menu** berfungsi. |
| Rekor dan pengaturan | Sesi tamat sah mencatat waktu 07:35, restorasi terbanyak 3, tingkat tertinggi I, dan 1 sesi. Nilai bertahan setelah Coba Lagi dan reload dengan origin yang sama. Posisi slider volume utama bertahan setelah reload. Sesudah tiga sesi sah, menu menunjukkan 09:06, 4 restorasi, tingkat I, dan 3 sesi. Keempat nilai menggunakan kunci penyimpanan masing-masing. Pengujian maksimum dari beberapa sesi berbeda berasal dari baseline Sprint 5C. |
| Console browser | Tidak ada crash, fatal JavaScript, atau permintaan aset gagal. Chrome dan Edge mencatat probe `INVALID_ENUM getInternalformatParameter`. Chrome juga mencatat dua `INVALID_OPERATION drawArrays` saat transisi fullscreen, serta peringatan prioritas atribut fullscreen dari iframe lokal. Menu dan gameplay terus berjalan. |

## Performa browser

Sampel singkat dari frame yang benar-benar menjalankan draw atau clear WebGL. Canvas 1280 × 720. Frame time adalah interval presentasi, dalam milidetik. Angka mencerminkan satu komputer pengujian dan satu beban sesi per baris.

| Zona | Detik | FPS | p95 | Maksimum |
| --- | ---: | ---: | ---: | ---: |
| Desa | 4,78 | 60,00 | 16,8 | 16,9 |
| Sungai dan jembatan | 4,00 | 60,00 | 16,8 | 16,9 |
| Restorasi jembatan | 3,90 | 60,00 | 16,8 | 16,8 |
| Hutan dan saluran | 4,25 | 60,00 | 16,8 | 16,8 |
| Mangrove | 4,40 | 60,00 | 16,8 | 16,8 |
| Pesisir dan dermaga | 4,35 | 60,00 | 16,7 | 16,8 |

Heap Wasm terukur 256 MiB. Heap JavaScript terpakai sekitar 64–67 MiB. AudioContext aktif dan sinyal keluaran terukur setelah interaksi pemain. Musik utama dan tiga ambience mempunyai buffer PCM berbeda. Probe browser mencatat buffer untuk scan, konfirmasi, kerja, pemulihan, dan peringatan lingkungan. Buffer peringatan juga tercatat saat Game Over genangan pesisir. Keluaran audio campuran terdeteksi dan tidak terjadi error audio fatal. Audibilitas dan kemungkinan duplikasi per cue belum diperiksa secara terisolasi.

## Cakupan dan batas

- Pemain memakai input normal pada 1×. Uji browser bersifat representatif. Angka Sprint 5D **54/54 Play Mode**, **7/7 skenario kegagalan terkontrol**, serta cakupan 18 sasaran dan 15 lokasi adalah bukti Editor terdahulu. Sprint 6 tidak menjalankan ulang suite karena build rilis memakai sumber gameplay dan scene yang disetujui.
- Tiga Game Over alami terjadi pada origin HTTP lokal. Luapan sungai mengakhiri sesi pertama pada 07:35 dengan 3 pemulihan, degradasi vegetasi kritis pada 05:53 dengan 3 pemulihan, dan genangan pesisir pada 09:06 dengan 4 pemulihan. Tingkat tertinggi dalam sesi browser adalah I. Hosting dan penyimpanan pada origin itch.io, perangkat mobile, serta beban lintas perangkat masih belum diuji.
- Pada 1280 × 720, peta yang diperbesar dapat menutupi sebagian header laporan scan. Peta standar memberi ruang penuh untuk panel. Pemain dapat memakai M untuk memperkecil peta atau Esc untuk menutup laporan.
- Kelayakan publikasi manual didasarkan pada ZIP final yang lulus uji lokal. Opsi halaman dan pengecekan pratinjau tersedia di panduan upload.
- Skill yang dipakai adalah `unity-mcp-orchestrator`, `unity-gameplay-architecture`, dan `retropica-art-direction`. Unity MCP dipakai untuk identitas Editor, build, inventaris read-only titik kerja, dan baca Console. Playwright menjalankan input UI, tangkapan canvas asli, dan pengukuran browser. Tidak diperlukan perubahan gameplay atau aset setelah feature freeze.

[Tangkapan layar](Screenshots/) · [Panduan upload](Itch-io-Upload-Guide.md) · [Hasil Sprint 5D](C:/gamedev/ReTropica-Backups/EmergencySprint5D-Validation/regression-final.json) · [Arsip bukti Sprint 6](C:/gamedev/ReTropica-Backups/EmergencySprint6-Validation)
