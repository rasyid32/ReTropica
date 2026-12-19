# ReTropica — Tropical Vegetation Production

Phase 6A · 26 November 2026

## Acuan visual

[Papan visual](References/Phase-6A/ReTropica-Phase-6A-Visual-Board.png) memakai tangkapan asli pengguna. [Catatan sumber](References/Phase-6A/Referensi-Visual.md) menghubungkan siluet, konstruksi daun, pangkal batang, palet, pencahayaan, dan komposisi dengan bentuk tropis yang dibuat untuk ReTropica. Prinsip utama dari screenshot adalah tajuk yang membingkai jalur, lapisan daun yang mengikuti bentuk tajuk, dan bayangan yang mengikat batang serta rumpun kecil ke tanah.

Fase ini dimulai dengan Kapur Hero, kelapa Littoral, semak Bank, pakis Sword, dan rumput Edge. Putaran pertama memakai lebih sedikit anak daun dan menghasilkan dasar tajuk yang terlalu membulat dari samping. Putaran pemodelan berikutnya membentuk tepi tajuk yang jatuh, mengubah percabangan, menurunkan ujung akar ke tanah, serta memperjelas susunan anak daun. Putaran Unity menemukan kompensasi skala pada FBX berisi satu mesh. Ekspor dengan skala unit FBX, pemetaan sumbu, dan pemeriksaan ukuran renderer membuktikan koreksinya. Setelah pilot dibaca dari kamera permainan, keluarga varian diproduksi.

## Source dan struktur kit

- [Library Blender](../../ArtSource/Blender/Vegetation/Phase-6A/ReTropica_Vegetation_6A.blend) berisi satu scene dengan koleksi per aset, mesh LOD yang dinamai eksplisit, dan atlas terkemas. Koleksi disusun berjajar untuk inspeksi. Origin setiap bagian mengikuti pijakan aset di koleksinya dan dipindahkan ke 0 saat ekspor terpilih.
- [Atlas sumber](../../ArtSource/Blender/Vegetation/Phase-6A/Vegetation_Atlas.png) dan [atlas Unity](../../Assets/Textures/Vegetation/Phase-6A/Vegetation_Atlas.png) berbagi gambar 1024 × 1024. Gradasi UV memisahkan warna pangkal, tulang daun, ujung, serta kayu. Pengulangan tile dan kulit daun bersisi terbuka disengaja. Batang dan akar memakai shell tertutup.
- [Material URP foliage](../../Assets/Materials/Vegetation/Phase-6A/RT_Veg_Foliage_URP.mat) memakai geometri daun opaque, dua sisi, dan mipmaps. [Material kayu](../../Assets/Materials/Vegetation/Phase-6A/RT_Veg_Wood_URP.mat) memakai atlas yang sama dengan culling satu sisi. Kedua material mengaktifkan opsi instancing. Pengukuran tidak mengasumsikan semua draw call digabung.
- [Contoh FBX](../../Assets/Models/Vegetation/Phase-6A/RT_Tree_KapurHero.fbx) dan [prefab Kapur Hero](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Tree_KapurHero.prefab) menunjukkan pemisahan trunk dan canopy. Pohon serta kelapa memakai capsule pada batang. Semak, pakis, pisang, rumput, dan bunga berfungsi sebagai dekorasi tanpa collider movement maupun scan.

## Showcase

Buka [Vegetation_Showcase.unity](../../Assets/Scenes/Validation/Vegetation_Showcase.unity) dan gunakan kontrol player yang sudah ada. Jalur berbelok dari bukaan awal menuju Kapur Hero, tepi pisang, cekungan pakis, dan bukaan kelapa. Tajuk yang terpotong di tepi berperan sebagai foreground, semak dan tanaman berdaun lebar mengisi lapisan tengah, serta rumpun pohon yang lebih kecil mengisi latar. Bebatuan adalah greybox. Kamera permainan tetap memakai rig Phase 2B dan lensa 34°. Scene mengatur cahaya dan material tanah secara lokal.

## Unity MCP dan Blender MCP

