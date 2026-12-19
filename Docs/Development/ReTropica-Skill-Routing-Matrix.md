# ReTropica - Skill Routing Matrix

**Phase 1C · 25 November 2026.** Mulai dengan [AGENTS.md](../../AGENTS.md). Pilih skill berdasarkan hasil yang diminta dan ulangi pemilihan saat tanggung jawab berpindah. Rincian struktur dan audit ada di [Skill Registry](ReTropica-Skill-Registry.md).

| Pekerjaan | Skill proyek yang relevan | Peran Unity MCP dan Blender MCP |
| --- | --- | --- |
| Pohon tropis atau mangrove | `retropica-art-direction` + `blender-game-asset-modeling` + `tropical-environment-design` | Blender membangun bentuk dan varian. Unity menilai kelompok vegetasi, oklusi, dan route readability saat diintegrasikan. |
| Rumah desa | `retropica-art-direction` + `blender-game-asset-modeling` | Blender membuat kit modular. Gunakan pipeline bila rumah akan diimpor atau ditempatkan di Unity. |
| Karakter NPC | `retropica-art-direction` + `blender-game-asset-modeling` + `blender-rigging-animation` | Blender menyiapkan siluet, mesh, rig, dan klip. Gunakan pipeline untuk Avatar dan Animator di Unity bila termasuk scope. |
| Map pulau atau greybox | `tropical-environment-design` + `retropica-art-direction` + `unity-gameplay-architecture` | Unity menangani layout, collision, kamera, scan, dan jalur warga. Blender menyediakan aset buatan khusus bila diperlukan. |
| Transfer FBX atau reimport | `blender-unity-pipeline` | Periksa Unity → inspeksi/ekspor Blender → impor, prefab, collider, dan Game View Unity. Rute kembali ke modeling atau rig ketika source perlu dibenahi. |
| Scan, konfirmasi, timer, dan akses | `unity-gameplay-architecture` | Unity menangani data, Input System, penghalang, UI, NavMesh, ujian, dan profil. |
| Animasi warga siap dipakai di Unity | `blender-rigging-animation` + `blender-unity-pipeline` | Blender menangani IK/FK, bobot, siklus, kontak, dan bake. Unity menangani Avatar, Animator, binding, dan review runtime. |
| Review visual UI, lighting, atau framing | `retropica-art-direction` | Unity menyediakan bukti Game View. Tambah skill Unity ketika diminta mengubah perilaku atau kamera runtime. |
| Validasi gameplay | `unity-gameplay-architecture` | Unity melakukan Edit Mode, Play Mode, pemeriksaan Console, dan profiling yang sesuai. Tambah pipeline bila validasi khusus FBX/reimport. |

## Pemakaian skill host

`unity-mcp-orchestrator` melengkapi jalur Unity dengan pemeriksaan instance dan resource, pemilihan operasi editor, pemeriksaan Console, testing, dan troubleshooting MCP. Skill proyek menangani pemilihan keputusan berdasarkan GDD/art direction dan kriteria penerimaan. Panggil skill host saat pekerjaan menyentuh editor Unity, termasuk bagian Unity dalam pipeline FBX. Jika tidak tersedia pada sesi lain, baca tool dan resource MCP yang tersedia dan gunakan [Agent Workflow](ReTropica-Agent-Workflow.md) untuk checkpoint ReTropica.

`find-skills` berguna bila ada kesenjangan kemampuan yang benar-benar belum tertangani. `gpt-taste` berfokus pada frontend web dan tidak dipakai sebagai panduan Unity UI ReTropica. Baik rekomendasi plugin maupun penemuan skill tidak memberi izin instalasi.

## Aturan kombinasi

- Untuk penilaian saja, gunakan skill paling dekat dengan keputusan yang dibutuhkan. Pekerjaan Blender modeling, rig, placement, dan transfer mempunyai batas yang berbeda.
- Untuk pekerjaan lintas editor, mulai dari pemilik kebutuhan, lalu masuk ke [pipeline](../../.agents/skills/blender-unity-pipeline/SKILL.md) saat ada handoff. Libatkan skill sumber kembali hanya jika perbaikan diperlukan.
- Konfirmasi fase sebelum melakukan mutasi. Perintah menilai atau menyimulasikan routing tidak berarti otorisasi produksi.

## Skenario simulasi Phase 1C

| Skenario baca-saja | Keputusan |
| --- | --- |
| “Buat varian pohon untuk tepi jalur mangrove.” | Art direction menjaga habitat serta siluet; modeling menangani bentuk; environment menilai konteks. Pipeline baru diperlukan bila ada handoff ke Unity. |
| “Rancang rumah panggung modular.” | Art direction + modeling. Tangani tapak, pivot, dan varian sebelum menentukan impor. |
| “Siapkan karakter warga beraneka siluet.” | Art direction + modeling + rigging. Hasil rig di Blender dan Avatar Unity dicatat terpisah. |
| “Rancang rute desa sampai mangrove dengan penghalang scan.” | Environment + art direction + Unity architecture. Skill host membantu verifikasi editor pada fase yang mengizinkannya. |
| “Buktikan reimport FBX menjaga prefab.” | Pipeline menangani cek source, path, .meta, GUID, serta referensi prefab. Phase 1C berhenti pada instruksi; uji nyata menunggu Phase 1D. |
| “Repair ditekan dua kali saat NPC belum tiba.” | Unity architecture memeriksa duplikasi serta pemisahan dispatch dan kerja. Timer masih berhenti. |
| “Walk warga meluncur setelah dimasukkan ke Animator.” | Rigging mengisolasi siklus dan root; pipeline memeriksa hasil bake/FBX dan Animator. |
| “Saran perbaikan warna dari screenshot saja.” | Art direction mencatat observasi dan menandai nilai yang masih Proposed. Tidak mengubah editor. |
| “Rute gagal setelah pemain pindah area.” | Unity architecture menjaga kegagalan sebelum kerja dapat dipulihkan dan kerja yang sudah dimulai tetap mengikuti status tugas. |

Simulasi memeriksa pilihan skill, pembagian alat, dan batas fase. Skenario di atas merupakan pembacaan aturan dan perbandingan terhadap routing, tanpa menjalankan produksi atau test di editor.
