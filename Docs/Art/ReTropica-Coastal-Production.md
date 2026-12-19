# ReTropica · Phase 6C · Produksi pesisir dan restorasi

26 November 2026 · Blender 5.3.0 · Unity 6000.3.29f1 URP

32 aset P0 berstatus **Accepted Internally**. Coastal Showcase dan scene integrasi tersedia. Ketiga lokasi restorasi mencapai Restored dan menghasilkan Healthy saat dipindai ulang. Suite regresi selesai dengan **79/79 lulus**, 0 gagal dan 0 dilewati. Persetujuan visual akhir berada pada pengguna.

## Sumber dan berkas produksi

| Berkas | Isi |
| --- | --- |
| [ReTropica_Coastal_6C.blend](C:/gamedev/ReTropica/ArtSource/Blender/Coastal/Phase-6C/ReTropica_Coastal_6C.blend) | 1.026.965 byte. Scene aktif `Coastal Assembly \| Phase 6C`, 32 collections, 50 mesh, atlas albedo 2048 × 2048 packed (437.249 byte). |
| [FBX](C:/gamedev/ReTropica/Assets/Models/Coastal/Phase-6C) | 32 FBX. Metadata Unity dipertahankan pada enam reimport pilot. |
| [Prefab](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C) | 32 reusable prefab. Sebelas memiliki LOD1. |
| [Material URP](C:/gamedev/ReTropica/Assets/Materials/Coastal/Phase-6C) | Dua material model, empat material air, material tepian, dan shader permukaan. |
| [Atlas Unity](C:/gamedev/ReTropica/Assets/Textures/Coastal/Phase-6C/Coastal_Atlas.png) | 2048 × 2048, albedo sRGB. |
| [Coastal_Showcase.unity](C:/gamedev/ReTropica/Assets/Scenes/Validation/Coastal_Showcase.unity) | Desa tepi air, dermaga, sungai, jembatan, teluk perahu, dan titian bakau. 135 instance, termasuk vegetasi Phase 6A dan bangunan Phase 6B. |
| [Coastal_Restoration_Integration.unity](C:/gamedev/ReTropica/Assets/Scenes/Validation/Coastal_Restoration_Integration.unity) | Salinan scene progres dengan model produksi untuk bridge-03, culvert-04, dan mangrove-05. |
| [Laporan PDF](C:/gamedev/ReTropica/Docs/Art/ReTropica-Laporan-Phase-6C.pdf) | Ringkasan produksi, dokumentasi visual, inventaris, pengujian, dan handover. |

Path sumber absolut `C:/gamedev/ReTropica/ArtSource/Blender/Coastal/Phase-6C/ReTropica_Coastal_6C.blend`. Disimpan pada 2026-11-26 15:07:20 WIB. SHA-256 `2322cbac51284a43698f2165178455a7d1a9599e1f2481a2dd066bf1c6e3eaeb`. Uji membuka ulang dilakukan dengan Blender 5.3.0 pada proses terpisah. Scene kerja aktif terbuka langsung dari disk, tidak memiliki perubahan yang belum tersimpan, dan data piksel atlas packed berhasil dibaca.

## Arah visual dan pilot

Akar tunjang melengkung dan bercabang di bawah tajuk. Tiga varian bakau membentuk siluet tajuk dan ruang akar yang berbeda. Bebatuan memakai bentuk membulat dengan variasi bidang dan garis endapan. Modul kayu memakai balok penyangga, papan, dan sambungan yang terbaca dari kamera gameplay. Cadik, lambung, dan dudukan perahu mengikuti referensi bentuk tanpa mengadopsi model pihak lain.

Pilot terdiri dari enam FBX yang mewakili lima kelompok. Putaran kedua mengecilkan celah pada transisi air, membuka pandangan pemain dekat balai, serta memperjelas akar udara, penumpu dermaga, ikatan cadik, dan rongga papan patah. Audit mesh final menemukan River Cairn kehilangan sembilan triangle pada triangulasi FBX. Cap batu dibangun ulang sebagai kubah tertriangulasi, dirender lagi, dan diimpor ulang dengan geometri yang cocok.