Blender MCP menjalankan pemodelan dan ekspor lewat Blender Python serta inspeksi sudut dan render EEVEE asli. Unity MCP merespons melalui HTTP langsung ke endpoint lokal yang sudah digunakan pada Phase 5. Konektor desktop gagal saat handshake. Tool resource dan operasi scene editor, FBX import, Play Mode, Test Framework, serta Console berjalan melalui koneksi yang sama. Skill yang dipakai meliputi `unity-mcp-orchestrator`, `retropica-art-direction`, `blender-game-asset-modeling`, `tropical-environment-design`, `blender-unity-pipeline`, dan `pdf`.

## Inventaris dan status

**Accepted Internally** mencakup 19 aset P0 dan tiga bunga liar P1. Kit sudah dapat dirakit di showcase. **Needs Revision** tidak memuat aset yang tertahan pada pemeriksaan internal ini. Hasil visual tetap menunggu persetujuan pengguna. **Deferred** mencakup dua bambu, tiga tanaman penutup tanah, dua pohon muda, dan dua tanaman merambat P1. Mangrove produksi berada pada Phase 6C.

| Varian | Tris LOD0 | Tris LOD1 | Mesh / material LOD0 | Dimensi m (X × Y × Z) |
| --- | ---: | ---: | ---: | --- |
| [Tree KapurHero](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Tree_KapurHero.prefab) | 7.808 | 2.728 | 2 / 2 | 10,02 × 8,19 × 7,45 |
| [Tree Payung](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Tree_Payung.prefab) | 4.132 | 1.988 | 2 / 2 | 7,51 × 6,04 × 5,88 |
| [Tree Terrace](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Tree_Terrace.prefab) | 4.154 | 2.004 | 2 / 2 | 7,13 × 7,61 × 5,46 |
| [Tree Windward](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Tree_Windward.prefab) | 3.388 | 1.648 | 2 / 2 | 6,83 × 5,61 × 5,67 |
| [Palm Leaning](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Palm_Leaning.prefab) | 4.092 | 1.836 | 2 / 2 | 5,84 × 7,55 × 5,43 |
| [Palm Littoral](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Palm_Littoral.prefab) | 4.092 | 1.836 | 2 / 2 | 5,95 × 8,36 × 6,12 |
| [Palm Village](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Palm_Village.prefab) | 4.092 | 1.836 | 2 / 2 | 5,32 × 9,69 × 5,99 |
| [Banana River](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Banana_River.prefab) | 936 | 384 | 1 / 1 | 3,37 × 4,15 × 3,15 |
| [Banana Young](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Banana_Young.prefab) | 816 | 336 | 1 / 1 | 2,51 × 3,47 × 2,21 |
| [Bush Bank](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Bush_Bank.prefab) | 1.530 | 720 | 1 / 1 | 2,91 × 1,45 × 3,38 |
| [Bush Lantern](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Bush_Lantern.prefab) | 1.318 | 656 | 1 / 1 | 2,18 × 1,89 × 2,01 |
| [Bush Shelf](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Bush_Shelf.prefab) | 1.222 | 584 | 1 / 1 | 3,05 × 0,88 × 3,67 |
| [Fern Fan](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Fern_Fan.prefab) | 1.036 | 700 | 1 / 1 | 2,13 × 0,54 × 2,04 |
| [Fern Sword](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Fern_Sword.prefab) | 1.184 | 800 | 1 / 1 | 2,54 × 0,97 × 2,59 |
| [Fern Young](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Fern_Young.prefab) | 888 | 600 | 1 / 1 | 1,29 × 0,68 × 1,53 |
| [Grass Edge](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Grass_Edge.prefab) | 144 | Cull | 1 / 1 | 0,79 × 0,59 × 0,70 |
| [Grass Light](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Grass_Light.prefab) | 108 | Cull | 1 / 1 | 0,78 × 0,49 × 0,59 |
| [Grass Trail](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Grass_Trail.prefab) | 96 | Cull | 1 / 1 | 0,64 × 0,41 × 0,63 |
| [Grass Wet](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Grass_Wet.prefab) | 120 | Cull | 1 / 1 | 0,72 × 0,72 × 0,54 |
| [Flower Ivory](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Flower_Ivory.prefab) | 800 | Cull | 1 / 1 | 0,56 × 0,39 × 0,58 |
| [Flower Marigold](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Flower_Marigold.prefab) | 624 | Cull | 1 / 1 | 0,56 × 0,43 × 0,47 |
| [Flower Terracotta](../../Assets/Prefabs/Vegetation/Phase-6A/RT_Flower_Terracotta.prefab) | 600 | Cull | 1 / 1 | 0,56 × 0,49 × 0,48 |

