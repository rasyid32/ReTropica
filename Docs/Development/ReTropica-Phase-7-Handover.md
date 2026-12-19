# ReTropica · Handover Phase 7

Gunakan 11 prefab animasi Phase 6E, dengan Worker01–04 sebagai model calon pekerja, Villager01–04 sebagai warga ambient, Child01–02 sebagai pasangan anak, dan penjelajah pada root movement lama. Tempatkan visual dengan orientasi yang disampaikan pada [integrasi Animator](C:/gamedev/ReTropica/Docs/Development/ReTropica-Animator-Integration.md).

| Area | Kebutuhan scene dan navigasi |
| --- | --- |
| Balai dan permukiman | Spawn untuk penjelajah dan empat warga pekerja. Hubungkan home, waypoint harian, dan titik kumpul dengan permukaan NavMesh yang dapat mencapai rute utama. Sediakan ruang agar dua warga dapat lewat tanpa saling mengunci. |
| Rumah, bangku, dan tepi jalan | Empat warga ambient memakai rute pendek dengan titik berdiri, melihat sekitar, dan duduk. Tempatkan marker pendekatan, orientasi kaki, serta ketinggian duduk sesuai mesh bangku. Gunakan klip Sit Down, Sitting Idle, dan Stand Up. |
| Halaman desa | Dua anak berbagi area bermain terlokalisasi dengan dua titik spawn dan jarak aman dari air, gerbang, dek rusak, dan titik kerja. Cek clearance saat berhenti, berbalik, serta melompat kecil. |
| Jembatan | Dua slot kerja dengan jalur datang dan pulang. Arahkan kontak palu ke papan melalui marker yang dapat diuji bersama collision. |
| Saluran | Dua slot dengan posisi garu, titik Secondary_Grip, dan clearance bilah dari kaki. Pertahankan posisi scan alternatif yang mengatasi obstruksi. |
| Mangrove | Sediakan pendekatan yang terbuka setelah progres. Cadangkan ruang untuk empat slot terpisah dalam prototipe Severe apabila opsi empat warga disetujui. Pisahkan rute dari tepi air yang tidak dapat dilalui. |

## Pilihan tim untuk diuji

**Satu pekerjaan dengan dua atau empat warga.** Gunakan dua warga untuk Light dan Medium. Evaluasi empat warga pada satu worksite Severe setelah posisi kerja dan lintasan keluar dapat ditempati tanpa benturan. Reservasi seluruh slot di awal, lalu mulai pekerjaan saat semua anggota yang disyaratkan siap. Jika rute gagal, pulihkan status visual, lepaskan reservasi, dan beri pemain kesempatan mencoba lagi.

**Dua tim berisi dua warga.** Uji setelah playtest menunjukkan manfaat pekerjaan paralel. Atur penugasan otomatis, hindari reservasi ganda di gerbang atau target, dan uji dua commit yang berdekatan. Isolasi rollback tiap job dan pertahankan pemeriksaan prerequisite. Bandingkan CPU, ketersediaan anggota, panjang rute, dan keterbacaan hasil sebelum memilih kebijakan.

Pekerjaan Light, Medium, dan Severe tetap 10, 20, dan 30 detik. Untuk mengisi waktu menunggu, letakkan target Healthy, titik pandang, atau cabang pendek di area yang sudah terbuka. Gunakan pemberitahuan completion yang ada untuk mengembalikan perhatian ke hasil restorasi.

## Kesiapan aplikasi

Pertahankan Animator sebagai presentasi. Uji culling pada warga yang keluar frustum, pekerjaan yang selesai di luar kamera, reentry, alat tetap terpasang, dan collision setelah commit. Profilkan build Windows pada kepadatan map utama sebelum menetapkan target FPS. Uji LOD, jarak bayangan, dan bounds animasi apabila profiler menunjukkan kebutuhan. [Profiling dan batas Phase 6E](C:/gamedev/ReTropica/Docs/Development/ReTropica-NPC-Optimization-Results.md)
