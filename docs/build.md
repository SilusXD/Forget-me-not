# Сцены, ресурсы и сборка

## Версия Unity и пакеты

Проект закреплён на **Unity 6000.7.1f1**. Точные версии зависимостей хранятся в `Packages/manifest.json` и `Packages/packages-lock.json`. Основные пакеты: `com.unity.render-pipelines.universal 17.7.0`, `com.unity.ugui 2.7.0`, `com.unity.inputsystem 6.7.0`, `com.unity.2d.sprite`, средства 2D, IDE-интеграции, тестовый фреймворк и примеры Unity. Отдельных asmdef и сторонних DLL игровой логики нет.

При открытии проекта Unity сама создаёт `Library`, `Temp`, `Logs`, `UserSettings` и `.csproj`/`.slnx`. Эти результаты локального импорта не являются исходниками игры.

## Сцены

Порядок из `ProjectSettings/EditorBuildSettings.asset`:

| Индекс | Сцена | Назначение | Компоненты игровых объектов |
|---:|---|---|---|
| 0 | `Assets/Scenes/MainMenu.unity` | Главное меню | `CameraSize` на камере; `LoadSceneParamsSelection` на `StartGame`; `LoadSceneTraining` на `StartTraining`; `ExitGame` на `ExitGame` |
| 1 | `Assets/Scenes/ParamsSelection.unity` | Выбор пар/троек и ограничений | `CameraSize`; `ModeSelection` на `Mode`; три `ParamsSelection` на `Easy`, `Medium`, `Hard`; `ToggleButtonCustom` на `CustomToggle`; кнопки перехода в игру и меню |
| 2 | `Assets/Scenes/Game.unity` | Игровая партия | `CameraSize` на `Main Camera`; `GameVariables`, `CardsSpawner`, `CardCollector`, `GameJudge`, `MessageController` на `GameController`; `Pause` на `Pause` и `Continue`; `RestartGameScene` на кнопках рестарта; `ExitToMenu` на кнопках выхода |
| 3 | `Assets/Scenes/Training.unity` | Пошаговая инструкция | `TrainingController` на `TrainingController`, навигационные кнопки с `Back`, `Next`, `ToMenu` |

Все четыре сцены включены в сборку. `RestartGameScene` использует индекс активной сцены, остальные переходы — точные имена сцен. При переименовании файла сцены нужно обновить строку в соответствующем загрузчике.

## Префабы и анимации

### `Assets/Prefabs/Card.prefab`

Содержит `SpriteRenderer`, `Animation`, `BoxCollider2D` и `Card`. `CardsSpawner` создаёт экземпляры во время `Start`, поэтому до запуска партии в иерархии сцены карточек нет. Спрайты карточек и рубашка задаются ссылками `CardsSpawner` на `GameController`.

### `Assets/Prefabs/MessageBox.prefab`

Содержит `MessageBox` и дочерний `TextImage` с `Image`. `MessageController` создаёт копию под Canvas на время сообщения о перемешивании.

### Клипы в `Assets/Animations`

| Клип | Где воспроизводится | Особенность |
|---|---|---|
| `ToFront.anim` | `Card.CardAnimation` при открытии лица | Вращает карточку; в середине Animation Event `ChangeSpriteCard` меняет рубашку на лицо |
| `ToBack.anim` | `Card.CardAnimation` при закрытии | Меняет спрайт событием `ChangeSpriteCard`, ближе к концу вызывает `EnableCollider` |
| `SwitchOn.anim` | `ToggleButtonCustom.OnValueChanged` | Анимация включения переключателя |
| `SwitchOff.anim` | `ToggleButtonCustom.OnValueChanged` | Анимация выключения переключателя |

`ToFront` и `ToBack` используют компонент `Animation` и события по именам методов. Если переименовать `ChangeSpriteCard` или `EnableCollider`, нужно обновить события в обоих клипах.

## Ввод

В `ProjectSettings.asset` установлено `activeInputHandler: 1` — **Input System Package (New)**. То же значение записано в каждом build profile. Режим Both намеренно не используется: Unity предупреждает, что на Android он может вызывать проблемы ввода и производительности.