[Papan visual](C:/gamedev/ReTropica/Docs/Art/References/Phase-6C/ReTropica-Phase-6C-Visual-Board.png) · [Sumber dan lisensi foto](C:/gamedev/ReTropica/Docs/Art/References/Phase-6C/Referensi-Visual.md)

## Inventaris P0

Dimensi merupakan bounds visual Unity dalam meter (X × Y × Z). Kolom mesh menghitung LOD0. Jumlah collider berasal dari prefab standar. Pada scene integrasi pekerjaan, collider kit dekoratif dinonaktifkan dan collider fungsional memakai konfigurasi scene progres.

| Aset · RT_Coast_ | Keluarga | Tri LOD0 | Tri LOD1 | Mesh LOD0 | Material | Collider | Bounds Unity (m) | Status |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- |
| [Bakau Arches](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bakau_Arches.prefab) | Mangrove | 6.022 | 2.230 | 2 | 2 | 1 | 5,79 × 5,68 × 4,92 | Accepted Internally |
| [Bakau Muara](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bakau_Muara.prefab) | Mangrove | 5.300 | 1.932 | 2 | 2 | 1 | 5,12 × 6,29 × 4,54 | Accepted Internally |
| [Bakau Rakit](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bakau_Rakit.prefab) | Mangrove | 4.578 | 1.634 | 2 | 2 | 1 | 5,76 × 4,83 × 4,30 | Accepted Internally |
| [Boat Cadik](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Boat_Cadik.prefab) | Boat | 1.884 | 1.268 | 1 | 1 | 0 | 3,30 × 1,17 × 4,57 | Accepted Internally |
| [Boat Selat](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Boat_Selat.prefab) | Boat | 1.324 | 708 | 1 | 1 | 0 | 1,60 × 1,26 × 4,18 | Accepted Internally |
| [Bridge Core](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_Core.prefab) | Bridge | 1.960 | — | 1 | 1 | 0 | 3,20 × 2,41 × 6,64 | Accepted Internally |
| [Bridge Damaged](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_Damaged.prefab) | Bridge | 2.280 | — | 1 | 1 | 1 | 3,32 × 2,41 × 6,64 | Accepted Internally |
| [Bridge PatchBroken](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_PatchBroken.prefab) | Bridge | 60 | — | 1 | 1 | 0 | 2,98 × 0,23 × 0,34 | Accepted Internally |
| [Bridge PatchNew](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_PatchNew.prefab) | Bridge | 84 | — | 1 | 1 | 0 | 3,12 × 0,15 × 0,33 | Accepted Internally |
| [Bridge Rail](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_Rail.prefab) | Bridge | 28 | — | 1 | 1 | 0 | 0,16 × 0,15 × 1,00 | Accepted Internally |
| [Bridge Restored](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Bridge_Restored.prefab) | Bridge | 2.268 | — | 1 | 1 | 3 | 3,20 × 2,41 × 6,64 | Accepted Internally |
| [Culvert](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Culvert.prefab) | Culvert | 620 | — | 1 | 1 | 0 | 2,27 × 1,17 × 1,59 | Accepted Internally |
| [Debris Bottle](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Bottle.prefab) | Prop | 160 | — | 2 | 1 | 0 | 0,67 × 0,22 × 0,20 | Accepted Internally |
| [Debris Branch](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Branch.prefab) | Prop | 116 | — | 1 | 1 | 0 | 1,16 × 0,32 × 0,66 | Accepted Internally |
| [Debris Can](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Can.prefab) | Prop | 112 | — | 1 | 1 | 0 | 0,38 × 0,22 × 0,22 | Accepted Internally |
| [Debris Driftwood](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Driftwood.prefab) | Prop | 120 | — | 1 | 1 | 0 | 1,48 × 0,39 × 0,70 | Accepted Internally |
| [Debris Silt](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Silt.prefab) | Prop | 212 | — | 1 | 1 | 0 | 2,07 × 0,40 × 1,45 | Accepted Internally |
| [Debris Twine](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Twine.prefab) | Prop | 376 | — | 1 | 1 | 0 | 0,86 × 0,13 × 0,46 | Accepted Internally |
| [Debris Wrapper](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Debris_Wrapper.prefab) | Prop | 40 | — | 1 | 1 | 0 | 0,62 × 0,17 × 0,43 | Accepted Internally |
| [Pier Corner](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Pier_Corner.prefab) | Deck | 1.512 | — | 1 | 1 | 2 | 3,97 × 1,36 × 2,46 | Accepted Internally |
| [Pier End](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Pier_End.prefab) | Deck | 980 | — | 1 | 1 | 1 | 2,85 × 1,81 × 2,25 | Accepted Internally |
| [Pier Straight](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Pier_Straight.prefab) | Deck | 812 | — | 1 | 1 | 1 | 2,46 × 1,29 × 2,58 | Accepted Internally |
| [River Bench](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_River_Bench.prefab) | Rock | 424 | 132 | 1 | 1 | 1 | 3,98 × 0,91 × 1,80 | Accepted Internally |
| [River Cairn](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_River_Cairn.prefab) | Rock | 324 | 92 | 1 | 1 | 1 | 2,37 × 1,88 × 2,15 | Accepted Internally |
| [River Split](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_River_Split.prefab) | Rock | 318 | 88 | 1 | 1 | 1 | 3,26 × 1,35 × 2,00 | Accepted Internally |
| [Shore Round](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Shore_Round.prefab) | Rock | 318 | 88 | 1 | 1 | 1 | 2,31 × 1,02 × 2,20 | Accepted Internally |
| [Shore Slab](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Shore_Slab.prefab) | Rock | 318 | 88 | 1 | 1 | 1 | 4,30 × 0,77 × 1,69 | Accepted Internally |
| [Shore Stack](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Shore_Stack.prefab) | Rock | 318 | 88 | 1 | 1 | 1 | 2,72 × 1,90 × 2,32 | Accepted Internally |
| [TidalBank](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_TidalBank.prefab) | Tidal | 1.590 | — | 1 | 1 | 0 | 4,54 × 0,32 × 2,86 | Accepted Internally |
| [Titian Bend](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Titian_Bend.prefab) | Deck | 1.568 | — | 1 | 1 | 3 | 3,12 × 2,03 × 1,94 | Accepted Internally |
| [Titian Straight](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Titian_Straight.prefab) | Deck | 1.008 | — | 1 | 1 | 3 | 1,94 × 2,03 × 2,16 | Accepted Internally |
| [Titian Transition](C:/gamedev/ReTropica/Assets/Prefabs/Coastal/Phase-6C/RT_Coast_Titian_Transition.prefab) | Deck | 1.036 | — | 1 | 1 | 3 | 1,94 × 2,03 × 2,23 | Accepted Internally |

