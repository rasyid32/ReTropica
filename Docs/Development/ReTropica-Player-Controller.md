# ReTropica — Player Controller

Phase 2A · Player Controller & Movement · 25 November 2026

## Arsitektur

`CharacterController` menyediakan kapsul, batas kemiringan, langkah, dan collision kinematik. `Rigidbody` cocok untuk karakter yang perlu menerima gaya dan impuls fisika. Eksplorasi ReTropica membutuhkan respons langsung terhadap input dengan jarak pengereman yang bisa dituning. Motor memanggil `CharacterController.Move` sekali per frame dan menerapkan gravitasi sendiri, sesuai kontrak API Unity. [Manual Character Controller](https://docs.unity3d.com/6000.3/Documentation/Manual/class-CharacterController.html) · [API CharacterController.Move](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/CharacterController.Move.html)

| Komponen | Tanggung jawab |
| --- | --- |
| [`PlayerMoveInput.cs`](../../Assets/Scripts/Player/PlayerMoveInput.cs) | Mengambil aksi `Player/Move` dari `Input Action Asset` yang ditetapkan di Inspector, mengaktifkan salinan privat per instance, lalu melepasnya ketika komponen dinonaktifkan. Aset input asli menyediakan WASD dan tombol panah. |
| [`PlayerMovement.cs`](../../Assets/Scripts/Player/PlayerMovement.cs) | Membentuk basis horizontal dari arah kamera, membatasi magnitudo input ke satu, mengatur akselerasi dan deselerasi, lalu menggabungkan gerak horizontal dan gravitasi untuk satu panggilan `Move`. |
| [`PlayerVisualOrientation.cs`](../../Assets/Scripts/Player/PlayerVisualOrientation.cs) | Memutar `Visual Pivot` secara bertahap pada `LateUpdate` menuju arah input terakhir. Kapsul tetap tegak dan rotasi visual berjalan terpisah. |
| `CharacterController` | Satu komponen collision di root untuk kontak dengan tanah, tanjakan, pohon, dan penghalang. |

Scene uji menyetel referensi kamera pada instance player. Saat referensi kosong, prefab memakai kamera bertag `MainCamera`; bila kamera belum tersedia, motor memakai basis `+Z/+X` dunia. Ganti mesh di bawah `Visual Placeholder` dan pertahankan `Visual Pivot` beserta anchor. `Camera Follow Anchor` stabil pada root, sedangkan `Scanner Anchor` ikut arah hadap karakter.

```text
ReTropicaPlayer
├── Camera Follow Anchor  (Y = 0,65 m)
└── Visual Pivot
    ├── Visual Placeholder  (mesh tanpa collider)
    └── Scanner Anchor  (X = 0,27, Y = 0,73, Z = 0,22 m)
```

## Baseline Inspector

| Komponen | Parameter uji |
| --- | --- |
| Motor | Kecepatan 3,5 m/s, akselerasi 24 m/s², deselerasi 32 m/s² |
| Grounding | Gravitasi 24 m/s², batas jatuh 18 m/s, kecepatan tekan ke tanah 3,2 m/s |
| Orientasi | 720°/detik |
| Kapsul | Tinggi 1,45 m, radius 0,28 m, center Y 0,725 m |
| Kontak | Skin width 0,035 m, step offset 0,22 m, slope limit 42°, minimum move distance 0 m |

## Scene uji

Buka [`PlayerMovement_Validation.unity`](../../Assets/Scenes/Validation/PlayerMovement_Validation.unity) dan masuk Play Mode. Mulai dari lingkaran spawn. Gunakan jalur dengan belokan untuk mengecek rotasi dan proyeksi kamera. Ramp 12° mengarah ke landing sekitar 0,98 m. Jalur sempit memiliki celah 1,24 m. Scene memiliki dinding tipis 0,28 m, blok ber-collider, dan dua instance prefab pohon Phase 1D. Kamera uji statis memakai perspektif FOV vertikal 34°, pitch 47°, yaw 32°, dan jarak 18,5 m. Kamera dan penanda berpalet hangat mengacu pada [Art Direction](../Art/ReTropica-Art-Direction.md) serta [Camera Reference Analysis](../Art/ReTropica-Camera-Reference-Analysis.md).

## Menjalankan tes

Pada Unity Test Runner, buka tab **PlayMode**, lalu jalankan `ReTropica.Player.PlayModeTests`. Suite memuat scene uji dan mengirim event keyboard melalui Input System. State perangkat sintetis dan pengaturan waktu dikembalikan saat cleanup. Unity Test Framework menghasilkan XML di direktori persistent-data Editor.

## Hasil dan bukti Play Mode

Sembilan dari sembilan tes lulus di Unity 6000.3.29f1 dalam 23,80 detik. [Output tes Unity](Evidence/Phase2A/Unity_PlayMode_Results.txt)

| Pemeriksaan | Hasil |
| --- | --- |
| Arah kamera dan input | Keempat arah lulus untuk WASD dan tombol panah. Dot product minimum antara perpindahan dan arah yang diharapkan 1,0000. |
| Kecepatan | 3,500 m/s untuk kardinal dan diagonal. |
| Respons dan rotasi | Perpindahan frame pertama 0,0067 m. Rotasi awal pada pembalikan 12°. Jarak berhenti setelah tombol dilepas 0,163 m dan drift idle datar di bawah 0,006 m selama 0,33 detik. |
| Tanjakan dan deteksi tanah | Player mendaki 12°, berhenti di lereng dengan drift terukur 0 m selama 0,45 detik, lalu turun kembali. Kapsul tetap grounded pada sampel lereng dan landing. |
| Collision | Input berkelanjutan berhenti di dinding pada Z lokal −1,335 m dan di batang pohon pada Z lokal 2,645 m. |
| Jalur sempit dan jatuh | Celah 1,24 m berhasil dilalui pada sumbu tengah. Jatuh dari Y 0,85 m dan mendarat grounded pada Y 0,035 m. |
| Variasi frame rate | Timestep simulasi 30/60/120 Hz mempertahankan 3,500 m/s. Pada run terakhir, cap 30/60/120 fps menghasilkan 30,1/59,0/79,6 fps terukur, dengan kecepatan 3,500 m/s pada ketiganya. Run sebelumnya mencapai 120,6 fps pada cap 120 dan menghasilkan 3,500 m/s. |
| Boundary prefab | Satu kapsul dan dua anchor. State `Player/Move` proyek tetap sama saat komponen input instance dimatikan lalu diaktifkan kembali. |

- [Game View 16:9 saat spawn](Evidence/Phase2A/Unity_GameView_Movement.png) dan [frame saat mendaki](Evidence/Phase2A/Unity_GameView_Ramp.png).
- [Inspector instance player](Evidence/Phase2A/Unity_Inspector_Player.png).
- [Rekaman pendek berformat GIF](Evidence/Phase2A/Unity_Movement_PlayMode.gif) dari frame Game View asli, dengan input sintetis A, W dan S. Rekaman memperlihatkan belokan, pendakian, berhenti, dan berbalik arah.

Tes memakai Unity Editor dan keyboard sintetis. Keyboard fisik, build Windows mandiri, dan terrain produksi berada di luar cakupan uji ini. Untuk Phase 2B setelah persetujuan, gunakan `Camera Follow Anchor` untuk menyetel framing dan ulangi tes gerak relatif kamera serta keterbacaan di dekat kanopi.

## Editor dan workspace

Audit awal Unity Console menunjukkan 0 error dan 1 warning WebSocket dari Unity MCP. Pembacaan akhir setelah pengujian menunjukkan 0 error dan 0 warning. Unity MCP aktif melalui HTTP dan merespons pada `ReTropica@d58038ec2569f5b0`. Validasi hash 23 file meliputi `SampleScene`, aset dan scene Phase 1D, aset input, GDD, serta manifest dan lock package. HEAD Git tetap sama. Scene validasi aktif dalam Edit Mode dan build index `-1`.

Skill yang dipakai meliputi `unity-mcp-orchestrator`, `unity-gameplay-architecture`, `retropica-art-direction`, `pdf:pdf`, serta `computer-use` untuk fokus jendela saat merekam. Tool Unity MCP yang dipakai meliputi resource editor, `execute_code`, `refresh_unity`, `run_tests`, `get_test_job`, `manage_editor`, `manage_camera`, `manage_scene`, dan `read_console`.

## File fase ini

- `Assets/Scripts/Player/` berisi tiga script runtime dan `ReTropica.Player.asmdef`.
- `Assets/Tests/PlayMode/` berisi suite `PlayerMovementPlayModeTests.cs` dan `ReTropica.Player.PlayModeTests.asmdef`.
- [`ReTropicaPlayer.prefab`](../../Assets/Prefabs/Player/ReTropicaPlayer.prefab) dan scene `Assets/Scenes/Validation/PlayerMovement_Validation.unity`.
- `Assets/Materials/Validation/PlayerMovement/` berisi `Ground`, `Marker`, `Obstacle`, `PlaceholderDark`, `Ramp`, `Route`, `Spawn`, dan `Terracotta`. Unity menyimpan `.meta` untuk aset dan folder baru.
- Konfigurasi prefab merujuk aksi pada [`Assets/InputSystem_Actions.inputactions`](../../Assets/InputSystem_Actions.inputactions).
- Dokumen ini, `ReTropica-Laporan-Phase-2A.pdf`, dan bukti pada `Evidence/Phase2A/`.
