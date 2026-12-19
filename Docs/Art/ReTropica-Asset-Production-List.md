# ReTropica - Asset Production List

**Phase 1B · 25 November 2026 · Proposed**

Daftar ini merencanakan produksi setelah persetujuan. P0 mencakup kebutuhan agar vertical slice desa–sungai–mangrove dapat dimainkan. P1 memperkuat mutu dan identitas visual. P2 mencakup perluasan dan polish bila waktu kompetisi mendukung. Satu entri dapat mewakili satu kit atau keluarga varian. **Rendah** berarti setup tunggal atau bagian kecil, **sedang** berarti beberapa varian atau material terkoordinasi, dan **tinggi** berarti rig, animasi, pergantian kondisi, atau integrasi navigasi dan collider. Rincian anggaran ada di [Visual Standards](ReTropica-Visual-Standards.md).

**Pembagian kerja.** Blender MCP menangani modeling, UV, material sumber, rig, animasi, dan ekspor FBX. Unity MCP menangani assembly, prefab, runtime material, collider, navigasi, UI, VFX, pergantian kondisi, evaluasi visual, dan profiling.

## P0 - Vertical Slice Essential

| Aset | Kategori / zona | Fungsi gameplay | Bentuk dan varian wajib | Damaged / Restored | Kompleksitas | Prioritas | Metode dan tanggung jawab |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Jalur tanah dan tepian dasar | Terrain / desa, sungai, mangrove | Menuntun eksplorasi dan menyediakan titik pendekatan scan | Jalur oker, tepi rumput, tanah lembap; lurus, tikungan, percabangan, transisi lumpur | Varian jalur inspeksi tergenang dan terbuka | Sedang | P0 | Unity assembly terrain, material dan collider; Blender untuk potongan tepi bila diperlukan. |
| Rumah dan area kumpul | Bangunan / desa | Landmark awal dan titik rutinitas dua warga | Rumah kayu utama, beranda atau panggung pendek, area kerja, satu varian depan/samping | Healthy; varian fasilitas rusak masuk P2 | Sedang | P0 | Blender kit atap, dinding, tiang; Unity prefab dan titik rutinitas. |
| Petak bibit sehat | Objek scan / desa | Sasaran Healthy opsional dan aktivitas warga | Baki sederhana dan bibit muda, petak A/B dengan jumlah daun dan ukuran berbeda | Healthy; tidak memerlukan varian rusak | Rendah | P0 | Blender mesh dan atlas bersama; Unity marker serta titik scan. |
| Jembatan kayu | Objek restorasi / desa–sungai | Target Medium dan pembuka penyeberangan | Kepala, dek, pagar, papan terpisah; titik kerja di kedua sisi area aman | Dek berlubang / pose kerja / dek utuh dengan papan pengganti | Tinggi | P0 | Blender modul dan part swap; Unity collider, navigasi, prefab varian, dan status akses. |
| Batu penghalang | Geometri gameplay / sungai | Menghalangi scan dan mengarahkan pencarian sudut alternatif | Satu bongkah khas dengan anak batu. Profil tinggi, pipih, dan tepi basah berbagi material | Stabil; tidak berganti kondisi | Sedang | P0 | Blender bentuk organik; Unity collider dan layer scan yang selaras dengan siluet. |
| Sungai dan tepian stabil | Air dan objek scan / sungai | Landmark dan sasaran Healthy opsional | Air berkelok, tepian berbatu, dangkal dan teduh; belok dalam/luar | Sasaran Healthy; berlaku juga sebagai referensi pembacaan | Sedang | P0 | Blender modul tepi/batu jika dibutuhkan; Unity spline/mesh sederhana, material air dan anchor. |
| Saluran tepi sungai | Objek restorasi / sungai | Target Light, membuka jalur inspeksi | Saluran dangkal, peralihan aliran, tumpukan ranting dan lumpur terpisah | Sumbatan / kerja pengerukan / aliran terbuka dan genangan hilang | Tinggi | P0 | Blender saluran dan mesh sumbatan; Unity water swap, collider akses, serta titik kerja. |
| Mangrove inti dan lumpur | Vegetasi dan terrain / mangrove | Landmark akhir dan batas alami jalur | Tajuk lebar, akar tunjang, lumpur; dua arah akar dan dua profil tepian | Rumpun stabil; varian kerja ada pada prefab alur pasang | Sedang | P0 | Blender pohon dan bagian akar; Unity assembly, collider akar sederhana, dan material lumpur. |
| Alur pasang mangrove | Objek restorasi / mangrove | Target Severe dan penutup rantai | Alur air sempit, sampah tersangkut yang terbaca, keranjang dan anchor kerja | Sampah menutup alur / warga membersihkan / alur bebas dan air mengalir | Tinggi | P0 | Blender modular sampah dan prop kerja; Unity status, efek air, pembaruan visual dan penutup. |
| Kit vegetasi inti | Vegetasi / vertical slice | Membingkai rute tanpa menutup target | Tajuk lebar A/B, daun pisang, pakis, rumput pendek; rumpun kering/lembap | Vegetasi stabil di sepanjang rute | Sedang | P0 | Blender bentuk dan atlas; Unity penempatan kelompok, fade kanopi selektif, dan profiling. |
| Player dan alat scan | Karakter + prop / semua zona | Avatar dan sumber pulse scan | Siluet kecil, aksen terakota, pakaian kerja, scanner terpasang dan dalam genggaman | Tampilan konsisten; pose Idle, Walk, dan Scan | Tinggi | P0 | Blender mesh, rig, material dan animasi; Unity prefab, Animator, socket, dan VFX. |
| Dua warga dan alat kerja | Karakter + prop / vertical slice | Berjalan, bekerja bersama, lalu kembali beraktivitas | Topi atau apron, rompi atau ikat kepala; palu, keranjang, dan alat keruk | Perjalanan / dua pose kerja pada lokasi / Completion | Tinggi | P0 | Blender rig humanoid bersama dan animasi; Unity Animator, navigasi, titik kerja, dan state transisi. |
| UI dan VFX scan-restorasi | UI + efek / semua zona | Menjelaskan scan, Repair, perjalanan, timer, dan hasil | Prompt, marker, ring, panel, chip tingkat 1/2/3, progres pulau, pause dan hasil demo | Tanda Healthy, Damaged, Restoring, Restored, Blocked, Out of Range | Sedang | P0 | Unity uGUI dan efek lokal; aset ikon vektor/raster sederhana, data kondisi berpola konsisten. |