**Needs Revision** · 0 saat handover.

**Deferred** · Bakau muda, modul tebing, tanaman pesisir, jaring nelayan, tali dan pelampung sebagai properti mandiri, kerang, serta bintang laut. Twine dalam set P0 adalah sampah restorasi.

## Impor dan inspeksi mesh

- Blender dan Unity cocok untuk triangle count dan bounds 50 mesh. Semua mesh memiliki UV0 dan normal. Pemeriksaan source tidak menemukan face degenerate atau edge dengan lebih dari dua face. Source memakai skala objek satuan dan orientasi FBX ke sumbu Unity. Atlas bersama memakai material model opaque. Tajuk URP dirender dua sisi.
- Enam FBX pilot berubah byte saat reimport. GUID, local mesh ID, bytes prefab, dan metadata yang dibandingkan tetap stabil. Prefab mempunyai material dan collider sesuai kategori. Rock memakai volume rendah, bakau hanya pada batang, papan modular memiliki collider permukaan, dan sampah kecil tidak memblokir movement.
- Sebelas prefab memakai LOD1. Uji Game View dengan bias 2 melihat Bakau Arches memilih LOD0 pada 14,10 m dan LOD1 pada 68,00 m. Render LOD1 dan debris tidak menjadi shadow caster.
- [Inspeksi Blender dan Unity per mesh](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Blender_Unity_Coastal_Inspection.json).

