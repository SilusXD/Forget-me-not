# Документация Forget-me-not

| Документ | О чём он |
|---|---|
| [gameplay.md](gameplay.md) | Правила, этапы партии, таймеры, пауза, перемешивание и результат |
| [scripts.md](scripts.md) | Ответственность скриптов, сериализованные связи и точки входа |
| [build.md](build.md) | Сцены, префабы, ввод, URP, build profiles, сборка и ручная проверка |
| [ui-toolkit.md](ui-toolkit.md) | UXML/USS, Panel Renderer, локализация и адаптивные результаты |
| [testing.md](testing.md) | Обязательный чек-лист регрессионного тестирования, включая UI и Device Simulator |

## Как устроена игра

```text
MainMenu ──► ParamsSelection ──► Game
   │                              ▲
   └────────► Training            │
                 │                │
                 └────► MainMenu  └── Restart / ExitToMenu
```

Все четыре сцены — обычные одноимённые файлы в `Assets/Scenes`. Общего `DontDestroyOnLoad` нет. Выбор правил на экране настройки превращается в неизменяемый снимок `GameRules`; он хранится в `GameSession.Rules` до запуска следующей партии.

Логика разделена по ролям:

1. **Правила и вычисления** — `GameRules`, `GameSession`, `BoardLogic`, `RoundRules`. Не зависят от сцены и покрыты EditMode-тестами.
2. **Ход партии** — `GameRound` на `GameController`. Только он меняет этап, остаток времени и ходов, запускает и отменяет корутины и начисляет результат.
3. **Представление** — `Card`, `CardsSpawner`, `GameJudge`, `Pause`, `MessageController`. Показывают состояние и выполняют команды контроллера.
4. **Навигация, настройка и локализация** — `SceneNavigator`, `SetupController`, `SetupSelection`, `TrainingController`, `Localization`.

Основные связи:

```text
SetupController ──создаёт──► GameSession.Rules
                                   │ читает при Start
                                   ▼
Pointer ──► GameRound ──► Card (вид и геометрия)
                │  │
                │  ├──► CardsSpawner (создание поля и перестановка позиций)
                │  ├──► GameJudge (текст и экран результата)
                │  ├──► Pause (меню и иконка паузы)
                │  └──► MessageController (слой сообщения UI Toolkit)
                ▼
          Time.timeScale / результат
```

## Правила чтения кода

- Игровые классы находятся в глобальном пространстве имён. Чистая логика вынесена в одну сборку `Game.Core` (`Assets/Scripts/Core/Game.Core.asmdef`), остальные скрипты входят в стандартную `Assembly-CSharp`.
- `[SerializeField] private` означает ссылку из Inspector сцены или префаба. Переименование поля без правки YAML-ссылок нарушит настройку компонента.
- Карточки не имеют собственного `Update` и не включают коллайдеры как флаг доступности. `GameRound.Update` один раз читает указатель и принимает нажатие только в этапе `Playing`.
- Задержки этапов принадлежат одной корутине `GameRound`. Если партия заканчивается, корутина останавливается; пауза замораживает её через `Time.timeScale`.
- Legacy Animation Events используются только для смены спрайта в середине переворота. Доступность ввода и результат от событий анимации не зависят.
- Статические правила сбрасываются при старте Play Mode, даже если в редакторе отключена перезагрузка домена.

## С чего начать изучение

1. `Assets/Scripts/Core/GameRules.cs` и `BoardLogic.cs` — правила, колода, раскладка и результат.
2. `GameRound.cs` — полный жизненный цикл партии.
3. `SetupController.cs` и `SceneNavigator.cs` — выбор правил и переходы между сценами.
4. `docs/gameplay.md` — порядок этапов и пограничные случаи.
