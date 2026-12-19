# ReTropica - Skill Registry

**Phase 1C · 25 November 2026.** Scope repositori, dengan [AGENTS.md](../../AGENTS.md) sebagai panduan project-wide. Lihat [Routing Matrix](ReTropica-Skill-Routing-Matrix.md) dan [Agent Workflow](ReTropica-Agent-Workflow.md) untuk pemakaian.

## Audit skill yang sudah ada

Audit memeriksa direktori lokal, metadata skill di katalog sesi, dan hasil `skills/list` dari Codex CLI `0.171.0-alpha.13.2` dengan CWD `C:/gamedev/ReTropica`. Setelah penulisan, proses Codex lokal mengembalikan **23 skill aktif**, terdiri dari **6 repo**, **11 user**, dan **6 system**, dengan **0 error loader**. Katalog plugin di sesi ini juga menawarkan skill media, frontend, dan dokumen yang terpisah dari hasil enumerasi proses tersebut. Sebelum Phase 1C tidak ditemukan skill di repositori ReTropica.

| Skill host | Hasil dan keputusan |
| --- | --- |
| `unity-mcp-orchestrator` | **Gunakan kembali.** Menangani operasi Unity umum, resource editor, instance, Console, scene/komponen, visual check, pengujian, dan recovery. Bersinggungan dengan skill Unity dan pipeline hanya pada operasi editor. Skill proyek tidak menggandakan skema tool. |
| `find-skills` | **Tersedia bila dibutuhkan.** Menemukan dan menilai opsi skill eksternal. Audit tidak menemukan kebutuhan untuk mengusulkan instalasi pihak ketiga. |
| `gpt-taste` | **Di luar kebutuhan gameplay.** Berfokus pada frontend web, layout editorial, dan GSAP. Tumpang tindih pada istilah UI, dengan ruang lingkup yang berbeda dari HUD Unity dan art direction ReTropica. |

**Inventaris skill non-repo yang dikembalikan loader.** Selain tiga skill di atas, kelompok user memuat `computer-use:computer-use`, `documents:documents`, `pdf:pdf`, `presentations:Presentations`, `spreadsheets:Spreadsheets`, `spreadsheets:excel-live-control`, `template-creator:template-creator`, dan `visualize:visualize`. Kelompok system memuat `create-statusline`, `imagegen`, `openai-docs`, `review-agent`, `skill-creator`, dan `skill-installer`.

**Pemakaian kategori lain.** `skill-creator`, `openai-docs`, dan `pdf:pdf` mendukung penyusunan serta verifikasi dokumentasi fase ini. Skill computer-use mendukung tugas UI umum saat alat editor langsung tidak memenuhi kebutuhan. Katalog media, frontend, visualisasi, dan dokumen mendukung deliverable masing-masing. Tidak ditemukan dasar untuk mengganti pipeline gameplay, environment, rig, atau FBX ReTropica dengan salah satu skill tersebut.

## Enam skill repositori

| Skill | Batas tanggung jawab | Dibuat | Discovery | Uji implementasi |
| --- | --- | --- | --- | --- |
| [retropica-art-direction](../../.agents/skills/retropica-art-direction/SKILL.md) | Keputusan visual, analisis referensi, dan pemeriksaan kualitas dari kamera gameplay. | Ya | Repo, aktif | Belum |
| [blender-game-asset-modeling](../../.agents/skills/blender-game-asset-modeling/SKILL.md) | Mesh, bentuk, material sumber, UV, baking, optimasi, varian, dan persiapan ekspor. | Ya | Repo, aktif | Belum |
| [blender-rigging-animation](../../.agents/skills/blender-rigging-animation/SKILL.md) | Armature, skinning, klip, reuse rig, deformasi, serta kebutuhan Avatar dan Animator. | Ya | Repo, aktif | Belum |
| [tropical-environment-design](../../.agents/skills/tropical-environment-design/SKILL.md) | Layout, habitat, komposisi, jalur pemain, keterbacaan scan, dan ruang kerja warga. | Ya | Repo, aktif | Belum |
| [unity-gameplay-architecture](../../.agents/skills/unity-gameplay-architecture/SKILL.md) | Desain sistem C#, movement, kamera, scan, job warga, state, progres, test, dan profiling. | Ya | Repo, aktif | Belum |
| [blender-unity-pipeline](../../.agents/skills/blender-unity-pipeline/SKILL.md) | Handoff antar-editor, FBX, material runtime, prefab, collider/LOD, dan reimport. | Ya | Repo, aktif | Belum |

Folder mengikuti `.agents/skills/<nama>/SKILL.md`. Metadata wajibnya `name` dan `description` pada YAML frontmatter. Setiap skill langsung merujuk sumber Phase 1A/1B dan workflow yang relevan. Keenam skill memiliki alur dan kriteria penerimaan berbeda, sehingga tetap dipisah. Panduan operasi Unity umum tetap milik `unity-mcp-orchestrator`. [Dokumentasi Codex tentang lokasi skill](https://learn.chatgpt.com/docs/agent-configuration/build-skills#where-codex-loads-local-skills)

## Validasi dan penggunaan

- **Struktur dan metadata.** Keenam entrypoint lulus `quick_validate.py` dari `skill-creator` dengan parser YAML yang sudah ada di cache lokal. Tidak diperlukan instalasi dependency.
- **Discovery.** Keenam skill mengembalikan path repo dan `enabled: true` melalui `skills/list` dengan `forceReload` pada CWD proyek. Pemeriksaan ini memakai proses Codex lokal baru melalui stdio, tanpa turn model atau panggilan ke Unity/Blender.
- **Pemilihan dalam chat.** Buka proyek `C:/gamedev/ReTropica` dan panggil dengan `$nama-skill` bila ingin eksplisit. Jika picker sesi yang sudah terbuka belum menampilkan skill, buka chat baru pada proyek itu. Restart desktop tidak diperlukan untuk pemeriksaan discovery ini. [Skill discovery di Codex App Server](https://learn.chatgpt.com/docs/app-server#skills)
- **Uji implementasi.** Pemeriksaan struktur, discovery, dan simulasi routing tidak menguji Unity Scene, gameplay, rig, aset, atau transfer nyata. Bukti transfer menjadi bagian Phase 1D setelah disetujui.

## Keselarasan dan catatan

Audit membaca GDD, empat dokumen art, laporan Phase 0/1A/1B, dan screenshot referensi. Tidak ditemukan konflik keputusan yang membutuhkan perubahan desain. Status “menunggu persetujuan” pada laporan historis mencatat kondisi saat laporan dibuat. Brief Phase 1C mengonfirmasi Phase 1B telah disetujui sebagai baseline; parameter kamera final dan TBD tetap terbuka. Keputusan desain sebelumnya dipertahankan dan konfigurasi global tidak diubah.

Jika nanti ada kebutuhan third-party skill yang layak, laporkan repository, sumber, lisensi, fungsi, kompatibilitas, dan risiko sebelum meminta persetujuan. Belum ada kandidat eksternal yang direkomendasikan pada audit ini.
