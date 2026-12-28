# Скрипты и функции

Все игровые скрипты лежат в `Assets/Scripts`. Ниже описаны назначение каждого файла, важные поля и поведение каждого метода. Unity сама вызывает методы `Awake`, `Start`, `Update`; остальные методы вызываются кодом, кнопками UI или Animation Events.

## Быстрый указатель

| Скрипт | Где используется | Ответственность |
|---|---|---|
| `CameraSize.cs` | Камеры `MainMenu`, `ParamsSelection`, `Game` | Подгонка ортографической камеры под портретный экран |
| `Card.cs` | `Card.prefab` | Нажатие, переворот и доступность одной карточки |
| `CardCollector.cs` | `GameController` в `Game` | Сравнение группы, удаление/закрытие, скрытие при перемешивании |
| `CardsSpawner.cs` | `GameController` в `Game` | Создание поля, показ на старте, перемешивание |
| `GameVariables.cs` | `GameController` в `Game` | Текущее состояние партии |
| `GameProperties.cs` | Статический класс | Выбранные правила и константы раскладки |
| `GameJudge.cs` | `GameController` в `Game` | Часы, ходы, победа и поражение |
| `Pause.cs` | `Pause` и `Continue` в `Game` | Пауза и продолжение партии |
| `MessageController.cs` | `GameController` в `Game` | Создание сообщения о перемешивании |
| `MessageBox.cs` | `MessageBox.prefab` | Отображение и удаление сообщения |
| `RestartGameScene.cs` | `Restart` в `Game` | Перезапуск текущей сцены |
| `ExitToMenu.cs` | Кнопки меню в `Game`, `ParamsSelection`, `Training` | Возврат в `MainMenu` |
| `TrainingController.cs` | `TrainingController` в `Training` | Листание обучающих слайдов |
| `ModeSelection.cs` | `Mode` в `ParamsSelection` | Выбор пар или троек |
| `ParamsSelection.cs` | `Easy`, `Medium`, `Hard` в `ParamsSelection` | Состояние и запись ограничений партии |
| `ToggleButtonCustom.cs` | `CustomToggle` в `ParamsSelection` | Анимация пользовательского переключателя |
| `LoadSceneParamsSelection.cs` | Кнопка старта в `MainMenu` | Переход к настройке партии |
| `LoadSceneTraining.cs` | Кнопка обучения в `MainMenu` | Переход к обучению |
| `LoadSceneGame.cs` | Кнопка старта в `ParamsSelection` | Загрузка игровой сцены |
| `ExitGame.cs` | Кнопка выхода в `MainMenu` | Завершение приложения |

## `CameraSize.cs`

**Назначение:** сохранить композицию портретного интерфейса и игрового поля на экранах с разным соотношением сторон. Компонент установлен на `Main Camera`; камера должна иметь тег `MainCamera`, потому что код обращается к `Camera.main`.

**Константы:** `TargetSizeX = 720`, `TargetSizeY = 1280` — эталонное разрешение; `HalfSize = 200` — делитель для расчёта ортографического размера.

| Метод | Когда вызывается | Что делает |
|---|---|---|
| `Awake()` | При создании объекта камеры | Вызывает `CameraResize()`. |
| `CameraResize()` | Из `Awake` | Вычисляет `screenRatio = Screen.width / Screen.height` и `targetRatio = 720 / 1280`. Если экран шире эталона, вызывает `Resize()` без множителя. Если уже, вычисляет `targetRatio / screenRatio` и передаёт как `differentSize`. |
| `Resize(float differentSize = 1.0f)` | Из `CameraResize` | Устанавливает `Camera.main.orthographicSize = 720 / 200 × differentSize`, то есть базово `3.6` с поправкой на узкий экран. |

## `Card.cs`

**Назначение:** компонент одной игровой карточки. Требует `SpriteRenderer` и `BoxCollider2D`, также использует компонент `Animation` из префаба. После миграции ввод идёт через Input System, legacy `OnMouseDown` не используется.

**Поля:** `_variables` — ссылка на состояние партии; `_spriteRenderer`, `_animation`, `_boxCollider2D` — компоненты карточки; `_frontSprite`, `_backSprite` — изображения лица и рубашки; `_cardCollector` — посредник сравнения. `Index` — публичное свойство только для чтения, номер изображения; `isBackSide` — `true`, когда показана рубашка.