- UI-кнопки, переключатели и ползунки работают через `EventSystem` с `InputSystemUIInputModule`; в сценах используется проект действий `Assets/InputSystem_Actions.inputactions`.
- Карточки не используют именованные действия. `Card.Update` читает общий `Pointer.current`: его кнопку `press` и экранную позицию `position`. Для мыши это основной указатель, для сенсорного экрана — первичное касание.
- Нажатие засчитывается по `wasPressedThisFrame`, затем проверяется геометрия `BoxCollider2D`. Старый `OnMouseDown` и `UnityEngine.Input` в игровом коде отсутствуют.

Не переключайте проект в режим «Input Manager (Old)» без возврата альтернативного ввода UI и карточек: `InputSystemUIInputModule` и `Pointer.current` от него не работают.

## Графика и разрешение

- Активный цветовой режим — Linear (`m_ActiveColorSpace: 1`).
- Проект использует URP 2D: `Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`, глобальные настройки URP и профиль постобработки по умолчанию.
- Игровое поле и интерфейс рассчитаны на портретную композицию `720 × 1280`. `CameraSize` масштабирует ортографическую камеру на узких экранах.
- Основные спрайты лежат в `Assets/Sprites`: карточки `Cards.png`, фон, кнопки, панели, иконки и текстовые изображения в `TextImage`. Спрайты-надписи подключаются как `Image.sprite`, а не как обычный текст.
- `Forget-me-not.png` используется как источник иконок приложения в build profiles. Для четырёх платформенных настроек импорта отключено сжатие, чтобы Unity не предупреждала о потере качества иконок.
- `Assets/TextMesh Pro` — импортированные ресурсы, шрифты, шейдеры и примеры TextMesh Pro. Игровая логика от примеров не зависит, но часть шрифтов сцены хранится внутри `Examples & Extras/Resources`; удалять весь каталог примеров без переноса используемых шрифтов нельзя.

## Build profiles

Профили лежат в `Assets/Settings/Build Profiles` и выбираются в Unity через **File → Build Profiles**.

| Профиль | Назначение | Ключевые параметры |
|---|---|---|
| `Android™ Profile` | APK для ARM64 Android | Release, Gradle, LZ4HC, ThinLTO, символы Symbol Table |
| `iOS Profile` | Xcode-проект для iPhone/iPad | Release, LZ4HC, Xcode build configuration Release |
| `Windows` | Настольная Windows-сборка | Профиль сохранён для разработки и отладки на ПК |

### Android

Фактические значения, применённые при контрольной сборке:

- application ID: `com.Silus.ForgetMeNot`;
- название на устройстве: `Незабудь-ка!`, задаётся профилем Android;
- версия: `versionName 1.0`, `versionCode 1`;
- `minSdk 26`, `targetSdk 36`, `compileSdk 36`;
- ABI: только `arm64-v8a`;
- архитектура сборки: Gradle, задача `assembleRelease`, формат APK (`Build App Bundle` выключен);
- Development Build выключен, `m_BuildType = Release`;
- тип сжатия данных: `m_CompressionType = 3` (LZ4HC);
- оптимизация движка: `m_LinkTimeOptimization = 1` (ThinLTO);
- отладочные символы: `Symbol Table`, формат ZIP с прежним расширением; локальный архив символов создаётся рядом с APK.

Профиль не содержит пользовательского keystore, поэтому Unity подписывает APK отладочным сертификатом `Android Debug`. Такой APK можно устанавливать для проверки, но он не подходит для публикации в Google Play. Для магазина потребуются собственный keystore, ключ и переключение на AAB. Сами секреты нельзя хранить в репозитории.

### iOS

Unity на Windows генерирует каталог Xcode-проекта; компиляция `.app`, архив IPA, подпись и загрузка в App Store выполняются на macOS через Xcode.

