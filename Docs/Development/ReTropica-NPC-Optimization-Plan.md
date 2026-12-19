# ReTropica · Rencana optimasi NPC

Cast Phase 6D terdiri dari empat calon pekerja restorasi, enam calon warga ambient, dan satu penjelajah. Character Showcase mengukur biaya render model statis. Profiling skinning, Animator, AI Navigation, dan aktivitas dijadwalkan di fase terkait. [Produksi karakter](C:/gamedev/ReTropica/Docs/Art/ReTropica-Character-Production.md)

## Phase 6E · Rig dan animasi

- Ukur satu Avatar dewasa dan satu anak. Bandingkan biaya skinning, evaluasi klip, bayangan, dan render karakter dengan beban lingkungan yang sama.
- Mulai dengan empat influence per vertex dan jumlah tulang yang cukup untuk pose. Uji kontak alat dan deformasi sebelum mengurangi budget.
- Uji `CullUpdateTransforms` pada karakter di luar kamera. Periksa state, kontak kaki, dan posisi ketika kembali terlihat. `CullCompletely` untuk warga ambient perlu uji state dan pose.
- Perluas bounds SkinnedMeshRenderer mengikuti pose dan ayunan alat. Aktifkan `Update When Offscreen` bila bukti menunjukkan render keluar terlalu awal.
- Pertimbangkan LOD karakter bila draw call, bayangan, atau GPU terbukti menjadi bottleneck. Pertahankan rambut, topi, dan aksen penjelajah yang terbaca dari atas. Gunakan atlas 1024 bersama yang sudah tersedia.

## Phase 7 · Perilaku dan navigasi

Pekerja tetap menjalankan NavMeshAgent, timer, dan perubahan lingkungan saat di luar pandangan. Lifecycle gameplay mengatur commit target dan akses. Animation event dapat menyelaraskan efek kontak alat.

Warga ambient dapat memakai waypoint lokal atau NavMesh terbatas di desa. Gunakan state singkat untuk berjalan, idle, duduk, serta bermain setelah aktivitas disetujui. Beri jeda yang bervariasi dan jadwal sederhana. Kurangi frekuensi keputusan di kejauhan dan hitung rute saat tujuan berubah atau jalur invalid. Anak tetap di halaman desa dengan clearance dari air dan worksite.

## Alternatif jadwal restorasi

| Pertimbangan | Opsi A · Dua tim berisi dua warga | Opsi B · Dua atau empat warga per pekerjaan |
| --- | --- | --- |
| Ritme | Hingga dua pekerjaan serentak hanya untuk target yang memenuhi progres. | Light dan Medium dikerjakan dua warga, Severe hingga empat. Fokus eksplorasi mengikuti satu pekerjaan. |
| Gotong royong | Aktivitas kecil terlihat di dua lokasi, dengan peluang melewatkan satu momen completion. | Kontribusi empat warga terlihat di satu lokasi Severe. Peran kerja perlu dibedakan secara visual. |
| Jalur dan worksite | Dua rute melintasi jalur sempit serta memakai dua set titik kerja yang harus direservasi terpisah. | Severe memerlukan empat posisi yang dapat dimasuki dan ditinggalkan tanpa saling menghalangi. |
| Ketersediaan | Tim A Worker01–02, tim B Worker03–04. Penugasan otomatis, reservasi atomik, dan prioritas target. | Reservasi atomik sesuai jumlah warga. Severe menunggu empat warga siap dan rute yang valid. |
| Performa | Animasi, rute, dan commit dua pekerjaan dapat aktif dalam jendela sama. | Puncak empat warga terkonsentrasi pada satu worksite sehingga mudah diprofilkan. |
| Lifecycle dan softlock | Menangani rollback tiap tim, prerequisite yang berubah, dan completion bersamaan. | Mempertahankan satu lifecycle, dengan risiko formasi empat orang menghalangi kedatangan. |
| Pemulihan | Lepaskan hanya reservasi job yang gagal. Komit akses setelah target masing-masing selesai. | Pulihkan visual dan lepaskan semua reservasi bila formasi atau rute gagal. Uji retry setelah lokasi aman. |

Uji **Opsi B pada satu worksite Severe** sebagai kandidat Phase 7. Mulai timer setelah seluruh pekerja yang dipesan tiba di posisi kerja. Durasi tetap 10, 20, dan 30 detik. Ukur empat jalur masuk dan keluar. Jika kapasitas lokasi belum memadai, pakai baseline satu tim berisi dua sambil membenahi authoring worksite. Opsi A layak diprototipe jika playtest menunjukkan manfaat nyata dari pekerjaan paralel.

Uji pekerjaan yang berlangsung di luar kamera, kedatangan ulang ke lokasi, kegagalan rute, retry, completion sekali, pembatas progres, dan pergerakan di jalur sempit. Catat FPS, CPU, GPU, p95, draw calls, triangles, SetPass, dan penggunaan memori. Pilih optimasi berdasarkan profiler sebelum mengubah jumlah warga.