Hero menyediakan detail di bagian tajuk dan cabang yang paling dekat kamera. Beberapa pohon reguler dan kelapa melewati acuan awal 3.500 triangles pada LOD0. Profil terpisah menunjukkan kebutuhan menjaga populasinya. Semak dan pakis memakai LOD1 untuk menekan biaya dari jarak permainan. Bunga kecil dan rumput menyembunyikan caster bayangan dan memakai culling berbasis ukuran layar.

## Bukti FBX, Play Mode, dan LOD

Lima FBX pilot mempertahankan GUID dan file ID mesh yang dirujuk prefab. Tinggi semak Bank berubah pada ekspor lanjutan. FBX hasil ekspor ulang berbeda byte, sedangkan .meta dan prefab Bank cocok byte per byte. Audit source mencocokkan triangles dan dimensi 51 mesh Blender dengan renderer Unity. Atlas kedua editor cocok SHA-256.

Pemain berjalan **31,49 m** melalui lima sudut. Capsule batang Kapur terdeteksi pada raycast. Probe memindai dalam radius 6 m dan tercatat Blocked oleh batang, lalu Scanned melalui pakis. Pemilihan otomatis Kapur beralih dari LOD0 pada 13,8 m ke LOD1 pada 87,0 m dengan bias LOD editor saat diuji. Pada 31 sampel jalur utama, tajuk membingkai pandangan dan siluet player tetap terlihat. Evaluasi ini terbatas pada jalur showcase.

**75/79 tes Play Mode lulus** dalam 313,57 detik. Sebanyak 4 gagal dan 0 dilewati. Percobaan sebelumnya menghasilkan 73/79, 42/79, 71/79. Enam tes movement sempat menerima input nol. Kegagalan lain muncul setelah fokus editor berpindah. Percobaan akhir berjalan dalam sesi khusus dengan pemantauan fokus Unity dan Game View. Assertion, nama, dan source test sebelumnya tetap sama. Uji ulang terfokus terhadap empat kegagalan terakhir lulus 4/4. Cakupan kelulusan gabungan semua percobaan adalah 79/79 tes. Unity Console akhir mencatat 0 error dan 0 warning. Seluruh 1.193 file baseline Unity cocok SHA-256. Source Blender Phase 1D juga cocok.

## Stress test 1920 × 1080

Setiap skenario memakai kamera, cahaya, terrain, dan campuran aset yang sama. Tabel memakai 100 frame setelah 28 frame pemanasan pada Ryzen 5 5600H, Radeon Graphics dan Direct3D11. Draw call, SetPass, dan triangles mencakup pass bayangan dan render terrain.

| Instance | Frame ms | p95 ms | CPU main ms | GPU ms | Draw calls | Triangles | SetPass | FPS |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 50 | 16,68 | 18,58 | 16,63 | 15,21 | 220 | 398.946 | 25 | 59,9 |
| 100 | 19,17 | 21,55 | 19,12 | 17,77 | 422 | 663.770 | 25 | 52,2 |
| 250 | 26,45 | 30,90 | 26,47 | 25,49 | 1001 | 1.427.020 | 27 | 37,8 |