## P1 - Visual Quality and World Identity

| Aset | Kategori / zona | Fungsi gameplay | Bentuk dan varian wajib | Damaged / Restored | Kompleksitas | Prioritas | Metode dan tanggung jawab |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kit tajuk tropis lanjutan | Vegetasi / desa, sungai, hutan tepi | Memberi orientasi dan identitas tropis | Tajuk payung, bertingkat, memanjang; batang bercabang dan profil muda/dewasa | Sehat; cedera bantaran dibahas pada P2 | Tinggi | P1 | Blender keluarga mesh dengan LOD; Unity kelompok, shading angin ringan dan profiling. |
| Kit pagar, beranda, dan prop desa | Bangunan + prop / desa | Membuat rutinitas dan batas jalur mudah dipahami | Pagar bambu/kayu, tiang, bangku, karung, ember, anyaman, tali; lurus, sudut, ujung | Kondisi normal; papan lepas hanya bila terkait tugas | Sedang | P1 | Blender trim sheet, variasi siluet; Unity prefab modular dan penempatan. |
| Kit tepian dan batu | Lingkungan modular / sungai dan mangrove | Memperjelas lintasan dan perubahan material dekat air | Belok dalam, belok luar, tanjakan, batu bulat/pipih, pita lembap dan transisi pasir | Varian tepi genangan terkait saluran P0; tepi stabil berbagi kit | Sedang | P1 | Blender mesh tepian dan varian batu; Unity blend material dan collider statis sederhana. |
| Lapisan akar dan semak mangrove | Vegetasi / mangrove | Memperjelas habitat dan membingkai tanda pemulihan | Akar rapat atau berongga dan semak pesisir rendah; rumpun muda untuk tepi aman | Perbedaan bersih dan tersangkut melalui sampah dari prefab P0 | Sedang | P1 | Blender variasi akar/tajuk; Unity cek oklusi, material lumpur, dan titik pandang. |
| Isyarat kerja lokal | Prop dan VFX / ketiga lokasi | Menunjukkan progres tanpa mengalihkan fokus | Segmen papan pengganti, ikatan keranjang, riak kerja, serpihan rendah intensitas | Efek selama kerja dan jejak setempat setelah selesai | Sedang | P1 | Blender prop kecil; Unity VFX terikat animasi dan pemeriksaan biaya frame. |
| Profil cahaya dan air | Material dan volume / vertical slice | Menjaga siluet, nilai warna, kondisi air, serta konteks pulau | Profil matahari/ambient, air tawar/muara, palet dasar; DoF A/B | Respons air per keadaan saluran dan alur P0 | Sedang | P1 | Unity URP dan material bersama; Blender preview swatch serta comparison capture. |

