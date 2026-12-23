# Tasks — Расширение воксельной сцены и дневное освещение

## Phase 1 — Setup

- [x] T001 Подготовить `specs/020-minecraft-scene-lighting/plan.md` и проверить требования.

## Phase 2 — Foundation

- [x] T002 Зафиксировать размеры, ID материалов и границы изменений в `specs/020-minecraft-scene-lighting/data-model.md` и `specs/020-minecraft-scene-lighting/contracts/demo.md`.

## Phase 3 — User Story 1 (P1)

**Independent Test** — облететь четыре дерева, проверить края и установить по одному добытому блоку каждого нового типа.

- [x] T003 [P] [US1] Расширить сетку, создать траву и четыре кроны, использовать размеры мира в луче и проверить границы в `examples/minecraft/Классы/Мир.os`, `examples/minecraft/Модули/ВоксельныйЛуч.os`, `examples/minecraft/tests/testWorld.os` и `examples/minecraft/tests/testRaycast.os`.
- [x] T004 [P] [US1] Провести ID 4/5 и клавиши 6/7 через добычу, запасы, установку и HUD в `examples/minecraft/Классы/Инвентарь.os`, `examples/minecraft/Модули/Редактирование.os`, `examples/minecraft/Модули/Добыча.os`, `examples/minecraft/app.os` и логических тестах инвентаря, добычи и редактирования.
- [x] T005 [P] [US1] Добавить изображения граней травы и рисунок листвы в `examples/minecraft/Модули/Отрисовка.os` и `resources/shaders/minecraft/blocks.fs`.

## Phase 4 — User Story 2 (P1)

**Independent Test** — осмотреть небо, сравнить грани, изменить положение камеры и размеры окна.

- [x] T006 [US2] Добавить дневное небо, общую ориентацию солнца и рассеянный свет в `examples/minecraft/Модули/Отрисовка.os` и `resources/shaders/minecraft/`.
- [x] T007 [US2] Подключить фон в `examples/minecraft/app.os` после T004 и обновить оконную пробу `examples/minecraft/tests/testLighting.os`.

## Phase 5 — User Story 3 (P2)

**Independent Test** — наблюдать непрерывность ряби и изменение блика с двух сторон пруда.

- [x] T008 [US3] Добавить рябь и блик по направлению на солнце и камеру в `resources/shaders/minecraft/blocks.fs` и `examples/minecraft/Модули/Отрисовка.os` после T006.

## Final Phase — Validation and Documentation

- [x] T009 Адаптировать профили для новых размеров в `examples/minecraft/tests/testPerformance.os` и измерить стартовую и отредактированную сцены.
- [x] T010 Проверить сборку, логические сценарии, окно и зафиксировать открытые пункты в `specs/020-minecraft-scene-lighting/manual-checklist.md`.
- [x] T011 Обновить `examples/minecraft/README.md`, `specs/README.md` и статус в `specs/020-minecraft-scene-lighting/spec.md`.

## Dependencies & Execution Order

T003 и T004 выполняются параллельно по общему контракту. T005 и T006 принадлежат одному исполнителю, после них T008. Ввод и рендер в `app.os` интегрируются последовательно в T004 и T007. После интеграции выполняется оконная и итоговая проверка.