| Метод | Когда вызывается | Что делает |
|---|---|---|
| `Awake()` | Инициализация экземпляра префаба | Находит `GameVariables` через `FindAnyObjectByType`, получает локальные компоненты `SpriteRenderer`, `Animation`, `BoxCollider2D`. |
| `Update()` | Каждый кадр | Если коллайдер выключен, сразу выходит. Читает `Pointer.current`; при `press.wasPressedThisFrame` переводит `pointer.position` из экранных координат в мировые через `Camera.main.ScreenToWorldPoint` и проверяет `BoxCollider2D.OverlapPoint`. При попадании и наличии свободного места в группе сбрасывает `cardsIsCompared`, отключает свой коллайдер, переворачивает карточку, добавляет себя в `openedCards`. Если группа набрана, планирует `CardCollector.CompareCards` через 1 секунду. |
| `Settings(int index, Sprite front, Sprite back)` | Из `CardsSpawner.Spawn` сразу после `Instantiate` | Запоминает `Index`, передний спрайт и рубашку; текущий спрайт renderer становится рубашкой. |
| `CardAnimation()` | При показе/скрытии поля, клике, закрытии и перемешивании | Инвертирует `isBackSide`. Если теперь рубашка — запускает клип `ToBack`, иначе `ToFront`. |
| `ChangeSpriteCard()` | Только Animation Event клипов `ToFront` и `ToBack` в середине переворота | По текущему `isBackSide` подставляет `_frontSprite` или `_backSprite`. Из обычного кода напрямую не вызывается. |
| `EnableCollider()` | Из кода и Animation Event `ToBack` | Включает `BoxCollider2D`, снова разрешая нажатия. |
| `DisableCollider()` | Из кода | Выключает `BoxCollider2D`, блокируя повторное нажатие и проверку указателя. |
| `SetCardCollector(CardCollector cardCollector)` | Из `CardsSpawner.Spawn` | Сохраняет ссылку на общий коллектор, которому карточка делегирует сравнение. |

## `CardCollector.cs`

**Назначение:** правила сравнения и общая блокировка карточек. Находится на `GameController`.

**Поле:** `_variables` — найденный в `Awake` объект `GameVariables`.

| Метод | Что делает |
|---|---|
| `Awake()` | Находит `GameVariables`. |
| `IsCardsOpened()` | Возвращает `true`, когда `openedCards.Count == GameProperties.countOfClosedCards`. |
| `CompareCards()` | Берёт снимок всех активных `Card`, отключает им коллайдеры. Проверяет, что `Index` всех карточек в `openedCards` одинаков. При совпадении вызывает `DeleteCards`; если в снимке было ровно `countOfClosedCards` объектов, ставит `cardsIsDeleted = true`. При несовпадении вызывает `CloseCards()`. Затем уменьшает `countOfSteps` на 1, ставит `cardsIsCompared = true` и снова включает коллайдеры объектам снимка. |
| `CloseCards(List<Card> cardsToClose)` | Переворачивает рубашкой вверх только переданный список карточек. Используется при перемешивании для видимых карточек. Список `openedCards` здесь не очищается. |
| `CloseCards()` | Переворачивает все карточки из `openedCards` и очищает список. Используется после неудачного сравнения. |
| `DeleteCards()` | Для всех `openedCards` вызывает `Destroy(card.gameObject)`, удаляет ссылки из `GameVariables.cards` и очищает `openedCards`. |
| `HideCards()` | Ставит `startTimer = false`, отключает коллайдеры всех оставшихся карточек и сдвигает их по `z` на `+1`. Вызывается из `MessageController` при перемешивании. |
| `ShowCards()` | Включает коллайдеры карточек из `GameVariables.cards`, сдвигает их по `z` на `−1` и устанавливает `startTimer = true`. Вызывается отложенно из `MessageController`. |

## `CardsSpawner.cs`

**Назначение:** генерирует игровое поле из префаба, показывает его игроку до старта таймера и один раз перемешивает оставшиеся карточки. Находится на `GameController` вместе с `CardCollector`.

**Сериализованные поля:** `cardPrefab` — ссылка на `Card.prefab`; `backSprite` — рубашка; `allSprites` — список передних спрайтов, индексируемый значением `Index`. **Ссылки:** `_cardCollector` берётся с того же объекта, `_variables` и `_messageController` находятся в `Awake`.

