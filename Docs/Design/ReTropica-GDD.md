# ReTropica Game Design Document

**Phase 1A · IT RUSH 2026 · 25 November 2026 · Menunggu persetujuan**

Dokumen ini memakai hasil audit Phase 0 sebagai baseline teknis dan brief Phase 1A sebagai acuan desain. **Ketentuan brief** menyatakan batasan dan perilaku yang telah ditetapkan. **Proposed** menandai usulan untuk ditinjau. **TBD** menandai keputusan yang masih terbuka.

## 1. Game Overview

ReTropica adalah petualangan cozy single-player di pulau tropis. Pemain mengeksplorasi pulau, menggunakan **AI Restoration Scan** untuk menilai kondisi lingkungan, lalu mengonfirmasi rekomendasi restorasi. Warga datang dan bergotong royong. Hasil kerja mereka terlihat pada lingkungan dan dapat membuka akses menuju lokasi berikutnya.

**Proposed.** Demo mengikuti satu rangkaian pemulihan dari desa, menyusuri sungai, hingga mencapai mangrove. Pemain melihat dampak keputusan pertama sebelum menemukan masalah berikutnya.

## 2. Game Identity

| Aspek | Ketentuan brief |
| --- | --- |
| Judul | ReTropica |
| Kompetisi | IT RUSH 2026 |
| Tema Game Jam | “Only one mechanics in a tropical” |
| Tema utama | “AI Teknologi untuk Penguatan Masyarakat serta Keberlanjutan Pesisir dan Hutan Tropis” |
| Genre | 2.5D Cozy Adventure, Environmental Puzzle, Exploration, Community Restoration |
| Platform dan mode | Windows PC, single-player |
| Dunia | Satu pulau terpencil dengan permukiman, hutan tropis, sungai, mangrove, pantai, dan dermaga |
| Kamera dan aset | Kamera fixed-angle 2.5D dengan lingkungan dan aset 3D |

## 3. High Concept

**Proposed.** Setelah hujan lebat, jalur penghubung desa dan muara terganggu. Pemain membawa pemindai kondisi lingkungan. Dari sudut pandang yang tepat, pemain menemukan gangguan, meneruskan rekomendasi, dan menyaksikan warga membuka kembali jalur menuju mangrove.

Pengalaman yang dijanjikan adalah membaca lanskap, memilih posisi scan, dan melihat satu keputusan kecil mengubah perjalanan pulau.

## 4. Game Design Pillars

| Pilar | Implikasi desain |
| --- | --- |
| One Core Mechanic | Scan menghasilkan informasi dan rekomendasi. `Repair` mengonfirmasi rekomendasi di dalam alur scan. |
| Meaningful Environmental Exploration | Radius, halangan, dan akses menuntut pemain membaca medan untuk menemukan posisi scan. |
| Community-Driven Restoration | Warga berjalan, berkumpul, bekerja, lalu kembali beraktivitas secara otomatis. |
| Progressive Environmental Transformation | Lokasi yang pulih menunjukkan perubahan visual. Lokasi tertentu membuka akses menuju bagian pulau berikutnya. |
| Handcrafted Stylized Visual Identity | Lingkungan 3D, karakter kecil, dan vegetasi tropis disusun agar terbaca dari kamera tetap. |

**Proposed.** Pertahankan fitur ketika fitur tersebut memperjelas eksplorasi, scan, kontribusi warga, atau perubahan lingkungan. Uji keterkaitan itu dalam build sebelum menambah cakupan.

## 5. Target Player Experience

**Proposed.** Pemain baru yang menyukai eksplorasi santai dan puzzle lingkungan dapat memahami interaksi pertama dari tata letak, kondisi objek, serta petunjuk singkat dalam UI. Sesi pertama menargetkan **6–10 menit**, termasuk perjalanan, dua temuan opsional, dan restorasi terakhir. Angka ini adalah sasaran playtest.

- **Penasaran.** Siluet jembatan dan perubahan aliran air memberi alasan untuk mendekat tanpa daftar tugas panjang.
- **Paham.** Pesan scan membedakan objek di luar radius, sinyal terhalang, kondisi sehat, dan kerusakan yang dapat direstorasi.
- **Terhubung dengan warga.** Pemain dapat melihat warga meninggalkan aktivitas rutin, datang dari jalur yang sama-sama terlihat, dan bekerja bersama.
- **Puas.** Perubahan pada jembatan, jalur, dan muara memberi bukti visual bahwa tindakan pemain berdampak pada pulau.

