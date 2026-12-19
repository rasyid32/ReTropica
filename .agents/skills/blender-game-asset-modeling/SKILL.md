---
name: blender-game-asset-modeling
description: Buat atau koreksi mesh game-ready ReTropica di Blender MCP, termasuk siluet, modularitas, UV, baking, optimasi, pivot, dan persiapan FBX.
---

# Blender Game Asset Modeling

## Pemicu dan rujukan

Gunakan untuk pekerjaan mesh lingkungan, properti, bangunan, atau mesh karakter sebelum rig. Gunakan Blender MCP dan Blender Python untuk observasi, modeling terarah, dan pengukuran. Arah visual ditangani oleh [retropica-art-direction](../retropica-art-direction/SKILL.md); rig dan klip oleh [blender-rigging-animation](../blender-rigging-animation/SKILL.md); transfer oleh [blender-unity-pipeline](../blender-unity-pipeline/SKILL.md).

Baca [AGENTS.md](../../../AGENTS.md), [Art Direction](../../../Docs/Art/ReTropica-Art-Direction.md), [Visual Standards](../../../Docs/Art/ReTropica-Visual-Standards.md), dan baris yang sesuai dalam [Asset Production List](../../../Docs/Art/ReTropica-Asset-Production-List.md). Untuk aset restorasi, baca kondisinya di Art Direction dan GDD.

## Workflow

1. Identifikasi aset yang tersedia dan spesifikasi fungsi, zona, skala, siluet dari kamera, varian, kondisi restorasi, serta kebutuhan modular.
2. Lakukan shape blocking dengan massa besar. Refine siluet dari depan, sisi, dan sudut gameplay. Gunakan geometri organik, bevel terkontrol, asimetri natural, dan detail selektif di sambungan atau tepi.
3. Buat topologi dan UV sesuai pemakaian. Jaga loop deformasi pada karakter. Gunakan margin dan kepadatan texel sesuai panduan. Atur material sumber. Bake hanya map yang dibutuhkan, lalu periksa seam dan hasil mip.
4. Normalisasi unit, transform, origin, serta pivot. Buat varian yang berbeda bentuk, umur, tekstur, atau ukuran tanpa mengganggu modularitas. Pisahkan bagian yang bertukar kondisi, perlu fade, atau ikut bergerak.
5. Ukur triangles setelah triangulasi per mesh/kondisi tampak. Pakai anggaran Phase 1B sebagai target awal, bukan batas mutlak. Evaluasi LOD bila skala atau jumlah salinan memengaruhi frame. Siapkan pilihan objek dan material FBX untuk handoff.

## Persyaratan dan batas

- Ikuti satu meter sebagai satuan produksi dan cek sambungan varian pada ukuran yang sama. Pertahankan bentuk yang dibutuhkan layer penghalang, collider, atau titik kerja.
- Periksa siluet dan material di viewport sebelum mengoptimasi bagian yang terlihat. Uji normal, non-manifold yang tidak disengaja, overlapping face, UV yang salah, dan jumlah slot material.
- Gunakan Blender MCP untuk karya final buatan sendiri. Meshy, Tripo AI, dan generator 3D eksternal hanya boleh dipakai dengan persetujuan.

## Validasi dan selesai

- [ ] Review visual pada sudut depan, sisi, dan perkiraan kamera gameplay, termasuk aset yang bersebelahan bila modular.
- [ ] Review teknis mencatat ukuran, pivot, transform, triangles, normal, UV, material, dan LOD yang relevan.
- [ ] Source `.blend` dan tekstur siap handoff. Sebutkan varian yang tersedia, status review, dan apakah transfer belum diuji.

Jika sambungan, normal, atau baking gagal, koreksi bagian sumber, kemudian ulangi pemeriksaan yang terdampak. Jika Blender MCP tidak merespons atau scene/file aktif berbeda, catat status dan lanjutkan hanya inspeksi yang dapat dilakukan tanpa mutasi editor.