| Метод | Когда вызывается | Что делает |
|---|---|---|
| `Awake()` | Инициализация | Находит `GameVariables` и `MessageController`, получает `CardCollector` через `GetComponent`. |
| `Start()` | Перед первым кадром сцены | Вызывает `Spawn`, затем приватный `ShowCards`; планирует приватный `HideCards` через `GameProperties.showCardsTime`. |
| `Update()` | Каждый кадр до отключения компонента | Проверяет `time <= originalTime - shuffleTime`. При срабатывании отключает коллайдеры всем оставшимся карточкам, планирует `ShuffleCards` через 1,5 секунды и ставит `enabled = false`, чтобы условие не сработало повторно. |
| `ShowCards()` | Только из `Start` | Для каждой созданной карточки отключает коллайдер и вызывает `CardAnimation`, открывая лицо на время запоминания. Это отдельный метод от публичного `CardCollector.ShowCards`. |
| `HideCards()` | Отложенно из `Start` | Для каждой карточки переворачивает её обратно, включает коллайдер и ставит `startTimer = true`. Это отдельный метод от `CardCollector.HideCards`. |
| `Spawn()` | Из `Start` | Получает случайные индексы, вычисляет округлённое вниз число карточек `((rows × columns) / groupSize) × groupSize`, создаёт экземпляры префаба, задаёт имя, коллектор, координаты и спрайты, добавляет каждую карточку в `GameVariables.cards`. |
| `GetListRandomIndexes()` | Из `Spawn` | Создаёт `rows × columns / countOfClosedCards` групп; каждую группу повторяет `countOfClosedCards` раз; перемешивает индексы проходом Фишера — Йетса через `UnityEngine.Random.Range(i, count)`. Возвращает список индексов изображений. |
| `ShuffleCards()` | Отложенно из `Update` | Показывает сообщение и убирает карточки через `MessageController.ShowMessageShuffle`, переворачивает все карточки с `isBackSide == false` через `CloseCards(List)`, выключает таймер и через 1,5 секунды планирует `Shuffle`. |
| `Shuffle()` | Отложенно из `ShuffleCards`; приватный | Перемешивает позиции оставшихся карточек тем же алгоритмом обмена, включает им коллайдеры, очищает `openedCards` и снова запускает таймер. Состав карточек и их `Index` не меняются. |

## `GameVariables.cs`

**Назначение:** контейнер изменяемого состояния одной партии на объекте `GameController`.

**Поля:** `cards` — все живые карточки поля; `openedCards` — карточки, ожидающие сравнения; `time` — остаток времени; `countOfSteps` — остаток ходов; `cardsIsDeleted` — последнее сравнение удалило карточки и поле очищено; `cardsIsCompared` — сравнение завершено; `startTimer` — разрешён ли отсчёт времени.

**`Awake()`:** создаёт новые списки, копирует `GameProperties.originalTime` и `originalCountOfSteps`, сбрасывает три булевых флага в `false`. При новом запуске сцены создаётся новый экземпляр, поэтому состояние партии не переносится между перезапусками.

## `GameProperties.cs`

**Назначение:** статическая конфигурация. Не наследует `MonoBehaviour`, на объект не вешается.

- Константы раскладки: `positionX`, `offsetX`, `positionY`, `offsetY`.
- Изменяемые настройки: `countColumns = 4`, `countRows = 3`, `countOfClosedCards = 2`, `originalCountOfSteps = 10`, `originalTime = 45.0f`.
- Константы времени: `showCardsTime = 3.0f`, `shuffleTime = 28.5f`.

Методов нет. Значения читают `ModeSelection`, `ParamsSelection`, `GameVariables`, `CardsSpawner`, `Card` и `GameJudge`.

## `GameJudge.cs`

**Назначение:** часы, отображение лимитов и определение окончания партии. Находится на `GameController`.

**Сериализованные поля:** `_endMenu` — итоговое меню; `_pauseButton` — кнопка паузы, которую нужно заблокировать; `_imageVictoryOrDefeat` — `Image` результата; `_victory`, `_defeat` — спрайты; `_modes`, `_steps`, `_time` — объекты с `TMP_Text` для трёх показателей. **Ссылки:** `_variables` и `_pause` находятся в `Awake`.

