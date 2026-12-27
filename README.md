# `ucp_3_devGame` — Endless Runner (UCP 3 Serious Game)

Game ini dibuat untuk memenuhi **UCP 3** mata kuliah **Serious Game**, mengambil konsep *endless runner* 3D ala *Subway Surfers* / *Temple Run* dengan mekanik belok 90° dan sistem pengejaran (*Guard Pursuit System*).

Game ini menerapkan konsep yang telah dipelajari selama perkuliahan:
* **a. Player input** — New Input System (`Assets/Inputs/PlayerControls.inputactions`: `MoveLane`, `Jump`, `Slide`, serta belok 90° kontekstual di `TurnZone`)
* **b. Trigger/collider** — `OnTriggerEnter` (`TurnZone`) dan `OnControllerColliderHit` (`Wall`, `Obstacle`)
* **c. Manipulasi object – `Instantiate` dan `Destroy`** — Pooling lintasan & obstacle (`TrackGenerator`, `ObstaclePooler`), spawn baris `LeaderboardUI`, serta manajemen Singleton
* **d. Manipulasi object – perpindahan dan perubahan** — Gerak maju, pindah lane, lompat, rotasi 90°, perubahan tinggi collider saat *slide* (`PlayerController`), serta pergerakan Guard (`ChaserController`) *(dipilih dari opsi d/e)*
* **f. Audio** — `AudioManager` (`AudioSource` BGM `Loop = true` di `MainMenu` & `Result`, serta SFX melalui `PlayOneShot` untuk tombol UI, langkah kaki, pindah jalur, lompat, slide, tersandung, Guard muncul, dan tabrakan)
* **g. Coroutine** — `TurnRoutine` & `SlideRoutine` (`PlayerController`), `ChaseFlowRoutine` & `CatchFlowRoutine` (`ChaserController`), dan `HandleGameOverRoutine` (`GameplayUI`)
* **h. User Interface** — UI di `MainMenu`, `Gameplay`, dan `Result` (TextMeshPro, Button, `TMP_InputField`, `LeaderboardPanel` dinamis)
* **i. Scene flow** — `SceneController` & `Build Settings` (`MainMenu` → `Gameplay` → `Result`)
* **j. Data Persistence** — `GameSessionManager` (`DontDestroyOnLoad` untuk data antar scene) dan `LeaderboardManager` (simpan & muat skor ke file JSON `leaderboard.json`)

---

## A. Gameplay Utama

| Elemen | Mekanisme |
| :--- | :--- |
| **Player** | Berlari otomatis ke depan mengikuti arah hadap (`transform.forward`) |
| **Lane** | 3 jalur utama (`-1`, `0`, `1`) dengan batas tepi `-2` s/d `2` untuk memicu benturan samping `Wall` |
| **Movement** | Pindah lane kiri/kanan (`A/D` atau panah), lompat (`W`/Up), slide (`S`/Down), dan belok 90° (`A/D` saat berada di dalam `TurnZone`) |
| **Track & Obstacle** | Lintasan lurus & belokan kiri/kanan dengan *Object Pooling* serta aturan 3 arah (`+Z`, `-X`, `+X`) agar lintasan tidak bertumpuk |
| **Kamera** | Menjadi child dari `PlayerRoot` sehingga otomatis mengikuti posisi dan rotasi 90° player |
| **Score** | Bertambah otomatis seiring jarak tempuh horizontal (XZ) player (`ScoreManager`) |
| **Obstacle & Wall** | Tabrakan depan dengan `Obstacle` atau ujung `Wall` (lupa belok) langsung Game Over; menyerempet samping `Wall`/`Obstacle` memantul kembali dan memicu Guard |
| **Game Over** | Memberi jeda singkat untuk animasi tertangkap, menyimpan skor ke session & leaderboard JSON, lalu pindah ke scene `Result` |

---

## B. Chase Mechanic (*Guard Pursuit System*)

```text
NORMAL
   |
   | Menabrak dinding samping / menyerempet obstacle (Stumble)
   v
GUARD VISIBLE (ChaserController.TriggerChase — bertahan ~3 detik)
   |
   |-- Menabrak pembatas/obstacle lagi sebelum 3 detik (atau tabrak depan)
   |       |
   |       v
   |    CAUGHT (CatchPlayer -> Game Over)
   |
   |-- Tidak menabrak lagi selama durasi pengejaran
           |
           v
        RESET (Guard mundur keluar layar & nonaktif)
```

---

## C. Arsitektur Scene Unity

