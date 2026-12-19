# ReTropica · Phase 6D · Produksi karakter dan peralatan

26 November 2026 · Blender 5.3.0 · Unity 6000.3.29f1 URP

Sebelas karakter dan tujuh aset peralatan orisinal, 18 FBX, 18 prefab, serta satu scene Character Showcase tersedia. Semua aset berstatus **Accepted Internally** sebagai model statis untuk handover. Persetujuan visual akhir tetap pada pengguna. Regresi 79/79 lulus, 0 gagal, 0 dilewati.

## Source dan produksi

- [Source Blender](C:/gamedev/ReTropica/ArtSource/Blender/Characters/Phase-6D/ReTropica_Characters_6D.blend) · `C:/gamedev/ReTropica/ArtSource/Blender/Characters/Phase-6D/ReTropica_Characters_6D.blend` · 694.688 byte, disimpan 16:16:43 WIB. SHA-256 `f1b993ae6ca486ea55faecb750d3939e95e155d44d98289f83e975e1fd49d99d`.
- Proses Blender kedua membuka source langsung dari disk. Scene aktif `ReTropica | Characters 6D`, 25 collections, 40 mesh, 11 karakter, dan tujuh peralatan. Atlas 1024 × 1024 packed (78.476 byte), piksel dapat dibaca setelah reopen.
- [FBX](C:/gamedev/ReTropica/Assets/Models/Characters/Phase-6D) · [Prefab](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D) · [Material](C:/gamedev/ReTropica/Assets/Materials/Characters/Phase-6D) · [Atlas sRGB](C:/gamedev/ReTropica/Assets/Textures/Characters/Phase-6D/Character_Atlas.png).
- [Character_Showcase.unity](C:/gamedev/ReTropica/Assets/Scenes/Validation/Character_Showcase.unity) · [Handover rigging](C:/gamedev/ReTropica/Docs/Art/ReTropica-Rigging-Handover.md) · [Rencana optimasi NPC](C:/gamedev/ReTropica/Docs/Development/ReTropica-NPC-Optimization-Plan.md) · [Laporan PDF](C:/gamedev/ReTropica/Docs/Art/ReTropica-Laporan-Phase-6D.pdf).

Pilot mencakup penjelajah, pekerja jerami, warga berkepang, anak laki-laki, dan scanner. Empat putaran di Blender mengoreksi penetrasi rambut dan topi, siluet rambut anak, serta sambungan kelim. Pada reimport awal, sufiks nama Blender pada staging in-memory mengubah local mesh ID. Rebind prefab pilot dilakukan sekali. Nama ekspor berikutnya tetap sama dan kelima FBX pilot mempertahankan GUID model, GUID prefab, serta local mesh IDs saat diganti oleh ekspor produksi.

[Board referensi](C:/gamedev/ReTropica/Docs/Art/References/Phase-6D/ReTropica-Phase-6D-Visual-Board.png) · [Rujukan visual](C:/gamedev/ReTropica/Docs/Art/References/Phase-6D/Referensi-Visual.md)

## Inventaris

