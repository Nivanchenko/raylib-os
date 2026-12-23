# Quickstart

1. Из корня выполнить `dotnet build src/raylibos/raylibos.csproj` и `oscript -check` для затронутых OneScript-файлов.
2. Запустить логические сценарии `testWorld.os`, `testRaycast.os`, `testEditing.os`, `testInventory.os`, `testMining.os`, `testPlayer.os` из `examples/minecraft/tests`. Ожидаются завершающие сообщения OK.
3. Запустить `examples/minecraft/tests/testLighting.os` и `examples/minecraft/app.os`. Проверить небо, грани, HUD, края и непрерывность ряби по SC-001–SC-004.
4. Выполнить `oscript examples/minecraft/tests/testPerformance.os`. Сверить оба рабочих профиля со SC-005. Шахматный профиль использовать для диагностики.