Urutan *Build Settings* (`EditorBuildSettings.asset`): `0 = MainMenu`, `1 = Gameplay`, `2 = Result`.

### `01 — MainMenu` (`MainMenu.unity`)
* Input nama pemain (`TMP_InputField`).
* Validasi nama pemain (`PlayButton` nonaktif jika kolom nama kosong atau hanya spasi).
* Tombol **`PLAY!`** untuk memulai permainan.
* **`LeaderboardPanel`** di kanan atas menampilkan Top 5 skor tertinggi dari JSON.
* Menampung manager persisten (`DontDestroyOnLoad`): `SceneController`, `GameSessionManager`, `LeaderboardManager`, dan `AudioManager`.

### `02 — Gameplay` (`Gameplay.unity`)
* `PlayerRoot` (Player, Kamera, dan Guard) + `ChaserController`.
* `TrackGenerator` + `ObstaclePooler` (lintasan lurus & belokan 90°).
* `ScoreManager` & `ScoreText` (skor jarak XZ real-time).
* `GameManager` & `GameplayUI` (mengelola status Game Over, menyimpan skor ke session & leaderboard, lalu transisi ke `Result`).

### `03 — Result` (`Result.unity`)
* **`TotalScoreText`** menampilkan skor akhir saat Game Over.
* **`LeaderboardPanel`** menampilkan Top 5 skor terbaru yang sudah tersimpan di JSON.
* Tombol **`Play Again`** untuk mengulang `Gameplay` langsung menggunakan **nama pemain yang sama**.
* Tombol **`Back to Menu`** untuk kembali ke `MainMenu`.

### Alur Scene
```text
      MAIN MENU
          |
   Input Player Name (Validasi)
          |
        PLAY!
          |
          v
       GAMEPLAY
          |
  Collision / Guard Caught
          |
      GAME OVER (simpan skor & JSON)
          |
          v
     RESULT SCENE
       /       \
      /         \
 PLAY AGAIN   BACK TO MENU
     |             |
     v             v
  GAMEPLAY     MAIN MENU
```

---

## Aturan Data Antarscene

| Data | Ketika *Play Again* |
| :--- | :--- |
| **Nama Pemain** | Tetap dipertahankan (`GameSessionManager`) |
| **Current Score** | Reset ke `0` |
| **Guard State** | Reset ke Normal (scene `Gameplay` dimuat ulang) |
| **Posisi Player & Track** | Reset ke awal |
| **Leaderboard & High Score** | Tetap tersimpan persisten di `leaderboard.json` |

---

## Arsitektur Folder Proyek

```text
Assets/
│
├── Art/                  # Model karakter, environment, dekorasi, dan tekstur UI
├── Audio/
│   ├── Music/            # BGM (farm.mp3)
│   └── SFX/              # SFX tombol, langkah kaki, gerak lane, lompat, slide, stumble, guard, crash
├── Inputs/               # PlayerControls.inputactions & PlayerControls.cs
├── Materials/
├── Prefabs/
│   ├── Characters/       # PlayerRoot.prefab, Guard.prefab, Budak1.prefab
│   ├── Obstacles/
│   ├── TrackSegments/    # Prefab lintasan lurus & belokan (Track_Straight_01, Track_Turn_Left_01, Track_Turn_Right_01)
│   └── UI/               # LeaderboardPanel.prefab
│
├── Scenes/
│   ├── MainMenu.unity
│   ├── Gameplay.unity
│   └── Result.unity
│
├── Scripts/
│   ├── Core/
│   │   ├── AudioManager.cs
│   │   ├── GameSessionManager.cs
│   │   └── SceneController.cs
│   │
│   ├── Data/
│   │   └── LeaderboardManager.cs
│   │
│   ├── Environment/
│   │   ├── ObstaclePooler.cs
│   │   ├── TrackGenerator.cs
│   │   ├── TrackPiece.cs
│   │   └── TurnZone.cs
│   │
│   ├── Gameplay/
│   │   ├── ChaserController.cs
│   │   ├── GameManager.cs
│   │   └── ScoreManager.cs
│   │
│   ├── Player/
│   │   ├── CameraFollow.cs
│   │   └── PlayerController.cs
│   │
│   └── UI/
│       ├── GameplayUI.cs
│       ├── LeaderboardUI.cs
│       ├── MainMenuUI.cs
│       └── ScoreUI.cs
│
├── Settings/             # Konfigurasi URP & Render Pipeline
└── Testing/              # Aset/prefab eksperimen selama pengembangan
```