## 6. Story and World Background

**Proposed.** Warga mengelola jalur sungai, kebun bibit, dan akses ke muara. Sebelum permainan dimulai, hujan merusak jembatan kecil dan membawa sumbatan ke saluran tepi sungai serta sampah hanyut ke alur pasang. Pemain membantu warga memeriksa kondisi melalui pemindai yang dibawa ke lapangan. Warga memilih cara kerja melalui rekomendasi otomatis yang sesuai jenis kerusakan.

Cerita disampaikan lewat rutinitas warga, sasaran yang terlihat dari jalur, dan perubahan lingkungan. Muara yang kembali dapat digunakan warga menjadi penutup singkat. **TBD.** Nama pulau, nama tokoh, dan ada atau tidaknya dialog singkat akan dievaluasi setelah alur demo terbukti.

## 7. Core Mechanic

**AI Restoration Scan** menganalisis satu sasaran lingkungan dan menghasilkan keputusan yang bisa ditindaklanjuti. Sasaran sehat memberi informasi kondisi aman dan selesai pada pembacaan tersebut. Sasaran rusak menyajikan jenis, tingkat, dan estimasi durasi kerja, serta `Repair` untuk konfirmasi.

Setelah konfirmasi, proses berangkat, bergotong royong, dan menyelesaikan restorasi berjalan otomatis. Pemain tetap dapat bergerak. Alur ini hanya memerlukan keputusan pemain untuk memindai dan mengonfirmasi rekomendasi yang muncul.

**Proposed.** Indikator seperti papan lepas, sumbatan, atau perubahan penampakan air mengarahkan perhatian. Pembacaan scan memberikan klasifikasi resmi dan rekomendasi di dalam permainan.

## 8. Core Gameplay Loop

1. Jelajahi pulau dan temukan sasaran lingkungan.
2. Dekati sasaran. Cari posisi lain bila jarak atau penghalang memutus sinyal.
3. Pindai dan baca hasilnya.
4. Untuk sasaran sehat, lanjutkan eksplorasi. Untuk sasaran rusak, pilih `Repair` untuk mengonfirmasi rekomendasi.
5. Amati warga berangkat dan mulai bekerja, atau terus jelajahi area yang sudah terbuka.
6. Lihat hasil restorasi dan ambil jalur baru bila akses terbuka.

**Proposed.** Selama warga bekerja, sediakan sasaran sehat, titik pandang, atau putaran pendek yang dapat dijelajahi dari area aman. Pemain menerima kabar selesai dari lokasi lain. Rute utama berlanjut setelah perubahan lingkungan dapat dilihat.

## 9. Player Controls

**Proposed.** MVP memprioritaskan keyboard dan mouse pada Windows PC.

| Input | Tindakan |
| --- | --- |
| WASD atau tombol panah | Bergerak mengikuti arah layar pada permukaan medan. |
| E | Pindai sasaran yang sedang ditandai pemindai. |
| Klik kiri pada `Repair`, atau Enter saat tombol fokus | Konfirmasi rekomendasi yang sedang tampil dan valid. |
| Esc | Tutup panel hasil scan dan lanjutkan eksplorasi. |

Kamera mengikuti pemain dari sudut tetap. Penentuan sasaran menggunakan posisi dan arah hadap karakter. UI memakai fokus yang terlihat agar Enter mengonfirmasi tombol yang tepat. **TBD.** Dukungan gamepad untuk rilis kompetisi, proyeksi kamera, jarak follow, dan tingkat smoothing.

## 10. Scan System

**Proposed.** Radius awal **6 meter** dari pemain ke titik scan sasaran. Sistem memilih satu sasaran di depan karakter dan memakai jarak sebagai pemecah seri. Marker menegaskan sasaran sebelum input. Bila dua sasaran berdekatan, pemain dapat mengubah posisi atau arah hadap. Tiap target memakai titik scan yang sengaja diletakkan agar terbaca dari jalur dan kamera gameplay.