## Baseline material air

Shader Coastal Surface memakai pass UniversalForward opaque, animasi riak, warna air dangkal dan dalam, dan vertex color untuk kendali tepian. Shallow dan Ocean berbagi palet dan pengaturan gelombang. Vertex color memungkinkan peralihan dari dermaga ke laut tanpa garis warna tajam.

| Material | Depth Bias | Vertex Blend | Wave Strength | Pemakaian |
| --- | ---: | ---: | ---: | --- |
| RT_Water_River | 0,38 | 0,18 | 0,33 | Sungai dan aliran di bawah jembatan. |
| RT_Water_Shallow | 0,24 | 1,00 | 0,55 | Tepi pantai dan teluk perahu. |
| RT_Water_Ocean | 0,57 | 1,00 | 0,55 | Bentang laut terbuka. |
| RT_Water_Tidal | 0,46 | 0,14 | 0,23 | Kanal pasang di bakau. |

## Pengujian lintasan dan restorasi

Pemain berjalan 40,12 m melalui sepuluh waypoint dengan status grounded. Titian dapat dilalui. Collider batu menghentikan gerak, dengan clearance 0,314 m. Permukaan air tidak memiliki collider dan raycast di bentang terbuka tidak mendapat pijakan.

Playthrough scene integrasi memakai input keyboard dan gamepad dari spawn. Durasi rekaman simulasi hingga completion 165,132 detik pada timeScale 2. Dua warga tiba, bekerja, dan pulang pada setiap target. Timer dimulai sesudah tiba di worksite.

| Target | Kerja menurut data | Perjalanan teramati | Kerja teramati | Pulang teramati | Milestone | Scan ulang |
| --- | ---: | ---: | ---: | ---: | --- | --- |
| bridge-03 | 20 dtk | 6,324 dtk | 20,174 dtk | 6,217 dtk | 25%, 50%, 75% | Healthy · 0 dtk · Repair tersembunyi |
| culvert-04 | 10 dtk | 15,058 dtk | 10,414 dtk | 15,441 dtk | 25%, 50%, 75% | Healthy · 0 dtk · Repair tersembunyi |
| mangrove-05 | 30 dtk | 20,306 dtk | 30,049 dtk | 18,855 dtk | 25%, 50%, 75% | Healthy · 0 dtk · Repair tersembunyi |

- **bridge-03** · Input maju tertahan pada z = −1,835 m sebelum restorasi. Pada pengujian rollback seorang pekerja dinonaktifkan setelah 50%. Kondisi kembali Damaged, milestone dan ledger kembali 0, dan pembatas masih tertutup. Percobaan ulang berhasil setelah pekerja diaktifkan. Jembatan terbuka setelah commit.
- **culvert-04** · Scan dari 5,25 m terhalang oleh Signal Obstruction Boulder. Scan dari posisi alternatif pada jarak 2,86 m berhasil. Endapan dan ranting berkurang, riak kembali terbaca, dan gate inspeksi terbuka setelah commit.
- **mangrove-05** · Warga mencapai alur melalui akses yang sudah dibuka. Sampah berkurang dalam tiga milestone sementara bakau yang ada dipertahankan. Panel completion menunjukkan 3/3. Scan ulang dilakukan setelah panel ditutup.

## Performa 1080p

