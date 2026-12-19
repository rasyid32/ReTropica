# ReTropica — Challenge & Progression

Phase 5 · 26 November 2026

## Mulai dari desa

Buka [Progression_Validation.unity](../../Assets/Scenes/Validation/Progression_Validation.unity) dan masuk Play Mode. Gunakan **WASD** atau tombol panah untuk bergerak, **E** untuk memindai, dan **Repair** untuk mengonfirmasi rekomendasi. Batas scan 6 m, obstruction, NPC, timer, dan perubahan lingkungan memakai sistem fase sebelumnya.

```mermaid
flowchart LR
    Desa["Desa · 0/3<br/>petak bibit dan tepian sehat"] --> Bridge["Jembatan · 20 dtk"]
    Bridge -->|"Jembatan aman · 1/3"| River["Sungai<br/>belokan batu"]
    River --> Culvert["Saluran · 10 dtk"]
    Culvert -->|"Aliran pulih · 2/3"| Coast["Jalur inspeksi dan titian timur terbuka"]
    Coast --> Mangrove["Alur pasang · 30 dtk"]
    Mangrove -->|"Restored + Healthy + ledger · 3/3"| Finish["Penutup vertical slice"]
```

## Hubungan ruang dan akses

| Sambungan | Kondisi awal | Setelah pekerjaan |
| --- | --- | --- |
| Desa ke sungai | Barikade kayu dan tanda **Jembatan ditutup** di atas bagian dek yang aman didatangi. Kedua slot warga dan jalur pulangnya berada di sisi desa, di luar lajur barikade. | Jembatan terbuka setelah hasil kerja diterapkan. Dek penopang dan pagar pulih tetap menopang player dan warga. |
| Sungai ke pesisir | Limpasan dari saluran tersumbat menggenangi celah jalur inspeksi di dekat pematang. Tepian batu dan akar mengapit celah dan berujung pada sungai serta batas utara. | Setelah saluran dibersihkan, jalur inspeksi terbuka dan papan lintasan terlihat. Peralihan ini memberi akses untuk memeriksa mangrove. |
| Titian timur | Barikade dan tanda **Titian ditutup** mencegah pemain memotong rantai dari area desa. | Titian kembali terhubung setelah jembatan dan saluran dipulihkan. Warga dapat memakai rute timur menuju mangrove. |

Dari simpang utara, batu besar menghalangi scan saluran dari cabang dekat sungai. Panel memberikan alasan obstruction dan HUD menyarankan mencari sudut lain. Mundur ke cabang, lalu ikuti belokan mengitari batu menuju sisi bawah saluran. Kedua titik berada di dalam radius 6 m. Pemain menemukannya dengan membaca bentuk batu, saluran, dan jalan.

## State dan verifikasi completion

- `RestorationObjective` menyimpan target, referensi transformasi, dependensi ID, kebutuhan progres, dan petunjuk pada scene. Satu objective dapat mempunyai beberapa prasyarat. Objective yang berbagi prasyarat dapat dibuka bersamaan untuk percabangan selanjutnya.
- `IslandProgression` menyimpan discovery dan snapshot progres per sesi. `WorkCompleted` memicu pemeriksaan bahwa ledger merujuk sasaran yang sama, visual sudah `Restored`, dan `EnvironmentalCondition` runtime sudah `Healthy`. Ketiga syarat dipakai untuk menghitung kemenangan dan membuka akses.
- `AreaAccessGate` menghubungkan daftar prasyarat dengan visual, collider dan `NavMeshObstacle`. Pembukaan hanya melepas pembatas vertikal atau timbunan sementara. Pijakan utama dan ruang kerja warga selalu tersedia. Carving memakai NavMesh yang dibawa dari Phase 4C dan berlaku pada scene Phase 5. Pembukaan gate tidak membutuhkan bake baru.
- `IRestorationObjectiveGate` adalah opsi tambahan pada `RestorationCoordinator`. Scan sah ke sasaran yang masih terkunci memberi alasan akses, dan receiver menolak request langsung untuk sasaran yang sama. Sistem ini memakai satu lifecycle, timer, dan ledger yang sudah ada.
- `IslandProgressView` menampilkan jumlah lokasi wajib, indikator progress, serta satu petunjuk aktif di kanan atas. Panel diagnosis tetap di kanan bawah dan banner warga di kiri atas. `IslandCompletionView` membuka penutup satu kali. **Jelajahi Kembali** mengembalikan kontrol pada pulau yang sudah dipulihkan. **Main Ulang** memuat ulang scene dengan spawn, sasaran, pembatas dan discovery awal.

Scene validasi dapat dimuat ulang melalui Play Mode Editor. Saat dimasukkan ke build Windows, pemuatan ulang memakai build index scene. Profil build dan save system berada di fase selanjutnya.

## File dan rujukan

- [Scene validasi](../../Assets/Scenes/Validation/Progression_Validation.unity) memuat konfigurasi objektif, pembatas, celah pematang, HUD, dan penutup.
- [Runtime progression](../../Assets/Scripts/Progression/IslandProgression.cs), [objective](../../Assets/Scripts/Progression/RestorationObjective.cs), [gate](../../Assets/Scripts/Progression/AreaAccessGate.cs), [HUD](../../Assets/Scripts/Progression/IslandProgressView.cs), dan [penutup](../../Assets/Scripts/Progression/IslandCompletionView.cs).
- [Kontrak objective gate](../../Assets/Scripts/Restoration/IRestorationObjectiveGate.cs) dan integrasi opsional pada [RestorationCoordinator](../../Assets/Scripts/Restoration/RestorationCoordinator.cs).
- [Suite Play Mode progression](../../Assets/Tests/PlayMode/Progression/ProgressionValidationPlayModeTests.cs).