| Kondisi saat E ditekan | Respons yang diusulkan |
| --- | --- |
| Tidak ada sasaran yang terdeteksi | Umpan balik singkat “Tidak ada sasaran” dan tidak membuka panel. |
| Sasaran terdeteksi di luar radius | “Dekati sasaran”. Marker memberi arah umum tanpa menampilkan klasifikasi kerusakan. |
| Dalam radius, sinyal terhalang | “Sinyal terhalang”. Tebing, batu besar, atau penghalang geografis pada layer khusus memutus jalur scan menuju titik sasaran. |
| Dalam radius dan sinyal bebas | Sistem menampilkan kondisi dan rekomendasi untuk sasaran tersebut. |
| Sasaran sedang direstorasi atau sudah pulih | Tampilkan status kerja atau hasil pembacaan terbaru. Aksi konfirmasi tersedia hanya untuk pekerjaan baru yang memenuhi syarat. |

**Proposed.** Marker mencakup sasaran terdekat yang bisa dikenali di sekitar batas radius. Jendela UI menyimpan identitas sasaran hasil scan. Saat konfirmasi dipilih, periksa ulang radius, penghalang, kondisi, prasyarat, serta ketersediaan tim agar panel lama tidak mengirim tugas ganda atau tugas yang sudah tidak valid. **TBD.** Lebar area pemilihan sasaran dan jarak visual marker setelah uji greybox.

## 11. Damage Classification

| Kondisi | Perilaku yang ditetapkan | Durasi kerja |
| --- | --- | --- |
| Healthy | Tampilkan kondisi aman. Tombol `Repair` tidak ditampilkan. | Tidak membutuhkan restorasi |
| Light Damage | Tampilkan jenis, tingkat kerusakan, estimasi kerja, dan `Repair`. | 10 detik |
| Medium Damage | Tampilkan jenis, tingkat kerusakan, estimasi kerja, dan `Repair`. | 20 detik |
| Severe Damage | Tampilkan jenis, tingkat kerusakan, estimasi kerja, dan `Repair`. | 30 detik |

Timer dihitung sejak warga tiba dan mulai bekerja. Durasi di atas berlaku untuk pekerjaan di lokasi. Perjalanan warga berlangsung sebelum timer mulai.

**Proposed.** Gunakan indikator authored per jenis sasaran, misalnya sumbatan dangkal, kerusakan struktur lokal, atau sumbatan berat di alur pasang. Aturan membaca indikator dan status lokasi untuk menentukan tingkat, teks rekomendasi, serta durasi dari tabel. Setelah selesai, hasil scan kembali menampilkan Healthy. Catatan “Dipulihkan” dapat menjelaskan mengapa lingkungan terlihat berbeda.

## 12. Community Restoration System

**Proposed.** MVP memiliki satu tim beranggotakan dua warga dengan satu tugas aktif. Keduanya mempunyai rutinitas singkat di desa. Ketersediaan tim ditampilkan saat pemain memindai sasaran lain dan tetap memungkinkan pembacaan kondisi.

| Tahap | Perilaku warga dan dampak sistem |
| --- | --- |
| Rutinitas | Warga merawat area bibit atau beraktivitas di ruang bersama. |
| Rekomendasi diterima | Setelah konfirmasi valid, tim menerima tugas dan meninggalkan rutinitas. Status terlihat sebagai “Warga menuju lokasi”. |
| Tiba dan berkumpul | Warga menempati dua titik kerja terpisah. Posisi dan jeda kedatangan menghindari keduanya saling menumpuk. |
| Mulai bekerja | Ketika kedua warga siap dan animasi kerja dimulai, timer berjalan. Contoh animasi meliputi membenahi papan jembatan, mengangkat sumbatan, dan membersihkan sampah hanyut. Alat kerja milik warga tampil sebagai properti visual. |
| Selesai | Sistem memperbarui kondisi visual, status scan, dan akses yang bergantung pada restorasi. Warga menyelesaikan animasi lalu berjalan kembali ke aktivitas rutin. |

**Proposed.** Jika salah satu titik kerja tidak bisa dicapai, sistem mencari pendekatan cadangan agar kedua warga tetap memiliki titik kerja yang berbeda. Bila tetap tidak ada rute, tim kembali ke rutinitas, timer tetap belum berjalan, dan UI menampilkan alasan. Sasaran bisa dikonfirmasi lagi setelah tersedia rute yang valid. Selama pekerjaan sudah berjalan, penyelesaian mengikuti status tugas meskipun pemain meninggalkan lokasi.

