# ReTropica — Exploration Test Environment

Phase 2C · 25 November 2026 · Greybox eksplorasi untuk persetujuan

## Membuka scene

Buka [`Exploration_Validation.unity`](../../Assets/Scenes/Validation/Exploration_Validation.unity) dan masuk Play Mode. Pemain mulai di sisi selatan, menghadap papan **Desa**. Gunakan WASD atau tombol panah. Scene memuat `ReTropicaPlayer.prefab` dan `FixedAngleCameraRig.prefab` sebagai instance prefab. `Camera Follow Anchor` menjadi target rig dan kamera rig juga menjadi acuan arah input.

Rig memakai baseline yang disetujui pada Phase 2B. Perspective FOV 34°, pitch 47°, yaw 32°, roll 0°, jarak 18,5 m, offset maju 0,9 m, damping horizontal 0,25 detik dan vertikal 0,35 detik. Tinggi anchor 0,65 m dari pijakan. Scene ini terpisah dan tidak masuk daftar build.

## Layout dan rute

Area yang bisa dilalui sekitar **51 × 55 m**, dengan mesh keliling yang memberi latar. Ukuran awal 60 × 60 m dipakai sebagai acuan. Batas aktual mengikuti lebar pesisir dan jarak antarpersimpangan yang diperlukan untuk pengujian. Koordinat lokal `Exploration Course` memakai +Z searah pandang horizontal kamera dan +X ke arah pesisir.

1. **Spawn → Desa.** Jalur oker mengarahkan pemain dari rumpun pohon ke bukaan permukiman. Atap genteng dan atap rumbia membedakan bangunan. Cabang barat mengarah ke petak bibit.
2. **Desa → Jembatan utama.** Papan **Jembatan** mengarahkan ke barat laut. Jembatan punya dek yang kontinu dan panel pagar yang tampak rusak. Tepian sehat dapat didatangi lewat spur dari persimpangan selatan.
3. **Jembatan → Saluran dan pematang.** Di pertigaan utara, cabang barat menuju saluran. Batu besar menghalangi satu sudut pendekatan. Jalur bawah batu menyediakan sudut baca kedua, lalu mengitari batu menuju ruang kerja. Jalur naik ke timur lewat **Pematang**, dengan batu besar sebagai landmark.
4. **Pematang → Pesisir dan alur pasang.** Jalur terbuka di antara tajuk menuju pesisir. Siluet akar tunjang greybox menandai area mangrove dan ruang kerja berada di belakang jalur tepi.
5. **Pesisir → Titian timur → Desa.** Jalur alternatif selebar sekitar 2,05 m pada dek menghubungkan kembali dua tepian. Papan **Jalur Tepi** terlihat dari sisi utara dan papan **Pesisir** menandai pilihan dari selatan. Kedua penyeberangan dapat dilalui selama validasi.

[Peta layout beranotasi](Evidence/Phase2C/ReTropica_Exploration_Layout.png) · [Tangkapan atas asli Unity](Evidence/Phase2C/Unity_12_Layout_Top.png)

## Lima calon lokasi scan

Di Hierarchy, buka `Exploration Course/Future Scan Sites`. `Target` menunjukkan titik sasaran usulan. `Approach` menunjukkan titik baca setinggi mata uji. Penanda papan hanya untuk orientasi di greybox.

| Penanda | Lokasi dan fungsi yang diusulkan |
| --- | --- |
| **01 Bibit** | Petak bibit sehat di cabang permukiman. Pendekatan dari sisi timur petak berjarak 2,02 m. |
| **02 Tepian** | Tepian sungai sehat di spur selatan dekat titian timur. Pendekatan berjarak 3,38 m. |
| **03 Jembatan** | Pagar jembatan utama rusak. Pendekatan dari landing selatan sejauh 4,18 m. Footprint kerja 4 × 4 m berada di sisi timur landing. |
| **04 Saluran** | Saluran tersumbat. `Obstructed Approach` berjarak 5,47 m dan terhalang `Signal Obstruction Boulder`. Cabang bawah batu memberi garis pandang sejauh 3,16 m. Footprint kerja 4,5 × 4 m terletak di balik belokan luar. |
| **05 Alur Pasang** | Placeholder kayu hanyut di zona akar tunjang. Pendekatan dari jalur pesisir berjarak 2,84 m, dengan ruang kerja 4 × 4 m pada bukaan barat laut. |