| Prefab | Triangles | Vertex Blender / Unity | Mesh | Mat. | Tinggi Unity m | Identitas |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| [Player](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Player/RT_Char_Player.prefab) | 5.174 | 2.693 / 6.062 | 3 | 1 | 1,50 | Terakota dan krem, rambut sapu asimetris, pakaian lapangan dan tas kecil. |
| [Worker01](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Workers/RT_Char_Worker01.prefab) | 3.750 | 1.937 / 4.265 | 3 | 1 | 1,63 | Topi jerami, pakaian zaitun, lap kantong dan celana kerja pendek. |
| [Worker02](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Workers/RT_Char_Worker02.prefab) | 3.462 | 1.793 / 3.888 | 3 | 1 | 1,48 | Ikat kepala dengan simpul, kain silang, pakaian merah tanah. |
| [Worker03](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Workers/RT_Char_Worker03.prefab) | 3.446 | 1.785 / 3.794 | 3 | 1 | 1,65 | Bahu lebih lebar, tubuh terbesar, apron kanvas dan celana longgar. |
| [Worker04](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Workers/RT_Char_Worker04.prefab) | 3.636 | 1.886 / 4.090 | 3 | 1 | 1,53 | Tubuh ramping, jambul, kaus hijau kebiruan dan lengan kontras. |
| [Villager01](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Villagers/RT_Char_Villager01.prefab) | 4.212 | 2.196 / 4.824 | 3 | 1 | 1,48 | Kepang, blus biru berlapis, kancing dan aksen ungu. |
| [Villager02](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Villagers/RT_Char_Villager02.prefab) | 3.810 | 1.977 / 4.278 | 3 | 1 | 1,45 | Sanggul, blus silang warna persik, bawahan hijau gelap. |
| [Villager03](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Villagers/RT_Char_Villager03.prefab) | 3.958 | 2.045 / 4.431 | 3 | 1 | 1,57 | Topi teduh lebar, rompi hijau muda dan kain selempang. |
| [Villager04](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Villagers/RT_Char_Villager04.prefab) | 4.146 | 2.161 / 4.806 | 3 | 1 | 1,41 | Rambut kelabu, tunik ungu, kain bahu dan palet teduh. |
| [Child01](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Children/RT_Char_Child01.prefab) | 3.520 | 1.838 / 4.062 | 3 | 1 | 1,11 | Kepala relatif besar, rambut berjambul pendek, celana pendek dan sandal. |
| [Child02](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Children/RT_Char_Child02.prefab) | 3.844 | 2.010 / 4.459 | 3 | 1 | 1,04 | Rambut bob, pinafore merah tanah, proporsi paling pendek. |
| [AI_Scanner](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_AI_Scanner.prefab) | 1.046 | 551 / 1.522 | 1 | 2 | 0,24 | Perangkat genggam, casing krem dan hijau, layar mint, dua tombol, aperture sensor. |
| [Field_Backpack](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Field_Backpack.prefab) | 656 | 342 / 879 | 1 | 1 | 0,34 | Tas kain lapangan, saku berlapis, handle dan dudukan punggung. |
| [Hammer](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Hammer.prefab) | 292 | 152 / 319 | 1 | 1 | 0,37 | Palu kayu dan logam dengan grip serta titik kontak. |
| [Rake](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Rake.prefab) | 484 | 260 / 692 | 1 | 1 | 1,07 | Garu bergagang kayu dengan tujuh gigi dan grip kedua. |
| [Litter_Grabber](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Litter_Grabber.prefab) | 366 | 193 / 530 | 1 | 1 | 0,85 | Penjepit sampah dengan dua rahang, grip tombol dan titik kontak. |
| [Shovel](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Shovel.prefab) | 180 | 96 / 239 | 1 | 1 | 0,98 | Sekop dengan grip kedua dan permukaan kontak. |
| [Toolbox](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6D/Equipment/RT_Equip_Toolbox.prefab) | 376 | 198 / 534 | 1 | 1 | 0,36 | Kotak alat kayu dengan handle dan kait kuningan. |

**Accepted Internally** · Semua 18 aset yang diproduksi. Keranjang kerja memakai prefab anyaman Phase 6B. **Needs Revision** · 0 untuk gerbang model statis. **Deferred** · Rig final, pengujian pose dengan bobot, klip, dan perilaku NPC sesuai fase masing-masing.

Jumlah karakter mencapai **42.958 triangles** LOD0, termasuk rambut dan pakaian dalam ketiga renderer serta di luar tas dan alat terpisah. Keempat warga perempuan dan kedua anak melewati baseline individual. Rambut berlapis, wajah, tangan, dan alur sendi dipertahankan pada ukuran ini. Evaluasi penurunan detail wajah dan aksesori pada LOD berikutnya dari kamera gameplay bila profiling rig menunjukkan kebutuhan.

## Topologi, material, dan orientasi

- Mesh source tertutup dengan UV atlas, normals, dan tanpa edge non-manifold, face degenerate, atau vertex lepas pada audit. Triangle count dan bounds model cocok dengan impor Unity dalam toleransi 2 mm. Unity memisahkan vertex di batas normal dan UV.
- Atlas warna bersama memakai swatch dengan padding. Satu material opaque URP Lit digunakan untuk model. Layar scanner memakai material yang sama paletnya dengan emission rendah. Studio mempunyai dua material pementasan tersendiri.
- Rigging memakai A-pose awal, loop siku, lutut, pergelangan, bahu, leher, dan panggul. Periksa bobot jari, ibu jari, kelim, apron, dan kepang pada salinan Phase 6E. Marker tangan dan punggung tersedia.
- Sumber Blender menghadap −Y, Unity −Z untuk prefab visual. Player dan contoh worker lama memakai rotasi lokal 180° agar arah visual sesuai +Z gameplay. Pivot karakter di lantai. Pivot peralatan disesuaikan terhadap grip atau mount.

## Integrasi Unity

Saat Play Mode penjelajah bergerak 1,772 m dengan input gamepad dan grounded. CharacterController menjaga tinggi 1,45 m serta radius 0,28 m. Camera Follow Anchor berada pada (0, 0,65, 0) dan Scanner Anchor pada (0,27, 0,73, 0,22) dalam koordinat Unity lokal. Scanner visual terpasang sebagai child pada anchor lama. Prefab lama tidak disimpan ulang.

Kamera gameplay memakai FOV 34°, pitch 47°, yaw 32°, dan jarak 18,5 m. Penjelajah mencapai 9,06% tinggi frame. Aksen terakota, topi jerami, perbedaan tinggi anak, dan bentuk tas membantu membaca peran. Penempatan courtyard menjaga pandangan di sekitar bangku, jalur rumah, dan balai.

