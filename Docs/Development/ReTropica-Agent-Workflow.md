# ReTropica - Agent Workflow

**Phase 1C · 25 November 2026.** Ikuti [AGENTS.md](../../AGENTS.md) dan [Skill Routing Matrix](ReTropica-Skill-Routing-Matrix.md). Phase 1C menghasilkan instruksi dan dokumentasi. Phase 1D menunggu persetujuan sebelum uji transfer nyata.

## Sebelum bekerja

1. Baca brief terbaru untuk menentukan fase, hasil, file yang boleh berubah, dan kondisi verifikasi. Gunakan GDD untuk gameplay, dokumentasi visual Phase 1B untuk visual, dan jalur kerja pada Routing Matrix untuk tugas lintas disiplin.
2. Inspeksi aset, script, scene, prefab, dan konfigurasi yang sudah ada sesuai tugas. Periksa status Git agar perubahan pengguna dapat dipertahankan. Nyalakan pekerjaan editor hanya bila diperlukan untuk scope yang disetujui.
3. Saat mengandalkan MCP, uji editor yang relevan dengan operasi baca-saja. Untuk Unity, cocokkan nama/root proyek, instance, scene, dan kesiapan editor. Untuk Blender, cocokkan aplikasi, scene/file aktif, dan objek target. Gunakan skill host Unity jika tersedia.
4. Saat sumber berbeda, catat kedua sumber, versi keputusan, dan bagian pekerjaan yang terhambat. Lanjutkan pekerjaan independen dan tunggu keputusan untuk bagian yang berkonflik.

## Eksekusi sesuai tanggung jawab

| Pekerjaan | Alur |
| --- | --- |
| Unity saja | Gunakan Unity MCP untuk gameplay, scene, terrain, kamera, NAV, UI, VFX, prefab, dan collider. Verifikasi operasi dari keadaan aktual editor. Periksa Console dan mode test sesuai lingkup. |
| Blender saja | Gunakan Blender MCP untuk karya 3D, material, rig, animasi, dan inspeksi. Lihat hasil dari sudut gameplay yang relevan. Catat source serta inspeksi yang sudah dilakukan. |
| Handoff Blender–Unity | Inventaris Unity → spesifikasi → Blender, inspeksi, simpan source, FBX → Unity, validasi impor, prefab, Game View → revisi Blender dan reimport bila diperlukan. Rinciannya di [pipeline](../../.agents/skills/blender-unity-pipeline/SKILL.md). |
| Review tanpa mutasi | Ambil bukti baca-saja, periksa dokumentasi dan hasil yang tersedia, lalu labeli mana observasi, inferensi, dan bagian yang belum bisa diuji. |

Desain yang mengandalkan `.blend` menjaga source di luar `Assets`. Unity hanya memuat aset runtime yang diperlukan seperti FBX, tekstur, material, atau prefab. Gunakan ID/path stabil untuk reimport dan cek kembali referensi yang terdampak setelah revisi. Gunakan primitive geometry untuk greybox atau prototyping sesuai AGENTS.md.

## Bukti dan kegagalan

| Klaim | Bukti yang sesuai |
| --- | --- |
| MCP terhubung | Respons baca-saja dari editor target. Tool terdaftar atau lolos discovery belum membuktikan editor merespons. |
| Skill tersedia | Skill file valid dan `skills/list` untuk CWD proyek mengembalikan nama/path dengan status enabled. |
| Routing sesuai | Skenario baca-saja mengacu ke skill yang tepat, pembagian editor jelas, dan scope fase dipertahankan. |
| Gameplay berfungsi | Hasil uji Play Mode atau Edit Mode yang relevan, Console, dan perilaku yang diamati dari entry point permainan. |
| Transfer berhasil | FBX nyata terimpor, ukuran/orientasi diverifikasi, prefab teruji, dan perbandingan Game View sesuai kebutuhan. |
| Visual memenuhi baseline | Hasil Game View pada kamera gameplay menunjukkan siluet, warna, habitat, target, status pekerjaan, dan akses yang sesuai. |

- Saat editor sibuk atau tool timeout, baca kembali state dan periksa efek dari operasi terakhir sebelum mengulang. Hindari menulis duplikat atau mengasumsikan sukses.
- Bila editor tidak merespons, laporkan editor, instance/scene atau endpoint yang relevan, tindakan yang gagal, dan apa yang masih bisa diverifikasi. Perubahan konfigurasi MCP dan dependency membutuhkan persetujuan.
- Sebelum menyelesaikan fase, bandingkan hasil dengan permintaan pengguna. Sebutkan file, bukti yang benar-benar tersedia, hambatan, dan keputusan terbuka. Simpan commit atau push untuk instruksi berikutnya yang secara eksplisit mengizinkannya.
