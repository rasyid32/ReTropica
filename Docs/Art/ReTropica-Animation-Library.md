# ReTropica · Animation Library Phase 6E

Klip ditulis pada Blender 30 FPS dengan key pose, kurva antisipasi, perpindahan beban, dan solusi dua ruas kaki serta lengan yang dibake. Unity mengimpor Humanoid in-place dengan rotasi root, ketinggian root, dan perpindahan XZ dibake ke pose. Gerak gameplay tetap memakai komponen yang telah disetujui.

Pada gait pemain, lintasan telapak saat stance meningkat dari sasaran 0,51 m menjadi 0,62 m. Siklus menjadi 0,667 detik dan stance 47%. Cadence menggunakan MotionRate berbasis kecepatan aktual. Pada platform rata, sasaran teoretis klip mendekati 3,5 m/s di kecepatan penuh. Retarget, belok, percepatan, dan medan tidak rata dapat menyisakan pergeseran yang perlu diukur pada map produksi.

| Aset runtime | Durasi (dtk) | Loop | Prioritas | Status |
| --- | ---: | --- | --- | --- |
| [Player_Idle](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Player_Idle.anim) | 2,800 | Ya | P0 | Accepted Internally |
| [Player_Walk](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Player_Walk.anim) | 0,667 | Ya | P0 | Accepted Internally |
| [Player_Scan](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Player_Scan.anim) | 1,600 | Sekali | P0 | Accepted Internally |
| [Player_HoldingScanner](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Player_HoldingScanner.anim) | 2,267 | Ya | P0 | Accepted Internally |
| [Player_LookAround](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Player_LookAround.anim) | 3,000 | Sekali | P1 | Accepted Internally |
| [Worker_Idle](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Idle.anim) | 3,133 | Ya | P0 | Accepted Internally |
| [Worker_Walk](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Walk.anim) | 0,933 | Ya | P0 | Accepted Internally |
| [Worker_CarryTools](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_CarryTools.anim) | 1,000 | Ya | P0 | Accepted Internally |
| [Worker_Hammering](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Hammering.anim) | 1,500 | Ya | P0 | Accepted Internally |
| [Worker_Raking](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Raking.anim) | 2,200 | Ya | P0 | Accepted Internally |
| [Worker_PickingDebris](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_PickingDebris.anim) | 2,600 | Ya | P0 | Accepted Internally |
| [Worker_Lifting](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Lifting.anim) | 2,167 | Sekali | P1 | Needs Revision |
| [Worker_Celebration](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Worker_Celebration.anim) | 1,900 | Sekali | P1 | Accepted Internally |
| [Villager_Idle](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_Idle.anim) | 3,667 | Ya | P0 | Accepted Internally |
| [Villager_Walk](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_Walk.anim) | 1,100 | Ya | P0 | Accepted Internally |
| [Villager_LookAround](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_LookAround.anim) | 2,900 | Sekali | P1 | Accepted Internally |
| [Villager_SitDown](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_SitDown.anim) | 1,300 | Sekali | P0 | Accepted Internally |
| [Villager_SittingIdle](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_SittingIdle.anim) | 3,800 | Ya | P0 | Accepted Internally |
| [Villager_StandUp](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_StandUp.anim) | 1,367 | Sekali | P0 | Accepted Internally |
| [Villager_Wave](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Villager_Wave.anim) | 2,067 | Sekali | P1 | Accepted Internally |
| [Child_Idle](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Idle.anim) | 2,767 | Ya | P0 | Accepted Internally |
| [Child_Walk](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Walk.anim) | 0,867 | Ya | P0 | Accepted Internally |
| [Child_Run](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Run.anim) | 0,633 | Ya | P0 | Accepted Internally |
| [Child_Playing](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Playing.anim) | 3,467 | Ya | P0 | Accepted Internally |
| [Child_PlayfulJump](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_PlayfulJump.anim) | 1,500 | Sekali | P1 | Accepted Internally |
| [Child_Laugh](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Laugh.anim) | 1,700 | Sekali | P1 | Accepted Internally |
| [Child_Wave](C:/gamedev/ReTropica/Assets/Animations/Characters/Phase-6E/Runtime/Child_Wave.anim) | 1,567 | Sekali | P1 | Accepted Internally |

Worker Walk dipakai kembali saat warga pulang. Worker Lifting tersedia dan perlu kalibrasi kontak papan dengan ukuran worksite. Celebration tersedia di controller sebagai klip presentasi. Aktivitas harian tambahan yang belum diberi keyframe berstatus Deferred.

## Bukti playback 1×

- Player Walk · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Player_Walk_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Player_Walk_1x.gif).
- Player Scan · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Player_Scan_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Player_Scan_1x.gif).
- Worker Hammering · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Worker_Hammering_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Worker_Hammering_1x.gif).
- Worker Raking · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Worker_Raking_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Worker_Raking_1x.gif).
- Worker PickingDebris · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Worker_PickingDebris_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Worker_PickingDebris_1x.gif).
- Villager SitDown · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Villager_SitDown_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Villager_Sitting_1x.gif).
- Child Playing · [Blender](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Blender_Child_Playing_1x.gif) · [Unity](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Children_Playing_1x.gif).
- [Unity Stand Up](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Villager_StandUp_1x.gif) · [Unity carry tools](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Worker_Carry_1x.gif) · [Unity child run](C:/gamedev/ReTropica/Docs/Art/Evidence/Phase-6E/Unity_Child_Run_1x.gif).

Frame berasal dari Blender EEVEE dan Unity Game View. Blender dirender pada interval tiga frame dari 30 FPS. Unity direkam pada interval 1/12 detik game time. Playback dokumentasi memakai 1×.

