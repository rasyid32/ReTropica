# ReTropica · Integrasi Animator Phase 6E

Empat controller Unity memisahkan penjelajah, pekerja, warga perempuan, dan anak. Asset FBX animasi memakai Avatar referensi masing-masing keluarga. Setiap prefab visual memiliki Avatar humanoid sendiri, tiga SkinnedMeshRenderer, satu atlas material, dan Apply Root Motion dinonaktifkan. Gunakan collider, input, dan navigasi pada gameplay root.

| Controller | State utama dan masukan |
| --- | --- |
| Player | Blend Tree Locomotion dengan Idle dan Walk, MoveSpeed dari CharacterController, MotionRate untuk cadence, serta trigger Scan dari ScanController.Completed. Holding Scanner dan Look Around tersedia sebagai state presentasi. |
| Restoration Worker | Locomotion, Carry Tools, Hammering, Raking, Picking Debris, Lifting, dan Celebration. Bridge membaca keadaan anggota, kecepatan NavMeshAgent, identitas target, serta job coordinator. |
| Female Villager | Locomotion, Look Around, Sit Down, Sitting Idle, Stand Up, dan Wave. Sit Down masuk ke Sitting Idle, Stand Up kembali ke Locomotion. Preview diatur oleh scene untuk memperlihatkan duduk dan berjalan. |
| Child | Blend Tree Idle, Walk, dan Run. Playing, Playful Jump, Laugh, dan Wave dipakai pada presentasi. Preview menggunakan offset waktu berbeda di halaman desa. |

## Penjelajah dan scanner

[PlayerAnimationBridge](C:/gamedev/ReTropica/Assets/Scripts/CharacterAnimation/PlayerAnimationBridge.cs) membaca kecepatan aktual pada bidang tanah. Gerakan tetap dijalankan oleh PlayerMovement. Klip Scan dipicu setelah event scan dipublikasikan sehingga hasil diagnosis mengikuti timing lama dan pemain tetap dapat bergerak. `Scanner Anchor` tetap menjadi sumber logika scan. `RightHandSocket` hanya memasang visual scanner, yang memiliki `Scan_Emission_Point`.

Prefab visual yang menghadap −Z dipasang pada Visual Pivot melalui rotasi lokal Y 180°. Kamera, `Camera Follow Anchor`, `Scanner Anchor`, dan CharacterController dibiarkan mengikuti konfigurasi root asal.

## Warga pekerja

[WorkerAnimationBridge](C:/gamedev/ReTropica/Assets/Scripts/CharacterAnimation/WorkerAnimationBridge.cs) membaca status anggota dan job. Assigned, Traveling, serta Gathering dapat menampilkan alat yang sesuai target. Ketika job masuk Working dan warga mencapai ReadyToRestore, bridge memilih Hammering untuk bridge-03, Raking untuk culvert-04, dan Picking Debris untuk mangrove-05. Returning memakai locomotion. Perbedaan phase dan playback membedakan siklus kedua pekerja.

Scene integrasi memakai dua warga dan mempertahankan RestorationWorkMotion lama sebagai kontrak kesiapan coordinator. Renderer placeholder dan Tool Anchor visual lama dinonaktifkan pada salinan scene. Animator menampilkan model produksi di bawah root warga, menggunakan arah hadap horizontal dari Visual Pivot. Timer, navigasi, commit geometri, dan akses tetap berjalan melalui sistem yang ada. Celebration dan Lifting tersedia untuk preview dan penyusunan pose pada fase berikutnya.

[EquipmentAttachment](C:/gamedev/ReTropica/Assets/Scripts/CharacterAnimation/EquipmentAttachment.cs) menempatkan Grip_Point pada socket tangan. Garu memakai marker Secondary_Grip, kurva lengan yang dibake, serta satu pass IK Unity untuk menyesuaikan tangan kiri terhadap anatomi pekerja yang menerima retarget. BackSocket dan Back_Mount memasang tas. Alat diganti pada perubahan target atau keadaan visual.

## Culling dan bukti

Animator memakai CullUpdateTransforms dengan Update When Offscreen pada skinned mesh dinonaktifkan. Bounds tersedia dengan padding untuk pose, rambut, dan pergerakan anggota badan. State kerja dan durasi dibaca dari coordinator. Culling tidak menunda event scan, mengubah job, atau menghentikan timer.

Showcase memakai dua instance bangku rendah Phase 6B untuk Villager02 dan Villager04. Permukaan duduk terukur 0,326 m dan 0,313 m dari pijakan. Kedalaman dan posisi instance disesuaikan terhadap pelvis serta lutut model di Sitting Idle. Klip Sit Down dan Stand Up direkam ulang setelah koreksi penempatan. Gunakan kalibrasi serupa saat memasang marker kursi di map utama.

- [Kontak duduk pada Game View](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Seating_Calibrated.png)
- [Character Animation Showcase](C:/gamedev/ReTropica/Assets/Scenes/Validation/Character_Animation_Showcase.unity)
- [Scene integrasi restorasi](C:/gamedev/ReTropica/Assets/Scenes/Validation/Character_Restoration_Animation_Integration.unity)
- [Automated Play Mode Tests](C:/gamedev/ReTropica/Assets/Tests/PlayMode/CharacterAnimation/CharacterAnimationPlayModeTests.cs)
- [Library klip](C:/gamedev/ReTropica/Docs/Art/ReTropica-Animation-Library.md)
