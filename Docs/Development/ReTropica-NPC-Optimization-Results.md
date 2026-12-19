# ReTropica · Hasil optimasi karakter Phase 6E

Pengujian Editor Windows 1920 × 1080 pada courtyard Character Animation Showcase. Kamera 34°, pitch 47°, yaw 32°, jarak 18,5 m, serta pencahayaan tetap di setiap perbandingan A–F. Setiap skenario mengukur 100 frame setelah 32 frame warm-up. G berasal dari scene integrasi restorasi dengan dua pekerja dan kamera gameplay.

| Skenario | FPS | P95 ms | CPU ms | GPU ms | Draw | SetPass | Render tris | Tulang | Skinned | Mat. | Skin ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| A · Lingkungan | 91,88 | 12,953 | 10,881 | 9,835 | 298 | 25 | 406.198 | 0 | 0 | 0 | — |
| B · Sebelas statis | 84,13 | 13,178 | 11,848 | 10,839 | 463 | 25 | 620.988 | 0 | 0 | 1 | — |
| B · Skin tanpa Animator | 72,56 | 18,318 | 13,741 | 12,625 | 465 | 25 | 622.300 | 299 | 33 | 1 | 0,183 |
| C · Sebelas idle | 80,08 | 14,397 | 12,416 | 11,758 | 465 | 25 | 622.300 | 299 | 33 | 1 | 0,153 |
| D · Sebelas locomotion | 78,18 | 15,687 | 12,750 | 11,917 | 465 | 25 | 622.300 | 299 | 33 | 1 | 0,158 |
| E · Campuran, median tiga ulangan | 79,58 | 14,735 | 12,492 | 11,837 | 477 | 25 | 627.260 | 299 | 33 | 2 | 0,152 |
| E · Bayangan karakter mati, median tiga ulangan | 82,08 | 14,235 | 12,159 | 10,982 | 378 | 25 | 498.386 | 299 | 33 | 2 | 0,165 |
| F · Enam di luar frustum | 85,45 | 13,062 | 11,684 | 10,549 | 387 | 25 | 509.810 | 299 | 33 | 2 | 0,124 |
| G · Dua warga restorasi nyata | 56,28 | 23,060 | 17,797 | 16,530 | 871 | 33 | 759.412 | 81 | 9 | 2 | — |

Pengukuran E pertama mencatat 11,60 FPS, P95 249,173 ms, CPU 86,122 ms, dan GPU 13,312 ms. Pengukuran berikutnya mencatat 76,78 FPS. Penyebab lonjakan CPU awal belum terisolasi. Tiga pengulangan E dan tiga kontrol E tanpa bayangan tersimpan pada transkrip. Tabel membandingkan median.

A–B mengukur penambahan visual karakter statis. B skin-only menambahkan deform renderer dalam bind pose tanpa evaluasi Animator. C menambahkan pose Idle dan Animator. D dan E menunjukkan biaya saat klip aktif. E tanpa bayangan menonaktifkan caster karakter selama pengujian saja. F memindahkan enam karakter keluar frustum untuk menguji CullUpdateTransforms. G menggabungkan render, navigasi, dan gameplay pada scene lain.

Marker MeshSkinning.Update tersedia untuk A–F ketika renderer skinned aktif. Marker Animator dan NavMesh terpisah tidak dikembalikan oleh recorder pada sesi ini. Kontribusi Animator dibaca dari kontrol B–C dengan mempertimbangkan pose yang berubah. Biaya komponen navigation dan gameplay terukur bersama pada G. Draw calls dan triangle render mencakup beberapa pass.

- Maksimal empat pengaruh per vertex, 27–29 tulang per model, atlas bersama, dan tiga renderer skinned per karakter dipertahankan.
- CullUpdateTransforms dan Update When Offscreen nonaktif mengurangi evaluasi visual saat karakter jauh. Timer dan event completion tetap berjalan di luar frustum.
- Bounds skinned diberi padding untuk pose aktif. Kompresi Optimal FBX digunakan dengan pengaturan konservatif. LOD0 tetap utuh. Penurunan LOD dan shadow distance map utama menunggu hasil profiling scene produksi.

Standalone Windows Development · Succeeded · 197.827.064 byte · 0 error, 0 warning. Angka FPS di tabel berasal dari Editor.

Smoke test mencapai inisialisasi assembly dan proses tetap hidup hingga dihentikan setelah pemeriksaan. Log memuat 1 diagnostik D3D12 dan 0 kecocokan pola error startup. [Bukti build](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Windows_Build_Receipt.json) · [Log startup](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Windows_Startup.log).

[Transkrip lengkap](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Animation_Validation.txt)
[Hasil regresi](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_PlayMode_Regression.xml)

