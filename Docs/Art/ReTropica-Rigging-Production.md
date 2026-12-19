# ReTropica · Produksi rigging Phase 6E

26 November 2026 · Blender 5.3.0 · Unity 6000.3.29f1 URP

Sebelas karakter menggunakan armature masing-masing. Sembilan dewasa memakai penamaan tulang yang sama dan panjang ruas sesuai mesh. Dua anak memakai hierarki yang sama dengan ruas, telapak, dan cadence tersendiri. Empat pilot menjalani koreksi bobot pada tangan, panggul, dan kaki sebelum produksi diperluas.

## Source dan handoff

- [Source Blender rigged](C:/gamedev/ReTropica/ArtSource/Blender/Characters/Phase-6E/ReTropica_Characters_Rigged_6E.blend) · `C:/gamedev/ReTropica/ArtSource/Blender/Characters/Phase-6E/ReTropica_Characters_Rigged_6E.blend` · 2.876.892 byte · disimpan 17:23:38 WIB. SHA-256 `15972a8be885a6f18d30c9b0c29c2c2659f43a89b33db49bf3d6ffa084ca90b1`.
- Proses Blender terpisah membuka scene kerja **ReTropica | Rigged Characters 6E**. Source memuat 11 armature, 27 actions, tiga mesh yang di-skin per karakter, serta atlas 1024 × 1024 packed (78.476 byte). Source Phase 6D cocok dengan baseline SHA-256.
- Collection Phase 6E berasal dari salinan Phase 6D. Semua UV, atlas, material, identitas model, dan 42.958 triangles karakter tetap tersedia. Untuk re-ekspor per karakter, mentranslasikan root armature ke origin menghapus offset lineup. Skin dan socket mengikuti root yang sama.
- [FBX rig](C:/gamedev/ReTropica/Assets/Models/Characters/Phase-6E) · [Prefab animasi](C:/gamedev/ReTropica/Assets/Prefabs/Characters/Phase-6E) · [Asset Animator](C:/gamedev/ReTropica/Assets/AnimatorControllers/Characters/Phase-6E) · [Inspeksi rig dan Avatar](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Unity_Rig_Inspection.json).

## Armature dan skinning

Root menahan origin. Hips, Spine, Chest, Neck, dan Head mengikuti rantai tubuh. Bahu, UpperArm, LowerArm, Hand, serta Thumb membentuk lengan. Thigh, Shin, Foot, dan Toes membentuk tungkai. Socket tangan kanan, tangan kiri, dan punggung ikut struktur, dengan dua tulang ekstra pada kepang Villager01. Blender memakai −Y sebagai depan dan Unity FBX menghadap −Z. Scene gameplay mengaplikasikan rotasi visual tepat sekali.

Bobot diperoleh dari region anatomi, proyeksi posisi terhadap ruas, dan penghalusan dua putaran pada area pertemuan yang relevan. Audit pilot menemukan beberapa vertex tangan terhubung ke pinggul dan vertex sepatu anak mendapat sisi kaki yang salah. Perbaikan mengutamakan region lengan dan mengidentifikasi sisi berdasarkan kelompok geometri. Bobot dinormalisasi dan dipotong ke maksimal empat pengaruh. Rambut kepala ditahan pada Head. Kepang mendapat dua tulang tambahan.

| Karakter | Keluarga | Tulang total | Deform | Mesh | Triangles | Pengaruh maks. | P95 regang tepi terburuk | Status |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Player | Dewasa | 27 | 23 | 3 | 5.174 | 4 | 1,14× | Accepted Internally |
| Worker01 | Dewasa | 27 | 23 | 3 | 3.750 | 4 | 1,17× | Accepted Internally |
| Worker02 | Dewasa | 27 | 23 | 3 | 3.462 | 4 | 1,16× | Accepted Internally |
| Worker03 | Dewasa | 27 | 23 | 3 | 3.446 | 4 | 1,16× | Accepted Internally |
| Worker04 | Dewasa | 27 | 23 | 3 | 3.636 | 4 | 1,16× | Accepted Internally |
| Villager01 | Dewasa | 29 | 25 | 3 | 4.212 | 4 | 1,15× | Accepted Internally |
| Villager02 | Dewasa | 27 | 23 | 3 | 3.810 | 4 | 1,15× | Accepted Internally |
| Villager03 | Dewasa | 27 | 23 | 3 | 3.958 | 4 | 1,16× | Accepted Internally |
| Villager04 | Dewasa | 27 | 23 | 3 | 4.146 | 4 | 1,15× | Accepted Internally |
| Child01 | Anak | 27 | 23 | 3 | 3.520 | 4 | 1,17× | Accepted Internally |
| Child02 | Anak | 27 | 23 | 3 | 3.844 | 4 | 1,21× | Accepted Internally |

P95 diukur pada edge tubuh yang panjang awalnya lebih dari 11 mm dan diambil dari pose ekstrem dengan nilai P95 tertinggi. Edge pendek individual dapat meregang lebih jauh. Pose bahu terangkat, siku tekuk, pergelangan, duduk, membungkuk, jalan, lari, dan lompatan kecil ditinjau bersama render. Untuk map utama, periksa kembali apron, ujung strap, dan kelim terhadap prop dan marker yang dipakai pada lokasi kerja.

## Transfer dan reuse

Seluruh 11 Avatar valid dan Humanoid. Sembilan sampel Unity memakai PlayableGraph untuk mengukur perpindahan tulang dan mengonfirmasi root tetap di tempat. Termasuk Raking pada Worker03, Sit Down pada Villager04, dan Run pada Child02 dari klip model referensi yang berbeda.

Reimport model pilot mempertahankan model GUID, prefab GUID, dan local mesh IDs. Penyempurnaan cadence Walk mengubah sub-asset ID klip FBX meski GUID FBX tetap. Controller kini merujuk 27 aset native .anim hasil ekstraksi. Reimport eksplisit model penjelajah dan FBX Walk mempertahankan GUID serta file ID seluruh aset runtime yang diuji.

[Bukti retarget Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Avatar_Retarget.txt) · [Frame armature Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_All_Armatures.png) · [Hasil pengujian Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Animation_Validation.txt).

