# Сцены, ресурсы и сборка

## Версия Unity и пакеты

Проект закреплён на **Unity 6000.7.1f1**. Версии зависимостей хранятся в `Packages/manifest.json` и `Packages/packages-lock.json`.

Основные пакеты:

- `com.unity.render-pipelines.universal 17.7.0` — URP 2D;
- `com.unity.ugui 2.7.0` — uGUI и TextMesh Pro;
- `com.unity.inputsystem 6.7.0` — UI и `Pointer.current`;
- `com.unity.2d.sprite 1.0.0` — работа со спрайтами в редакторе;
- `com.unity.test-framework 1.9.0` — EditMode-тесты;
- IDE-интеграции Visual Studio и Rider.

Метапакет `feature.2d`, Timeline, Visual Scripting, Multiplayer Center и симулятор устройств удалены из прямых зависимостей: игровой код и сцены их не используют. `com.unity.2d.sprite` оставлен явно, поскольку нужен для настройки спрайтов.

Игровая логика не использует сторонние DLL. В `Assets/Scripts/Core` есть одна сборка `Game.Core` для чистых правил и расчётов; остальные скрипты входят в стандартную `Assembly-CSharp`. Дробить проект на asmdef для каждого компонента не нужно.

При открытии Unity создаёт `Library`, `Temp`, `Logs`, `UserSettings` и `.csproj`/`.slnx`. Эти результаты импорта не являются исходниками игры.

## Сцены

Порядок из `ProjectSettings/EditorBuildSettings.asset`:

| Индекс | Сцена | Назначение | Игровые компоненты |
|---:|---|---|---|
| 0 | `Assets/Scenes/MainMenu.unity` | Главное меню | `CameraSize`; один `SceneNavigator` на `StartGame`, его методы назначены трём кнопкам |
| 1 | `Assets/Scenes/ParamsSelection.unity` | Выбор режима и ограничений | `CameraSize`; `SetupController` на `Mode`; `SceneNavigator` на кнопке `BtnNext` |
| 2 | `Assets/Scenes/Game.unity` | Игровая партия | `CameraSize`; `CardsSpawner`, `GameJudge`, `GameRound`, `MessageController` на `GameController`; один `Pause` на кнопке паузы; `SceneNavigator` |
| 3 | `Assets/Scenes/Training.unity` | Пошаговая инструкция | `TrainingController`; `SceneNavigator` |

Все четыре сцены включены в сборку. Переходы выполняет `SceneNavigator` по точным именам сцен; рестарт использует имя активной сцены. При переименовании файла сцены обновите соответствующую константу в `SceneNavigator.cs`. Отдельный асинхронный загрузчик или аддитивные сцены для такого объёма не нужны.

В `ParamsSelection` сериализованные события переключателей очищены: `SetupController` подписывается на них в `Awake`, поэтому обработчики не дублируются и не зависят от порядка вызовов в сцене. У кнопок остаются только точки входа `SetupController.StartGame` и методы `SceneNavigator`.

## Префабы и анимации

### `Assets/Prefabs/Card.prefab`

Содержит `SpriteRenderer`, `Animation`, `BoxCollider2D` и `Card`. `CardsSpawner.CreateBoard` создаёт экземпляры во время первого `Start` партии, поэтому до запуска в иерархии сцены карточек нет. Коллайдер постоянно включён и используется только для проверки попадания точки; доступность нажатия определяет этап `GameRound`.

### `Assets/Prefabs/MessageBox.prefab`

Содержит `MessageBox` и дочерний `TextImage` с `Image`. `MessageController.ShowShuffle` создаёт копию последним дочерним объектом Canvas, `MessageBox.Hide` уничтожает её. Таймер показа находится в корутине перемешивания `GameRound`.

### Клипы в `Assets/Animations`

| Клип | Где воспроизводится | Особенность |
|---|---|---|
| `ToFront.anim` | `Card.Flip(true)` | Вращает карточку; событие `ChangeSpriteCard` в середине меняет рубашку на лицо |
| `ToBack.anim` | `Card.Flip(false)` | Событие `ChangeSpriteCard` возвращает рубашку; события включения коллайдера больше нет |
| `SwitchOn.anim` | `SetupController` при включении пользовательского режима | Анимация переключателя |
| `SwitchOff.anim` | `SetupController` при выключении пользовательского режима | Анимация переключателя |

Animation Event `ChangeSpriteCard` остаётся частью представления: при переименовании метода нужно обновить оба клипа переворота. Доступность ввода, таймеры и результат от Animation Events не зависят: `GameRound` сам ожидает длительность клипа и вызывает `CompleteFlip` для окончательной фиксации спрайта.