Tiga marker `Future access threshold` menandai urutan yang kelak bisa dipakai untuk Restoration Chain, dari dek jembatan ke jalur tepi saluran lalu ambang pasang. Collider pada fase ini mengikuti tujuan uji eksplorasi. Marker dan footprint merupakan data tata ruang untuk fase berikutnya.

## Komposisi dan collider

Jalur hangat dan karakter beraksen terakota memakai hierarki warna screenshot referensi. Pohon Phase 1D dikelompokkan di sisi jalur, latar pematang, dan bingkai depan. Bukaan desa, landing, dan pesisir memberi kontras dengan koridor yang lebih rapat. Rumah, jembatan, batu, tanaman pesisir, serta saluran dibuat sebagai placeholder bentuk.

Mesh tanah punya collider kontinu. Masing-masing jembatan memakai satu mesh pijakan dengan pendekatan landai dan collider samping. Collider batang berasal dari prefab Phase 1D. Penghalang di badan sungai dan pesisir mengikuti batas gundukan dan dibantu batu sebagai petunjuk tepi. Batas utara, selatan dan barat berada di luar rute. Titik diagnostik kanopi berada di tanah kering sebelah tenggara permukiman.

## Mengulang pengujian

Pada **Unity Test Runner → PlayMode**, pilih `ReTropica.Exploration.PlayModeTests`, `ReTropica.Camera.PlayModeTests`, dan `ReTropica.Player.PlayModeTests`. Tes eksplorasi memuat scene isolasi ini dan memakai input sintetis melalui Input System. Tes jalan mengarahkan analog stick melalui checkpoint. Tes geometri memeriksa jarak 6 m, `Physics.Linecast`, dan volume kosong area kerja sebagai pemeriksaan tata ruang.

## Hasil Unity Play Mode

- **19/19 lulus** dalam 100,78 detik, meliputi sembilan tes Phase 2A, enam tes Phase 2B, dan empat tes Phase 2C.
- **46 kunjungan checkpoint dan 187,8 m** ditempuh dalam satu putaran, termasuk lima pendekatan scan, kedua penyeberangan, dan jalur kembali ke spawn. Elevasi player terukur −0,03 hingga 1,85 m. Perpindahan kamera maksimum 0,0592 m per frame pada timestep 60 Hz. Anchor berada di X 45,3–54,6% dan Y 48,6–63,7% dari atas selama lintasan.
- Uji tahan input memeriksa tepi sungai, pesisir, pagar jembatan, dinding gudang, batang pohon, dan batas selatan. Pada tepian lengkung, player bergeser sejajar collider dan tetap sekitar 1,23 m di sisi darat garis pesisir. Tidak ditemukan softlock pada rute yang diuji.
- Kelima pendekatan berada di dalam 6 m dengan garis pandang bebas. Uji saluran membedakan posisi yang terhalang dan pendekatan alternatif. Ketiga footprint kerja lulus pemeriksaan volume dari collider penghalang.

[Transkrip pengujian, pengukuran, dan pengambilan bukti](Evidence/Phase2C/Unity_PlayMode_Results.txt)

## Bukti visual

- [Permukiman](Evidence/Phase2C/Unity_01_Village_1080p.png) · [Petak bibit](Evidence/Phase2C/Unity_02_Nursery_1080p.png) · [Jembatan utama](Evidence/Phase2C/Unity_03_Main_Bridge_1080p.png)
- [Saluran](Evidence/Phase2C/Unity_04_Culvert_1080p.png) · [Pematang](Evidence/Phase2C/Unity_05_Ridge_1080p.png) · [Mangrove](Evidence/Phase2C/Unity_06_Mangrove_1080p.png) · [Titian timur](Evidence/Phase2C/Unity_07_East_Boardwalk_1080p.png)
- [Permukiman 720p](Evidence/Phase2C/Unity_08_Village_720p.png) · [Mangrove 720p](Evidence/Phase2C/Unity_09_Mangrove_720p.png) · [Probe kanopi](Evidence/Phase2C/Unity_10_Canopy_Probe.png) · [Celah pandang](Evidence/Phase2C/Unity_11_Canopy_Corridor.png)
- [GIF tur eksplorasi dipercepat](Evidence/Phase2C/Unity_Exploration_Tour.gif). Seluruh frame berasal dari Game View 1280 × 720 saat player berjalan menggunakan motor asli.