## 13. Gameplay Challenges

| Tantangan dari brief | Penerapan Proposed |
| --- | --- |
| Limited Scan Radius | Posisi awal memperlihatkan jembatan dari desa. Pemain harus berjalan ke tepi jalur untuk memperoleh pembacaan. |
| Scan Obstruction | Bongkah batu membuat pemindaian saluran dari jalur utama gagal. Dari tikungan sungai, titik scan terlihat jelas. |
| Restoration Chain | Jembatan membuka akses ke sungai. Saluran yang kembali mengalir membuka jalur inspeksi yang sebelumnya tergenang menuju mangrove. |
| Environmental Discovery | Bibit sehat dan tepian sungai stabil bisa dipindai di sela pekerjaan. Hasilnya membuat pemain membaca tanda kondisi, tanpa membuka tugas tambahan. |
| Progressive World Restoration | Papan jembatan tertata, aliran saluran terlihat, dan sampah hanyut hilang dari depan akar mangrove. Landmark yang sama memperlihatkan perubahan dari arah perjalanan pulang. |

**Proposed.** Jalur wajib memberi isyarat visual sebelum dan setelah pulih. Letakkan titik pandang dan sasaran sehat di cabang pendek agar waktu kerja bisa diisi eksplorasi sukarela. Saat jalur utama tertutup, sinyal, papan, air, atau siluet medan menjelaskan lokasi pendekatan berikutnya.

## 14. World and Level Design Concept

**Proposed.** Keenam wilayah berikut adalah konsep ruang satu pulau. MVP memakai tiga area yang bisa ditelusuri dalam satu rute utama.

| Wilayah | Identitas visual | Fungsi gameplay | Contoh sehat dan rusak | Keterkaitan |
| --- | --- | --- | --- | --- |
| Desa utama · MVP | Jalan tanah hangat, rumah panggung, area bibit | Memperkenalkan scan, warga, dan jalur pulang | Petak bibit terawat. Papan jembatan terlepas. | Pusat warga dan awal akses ke sungai. |
| Sungai · MVP | Alur air berkelok, batu besar, tepi lembap | Menguji radius, halangan, dan sudut scan | Tepian berbatu stabil. Saluran tepi tersumbat. | Mengalir dari arah hutan menuju muara. Jembatan dan saluran mengatur akses demo. |
| Mangrove · MVP | Akar tunjang, dataran pasang, hamparan air tenang | Menutup rantai restorasi dengan hasil visual yang mudah diamati | Rumpun dengan alur bebas. Sampah hanyut menyumbat alur pasang. | Menghubungkan sungai dengan pantai dan memberi ruang akhir demo. |
| Hutan tropis · setelah MVP | Tajuk bertingkat, liana, tumbuhan berdaun lebar | Variasi scan dengan tutupan visual dan belokan | Vegetasi bantaran rapat. Bantaran terbuka dan tergerus. | Menjadi hulu sungai, terhubung dengan jalur dari desa. |
| Pantai · setelah MVP | Pasir terang, garis pasang, pandan pantai | Eksplorasi garis pesisir dan perbandingan area sehat dan rusak | Vegetasi pantai utuh. Sampah hanyut menumpuk di garis pasang. | Menghubungkan mangrove dan dermaga. |
| Dermaga · setelah MVP | Papan kayu, tiang, perahu tertambat | Landmark orientasi dan potensi akses yang dipulihkan | Pijakan dan sambungan utuh. Beberapa papan longgar. | Pintu masuk pulau dari laut dan terhubung ke jalan desa. |

**Rute MVP Proposed.**

```mermaid
flowchart LR
    A["Desa dan jembatan<br/>Medium · 20 dtk"] -->|"Jembatan terbuka"| B["Tepian sungai dan saluran<br/>Light · 10 dtk"]
    B -->|"Jalur inspeksi terbuka"| C["Mangrove dan alur pasang<br/>Severe · 30 dtk"]
    C -->|"Alur pasang pulih"| D["Penutup demo<br/>Eksplorasi tetap terbuka"]
```

Rute tersebut menggambarkan hubungan ruang dan akses. **TBD.** Jarak, dimensi, posisi penghalang, dan batas kamera ditetapkan setelah greybox disetujui.