| Метод | Когда вызывается | Что делает |
|---|---|---|
| `Awake()` | Инициализация | Находит `GameVariables` и один из компонентов `Pause`. |
| `Start()` | Перед первым кадром | Печатает число карточек в группе, для ходов и времени временно ставит `X`. |
| `Update()` | Каждый кадр | Каждый кадр выводит `countOfSteps`. Если `startTimer`, вычитает `Time.deltaTime` из `time` и выводит остаток как `m:ss`. Затем вызывает `CheckVictoryOrDefeat`. |
| `CheckVictoryOrDefeat()` | Из `Update`; публичный, можно вызвать вручную | При `time <= 0` показывает поражение. При очищенном поле, неотрицательном числе ходов и завершённом сравнении показывает победу. Иначе при оставшихся карточках, нуле или отрицательном запасе ходов и завершённом сравнении показывает поражение по ходам. |
| `ShowEndMenu(Sprite _VictoryOrDefeat)` | Из `CheckVictoryOrDefeat` | Только если `_endMenu` ещё выключен: отключает `Button` паузы, вызывает `_pause.PauseGame()` для остановки времени и карточек, назначает картинку результата и включает итоговое меню. Повторные вызовы ничего не меняют. |

## `Pause.cs`

**Назначение:** ручное управление паузой. В `Game` компонент присутствует на объектах `Pause` и `Continue`, поэтому у каждого экземпляра свои `_active` и `_cards`.

**Сериализованные поля:** `_gameMenu` — панель паузы; `_pause`, `_play` — спрайты иконки кнопки. `_cards` — временный список, заполняется при поиске карточек.

| Метод | Что делает |
|---|---|
| `ShowAndHide()` | Если `_active` истинно, вызывает `HideMenu`, иначе `ShowMenu`. Назначен обработчиком кнопки в сцене. |
| `ShowMenu()` | Инвертирует `_active` (при обычном старте становится `true`), включает `_gameMenu`, вызывает `PauseGame`, устанавливает спрайт `_play` на `Image` родительского объекта. |
| `HideMenu()` | Заново собирает активные карточки в `_cards`, инвертирует `_active`, выключает меню, сдвигает карточки на `z − 1`, включает коллайдеры, меняет иконку на `_pause`, ставит `Time.timeScale = 1.0f` и очищает временный список. |
| `PauseGame()` | Собирает активные карточки, сдвигает их на `z + 1`, отключает коллайдеры, устанавливает `Time.timeScale = 0.0f` и очищает список. Вызывается также из `ShowMenu` и `GameJudge.ShowEndMenu`. |

## `MessageController.cs`

**Назначение:** показать плашку о перемешивании и согласовать её с состоянием карточек.

**Сериализованные поля:** `_messageBoxPrefab`, `_textImage` (используется `ShuffleTI`), `_canvas`. **Ссылки:** `_variables` находится в `Awake`, но после этого не используется; `_cardCollector` используется для скрытия и возврата карточек.

**Методы:** `Awake()` находит `GameVariables` и `CardCollector`; `ShowMessageShuffle()` вызывает `CardCollector.HideCards`, создаёт экземпляр `MessageBox` под Canvas без изменения масштаба, передаёт ему картинку, планирует `HideMessage` через 3 секунды и `CardCollector.ShowCards` через 3 секунды.

## `MessageBox.cs`

**Назначение:** одно временное сообщение, создаваемое из `MessageBox.prefab`.

**Поле:** `_textImage` — дочерний `Image` объекта `TextImage`.

- `Awake()` ищет дочерний объект `TextImage` и получает его `Image`.
- `ShowMessage(Sprite textImage)` ставит позицию в ноль, перемещает объект на индекс слоя 3 среди соседей Canvas и назначает спрайт.
- `HideMessage()` уничтожает весь объект сообщения. Вызывается через `Invoke` из `MessageController`.

## Навигация и завершение работы

Эти небольшие скрипты назначены обработчиками `OnClick` кнопок.

| Скрипт и метод | Поведение |
|---|---|
| `LoadSceneParamsSelection.Load()` | `SceneManager.LoadScene("ParamsSelection")`. |
| `LoadSceneTraining.Load()` | `SceneManager.LoadScene("Training")`. |
| `LoadSceneGame.Load()` | `SceneManager.LoadScene("Game")`. |
| `ExitToMenu.ToMenu()` | Если `Time.timeScale < 1`, возвращает `1.0f`, затем загружает сцену по имени `"MainMenu"`. Сбрасывать время важно после паузы или конца партии. |
| `RestartGameScene.Restart()` | Если время остановлено, возвращает `Time.timeScale = 1.0f`, затем перезагружает активную сцену по `SceneManager.GetActiveScene().buildIndex`. |
| `ExitGame.GameExit()` | Вызывает `Application.Quit()`. В редакторе Unity эта кнопка не останавливает режим Play. |

## `ModeSelection.cs`

**Назначение:** записать в настройки размер сравниваемой группы. Компонент расположен на объекте `Mode`.

