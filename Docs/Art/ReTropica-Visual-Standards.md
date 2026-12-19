# ReTropica - Visual Standards

**Phase 1B · 25 November 2026 · Proposed**

Standar ini menerjemahkan [Art Direction](ReTropica-Art-Direction.md) dan [Camera Reference Analysis](ReTropica-Camera-Reference-Analysis.md) menjadi titik awal produksi. Angka skala, LOD, material, dan performa harus diuji pada build Windows dengan kamera gameplay. Format transfer awal FBX mengikuti [GDD](../Design/ReTropica-GDD.md). Pengaturan dalam dokumen belum diterapkan ke proyek.

## Palet warna Proposed

HEX menggunakan **sRGB** dan menjadi acuan Base Color. Warna yang tampil di Game View dipengaruhi pencahayaan, respons material, dan color grading.

| Keluarga | HEX awal | Fungsi dan aturan |
| --- | --- | --- |
| Vegetasi tropis | `#214D3D` · `#3D7250` · `#7C9854` | Bayang tajuk, massa utama, dan daun muda. Tahan aksen terang pada gugus yang perlu terbaca dari atas. |
| Rumput dan penutup tanah | `#6D8246` · `#A5AB65` | Bidang dasar dan ujung rumpun. Rendahkan kontras pada sisi jalur yang dekat marker. |
| Tanah, jalan, dan lumpur | `#B87A49` · `#D39A60` · `#635A45` | Oker menuntun perjalanan. Varian terang untuk bagian kering atau sering dilalui. Lumpur mangrove lebih gelap dan redup. |
| Kayu | `#85583E` · `#AD7951` · `#5E473A` | Papan kering, penggantian lokal, dan tiang basah. Utamakan pola serat yang besar dan jarang. |
| Batu | `#777B70` · `#A3A092` | Massa batu netral dan bidang lereng terang. Tepi basah memakai varian gelap yang tetap berbeda dari air. |
| Pasir | `#DDC39A` · `#B99A70` | Pasir kering dan lembap. Bedakan garis pasang dengan nilai warna sebelum menambah tekstur. |
| Air sungai dan muara | `#4A8275` · `#81A99A` | Air sungai teduh dan dasar dangkal. Di mangrove, campur warna lumpur pada peralihan tepi. |
| Air laut | `#337E83` · `#82C2AF` | Air lebih dalam dan tepian terang. Gunakan gradien luas dan riak terukur. |
| Arsitektur desa | `#9B5C48` · `#D7BC92` | Aksen atap dan bidang anyaman. Kayu tetap menjadi warna mayoritas struktur. |
| Player dan warga | `#C65A46` · `#E4D4AE` · `#58737A` | Terakota player terlihat dari atas. Warga berbasis kain pasir dan biru abu dengan aksen terbatas. |
| Pemindai | `#87CBB4` · `#D1ECE1` | Mint pada garis, pulse, dan ikon. Opacity rendah pada dunia dan durasi singkat. |
| Kerusakan | `#61564A` · `#D1A152` · `#BF7849` · `#A4554C` | Endapan atau kayu aus untuk bentuk fisik. Light, Medium, Severe menggunakan aksen terpisah pada chip yang berlabel. Hindari pewarnaan seluruh zona. |
| Lingkungan pulih | `#83A66C` · `#AD7951` | Aksen bibit muda atau papan pengganti di titik kerja. Kondisi pulih dibaca lewat bentuk, fungsi, dan perubahan aliran. |
| UI dan Healthy | `#F5EBDD` · `#20382C` · `#4C785A` | Gading untuk panel, hijau gelap untuk teks, hijau tenang untuk ikon Healthy. Letakkan teks gelap pada bidang terang dan gunakan label serta pola ikon untuk status. |

**Proposed.** Pada frame tipikal, hijau dan bayang menguasai area, tanah hangat membentuk jalur, sedangkan warna saturasi tinggi terbatas pada karakter, tumbuhan fokus, dan UI. Kontrol palet dari Game View dengan aset bersisian. Cek pula pembacaan monokrom Jembatan, Saluran, Mangrove, dan panel tingkat kerusakan.

## Material dan kerja lintas Blender–Unity