## 15. Progression System

**Proposed.** Progres dicatat per lokasi. Tiga pemulihan wajib mengubah keadaan dunia. Rute baru hanya terbuka ketika kondisi visual, collider akses, dan status pekerjaan selesai disinkronkan.

1. **Jembatan desa pulih** membuka penyeberangan ke sisi sungai.
2. **Saluran tepi sungai pulih** membuka jalur inspeksi menuju mangrove.
3. **Alur pasang mangrove pulih** menyelesaikan rantai tujuan demo.

Dua pembacaan sehat bersifat opsional dan dapat ditemukan selama pemain menunggu pekerjaan. Akses yang sudah terbuka bertahan sepanjang sesi. **Proposed.** MVP menggunakan progres satu sesi. **TBD.** Kebutuhan save antar sesi untuk versi setelah kompetisi.

## 16. Win Condition

**Proposed.** Demo selesai saat tiga restorasi wajib tercatat selesai dan alur pasang mangrove telah beralih ke kondisi pulih. Pemain menerima pesan penutup singkat dan dapat tetap menjelajahi area yang sudah terbuka. Scan sehat opsional tidak diperlukan untuk selesai. Pemain dapat mengulang percobaan saat posisi scan kurang tepat atau tim belum tersedia.

## 17. UI/UX Concept

**Proposed.**

| Elemen | Informasi dan perilaku |
| --- | --- |
| Marker sasaran | Menampilkan sasaran fokus dan keadaan sinyal. Ikon dan teks membedakan siap, di luar radius, dan terhalang. |
| Panel hasil | Judul sasaran, kondisi, dan satu kalimat diagnosis. Untuk sasaran rusak, tampilkan jenis, tingkat, estimasi durasi kerja, dan `Repair`. Tambahkan alasan pada tombol yang sementara tidak tersedia. |
| Status tim | “Warga menuju lokasi” selama perjalanan. Progress bar atau hitung mundur muncul setelah pekerjaan dimulai. |
| Penyelesaian | Pesan singkat menyatakan lokasi yang pulih dan akses yang berubah. Pemain dapat melihat notifikasi dari area lain. |
| Keterbacaan | Tekankan tingkat kerusakan dengan label dan ikon. Pastikan marker dan panel tidak menutupi karakter, sasaran, atau jalur. |

**TBD.** Tipografi, ukuran komponen, palet status, dan posisi final HUD. Uji fokus, ukuran teks, dan keterbacaan di tangkapan Game View pada resolusi Windows yang ditetapkan tim.

## 18. Visual Direction Overview

Lingkungan 3D dibingkai dengan kamera fixed-angle 2.5D. Arah visualnya adalah cozy adventure dengan kesan miniatur buatan tangan. Gunakan bentuk organik membulat, karakter kecil bersiluet jelas, vegetasi tropis lebat, hijau yang harmonis, jalan tanah hangat, dan pencahayaan natural yang lembut. Pohon berdaun lebar, pandan, palem, atau akar tunjang memberi identitas tempat sesuai zonanya. Hutan pinus dikecualikan sebagai identitas utama pulau.

**Proposed.** Jaga area jalan dan titik scan tetap terbaca dengan menurunkan kepadatan vegetasi di depan jalur. Tunjukkan kerusakan dan pemulihan melalui bentuk dan komposisi, misalnya papan hilang yang kembali terpasang dan sumbatan yang dibersihkan, dengan warna sebagai penguat. **TBD Phase 1B.** Palet final, bahasa bentuk, karakter, konvensi material, dan target produksi aset.

## 19. Audio Direction Overview

**Proposed.** Gunakan ambience per zona, seperti aktivitas desa, aliran sungai, dan air pasang di mangrove. Bunyi scan memiliki isyarat pendek untuk hasil berhasil dan sinyal terhalang. Langkah warga, gesekan alat, serta bunyi kayu atau air mengikuti pekerjaan yang tampak. Saat restorasi selesai, aksen singkat dan perubahan bunyi lingkungan menegaskan hasil tanpa menghentikan eksplorasi.

**TBD.** Kebutuhan musik, sumber dan lisensi audio, serta target jumlah cue untuk demo. Prioritas MVP adalah bunyi yang memberi informasi gameplay dan suasana lokasi.

