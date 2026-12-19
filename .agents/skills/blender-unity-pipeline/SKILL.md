---
name: blender-unity-pipeline
description: Jalankan handoff aset ReTropica dari kebutuhan di Unity dan source Blender ke FBX, prefab URP, reimport yang stabil, dan bukti visual dalam game.
---

# Blender–Unity Pipeline

## Pemicu dan rujukan

Gunakan saat tugas melintasi Unity MCP dan Blender MCP, mengimpor FBX, membuat prefab dari aset Blender, atau memperbaiki reimport. Untuk operasi Unity umum gunakan `unity-mcp-orchestrator` bila tersedia. Gunakan skill modeling atau rigging untuk memperbaiki sumber yang relevan.

Baca [AGENTS.md](../../../AGENTS.md), [Visual Standards](../../../Docs/Art/ReTropica-Visual-Standards.md), [Asset Production List](../../../Docs/Art/ReTropica-Asset-Production-List.md), [Camera Reference Analysis](../../../Docs/Art/ReTropica-Camera-Reference-Analysis.md), dan [Agent Workflow](../../../Docs/Development/ReTropica-Agent-Workflow.md). Untuk perubahan akses atau collider kondisi, cek juga GDD.

## Workflow

1. Di Unity MCP, pastikan instance ReTropica aktif. Catat kebutuhan, cari aset yang sudah ada, dan tentukan spesifikasi serta ID atau path aset yang akan dipakai. Tetapkan fungsi, skala, pivot, material, kondisi, serta kebutuhan collider/LOD.
2. Di Blender MCP, buat atau revisi aset yang diperlukan. Periksa visual, topology, UV, material, pivot, dan scale. Simpan source `.blend` beserta rujukan tekstur di luar `Assets`. Ekspor objek pilihan sebagai FBX sesuai baseline Phase 1B.
3. Kembali ke Unity MCP. Impor FBX, periksa scale dan orientation, dan petakan material URP. Buat atau update prefab, collider, dan LOD bila dibutuhkan. Pada scope scene yang disetujui, tempatkan instance pada scene target.
4. Periksa Game View: siluet, ukuran, sambungan, marker, dan bentuk kondisi rusak/pulih jika relevan. Untuk aset beranimasi cek Avatar, root, klip, dan Animator. Simpan bukti yang sesuai tugas.
5. Jika perlu revisi, kembali ke source Blender. Reimport aset pada path yang sama dengan mempertahankan `.meta` dan nama sub-object/klip yang dipakai. Verifikasi GUID, binding, dan prefab/scene yang bergantung padanya sesudah reimport. Dokumentasikan source, FBX, prefab, varian, dan hasil.

## Persyaratan dan batas

- Gunakan FBX sebagai format transfer awal. Ikuti skala unit dan verifikasi arah sumbu dengan satu sampel sebelum mengulang pada kit atau rig. Jaga material sumber dan material runtime sebagai bagian yang bisa diverifikasi terpisah.
- Simpan file sementara, source Blender, dan cadangan di luar `Assets`. Pertahankan path serta referensi prefab pengguna. Lakukan migrasi yang disetujui jika pergantian hierarki atau klip memerlukan remapping.
- Phase 1C menyiapkan instruksi. Bukti transfer berhasil memerlukan uji nyata yang dijadwalkan pada Phase 1D.

## Validasi dan selesai

- [ ] Kedua editor merespons dan aset yang diproses dapat ditelusuri dari source file hingga prefab.
- [ ] Skala, sumbu, material, collider, dan LOD atau Avatar yang relevan sudah dicek di Unity.
- [ ] Prefab dan referensi yang berubah dicek setelah reimport. Hasil dilihat dari kamera gameplay ketika penempatan termasuk dalam scope.
- [ ] Status inspeksi, ekspor, impor, prefab, dan review Game View dicatat sesuai bukti yang ada.

Jika tool menunjukkan timeout atau editor yang salah, verifikasi koneksi baca-saja dan periksa apakah file sudah ditulis atau terimpor sebelum mengulang. Pada kegagalan referensi, pertahankan prefab yang masih berfungsi dan isolasi perubahan melalui sampel. Laporkan hambatan beserta editor, tool, dan tindakan pemulihan yang dibutuhkan.
