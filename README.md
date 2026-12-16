# PazzleUmineko

Паззл-игра (jigsaw) на **Unity 6** с меню, выбором уровня, настройками, сохранениями и отдельной сценой-«хоррор» от первого лица.

> **Что это за репозиторий.**
> Это публичный снимок **игрового кода** проекта (папка `Assets/!PazzleUmineko/**`). Он служит и витриной кода, и точкой отката при рефакторинге. Сторонние и крупные ассеты (исходные PSD, VRM-модель, сторонние арт-пакеты и т.п.) намеренно **не включены**, поэтому проект **не запускается «как есть» из коробки** — см. раздел «Зависимости».

## Стек

- **Unity 6000.7.0f1**, Universal Render Pipeline (URP)
- Input System, Addressables, Cinemachine, AI Navigation (NavMesh), ProBuilder, TextMesh Pro, UI Toolkit
- UniTask, DOTween, NaughtyAttributes, Easy Text Effects, UniVRM (VRM), ProceduralToolkit

## Архитектура (кратко)

- **`ServiceLocator` + `IService`** — лёгкий DI-контейнер; сервисы регистрируются на время жизни сцены.
- **`FSM` / `FsmState` / `Parameter*` / `Condition*` / `Transition`** — собственный фреймворк конечных автоматов (без Unity-зависимостей, состояние описывается кодом).
- **`ISpace<Transform>`** — «пространства» для перетаскивания (игровое поле `PazzleBoard` и пул фишек `PoolPazzle`).
- **`Bootstrap_*`** — точки входа (composition root) каждой сцены.
- **`SceneLoaderService` / `SwitchesScenes`** — загрузка и переходы сцен через Addressables.
- **`SaveManager` / `FileManager` / `Settings`** — сохранения игры и настроек в JSON.

## Поток сцен

```
Boot → LoadingScreen → Background / GeneralMenu → выбор уровня → PazzleGameplay → HorrorBeatrice
```

## Структура

```
Assets/!PazzleUmineko/
├─ Scripts/    — весь код игры
├─ Scenes/     — сцены (Boot, LoadingScreen, Background, GeneralMenu, PazzleGameplay, HorrorBeatrice)
├─ Prefabs/    — префабы (Level, Pazzle)
├─ Materials/  — материалы
├─ Shaders/    — шейдеры/ShaderGraph
├─ Icons/      — иконки
├─ Settings/   — настройки рендера/качества
├─ SO/         — ScriptableObject-данные уровней (LevelSO)
├─ Meshes/     — меши/анимации
└─ Textures/   — текстуры и спрайты
```

## Зависимости (что нужно, чтобы действительно запустить)

- **UPM-пакеты** подтягиваются автоматически из `Packages/manifest.json`.
- **DOTween** (`Assets/Plugins/Demigiant/DOTween`) — в этот репозиторий не входит; установите отдельно.
- Сторонние ассеты (Starter Assets, паки анимаций, часть текстур) исключены — сцены будут содержать отсутствующие ссылки.

## Лицензия

Лицензия явно не задана: код предоставлен как есть, все права принадлежат автору, если не указано иное.
(При желании легко добавить файл `LICENSE`, например MIT, только для исходного кода.)