| Material | Roughness linear awal | Pengolahan Proposed |
| --- | --- | --- |
| Daun, rumput, dan batang | Daun **0,65–0,85**. Batang **0,72–0,92**. | Utamakan bentuk massa dan variasi warna lembut. Pakai geometri pada tepi daun yang terbaca. Gunakan alpha clip bila diperlukan untuk rumpun tipis; cek overdraw. |
| Kayu dan anyaman | **0,68–0,88** | Gunakan 2–3 nilai warna per keluarga. Serat jarang, cekungan sambungan, dan bevel kecil memberi karakter dekat kamera. |
| Batu, pasir, dan tanah kering | **0,72–0,92** | Warna besar, bidang bentuk melunak, dan sedikit perubahan nilai pada jalur. Pita basah dibuat terlokalisasi. |
| Lumpur dan kayu basah | **0,40–0,62** | Gelapkan bagian dekat air, gunakan pantulan terbatas, dan sisakan tekstur makro. |
| Air | **0,25–0,45** sebagai acuan respons | Gunakan gradien kedalaman dan dua skala riak lembut. Sungai fokus aliran lokal. Laut fokus warna kedalaman dan tepi pasang. |
| Kain dan perangkat scan | Kain **0,75–0,90**. Casing matte **0,55–0,72**. | Bentuk pakaian melalui massa dan sambungan. Emisi terbatas pada indikator kecil alat. |

**Proposed.** Simpan set swatch sRGB dan gunakan Principled BSDF untuk preview di Blender. Di Unity gunakan URP Lit atau shader bersama untuk tanah, air, dan foliage. Mulai dari metalness 0 untuk kayu, batu, vegetasi, tanah, dan kain. Petakan roughness ke smoothness dengan `1 - roughness`; cek kanal packing pada material yang dipakai. Albedo berisi warna bahan. Normal map dan data mask diimpor sebagai data sesuai jenisnya. Bangun ulang material runtime di Unity dengan tekstur eksplisit dan cocokkan respons di bawah rig cahaya acuan. Preview FBX hanya satu langkah pemeriksaan.

## Skala, mesh, dan anggaran

**Proposed.** Blender Metric dengan Unit Scale **1,0**. Di Unity gunakan **1 unit = 1 m** untuk gameplay. Player **1,45 m** dan warga sekitar **1,40–1,60 m**. Mulai dari modul pagar **1 m**, modul dek kayu **2 m**, dan lebar dek sekitar **1,8 m** untuk uji penyeberangan. Lebar titik kerja, celah collider, dan struktur rumah harus dicek dengan karakter pada skala yang sama. Siluet uji memakai tampak depan, sisi, dan kamera gameplay.

| Kategori | Target awal triangles LOD0 | Tekstur dan material runtime awal |
| --- | --- | --- |
| Small props | **80–700** per prop | 256–512 px atlas bersama; 1 material. |
| Vegetasi | **150–900** rumpun; **900–3.500** pohon | 512–1.024 px atlas keluarga; 1–2 material. |
| Bangunan | **1.200–4.500** per modul utama | 1.024 px trim sheet/atlas; 1–2 material. |
| Hero assets | **4.000–10.000** per prefab statis fokus | 1.024–2.048 px bila terlihat dari kamera; 1–3 material. |
| Player | **4.000–7.000** untuk tubuh, pakaian, dan scanner tampak | 1.024 px berbagi bila cocok; 1–2 material. |
| NPC | **2.500–4.500** per karakter lengkap tampak | 512–1.024 px atlas pakaian bersama; 1–2 material. |
| Objek restorasi | **600–4.000** per prefab dan kondisi tampak | 512–1.024 px bersama antar kondisi; 1–2 material. |

Angka adalah anggaran uji, dihitung **setelah triangulasi** pada mesh yang terlihat di LOD0. Hero asset yang juga menjadi objek restorasi memakai satu target dominan dengan pengecekan biaya per kondisi. Kondisi berbeda dapat berbagi mesh dasar; partikel dan prop kerja dihitung pada profil frame aktif. Prioritaskan geometri di tepi yang terbaca. Uji rumah, mangrove, dan karakter yang paling padat pada Game View serta Profiler sebelum memperluas produksi.

