---
name: unity-gameplay-architecture
description: Kembangkan atau uji movement, kamera, scan, klasifikasi, job warga, timer, UI, dan progres ReTropica di Unity tanpa menambah mekanik utama.
---

# Unity Gameplay Architecture

## Pemicu dan rujukan

Gunakan untuk C#, Input System, collision, kamera 2.5D, AI Restoration Scan, AI Navigation, UI hasil, progres, Edit Mode/Play Mode, atau profiling gameplay. Gunakan `unity-mcp-orchestrator` yang tersedia untuk pemilihan instance, operasi editor, pembacaan Console, dan alat pengujian. Implementasi dimulai setelah fase terkait disetujui.

Baca [AGENTS.md](../../../AGENTS.md), [GDD](../../../Docs/Design/ReTropica-GDD.md), dan [Camera Reference Analysis](../../../Docs/Art/ReTropica-Camera-Reference-Analysis.md) untuk movement/camera. Untuk visual status dan UI, baca [Art Direction](../../../Docs/Art/ReTropica-Art-Direction.md). Untuk bukti implementasi, gunakan [Agent Workflow](../../../Docs/Development/ReTropica-Agent-Workflow.md).

## Workflow

1. Baca mekanik, input, kondisi target, serta hubungan akses yang terdampak. Inspeksi implementasi dan asset Input System yang aktif. Pertahankan komponen yang berfungsi dan uji hubungan sistem di entry point permainan.
2. Saat tugas terkait movement, proyeksikan sumbu kamera tetap ke bidang permainan. Uji collision, lereng, perubahan elevasi, dan follow yang halus. Nilai Phase 1B adalah baseline uji.
3. Untuk scan, pilih satu target melalui fokus, validasi jarak dan penghalang, lalu klasifikasikan kondisi dengan data authored dan aturan deterministik. UI mengikuti state dan menegaskan Healthy, Out of Range, Blocked, atau kondisi target rusak.
4. Saat Repair, validasi ulang sasaran, jangkauan, prasyarat, dan tim yang tersedia sebelum dispatch. Pertahankan satu pekerjaan aktif untuk baseline. Tangani konfirmasi ganda tanpa duplikasi. Pisahkan state menuju lokasi dari state bekerja.
5. Mulai timer dari pekerjaan di lokasi sesuai GDD. Restorasi terus berjalan dari state tugas ketika pemain meninggalkan area. Saat selesai, terapkan perubahan visual, hasil scan, collider, akses, dan progres sekali. UI membaca transisi ini.
6. Rancang tanggung jawab yang jelas antara input, evaluasi scan, status tugas, navigasi, dan presentasi. Gunakan komponen atau data yang sudah ada bila sesuai. Uji logika terisolasi yang perlu determinisme dan uji lintasan nyata di Play Mode.

## Persyaratan dan batas

- Pertahankan AI Restoration Scan sebagai satu-satunya core mechanic. Movement adalah kontrol dasar dan Repair hanya konfirmasi. Jangan hubungkan action template yang membuka combat atau fitur di luar GDD.
- Healthy tanpa Repair. Light **10 detik**, Medium **20 detik**, Severe **30 detik** dari saat kerja dimulai. Pastikan collider akses mengikuti kondisi pulih, sekalipun pemain berada di zona lain.
- Ikuti arsitektur modular yang sederhana. Lindungi perubahan state dari hasil scan kedaluwarsa, callback ganda, atau kegagalan navigasi.

## Validasi dan selesai

- [ ] Edit Mode mencakup evaluasi Healthy, luar radius, penghalang, konfirmasi berulang, dan transisi timer jika logika terkait diubah.
- [ ] Play Mode mencakup tim sibuk, rute NPC gagal atau alternatif, pemain pergi, timer selesai, dan collider serta akses berpindah dengan benar.
- [ ] Untuk perubahan movement atau visual, gunakan kamera gameplay dan periksa Input System, siklus fokus UI, Console, serta profil bila perubahan menyentuh lintasan yang padat.
- [ ] Laporkan scene/branch yang diuji, kasus yang dijalankan, hasil, dan celah yang belum terverifikasi.

Jika rute warga gagal sebelum kerja, ikuti fallback GDD dan pertahankan timer belum berjalan. Bila Console menunjukkan error baru atau editor belum siap, perbaiki atau tunggu kondisi editor yang sesuai, lalu ulangi pengujian yang terdampak. Jika MCP tidak tersedia, nyatakan batas bukti.