## P2 - World Expansion and Polish

| Aset | Kategori / zona | Fungsi gameplay | Bentuk dan varian wajib | Damaged / Restored | Kompleksitas | Prioritas | Metode dan tanggung jawab |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kit hutan hujan dan bantaran | Vegetasi + objek restorasi / hulu | Area eksplorasi dan pemulihan lanjutan | Tajuk berlapis, rotan, bambu, pakis, pohon berakar besar, bantaran berundak | Tanah tergerus / kerja pengaman dan tanam / pelindung dan bibit | Tinggi | P2 | Blender modular dan LOD; Unity assembly, rute warga, varian, serta profiling. |
| Pantai dan sampah pesisir | Terrain + objek restorasi / pantai | Orientasi pesisir dan pemulihan lanjutan | Pasir kering/lembap, kelapa, pandan, batu pesisir, hamparan sampah lokal | Sampah pasang / bersih-bersih warga / jalur bebas sampah | Tinggi | P2 | Blender prop dan vegetasi; Unity garis air, kondisi akses, dan anchor. |
| Kit dermaga dan perahu | Bangunan + prop / dermaga | Landmark dan perluasan ruang warga | Dek bercelah, tiang, perahu tertambat, tali, keranjang, jaring; segmen kepala, belok, ujung | Kondisi normal; opsi papan longgar atau pulih bila tugas disetujui | Sedang | P2 | Blender kit struktur dan alat; Unity prefab, collider serta penempatan jalur. |
| Fasilitas pembibitan desa | Objek restorasi / desa diperluas | Menambah bukti dampak kerja warga | Rangka kayu, naungan, baki tanam, jalur masuk, area kerja | Rangka miring / penyelarasan / rangka tegak dan siap dipakai | Sedang | P2 | Blender swap modul dan prop; Unity animasi aktivitas dan akses. |
| Variasi pakaian dan animasi warga | Karakter dan animasi / semua zona | Membedakan warga dan kerja lanjutan | Lapisan pakaian tropis, Planting, Digging, Carry, Completion | Sesuaikan pose dan properti pada tiap kondisi | Sedang | P2 | Blender reuse rig dan retarget; Unity Animator, socket dan loop. |
| Set detail penutup pulau | Prop dan ambience visual / zona perluasan | Memberi atmosfer dalam ruang yang sudah terbaca | Rumpun tambahan, riak pasang, detail kerja, dan penanda pertumbuhan bila disetujui | Opsional. Pertumbuhan ditunjukkan dengan penanda waktu | Rendah–sedang | P2 | Blender varian kecil jika diperlukan; Unity efek dan penempatan selektif. |

## Urutan produksi Proposed

1. Setelah fase implementasi disetujui, cek indeks aset Unity dan kunci ukuran player, layout kamera, posisi scan, dan lebar rute dalam greybox.
2. Uji satu transfer FBX jembatan atau modul rumah dan satu rig karakter bila produksi warga dimulai. Verifikasi skala, pivot, material URP, collider, dan clip.
3. Selesaikan aset P0 untuk tiga restorasi, dua sasaran Healthy, dua warga, dan satu siklus scan–Repair–kerja–pulih penuh. Review masing-masing kondisi dari kamera gameplay.
4. Tambahkan P1 ketika rute dan hasil kerja sudah terbaca. Profilkan biaya foliage, air, dan post-processing sebelum membuka P2.
5. Pilih P2 berdasarkan waktu kompetisi dan manfaat bagi keterbacaan atau perluasan pulau.

**TBD.** Penanggung jawab per orang, jadwal produksi, ambang LOD final, dan aset P2 yang masuk submission.