Unity MCP 3.4.11 merespons dari editor ReTropica Unity 6000.3.29f1 melalui endpoint lokal yang sudah terpasang. Konektor desktop gagal handshake, sehingga sesi memakai klien HTTP langsung ke endpoint yang sama. Skill yang digunakan mencakup `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `tropical-environment-design`, dan `pdf`. Perakitan greybox memakai aset dan material Unity yang sudah ada.

## Hasil pengujian

**79/79 tes Play Mode lulus** dalam 376,67 detik. Seluruh 76 regresi Phase 4C terdaftar di hasil XML. Tes baru memeriksa collider dan carving pada tiga pembatas, percobaan scan dan Repair sebelum prasyarat, transisi progress, callback duplikat, kegagalan dan retry, penutup, serta Main Ulang. Setelah fokus pemindai disembunyikan saat penutup tampil, ketiga tes progression kembali lulus. Unity Console akhir mencatat 0 error dan 0 warning.

Pemeriksaan visual 1080p menunjukkan HUD terpisah dari banner dan panel scan ketika aktif. Pemeriksaan Game View 720p juga membandingkan batas ketiganya di layar. Area HUD dan panel terbukti tidak tumpang-tindih. Angka koordinat ada di transkrip.

## Playthrough otomatis pada 1×

Dari spawn sampai penutup, rute otomatis memakai **138,36 detik** waktu permainan melalui Input System. Input berjalan mencapai waypoint, membidik, memindai, dan mengonfirmasi Repair. Pemain dan warga mencapai lokasi melalui lintasan runtime.

| Aktivitas pemain | Detik |
| --- | ---: |
| Berjalan dan eksplorasi | 42,41 |
| Inspeksi dan interaksi | 7,66 |
| Menunggu tanpa berjalan | 88,29 |

| Lokasi | Perjalanan | Kerja | Kepulangan |
| --- | ---: | ---: | ---: |
| Jembatan desa | 6,15 dtk | 20,10 dtk | 5,87 dtk |
| Saluran air | 15,71 dtk | 10,00 dtk | 13,80 dtk |
| Alur pasang mangrove | 19,59 dtk | 30,04 dtk | 18,93 dtk |

Pekerjaan berakhir pada frame pertama setelah timer mencapai durasinya. Angka perjalanan dan kepulangan mengukur tugas warga, yang dapat berimpit dengan aktivitas pemain. Kepulangan terakhir diverifikasi sesudah penutup. Scan pertama saluran mengenai batu pada 5,27 m. Posisi alternatif memberi bacaan pada 2,89 m. Petak bibit dan tepian sungai dipindai sebagai Healthy selama rute.

Rute otomatis mencapai tujuan dalam sekitar 2,3 menit. Baseline GDD 6–10 menit mencakup permainan manusia, termasuk orientasi dan percobaan. Bagian paling lama tanpa gerak pada rute ini terjadi saat tim menuju dan membersihkan mangrove. Dalam playtest Phase 7, bandingkan pilihan rute pendek saat menunggu serta keberangkatan dari titik aktivitas warga yang tersebar. Waktu kerja 10, 20, dan 30 detik tetap. Bukti ini berasal dari otomasi. Kenyamanan pemain dan durasi demo manusia masih perlu diuji.

## Bukti asli dan audit

- [0/3 dari spawn](Evidence/Phase5/Unity_01_Spawn_0of3.png)
- [Jembatan tertutup](Evidence/Phase5/Unity_02_Damaged_Bridge_Closed.png)
- [Warga memperbaiki jembatan](Evidence/Phase5/Unity_03_Bridge_Work.png)
- [Jembatan terbuka · 1/3](Evidence/Phase5/Unity_04_Bridge_Open_1of3.png)
- [Scan terhalang batu](Evidence/Phase5/Unity_05_Culvert_Blocked.png)
- [Scan dari belokan alternatif](Evidence/Phase5/Unity_06_Culvert_Alternate_Scan.png)
- [Saluran pulih · 2/3](Evidence/Phase5/Unity_07_Culvert_Restored_2of3.png)
- [Jalur inspeksi terbuka](Evidence/Phase5/Unity_08_Inspection_Route_Open.png)
- [Warga membersihkan mangrove](Evidence/Phase5/Unity_09_Mangrove_Work.png)
- [Mangrove pulih · 3/3](Evidence/Phase5/Unity_10_Mangrove_Restored_3of3.png)
- [Scan ulang setelah penutup](Evidence/Phase5/Unity_11_Mangrove_Rescan.png)
- [Penutup permainan](Evidence/Phase5/Unity_12_Completion.png)
- [Tata letak HUD 720p](Evidence/Phase5/Unity_13_HUD_720p.png)

- [GIF Game View](Evidence/Phase5/Unity_Progression_Playthrough.gif) berdurasi 15,20 detik dengan cuplikan kerja dan akses dari playthrough serta tangkapan penutup dari tes ulang.
- [Transkrip tes, playthrough, tata letak dan file](Evidence/Phase5/Unity_PlayMode_and_Playthrough.txt).
- [Laporan PDF Phase 5](ReTropica-Laporan-Phase-5.pdf).

Audit SHA-256 mencocokkan 1170 dari 1171 file lama. Integrasi opsional pada `RestorationCoordinator.cs` adalah perubahan source yang sudah ada. Scene, prefab, aset, test, package, dan konfigurasi dari fase sebelumnya cocok dengan baseline.