Contoh swap worker mempertahankan NavMeshAgent dengan radius 0,31 m, tinggi 1,5 m, dan Tool Anchor. Contoh worker berada dalam grup preview yang nonaktif, sedangkan cast courtyard memakai pose dan penempatan statis. Regresi menjalankan lifecycle dan NavMesh gameplay yang sudah ada. Cast produksi dipakai untuk bukti visual dan integrasi mesh agar penggunaan rig dan state aktual tetap dapat diuji pada fase berikutnya.

Empat preview A-pose di studio mencocokkan Grip_Point dan Anchor_Hand_R untuk scanner, palu, garu, serta penjepit. Preview memakai model statis untuk menilai ukuran dan posisi. Garu melintas di depan wajah pada pose netral itu, sehingga pose kerja dua tangan dan clearance wajah perlu diperiksa saat rig tersedia. [Contoh genggam scanner](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Unity_Grip_AI_Scanner.png)

## Performa

Windows Editor, Ryzen 5 5600H dan Radeon Direct3D 11 pada 1920 × 1080. Empat skenario berbagi posisi kamera, FOV, cahaya, dan 74 instance lingkungan. Setiap pengukuran terdiri dari 32 frame warm-up serta 100 frame sampel. Shadow distance 50 m dan SRP Batcher aktif. Skenario D merapatkan penempatan sebelas karakter supaya seluruhnya tampak dalam satu gambar.

| Skenario | FPS | Frame ms | CPU ms | GPU ms | P95 ms | Draw | SetPass | Triangle render | Renderer karakter & alat | Mat. | Memori atlas |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| A · Lingkungan | 95,8 | 10,436 | 10,403 | 9,345 | 12,184 | 287 | 25 | 402.428 | 0 | 0 | 0,00 MiB |
| B · Lima karakter | 93,6 | 10,683 | 10,652 | 9,663 | 11,984 | 368 | 25 | 507.292 | 17 | 2 | 2,67 MiB |
| C · Sebelas karakter | 82,2 | 12,162 | 12,123 | 10,486 | 15,181 | 456 | 25 | 619.378 | 35 | 2 | 2,67 MiB |
| D · Sebelas terlihat | 85,8 | 11,651 | 11,590 | 10,677 | 13,596 | 458 | 25 | 620.622 | 35 | 2 | 2,67 MiB |

D menambah 171 draw dan 218.194 triangle render dibanding A. SetPass tetap 25. CPU dan GPU sama-sama naik, bersama jumlah renderer dan triangle. Ukuran tersebut menggabungkan pass yang dirender. Data ini belum mengisolasi shadow pass, biaya material, atau instancing. Memori atlas adalah hasil Profiler.GetRuntimeMemorySizeLong pada tekstur yang dirujuk skenario, dengan 2.797.152 byte di B–D.

Kurangi biaya hanya setelah mengukur skinning, Animator, navigasi, dan shadow pada build target. Rekomendasi awal adalah meninjau culling dan jumlah renderer yang masuk shadow pass sebelum menentukan LOD atau jumlah warga akhir.

## Regresi dan bukti

Satu job 673ae1c7971442e993a33bb7843eef18 selesai dalam 348,13 detik. 79/79 lulus, 0 gagal, 0 dilewati. Daftar kasus cocok dengan Phase 6C. Callback isolasi input Phase 6A dipertahankan. Console mencatat 0 error dan 1 warning. Satu warning berasal dari WebSocket Unity MCP. Sambungan merespons lagi dan seluruh bukti Play Mode tersimpan. 1.564 file baseline cocok melalui SHA-256.

- [Bukti asli Blender dan Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D) · 92 render Blender, 13 tangkapan Game View produksi, empat preview grip, bukti pilot, chart tinggi, dan UV layout.
- [Lineup Unity 1080p](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Unity_Studio_Front.png) · [Sebelas karakter di kamera gameplay](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Unity_Profile_D_visible11.png) · [Perbandingan placeholder](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Unity_Gameplay_Placeholder.png).
- [Audit mesh dan sumber](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Blender_Unity_Character_Inspection.json) · [Transkrip validasi](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Character_Validation_Transcript.txt) · [Hasil Play Mode XML](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6D/Unity_PlayMode_Regression.xml).
- Skills yang dipakai mencakup unity-mcp-orchestrator, retropica-art-direction, blender-game-asset-modeling, blender-rigging-animation untuk persiapan topology, blender-unity-pipeline, unity-gameplay-architecture, dan pdf.
- Blender MCP memakai get_addon_status dan execute_blender_code. Unity MCP memakai manage_editor, execute_code, run_tests, get_test_job, read_console, dan resource editor. Native Blender membuka source dalam proses terpisah dan menghasilkan render studio.

Phase 6E menunggu persetujuan pengguna.