**Сериализованные поля:** `_twoCards`, `_threeCards` — объекты переключателей. В `Awake` у каждого ищется дочерний объект с точным именем `Text (TMP)`, из него берётся `TMP_Text`, а с корневого объекта — `Toggle`.

- `Awake()` получает тексты и переключатели.
- `Start()` вызывает `SetGameProperties`, чтобы применить стартовый выбор.
- `SetGameProperties()`: если включён `_twoCardsToggle`, парсит его подпись в `GameProperties.countOfClosedCards`; иначе если включён `_threeCardsToggle`, парсит подпись тройки. Значение должно быть целым числом 2 или 3.

## `ParamsSelection.cs`

**Назначение:** управление активными ограничениями сложности. В сцене `ParamsSelection` три таких компонента — на `Easy`, `Medium`, `Hard`.

**Сериализованные ссылки:** `_customSwitcher` — общий пользовательский переключатель; `_countCards`, `_time`, `_countSteps` — объекты трёх ограничений. Из их дочерних `Text (TMP)` читаются значения. В `Awake` также получаются четыре `Toggle`. Приватные `_countCardsIsOn`, `_timeIsOn`, `_countStepsIsOn` запоминают предыдущие состояния.

| Метод | Что делает |
|---|---|
| `Awake()` | Находит `Toggle` и тексты ограничений. |
| `Start()` | Копирует начальные состояния трёх переключателей в приватные поля и вызывает `SetGameProperties`. |
| `SetBaseDifficulty()` | Включает все три ограничения и синхронно устанавливает запомненные флаги в `true`. Вызывается из `ToggleButtonCustom` при выключении пользовательского режима. |
| `SelectDifficulty()` | Работает только когда пользовательский переключатель выключен. Если ранее выключенное ограничение включили, возвращает все три в `true`; иначе запоминает текущую комбинацию в приватных полях. |
| `SetGameProperties()` | Для каждого включённого ограничения обновляет настройки: `countRows = int.Parse(текст карточек) / countColumns`; `originalTime` парсит `m:ss` через `TimeSpan.ParseExact`; `originalCountOfSteps = int.Parse(текст ходов)`. Выключенные ограничения не меняют соответствующие статические поля. |

Методы `SelectDifficulty` и `SetGameProperties` многократно назначены в событиях кнопок и переключателей сцены. Поэтому значения должны оставаться целыми числами, а время — в формате `минуты:секунды`; иначе `Parse` выбросит исключение.

## `ToggleButtonCustom.cs`

**Назначение:** визуальное поведение пользовательского переключателя `CustomToggle`.

**Поля:** `_baseParamSelection` — компонент, которому делегируется сброс к базовой сложности; `_switcher` — объект с `Toggle` и `Animation`; `_onSprite`, `_offSprite` — картинки фона; `_cutomToggleImage` — `Image` этого объекта.

- `Awake()` получает `Image`, `Toggle` и `Animation`.
- `OnValueChanged()` вызывается событием переключателя. При включении играет `SwitchOn` и через 0,3 секунды планирует `ChangeSprite`. При выключении играет `SwitchOff`, планирует `ChangeSprite` и сразу вызывает `_baseParamSelection.SetBaseDifficulty()`.
- `ChangeSprite()` по текущему `_switcherToggle.isOn` ставит `_onSprite` или `_offSprite`.

## `TrainingController.cs`

**Назначение:** пошаговая инструкция в сцене `Training`.

**Сериализованные поля:** `_stepImage`, `_stepText` — объекты отображения; `_stepsSpites` — список спрайтов изображений (написание имени сохранено как в коде); `_stepsTexts` — список строк. Индексы двух списков должны соответствовать друг другу.

| Метод | Что делает |
|---|---|
| `Awake()` | Получает `RectTransform` и `Image` у `_stepImage`, `TMP_Text` у `_stepText`. |
| `Start()` | Вызывает `SetStepData` для элемента с индексом 0. |
| `Back()` | Уменьшает `_stepIndex`; с нулевого индекса переходит на последний. Затем обновляет изображение и текст. Назначен кнопкой «Назад». |
| `Next()` | Увеличивает `_stepIndex`; с последнего переходит на нулевой. Затем обновляет изображение и текст. Назначен кнопкой «Далее». |
| `SetStepData(Sprite sprite, string text)` | Вычисляет ширину как `высота RectTransform × ширина спрайта / высота спрайта`, задаёт горизонтальный размер через `SetSizeWithCurrentAnchors`, меняет спрайт и текст. |
