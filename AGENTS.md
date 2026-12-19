# AGENTS.md - ReTropica

## Identitas

ReTropica adalah **2.5D Cozy Adventure / Environmental Puzzle / Exploration / Community Restoration** single-player untuk Windows PC. Visualnya pulau tropis cozy dengan aset handcrafted stylized 3D dan kamera fixed-angle 2.5D. Teknologi produksi adalah Unity 6.3 LTS, URP, C#, Input System, AI Navigation, Unity MCP, Blender 5.3, Blender Python, dan Blender MCP.

- **IT RUSH 2026 · Game Jam** — “Only one mechanics in a tropical”
- **Tema utama** — “AI Teknologi untuk Penguatan Masyarakat serta Keberlanjutan Pesisir dan Hutan Tropis”
- **Satu core mechanic** — AI Restoration Scan

## Sumber keputusan

Baca [GDD](Docs/Design/ReTropica-GDD.md) sebelum mengubah perilaku permainan. Untuk pekerjaan visual, baca rujukan Phase 1B sesuai tugas.

| Tugas | Sumber utama |
| --- | --- |
| Logika permainan, kontrol, progres | [GDD](Docs/Design/ReTropica-GDD.md) |
| Gaya, lingkungan, karakter, scanner, UI | [Art Direction](Docs/Art/ReTropica-Art-Direction.md) |
| Framing, follow, proyeksi, oklusi | [Camera Reference Analysis](Docs/Art/ReTropica-Camera-Reference-Analysis.md) |
| Material, skala, aset, FBX, QA | [Visual Standards](Docs/Art/ReTropica-Visual-Standards.md) |
| Cakupan dan prioritas aset | [Asset Production List](Docs/Art/ReTropica-Asset-Production-List.md) |

Instruksi pengguna terbaru menentukan fase dan status persetujuan. Perlakukan nilai Proposed yang disetujui sebagai baseline uji dan pertahankan TBD sebagai keputusan terbuka. Jika sumber bertentangan, sebutkan kedua rujukan dan dampaknya. Tahan hanya bagian yang bergantung pada keputusan itu.

## Aturan gameplay

- Movement adalah kontrol dasar eksplorasi. Scan memeriksa satu sasaran melalui radius dan penghalang. Repair mengonfirmasi rekomendasi hasil scan.
- Warga menuju lokasi dan bergotong royong secara otomatis. Pemain dapat terus menjelajah. Saat pekerjaan selesai, sinkronkan tampilan, status scan, collider, dan perubahan akses yang relevan.
- **Healthy** menampilkan kondisi aman tanpa Repair. **Light Damage 10 detik**, **Medium Damage 20 detik**, **Severe Damage 30 detik**. Mulai timer saat warga mulai bekerja di lokasi. Pisahkan status perjalanan dari hitung mundur kerja.
- Gunakan klasifikasi berbasis aturan pada prototipe. Machine learning dan layanan AI eksternal memerlukan persetujuan terpisah.
- Jangan menambah inventory, resource gathering, crafting, combat, persyaratan material, building, survival, pengelolaan NPC manual, repair minigames, multiplayer, atau core mechanic lain.
- Vertical slice awal adalah desa–sungai–mangrove. Radius scan 6 m, WASD, E, Repair, dua NPC, dan demo 6–10 menit adalah baseline playtest. Buka cakupan wilayah lain sesuai fase dan waktu produksi yang disetujui.

## Aturan visual

- Gunakan referensi gambar pengguna untuk kamera, framing, komposisi, dan kualitas bentuk aset. Ikuti bahasa bentuk tropis yang organik dan membulat, palet Phase 1B, vegetasi berlapis, variasi natural, dan pencahayaan hangat.
- Nilai kamera Phase 1B adalah baseline untuk Phase 2B. Verifikasi siluet, arah jalur, fokus scan, aktivitas warga, dan hasil restorasi dari kamera gameplay.
- Bentuk dan penempatan aset harus menjelaskan fungsi, lokasi, atau habitat. Hindari siluet dan komposisi repetitif, dekorasi acak, material plastik, neon, bloom atau dekorasi UI berlebihan, serta aset fantasi atau hasil prosedural yang generik. Pinus bukan vegetasi dominan.
- Primitive geometry boleh untuk greybox dan gameplay prototyping. Gunakan aset buatan khusus dari Blender MCP untuk visual final jika dapat memberi kualitas lebih baik. Bentuk collider sederhana tetap sesuai bila cocok dengan fungsi.

## MCP dan skill

- **Unity MCP** menangani gameplay, scene, player controller, kamera, terrain, level, NPC, UI, VFX, prefab, collider, testing, dan profiling.
- **Blender MCP** menangani modeling, material sumber, UV, topologi, rigging, animasi, optimasi mesh, varian, dan ekspor FBX. Jika aset yang sesuai belum tersedia, tentukan kebutuhan dari Unity lalu gunakan Blender MCP.
- Untuk integrasi, gunakan kedua MCP bergantian dan verifikasi respons editor langsung. Pertahankan source Blender di luar `Assets`. Perlakukan keberhasilan transfer FBX sebagai hal yang perlu dibuktikan melalui uji Phase 1D.
- Pilih skill melalui [Skill Routing Matrix](Docs/Development/ReTropica-Skill-Routing-Matrix.md). Gunakan `unity-mcp-orchestrator` jika tersedia untuk operasi editor umum. Skill repo menyimpan workflow khusus ReTropica. Lihat [Agent Workflow](Docs/Development/ReTropica-Agent-Workflow.md) untuk urutan kerja, bukti, dan penanganan kegagalan.

## Aturan pengembangan

- Kerjakan fase yang sudah disetujui. Pertahankan komponen yang berfungsi dan pilih arsitektur modular yang sederhana serta dapat dirawat.
- Verifikasi perubahan melalui editor yang relevan dan laporkan pemeriksaan yang benar-benar dijalankan. Klaim implementasi, visual final, transfer, atau kelulusan test membutuhkan bukti yang sesuai.
- Minta persetujuan sebelum commit/push Git, mengubah konfigurasi MCP, atau menambah package, dependency, add-on, skill pihak ketiga, atau generator 3D eksternal seperti Meshy dan Tripo AI.