Windows Editor, Ryzen 5 5600H dan Radeon dengan Direct3D 11. Setiap rangkaian mengukur 100 frame sesudah 32 frame warm-up. Kamera 34°, shadow distance 50 m, dan SRP Batcher aktif. Draw calls, triangles, dan SetPass merupakan rerata. Stress test 50 berisi 4 struktur dan 46 vegetasi/batu, 100 berisi 8 dan 92, serta 250 berisi 11 dan 239.

| Skenario | FPS | Frame ms | P95 ms | CPU ms | GPU ms | Draw calls | Triangles | SetPass |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Showcase | 65,1 | 15,352 | 18,857 | 15,354 | 13,875 | 346 | 623.902 | 30 |
| Showcase · air datar URP Unlit | 56,4 | 17,720 | 21,470 | 17,704 | 15,476 | 349 | 627.738 | 33 |
| 50 instance | 78,3 | 12,780 | 15,290 | 12,770 | 11,480 | 192 | 308.840 | 22 |
| 100 instance | 66,4 | 15,055 | 17,917 | 15,021 | 13,331 | 356 | 543.122 | 22 |
| 250 instance | 45,1 | 22,175 | 27,286 | 22,092 | 20,920 | 883 | 1.474.720 | 23 |

Kontrol air datar memakai kamera, posisi, dan mesh yang sama. Draw, triangles, dan SetPass teramati berbeda. Selisih frame time mencakup seluruh frame. Biaya shader air, pixel overdraw, dan dampak GPU instancing belum diisolasi. Material model mengaktifkan opsi instancing dan pembuktian pengelompokan draw call masih memerlukan Frame Debugger. Air memakai opaque rendering.

Rerata Showcase 65,1 FPS disertai p95 18,86 ms. Pada 250 instance, jumlah draw meningkat ke 883 dan p95 mencapai 27,29 ms. Sebelum menetapkan target map final, ukur build standalone dan uji culling di tikungan sungai, jarak bayangan, batas transisi LOD, serta material bersama menggunakan rute yang sama.

## Regresi, Console, dan integritas

Satu rangkaian selesai dalam 389,15 detik. 79/79 Play Mode Tests lulus, 0 gagal, 0 dilewati. Nama tes cocok dengan suite Phase 6B. Callback isolasi input Phase 6A dipertahankan. Job Unity `d05389fd130c4c5281a2ec24feb9d2d2`.

Pemeriksaan akhir Unity Console mencatat 0 entri error atau warning. 

SHA-256 cocok untuk 1,394 file awal di Assets, ArtSource/Blender, Packages, dan ProjectSettings. Source dan scene fase sebelumnya tetap utuh. Proyek memakai dependensi dan konfigurasi MCP yang sama. Phase 6D menunggu persetujuan pengguna.

## Bukti dan alat

- [30 render asli EEVEE dan 39 tangkapan asli Game View](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C). Render menampilkan beberapa sudut dan wireframe. Tiga sequence Game View menampilkan Damaged, 25%, 50%, 75%, Restored, dan Healthy.
- [GIF eksplorasi](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Unity_Coastal_Exploration.gif) · [GIF restorasi](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Unity_Coastal_Restoration.gif).
- [XML regresi dengan 79 hasil tes](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Unity_PlayMode_Regression.xml) · [Transkrip validasi dan daftar file baru](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Coastal_Validation_Transcript.txt).
- [Skrip bukti Showcase](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Unity_Showcase_Validation.cs.txt) · [Skrip bukti integrasi restorasi](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6C/Unity_Restoration_Validation.cs.txt). Skrip dipakai oleh editor saat validasi dan disimpan sebagai dokumentasi.
- Skills yang dipakai meliputi unity-mcp-orchestrator, retropica-art-direction, blender-game-asset-modeling, tropical-environment-design, blender-unity-pipeline, unity-gameplay-architecture, dan pdf.
- Blender MCP memanggil get_addon_status dan execute_blender_code untuk produksi, render, save, dan FBX. Unity MCP memanggil manage_editor, manage_scene, execute_code, read_console, run_tests, dan get_test_job. Bukti dari Unity berasal dari editor yang membuka proyek ReTropica.