## 20. Technical Approach

**Baseline terverifikasi pada Phase 0.** Unity 6000.3.29f1 dengan URP, Input System, dan AI Navigation tersedia. Unity MCP dan Blender MCP dapat dipakai bergantian, termasuk pemeriksaan scene Blender dari Unity. Workspace masih berupa template. Kesiapan operator ekspor Blender sudah diperiksa. Transfer aset ke prefab Unity masih perlu diuji pada fase implementasi.

**Proposed.**

| Bagian | Pendekatan awal |
| --- | --- |
| Input, pemain, dan kamera | Gunakan Input System yang sudah ada. Evaluasi movement dengan CharacterController dan kamera follow bersudut tetap. Siapkan collider terrain, akses, dan penghalang scan pada layer yang jelas. |
| Scan dan klasifikasi | Aset atau data lokasi menyimpan indikator kondisi, titik scan, prasyarat, dan referensi perubahan visual. Pemeriksaan jarak dan garis pandang berlangsung di Unity. Aturan prototipe bersifat deterministik. |
| Status kerja dan dunia | Simpan status per situs, seperti Siap, Menuju Lokasi, Bekerja, dan Pulih. Mulai durasi dari event kerja di lokasi. Layanan restorasi menyelesaikan perubahan dunia sekali dan hanya mengaktifkan akses setelah syarat terpenuhi. |
| Navigasi warga | Gunakan kandidat NavMesh yang sudah tersedia pada proyek. Periksa jangkauan kedua titik kerja dan siapkan pendekatan cadangan. Pisahkan durasi kerja dari waktu tempuh. |
| UI, build, dan pengujian | Evaluasi uGUI yang sudah tersedia. UI membaca status scan dan tugas. Uji kasus radius, penghalang, kategori kerusakan, navigasi gagal, konfirmasi berulang, dan penyelesaian saat pemain berada di area lain. |

**Alur produksi berikutnya.** Unity MCP digunakan untuk gameplay, kamera, level, NPC, UI, VFX, dan testing. Blender MCP digunakan untuk modeling, topologi, material, UV, rigging, animasi, dan aset siap pakai. Cek aset Unity terlebih dulu. Simpan source Blender, periksa bentuk dan skala, transfer **FBX**, bentuk prefab dengan material dan collider, lalu cek kembali dari kamera gameplay. Generator 3D eksternal, termasuk Meshy dan Tripo AI, memerlukan persetujuan.

**TBD.** Target frame rate dan perangkat pengujian, struktur prefab final, serta kebutuhan konfigurasi build. Machine learning dan layanan AI eksternal memerlukan persetujuan terpisah.

## 21. Minimum Viable Product Scope

**Proposed.** Satu build Windows PC dengan satu rute desa–sungai–mangrove. Sasaran playable berdiri sendiri sebagai demo 6–10 menit dan menunjukkan semua tingkat kerusakan.

| Termasuk dalam MVP | Batas cakupan yang diusulkan |
| --- | --- |
| Wilayah | Tiga area terhubung dengan satu akses utama dan cabang pendek untuk eksplorasi saat warga bekerja. |
| Sasaran scan | Lima sasaran. Tiga rusak adalah jembatan desa, saluran tepi sungai, dan alur pasang mangrove. Dua sehat adalah petak bibit desa dan tepian sungai yang stabil. |
| Warga | Dua NPC, satu tugas aktif, rutinitas pendek, gerak ke titik kerja, dan animasi kerja yang sesuai untuk tiga restorasi. |
| Fitur inti | Movement, kamera 2.5D, scan terbatas dan terhalang, konfirmasi, timer dari mulai kerja, tiga perubahan visual, dua perubahan akses, dan penutup. |
| Presentasi | UI scan dan status tugas, audio esensial, serta kit lingkungan buatan sendiri yang bisa dipakai ulang. |

Hutan tropis penuh, pantai, dermaga, dialog bercabang, dan penyimpanan antar sesi berada di luar cakupan MVP Proposed. Batasan dari brief melarang inventory, resource gathering, persyaratan material, crafting, combat, building, hunger, stamina, pengelolaan NPC manual, repair minigame, multiplayer, dan mekanik tambahan tanpa persetujuan.

## 22. Theme Compliance Evaluation