- bundle ID: `com.Silus.ForgetMeNot`;
- отображаемое имя: `Forget-me-not`;
- `CFBundleShortVersionString = 1.0`, `CFBundleVersion = 1`;
- минимальная версия из сгенерированного проекта: iOS 16.0;
- семейство устройств: iPhone и iPad (`TARGETED_DEVICE_FAMILY = 1,2`);
- ориентация в сгенерированном `Info.plist`: только портретная;
- Development Build выключен, `m_iOSXcodeBuildConfig = Release`, архивная схема использует конфигурацию Release;
- сжатие данных: LZ4HC (`m_CompressionType = 3`);
- `DEVELOPMENT_TEAM` в проекте пустой: перед установкой на устройство или архивом нужно выбрать Apple Team и provisioning profile на Mac.

### Windows

Профиль `Windows.asset` также переведён на единый Input System. Он удобен для быстрой проверки игры в собранном Windows-плеере; путь и формат вывода задаются при сборке.

## Сборка из командной строки

Команды выполняются из корня Unity-проекта, где находятся `Assets`, `Packages`, `ProjectSettings`. Путь к редактору при необходимости замените.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$project = (Get-Location).Path

& $unity -batchmode -nographics -quit -projectPath $project `
  -activeBuildProfile 'Assets/Settings/Build Profiles/Android™ Profile.asset' `
  -build "$project\Builds\Android\ForgetMeNot.apk" `
  -logFile "$project\build-android.log"

& $unity -batchmode -nographics -quit -projectPath $project `
  -activeBuildProfile 'Assets/Settings/Build Profiles/iOS Profile.asset' `
  -build "$project\Builds\iOS" `
  -logFile "$project\build-ios.log"
```

При успехе в журнале будет `Build Finished, Result: Success.`, а процесс завершится с кодом 0. Android требует установленного модуля Android Build Support с OpenJDK, SDK, NDK и Gradle. iOS требует модуля iOS Build Support. Для сборки одной командой нельзя переключать платформы внутри одного запуска Unity: запускайте отдельный процесс на каждый профиль.

Результаты сборок (`Builds`, `*.apk`, `*.aab`, Xcode-проект, журналы) не следует добавлять в Git.

## Что означают сообщения при сборке

- **Surface shaders are deprecated** для `TextMeshPro/Mobile/Distance Field (Surface)` и `TextMeshPro/Distance Field (Surface)` относятся к двум старым шейдерам из примеров TMP. Основной мобильный шейдер уже очищен от устаревшего `#pragma`; предупреждения примеров не мешают текущим сборкам, но Surface-шейдеры не стоит переносить в следующую мажорную версию Unity.
- **TextureImporter/TrueTypeFontImporter below the supported minimum** — старые метаданные импортированных ресурсов TextMesh Pro. Unity всё равно импортирует их; для полного исчезновения сообщений файлы нужно открыть и пересохранить в актуальном редакторе.
- **Unable to upload symbols / Access token is empty** — необязательная загрузка символов в Unity Cloud Diagnostics пропущена, потому что в окружении нет токена. Локальная сборка и Android-архив символов при этом создаются.
- **Android Debug certificate** в `apksigner` — ожидаемый результат без настроенного release-keystore.

## Ручная проверка после изменений

1. В `MainMenu` проверить обе кнопки перехода; в собранной Windows-версии — также выход из приложения.
2. В `ParamsSelection` переключить пары/тройки, базовые сложности и пользовательский режим, затем начать игру.
3. Убедиться, что первые 3 секунды карточки открыты, таймер стоит, затем карточки закрываются и отсчёт начинается.
4. Открыть пару и тройку мышью; проверить совпадение, несовпадение, уменьшение ходов и победу на последнем ходе.
5. Проверить поражение по времени и по нулю ходов, кнопки «Заново» и «В меню».
6. Поставить паузу, убедиться, что таймер и карточки заморожены, затем продолжить.
7. Дождаться перемешивания после 28,5 секунды активного таймера: сообщение должно исчезнуть, оставшиеся карточки — поменять местами позиции, таймер — продолжить работу.
8. В `Training` пролистать шаги вперёд и назад через границу списка и вернуться в меню.
9. На Android-устройстве дополнительно проверить касания и системную кнопку «Назад»; на iOS — сборку и подпись проекта в Xcode на macOS.