| Aspek | Aturan Proposed |
| --- | --- |
| Topologi | Di mesh statis, kepadatan mengikuti siluet dan sambungan; gabungkan detail yang jauh dari kamera. Pada rig, gunakan loop deformasi di siku, bahu, panggul, dan lutut. Cek n-gon nonplanar, permukaan bertumpuk, dan mesh pecah yang tidak disengaja. |
| UV utama | UV0 tanpa overlap yang tidak direncanakan. Overlap simetris atau tileable boleh jika konsisten dengan baking. Jaga kepadatan texel konsisten antar modul yang bersisian dan mulai dari margin **8 px pada 1.024 px** untuk atlas. |
| Lightmap UV | UV1 unik dengan padding yang cukup untuk aset statis yang masuk bake. Verifikasi skala chart dan bleeding pada resolusi lightmap yang dipakai. |
| Normal dan smoothing | Normal face menghadap keluar. Periksa skala negatif, shading terbalik, normal map, edge keras yang disengaja, dan hasil triangulasi di Unity. Hindari split mesh yang tidak diperlukan. |
| Organisasi mesh | Pisahkan struktur, part swap kondisi, kanopi yang boleh fade, titik kerja, dan prop animasi sesuai kebutuhan runtime. Kelompokkan mesh kecil jika material dan perilaku sama. |
| Origin dan pivot | Props di titik kontak tanah atau titik kerja. Modul jembatan, pagar, dan tepi air memakai pivot sambungan yang sama antar varian. Pivot rig berada pada root yang konsisten. |
| Penamaan dan transform | Gunakan nama terbaca, misalnya `Environment_Bridge_Deck_Damaged`, `Environment_Bridge_Deck_Restored`, dan `Character_Villager_Gardener`. Gunakan sumbu, skala 1, dan rotasi netral pada root ekspor. Normalisasi static mesh sebelum ekspor dan rig sebelum skinning. |
| LOD | Mulai dengan LOD untuk pohon besar berulang, rumah yang terlihat jauh, dan hero asset pada tampilan panjang. Gunakan LOD1 sekitar **55–65%** dan LOD2 sekitar **20–35%** triangles LOD0 sebagai target awal. Pilih ambang berdasarkan ukuran di layar dan pertahankan akar, siluet, dan indikator kerusakan. Props kecil dan karakter diuji dulu manfaatnya. |
| Collider | Gunakan box atau capsule pada bentuk sederhana, compound collider pada jembatan dan rumah, serta mesh collider statis sederhana hanya bila bentuk gameplay perlu. Tangani collider akses, batas dunia, dan penghalang scan terpisah dari efek fade. Uji collider pada Damaged dan Restored. |
| Tekstur dan batching | Pakai atlas, trim sheet, warna vertex, atau varian material terkontrol. Utamakan satu keluarga shader dan material bersama. Uji batching/instancing, overdraw foliage, serta pembacaan mipmap di gameplay. |

## Modularitas

| Keluarga | Modul dan variasi Proposed |
| --- | --- |
| Tajuk tropis dan mangrove | Tiga siluet pohon darat, yaitu payung lebar, tajuk bertingkat, dan aksen daun memanjang. Dua pohon mangrove dengan sudut akar dan bentuk kanopi berbeda. Masing-masing memiliki kontras akar serta variasi umur. |
| Semak dan rumput | Rumpun pakis melengkung, daun lebar, dan rumput pendek. Variasikan tinggi, jumlah cabang, ruang kosong, dan warna berdasarkan pinggir jalan atau bawah tajuk. |
| Batu | Gunakan bongkah pipih, batu bulat berkelompok, dan massa besar penghalang. Variasikan patahan bentuk, pita basah, dan penempelan ke tanah. |
| Desa, pagar, dan jembatan | Dua profil atap, modul serambi atau panggung, dan panjang pagar lurus serta sudut. Jembatan menggunakan kepala, dek, pagar, dan bagian papan yang dapat ditukar antar kondisi. |
| Jalur, tepian, dan pesisir | Modul lurus, belok dalam, belok luar, ujung, atau transisi. Kelompokkan lumpur, air, pasir, dan tanah dengan warna bersama serta prop pesisir sesuai fungsi. |

Perbedaan variasi harus tampak pada bentuk, ukuran, warna, detail, dan siluet. Rotasi dan skala dapat membantu penataan setelah jenis modul dibedakan. Uji transisi sambungan, pengulangan silhouette, texel, dan collider dalam satu frame.

## Alur FBX Proposed

1. Cari aset relevan di Unity. Buat source Blender bila diperlukan. Simpan `.blend`, tekstur, dan daftar varian, lalu periksa siluet, kondisi, UV, normal, dan skala di Blender.
2. Ekspor objek yang dipilih dengan skala **1**, unit meter, dan kandidat **-Z Forward / Y Up**. Sertakan Mesh dan Armature sesuai kebutuhan. Uji opsi Apply Unit dan konversi sumbu pada satu sampel. Hindari menerapkan konversi dua kali pada impor.
3. Untuk rig, gunakan Add Leaf Bones nonaktif sebagai kandidat awal. Ekspor animasi yang diperlukan dengan bake yang terkontrol. Periksa root, arah hadap, clip, durasi, dan deformasi sebelum membuat banyak varian.
4. Impor melalui Unity MCP pada fase implementasi. Sesuaikan material URP, LOD dan collider, lalu buat prefab. Periksa root, skala nyata, arah sumbu, stitching, material, FX, dan kasus perubahan kondisi dari Game View.