### Oklusi

Di probe luar rute, kedua ray menuju kepala dan dada mengenai tajuk. Pemain kembali terbaca di celah tanah kering sekitar 2,90 m dari probe. Pada tur kontinu selama 57,82 detik waktu simulasi, 187 sampel memberi **0** kejadian kedua ray tertutup dan **4** kejadian satu ray tertutup. Ini adalah sampel dua titik per pose. Tangkapan Game View melengkapi pemeriksaan siluet. Jalur utama tetap terbaca dengan kanopi opak dan collider utuh.

Keterbacaan 1080p dan 720p dinilai lewat screenshot dan playback. Penemuan rute oleh pemain baru, perilaku di semua cabang bebas, navigasi warga, dan pengujian pada layout final masih terbuka.

## Performa awal Unity Editor

Pengukuran di AMD Ryzen 5 5600H dan AMD Radeon Graphics, Direct3D11. Game View difokuskan. Cap FPS dan VSync dimatikan sementara selama pengukuran. Setiap pandangan statis memakai pemanasan 1,3 detik lalu sekitar 3,5 detik sampel. Counter render mencakup pekerjaan render yang dilaporkan Unity pada sesi Editor ini.

| Lokasi | Resolusi | Sampel | FPS rata-rata | Frame time P95 | Draw call | Triangles |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Permukiman | 1920 × 1080 | 204 | 58,0 | 21,67 ms | 859 | 528.637 |
| Dek jembatan | 1920 × 1080 | 185 | 52,4 | 24,88 ms | 756 | 489.533 |
| Alur pasang | 1920 × 1080 | 226 | 64,3 | 17,80 ms | 567 | 345.455 |
| Alur pasang | 1280 × 720 | 362 | 103,0 | 11,65 ms | 567 | 345.455 |

Sampel performa diambil tanpa pengambilan screenshot atau GIF. Angka ini menjadi baseline mesin uji Editor. Build Windows mandiri dan performa saat lingkungan produksi belum diuji. [API Unity ProfilerRecorder](https://docs.unity.com/en-us/engine/6000.3/script-reference/unity/profiling/profilerrecorder)

## Editor, skill, dan integritas proyek

Unity MCP terverifikasi pada `ReTropica@d58038ec2569f5b0`, versi 6000.3.29f1. Blender MCP terverifikasi lewat pembacaan `bpy` di Blender 5.3.0, scene `Scene`. Unity Console menunjukkan 0 error dan satu warning WebSocket MCP saat audit awal, lalu 0 error dan 0 warning pada pembacaan akhir. Hash 157 file lama dan Git HEAD cocok dengan kondisi awal, termasuk aset serta assertion Phase 2A/2B.

Skill yang digunakan meliputi `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `tropical-environment-design`, `pdf:pdf`, dan `computer-use` untuk fokus Game View. Unity MCP dipakai untuk verifikasi instance, pembangunan scene, `run_tests`, `get_test_job`, `manage_editor`, tangkapan Game View, dan inspeksi Console. Blender MCP dipakai untuk verifikasi editor.

## File Unity baru

- `Assets/Scenes/Validation/Exploration_Validation.unity` dan `Assets/Scenes/Validation/Exploration/ExplorationGreybox.asset` untuk mesh dan tekstur khusus fixture.
- `Assets/Materials/Validation/Exploration/` untuk material placeholder.
- `Assets/Tests/PlayMode/Exploration/` untuk `ExplorationValidationPlayModeTests.cs` dan `ReTropica.Exploration.PlayModeTests.asmdef`.
- Unity membuat metadata `.meta` untuk aset dan folder baru. Prefab player, kamera, dan pohon berasal dari fase terdahulu.
