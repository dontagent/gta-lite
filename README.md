# GTA Lite — Unity 3D Açık Dünya Prototip

Unity 6.3 LTS için, hazır modellerle çalışan basit bir GTA tarzı 3D prototip:
yaya olarak gez, arabaya bin, şehirde dolaş; yayaları ezersen aranma seviyen artar.

## Özellikler

- 5x5 blokluk prosedürel şehir (yollar, binalar, parklar) — tek menü komutuyla kurulur
- Yaya modu: WASD ile kamera-göreceli yürüme, Shift ile koşma
- Araç modu: araba yakınında E'ye bas → bin/sür/in; arcade fizik (Rigidbody, `FixedUpdate`)
- 25 NavMesh yayasası: rastgele dolaşır, araba çarpınca devrilir ve 8 sn sonra başka yerde doğar
- Aranma (wanted) sistemi: çarpma = 1 yıldız, 15 sn'de bir 1 yıldız söner, HUD'da görünür
- HUD: hız göstergesi, etkileşim ipucu, aranma yıldızları
- Takip kamerası: yaya/araç için ayrı çerçeve, kare hızından bağımsız yumuşatma (`1 - exp(-rate*dt)`)

## Kurulum

1. **Unity Hub → New Project → Unity 6.3 LTS → "Universal 3D"** (Built-in 3D de olur; HDRP önerilmez).
2. **Window → Package Manager → Unity Registry**'den yükleyin (yoksa):
   - **Input System** (`com.unity.inputsystem`)
   - **AI Navigation** (`com.unity.ai.navigation`)
   Sorulursa eski Input Manager'ı devre dışı bırakmayı onaylayın (Active Input Handling = Input System).
3. Bu depodaki **`Assets/GtaLite`** klasörünü projenizin `Assets/` klasörüne kopyalayın.
4. Unity menüsünden **GTA Lite → Build City Scene** çalıştırın.
   Sahne `Assets/Scenes/GtaLiteCity.unity` olarak kaydedilir.
5. **Play**'e basın.

> Unity 6 şablonunun hazır `InputSystem_Actions.inputactions` varlığı kullanılır
> (Player/Move, Player/Sprint, Player/Interact). Projenizde yoksa Project Settings →
> Input System Package → Create project-wide actions ile oluşturun.

## Kontroller

| Tuş | Eylem |
|-----|-------|
| WASD / sol stick | Hareket / direksiyon |
| Shift | Koşma |
| E | Araca bin / aractan in |
| Fare | (kamera otomatik takip eder, fare gerekmez) |

## Hazır modelleri kullanma ("primitif" yerine gerçek modeller)

Scene builder, şu prefab'lar varsa onları kullanır, yoksa yer tutucu primitive'ler üretir:

| Dosya | Kullanım |
|-------|----------|
| `Assets/Models/Car.prefab` | Tüm park halindeki araçlar |
| `Assets/Models/Building.prefab` | Bina blokları |
| `Assets/Models/Pedestrian.prefab` | Yayalar |
| `Assets/Models/Player.prefab` | Oyuncu karakteri |

Ücretsiz/CC0 model paketleri önerisi:

- **Kenney** (kenney.nl): *Car Kit*, *City Kit (Commercial)* — tamamı CC0, ticari kullanım serbest.
  FBX'leri sahnede istediğiniz boyuta getirip üstteki prefab yollarına kaydedin.
- **Unity Asset Store → ücretsiz** filtresi: "low poly city", "low poly car" paketleri.

Prefab'ta `Collider` yoksa builder otomatik `BoxCollider`/`CapsuleCollider` ekler; `Rigidbody`,
`CarController`, `NavMeshAgent` gibi davranış bileşenleri eksikse yine builder tarafından tamamlanır.
Oyuncu prefab'ında da `ThirdPersonController` + `CarInteraction` eksikse eklenir.

## Teknik notlar

- Araç hareketi `FixedUpdate` içinde `linearVelocity`/`MoveRotation` ile yapılır (Transform'a yazılmaz).
- Yayalar kinematic Rigidbody + NavMeshAgent ile sürülür (agent + dinamik Rigidbody çakışması yok).
- NavMesh, sahne kurulduktan sonra `NavMeshSurface.BuildNavMesh()` ile pişirilir;
  araçlar/yayalar/oyuncu `NavMeshModifier(ignore)` ile pişirme dışında tutulur.
- Kamera `LateUpdate` içinde üstel yumuşatma kullanır; sabit `lerp(t=0.1)` kare hızına bağımlıdır,
  burada bilinçli olarak kaçınıldı.

## Sonraki adımlar (yol haritası)

- Trafik: yollar boyunca NavMesh ile sürülen NPC arabalar
- Polis / kovalamaca: aranma 1+ iken NavMeshAgent polisler
- Ses: motor, klaxon, çarpma (AudioMixer)
- Görev sistemi: ScriptableObject tabanlı teslimat görevleri

## Otomatik .exe build (GitHub Actions)

Windows `.exe`'i bu depo üzerinden GitHub Actions ile otomatik üretebilirsiniz
(sandbox'ta Unity kurulu olmadığı için build bulutta çalışır):

1. Unity lisansı alın ve depo **Settings → Secrets and variables → Actions**'a ekleyin:
   - `UNITY_LICENSE` — Unity Personal lisans dosyası (.ulf) içeriği.
     [game-ci aktivasyon rehberi](https://game.ci/docs/github/activation): Unity Hub'da manuel
     aktivasyon dosyası oluşturup `.ulf` içeriğini secret'e yapıştırın.
   - Pro/Plus lisansı kullanıyorsanız `UNITY_LICENSE` yerine `UNITY_EMAIL`,
     `UNITY_PASSWORD`, `UNITY_SERIAL` secret'larını ekleyin.
2. **Actions → Build Windows .exe → Run workflow** çalıştırın (push'ta da otomatik başlar).
3. İş bitince **Summary → Artifacts → GtaLite-Windows64** indirin: içinde `GtaLite.exe`
   ve yan dosyaları var. Zip'i açıp `GtaLite.exe`'yi çalıştırın.

Build, sahneyi kendisi üretir (`CiBuild.Run` → `CityBuilder.BuildCity()` →
`BuildPipeline.BuildPlayer`), yani sahneyi elle oluşturmanız gerekmez.