Satu sampel bangunan atau jembatan menguji skala dan pivot statis. Satu sampel rig menguji sumbu dan clip bila produksi karakter dimulai. [Blender Manual - FBX](https://docs.blender.org/manual/en/4.3/addons/import_export/scene_fbx.html)

## Pencahayaan dan post-processing URP

| Aspek | Baseline Proposed dan uji |
| --- | --- |
| Directional light | Satu matahari hangat dari kiri atas layar. Elevasi **50–55°** sebagai titik awal. Tetapkan exposure memakai kartu warna serta permukaan kulit, tanah, dan air sebelum shading detail. |
| Ambient lighting | Ambient fill sejuk lembut dengan nilai tengah yang cukup untuk wajah, rumpun gelap, dan akar dekat air. Gunakan satu lingkungan pencahayaan yang konsisten untuk vertical slice. |
| Soft shadows dan contact | Soft shadows aktif, shadow distance awal **35 m**, **2 cascades**, dan atlas **2.048 px** untuk uji PC. Periksa pertemuan kaki, akar, dan papan. Tambahkan contact lewat AO atau detail lokal hanya saat diperlukan. |
| Ambient occlusion | Mulai ringan untuk area sambungan besar. Bandingkan SSAO aktif dan nonaktif pada adegan foliage padat. Simpan AO yang menambah kontak tanpa menghitamkan lampu atau menghilangkan bentuk. |
| Color grading | Mulai dari Neutral dengan highlight hangat dan bayang sedikit sejuk. Cek ulang palet, kontras marker, dan whites UI. |
| Fog | Off pada baseline. Uji kabut jauh ringan dengan peralihan di luar jalur inti jika latar terlalu ramai. |
| Bloom | Off pada baseline. Efek scan sudah dibedakan oleh warna dan bentuk. Uji intensitas rendah setelah biaya serta keterbacaan terbukti. |
| Depth of field | Off pada baseline. Uji Gaussian far **23–32 m**, **Max Radius 0,4** jika foreground dan rute tetap tajam. [Unity URP - Depth of Field](https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp/volume-override-reference) |
| Water shading | Pakai warna kedalaman, riak terarah, dan tepi air hemat biaya. Tahan refleksi kuat di dekat marker. Pertimbangkan permukaan dasar opaque dengan tepian terkontrol setelah uji transparansi. |
| Vegetation shading | Pertahankan sisi daun yang terbaca, alpha clip saat dibutuhkan, dan gerak angin lembut pada ujung. Profilkan bayangan dan overdraw di sungai serta mangrove. |

**Proposed.** Target uji Windows **1080p / 60 fps** dengan anggaran frame **16,7 ms** setelah warm-up. Rekam CPU dan GPU frame time, batches, triangles, overdraw foliage, jumlah material aktif, dan biaya volume selama berjalan, scan, serta restorasi. Ambil sampel pada frame desa, jembatan, belokan batu, dan mangrove saat warga bekerja. Turunkan biaya shadow, foliage, air, dan efek pascaproses sesuai hasil pengukuran. **TBD.** Spesifikasi PC minimum, target performa final, render scale, dan opsi kualitas.

## Checklist penerimaan aset final

- [ ] **Konsistensi visual dan orisinalitas.** Aset menyatu dengan bahasa bentuk tropis ReTropica dan mempunyai ciri yang dirancang untuk proyek ini.
- [ ] **Siluet dan proporsi.** Aset terbaca dari kamera gameplay; skala terhadap karakter, jalur, pintu, dan titik kerja sesuai fungsi.
- [ ] **Material dan detail.** Roughness, warna, UV, normal, dan tekstur konsisten; detail mendukung bentuk yang terlihat dari kamera.
- [ ] **Keterbacaan gameplay.** Target, penghalang, jalur, karakter, dan perubahan akses terbaca pada 1080p dan 720p, termasuk saat marker tidak tampil.
- [ ] **Restorasi.** Damaged, Restoring, dan Restored dapat dibedakan melalui bentuk atau aksi. Titik kerja aman dan collider sesuai kondisi.
- [ ] **Optimasi.** Budgets, material, overdraw, LOD, dan collider diperiksa pada frame yang padat di Unity.
- [ ] **Reuse dan integrasi.** Pivot, penamaan, transform, dan modul konsisten; source Blender serta hasil FBX terverifikasi di prefab.
- [ ] **Autentisitas lingkungan.** Tumbuhan, properti, dan penggunaan ruang masuk akal untuk zona tropis yang digambarkan.
- [ ] **Review akhir.** Periksa Game View, tangkapan sebelum/selama/setelah, serta jejak profil performa. Export berhasil adalah tahapan antara.

Checklist ini disiapkan untuk penilaian pada fase produksi. Status target final dan ambang profil adalah **TBD** sampai build dapat diuji.