## Ввод

В `ProjectSettings.asset` установлено `activeInputHandler: 1` — **Input System Package (New)**. То же значение записано в каждом build profile. Режим Both намеренно не используется.

- UI-кнопки и переключатели работают через `EventSystem` с `InputSystemUIInputModule`; в сценах используется `Assets/InputSystem_Actions.inputactions`.
- Карточки не имеют `Update`. `GameRound.Update` один раз читает `Pointer.current`, переводит экранную позицию в мировую закэшированной основной камерой и проверяет `BoxCollider2D.OverlapPoint` у живых карточек.
- Нажатие принимается только при `phase == Playing`, по `press.wasPressedThisFrame`, и только для карточки рубашкой вверх. В `Reveal`, `Resolving`, `Shuffling`, `Paused`, `Won` и `Lost` указатель для поля не обрабатывается.
- Старый `OnMouseDown` и `UnityEngine.Input` в игровом коде отсутствуют.

## Графика, разрешение и ресурсы

- Активный цветовой режим — Linear (`m_ActiveColorSpace: 1`).
- Проект использует URP 2D: `Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`, глобальные настройки URP и профиль постобработки по умолчанию.
- В сцене `Game` два независимых Canvas. Фон `GameBackgroud` — отдельная корневая Canvas в режиме **Screen Space — Camera** (`Plane Distance = 12`), поэтому он рисуется за мировыми карточками. HUD, пауза, сообщение о перемешивании и итоговое меню находятся в корневой Canvas с режимом **Screen Space — Overlay** и всегда рисуются поверх карточек. Не возвращайте `GameBackgroud` внутрь Overlay Canvas: полупрозрачный фон снова начнёт обесцвечивать и перекрывать карточки.
- Базовые `ProjectSettings` и все три профиля приведены к портретной композиции `720 × 1280`: разрешена только обычная портретная ориентация, автоповорот выключен. `CameraSize` дополнительно масштабирует ортографическую камеру на более узких экранах.
- `companyName` — `Silus`, идентификатор Windows, Android и iOS — `com.Silus.ForgetMeNot`.
- Основные спрайты лежат в `Assets/Sprites`: карточки `Cards.png`, фон, кнопки, панели, иконки и текстовые изображения в `TextImage`. Спрайты-надписи подключаются как `Image.sprite`, а не как обычный текст.
- `Forget-me-not.png` используется как источник иконок приложения. Для платформенных настроек импорта отключено сжатие, чтобы Unity не предупреждала о потере качества иконок.
- В Android-профилях сохранены только поддерживаемые Adaptive-иконки. Устаревшие слоты Legacy и Round удалены из `ProjectSettings` и встроенных `PlayerSettings` профилей, поэтому предупреждение Unity об их исключении из сборки не появляется.
- В `Assets/TextMesh Pro` оставлены только необходимые шрифты, материалы, шейдеры и ресурсы. Каталог `Examples & Extras` удалён. Используемый сценами `Roboto-Bold SDF.asset` перенесён в `Resources/Fonts & Materials`, исходный `Roboto-Bold.ttf` и лицензии — в `Fonts`; GUID метаданных сохранены, поэтому ссылки сцен не изменились.

## Build profiles

Профили лежат в `Assets/Settings/Build Profiles` и выбираются в Unity через **File → Build Profiles**.

В Unity 6.7 настройки профиля хранятся в штатном native-формате: платформенные параметры находятся в `m_PlatformBuildProfile`, а общие Player Settings — во встроенном компоненте `BuildProfilePlayerSettings`. Редактируйте профили через окно Build Profiles. Ручная правка устаревшего блока `m_PlayerSettingsYaml` может снова привести к ошибкам импорта.

| Профиль | Назначение | Ключевые параметры |
|---|---|---|
| `Android™ Profile` | APK для ARM64 Android | Release, Gradle, LZ4HC, ThinLTO, символы Symbol Table |
| `iOS Profile` | Xcode-проект для iPhone/iPad | Release, LZ4HC, Xcode build configuration Release |
| `Windows` | Настольная Windows-сборка | Профиль для разработки и проверки на ПК |

### Android

Параметры Android-профиля:

- application ID: `com.Silus.ForgetMeNot`;
- название на устройстве: `Незабудь-ка!`;
- версия: `versionName 1.0`, `versionCode 1`;
- `minSdk 26`, целевой и compile SDK 36 при наличии установленного модуля Unity;
- ABI: только `arm64-v8a`;
- Gradle, `assembleRelease`, формат APK (`Build App Bundle` выключен);
- Development Build выключен, `m_BuildType = Release`;
- сжатие LZ4HC (`m_CompressionType = 3`);
- `m_LinkTimeOptimization = 1` (ThinLTO);
- отладочные символы `Symbol Table` создаются локально.

Без пользовательского keystore Unity подписывает APK отладочным сертификатом `Android Debug`. Для публикации нужны собственный keystore и AAB. Секреты нельзя хранить в репозитории.

### iOS

Unity на Windows создаёт Xcode-проект; сборка `.app`, подпись и IPA выполняются на macOS через Xcode.

- bundle ID: `com.Silus.ForgetMeNot`;
- отображаемое имя: `Forget-me-not`;
- `CFBundleShortVersionString = 1.0`, `CFBundleVersion = 1`;
- минимальная версия iOS 16.0;
- семейство устройств: iPhone и iPad;
- ориентация только портретная;
- Release, LZ4HC;
- `DEVELOPMENT_TEAM` пустой: команду Apple и provisioning profile нужно выбрать на Mac.

### Windows

`Windows.asset` использует единый Input System и портретные базовые размеры. Профиль удобен для проверки собранного плеера; путь и формат вывода задаются при сборке.

## Сборка из командной строки

Команды выполняются из корня Unity-проекта.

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

При успехе процесс завершается с кодом 0, а в журнале есть `Build Finished, Result: Success.`. Android требует Android Build Support с OpenJDK, SDK, NDK и Gradle. iOS требует iOS Build Support. Каждый профиль собирается отдельным процессом Unity. Каталоги `Builds`, `*.apk`, `*.aab`, Xcode-проект и журналы не входят в Git.

## Тесты

EditMode-тесты запускаются из Unity Test Runner или командой:

```powershell
& $unity -batchmode -nographics -projectPath $project `
  -runTests -testPlatform EditMode `
  -testResults "$project\TestResults\editmode.xml" `
  -logFile "$project\test-editmode.log"
```

Тесты покрывают `GameRules`, `GameSession`, раздачу колоды, координаты сетки, центрирование неполной строки, приоритет победы на последнем ходе, истечение времени и запрет ввода вне этапа `Playing`. Анимации, реальный указатель и пауза требуют ручной проверки или будущих PlayMode-тестов.

## Сообщения при сборке

- **Unable to upload symbols / Access token is empty** — необязательная загрузка в Unity Cloud Diagnostics пропущена. Локальные символы и сборка создаются.
- **Android Debug certificate** в `apksigner` — ожидаемый результат без release-keystore.
- Если появятся предупреждения об устаревших Surface-шейдерах, проверьте, не были ли снова импортированы примеры TMP: игровой проект их больше не содержит.

## Ручная проверка после изменений

1. В `MainMenu` проверить обе кнопки перехода; в собранной Windows-версии — также выход из приложения.
2. В `ParamsSelection` проверить пресеты Easy/Medium/Hard, пользовательский режим и возврат к Easy при его выключении. Для троек убедиться, что подписи показывают 12/15/18, а поле содержит полные тройки.
3. Запустить пары и тройки. Первые 3 секунды карточки открыты, таймер стоит; во время закрытия нажатия не принимаются. Затем начинается отсчёт.
4. Открыть пару и тройку мышью. Проверить совпадение, несовпадение, уменьшение ходов и победу на последнем ходе. Во время закрытия неправильной группы и во время секундного ожидания сравнения повторные нажатия не должны открывать карточки.
5. Проверить поражение по времени и по нулю ходов, кнопки «Заново» и «В меню» с экрана результата.
6. Поставить паузу в `Playing`, `Resolving`, во время начального показа и во время сообщения о перемешивании. После продолжения должен восстановиться именно предыдущий этап; таймер, сообщение и анимация продолжаются с того же места.
7. Интенсивно нажимать на карточки непосредственно перед 28,5 секунды активного времени и во время сообщения. В момент перехода в перемешивание ввод должен заблокироваться без исключений: ни одна карточка не остаётся открытой после сообщения, все карточки после перестановки лежат рубашкой вверх и реагируют с первого нажатия. После скрытия сообщения таймер продолжает отсчёт.
8. Проверить, что перемешивание происходит один раз, а при лимите времени меньше 28,5 секунды партия заканчивается по таймеру без него.
9. В `Training` пролистать шаги вперёд и назад через границу списка и вернуться в меню.
10. На Android проверить касания; на iOS — сборку и подпись Xcode-проекта на macOS.