SRP Batcher aktif. Kedua material vegetasi mendukung opsi GPU instancing. SetPass relatif stabil, sementara draw call dan GPU frame time bertambah dengan kepadatan. Jarak bayangan URP 50 m pada proyek yang diuji. Aset vegetasi memakai permukaan opaque tanpa alpha clipping. Overdraw per piksel belum dikuantifikasi. Pengujian dilakukan pada Editor. Batas 60 FPS dan kapasitas map produksi perlu diverifikasi di build Windows.

Untuk mengulang, buka `Vegetation_Showcase.unity` pada Game View 1920 × 1080, masuk Play Mode, lalu kirim isi [harness Unity MCP](Evidence/Phase-6A/Unity_Validation_and_Stress.cs.txt) ke `execute_code`. Ganti path output `Library/ReTropicaPhase6A/native` ke folder baru sebelum menjalankannya lagi. Harness memakai input gamepad sintetis untuk menempuh jalur, menyiapkan kamera tetap untuk setiap beban, dan mengembalikan VSync serta frame cap saat selesai. Tidak ada script pengujian tambahan di Assets.

## Bukti visual

- **Blender EEVEE** · [Kapur Hero](Evidence/Phase-6A/Blender_01_KapurHero.png) · [Kelapa](Evidence/Phase-6A/Blender_02_CoconutPalm.png) · [Semak](Evidence/Phase-6A/Blender_03_Bush.png) · [Pakis](Evidence/Phase-6A/Blender_04_Fern.png) · [Rumput](Evidence/Phase-6A/Blender_05_Grass.png) · [Pisang](Evidence/Phase-6A/Blender_06_Banana.png).
- **Sudut tambahan** · [Kapur depan](Evidence/Phase-6A/Blender_07_Kapur_Front.png) · [Kapur samping](Evidence/Phase-6A/Blender_08_Kapur_Side.png) · [Kapur atas](Evidence/Phase-6A/Blender_09_Kapur_Top.png).
- **Wireframe** · [Wire Kapur](Evidence/Phase-6A/Blender_10_Kapur_Wire.png) · [Wire kelapa](Evidence/Phase-6A/Blender_11_Palm_Wire.png) · [Wire pakis](Evidence/Phase-6A/Blender_12_Fern_Wire.png).
- **Gameplay 1080p** · [Bukaan awal](Evidence/Phase-6A/Unity_01_Entry.png) · [Belokan Kapur](Evidence/Phase-6A/Unity_02_Kapur_Turn.png) · [Tepi pisang](Evidence/Phase-6A/Unity_03_Banana_Bank.png) · [Cekungan pakis](Evidence/Phase-6A/Unity_04_Fern_Hollow.png) · [Bukaan kelapa](Evidence/Phase-6A/Unity_05_Palm_Opening.png).
- **Perbandingan pada tinggi 5,55 m** · [Phase 1D](Evidence/Phase-6A/Unity_06_Phase1D_Same_Camera.png) · [Phase 6A](Evidence/Phase-6A/Unity_07_Phase6A_Same_Camera.png).
- **LOD otomatis** · [Dekat](Evidence/Phase-6A/Unity_08_AutoLOD_Near.png) · [Jauh](Evidence/Phase-6A/Unity_09_AutoLOD_Far.png).
- **Stress** · [50 instance](Evidence/Phase-6A/Unity_Stress_50.png) · [100 instance](Evidence/Phase-6A/Unity_Stress_100.png) · [250 instance](Evidence/Phase-6A/Unity_Stress_250.png).
- [GIF eksplorasi native](Evidence/Phase-6A/Unity_Vegetation_Exploration.gif) · 8,12 detik.
- [Inspeksi mesh, UV, collider dan prefab](Evidence/Phase-6A/Blender_Topology_UV_and_Unity_Prefabs.json) · [Transkrip pengujian, profiling dan reimport](Evidence/Phase-6A/Unity_Test_Profiling_and_Reimport.txt).
- [XML hasil regresi Unity](Evidence/Phase-6A/Unity_PlayMode_Regression.xml).
- [XML hasil uji ulang terfokus](Evidence/Phase-6A/Unity_PlayMode_Targeted.xml).
- [Laporan PDF Phase 6A](ReTropica-Laporan-Phase-6A.pdf).