| Tema dan unsur | Bukti yang ditargetkan pada demo Proposed |
| --- | --- |
| “Only one mechanics in a tropical” | Pemain menghadapi tiga masalah melalui satu alur scan. Variasi berasal dari jarak, penghalang, lokasi pembacaan, dan urutan akses. |
| Penguatan masyarakat | Warga terlihat menerima rekomendasi, membuat perjalanan, bergotong royong, dan kembali beraktivitas. Pemulihan terkait langsung dengan penggunaan jalur oleh komunitas. |
| Keberlanjutan pesisir dan hutan tropis | MVP menunjukkan hubungan sungai dan mangrove lewat sumbatan dan akses. Hutan tropis hadir sebagai konteks hulu, dengan wilayah penuh dicadangkan untuk pengembangan setelah MVP. |
| Transparansi AI | Prototipe menyebut klasifikasi berbasis aturan. Presentasi menjelaskan masukan yang dianalisis dan keluaran yang dipakai warga. |

**TBD.** Jika ketentuan penjurian mensyaratkan metode AI tertentu, konfirmasi persyaratan sebelum menentukan pendekatan tambahan. Penerapan ML tetap memerlukan persetujuan terpisah.

## 23. Risks and Mitigation

| Risiko | Mitigasi Proposed dan bukti penerimaan |
| --- | --- |
| Pemain merasa hanya menunggu | Sediakan satu cabang eksplorasi atau titik pandang pada setiap jeda. Playtest mengamati apakah pemain bergerak secara sukarela dan memahami kabar selesai. |
| Posisi scan terasa tidak adil | Tunjukkan fokus dan sebab kegagalan dengan teks. Uji radius tepat di batas, halangan, pendekatan alternatif, dan dua sasaran berdekatan. |
| Warga gagal tiba atau timer dimulai terlalu dini | Uji NavMesh ke dua titik kerja dan satu pendekatan cadangan pada setiap sasaran wajib. Verifikasi timer hanya mulai saat animasi kerja berlangsung, serta pesan muncul jika rute buntu. |
| Konfirmasi berulang atau progres terkunci | Validasi pada saat konfirmasi dan selesaikan setiap restorasi sekali. Pastikan visual, collider, status scan, dan rute berubah konsisten meskipun pemain berada di area lain. |
| Biaya produksi pulau melampaui waktu jam | Pertahankan tiga area MVP. Validasi satu aset FBX di Unity sebelum membuat kit dan memakai ulang keluarga bentuk, material, serta animasi yang sesuai. |
| Presentasi mengesankan adanya ML | Tulis “analisis berbasis aturan” pada materi demo dan tampilkan hubungan antara data kondisi, klasifikasi, dan rekomendasi. |

## 24. Development Roadmap

**Proposed, setelah persetujuan yang relevan.**

| Urutan | Hasil yang dituju | Kriteria keluar |
| --- | --- | --- |
| 1. Phase 1B · Art direction | Tentukan identitas visual, palet, bentuk, skala, dan daftar aset prioritas sesuai kamera. | Arah visual dan prioritas MVP disetujui. |
| 2. Greybox eksplorasi | Uji tiga area, kontrol, kamera, collision, jangkauan, dan satu penghalang. | Pemain baru dapat menemukan sasaran dan posisi scan yang valid tanpa arahan lisan. |
| 3. Vertical slice restorasi | Hubungkan scan, UI, dua warga, kerja sesuai durasi, dan satu akses yang berubah. Lengkapi tiga tingkat pada rantai MVP. | Semua jalur inti, kasus gagal navigasi, dan progres saat pemain berpindah area dapat diuji. |
| 4. Produksi aset dan audio | Uji satu transfer FBX, lalu produksi aset untuk jalur utama, animasi warga, serta sinyal dan ambience. | Prefab teruji di kamera permainan. Kondisi sehat, rusak, dan pulih terbaca. |
| 5. Build kompetisi | Uji Windows, keterbacaan, performa, alur demo, dan bahasa presentasi AI. | Tiga restorasi dapat diselesaikan dalam build dari awal sampai penutup. Hasil playtest memandu pemangkasan lingkup. |

**Gerbang fase.** Phase 1A selesai dengan GDD dan laporan PDF. Phase 1B menunggu persetujuan atas dokumen ini.
