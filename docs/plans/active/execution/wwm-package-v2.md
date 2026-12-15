# Підтримка теки локалізації WWM Package v2

Статус: implemented, local validation passed. Межі та відкриття PR погоджено 2026-12-15.

Штатний профіль Code пройшов. Release build — 0 попереджень і 0 помилок. Усі 1275 тестів пройшли. Окремий запуск WwmStage10Tests — 130 із 130. Незалежний перегляд і регресії відновлення завершено.

## Причина та база

База: upstream main `3f9143e1bba5f213020906b87360d9ca180341aa`.
Steam depot 3564741 містить обидва EN targets у Package/HD/oversea/v2/locale. Хаб розпізнає лише попередній Package та LocalDataPatch.

## Scope

1. Додати точну PackageV2 layout за наявними ознаками гри, зберегти старі Package та LocalDataPatch і пріоритет офіційних Standard/Lite.
2. Використати чинний staging, snapshot і journal зі своїми точними root/layout/paths. Пропуск старого відновлення дозволений лише за підтверджених безпечних умов згідно з правилами даних. Не писати у фактичні інсталяції.
3. Синтетичні сценарії для detection, install, переходу, помилки й відкату. Code profile, незалежний перегляд, PR і перевірка CI точного SHA за наявності доступу. Merge і release лишаються власнику.
