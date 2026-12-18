# Variant 6 — Fuel Supply System

Лабораторна робота №5: модульна організація моделі автоматичної системи паливоподачі (.NET 10, MQTTnet 5.2.0.1603).

## Структура solution

- `FuelSupply.Core` — бібліотека класів предметної області.
  - `Sensors` — базові та конкретні класи аналогових і дискретних датчиків.
  - `Control` — класи аналогових і дискретних вихідних сигналів.
  - `FuelSupplySystem.cs` — клас системи паливоподачі.
- `lab3` — консольний застосунок, підключає бібліотеку через ProjectReference і виконує MQTT-публікацію.

MQTT-теми, формат JSON, період опитування та кількість циклів з ЛР4 не змінено.

## Запуск

1. Встановіть Mosquitto та запустіть локальний брокер на 127.0.0.1:1883. Якщо він вже працює як служба Windows, вдруге запускати його не потрібно.
2. У PowerShell відкрийте підписку:

```powershell
& "C:\Program Files\mosquitto\mosquitto_sub.exe" -h 127.0.0.1 -p 1883 -t "fuelSupply/1/sensors/#" -v
```

3. Відкрийте `lab3.slnx` у Visual Studio або виконайте з кореня репозиторію:

```sh
dotnet restore lab3/FuelSupply.csproj
dotnet run --project lab3/FuelSupply.csproj
```

Програма передає дев'ять повідомлень за цикл, всього 10 циклів із паузою 2 секунди між ними. Кожне повідомлення містить `value`, `unit` та `measuredAtUtc`. Для дискретних датчиків значення 0/1, одиниця вимірювання — порожній рядок.

## MQTT-теми

Префікс: `fuelSupply/1/sensors/`.

| Суфікс теми | Одиниця |
| --- | --- |
| level | % |
| temperature | °C |
| pressure/afterPump | bar |
| pressure/afterFilter | bar |
| flow | L/min |
| pump/speed | rpm |
| controlValve/position | % |
| pump/state | безрозмірний 0/1 |
| shutoffValve/state | безрозмірний 0/1 |

## Самоперевірка моделі

```sh
dotnet run --project lab3/FuelSupply.csproj -- --self-test
```

Цей режим не потребує MQTT-брокера. Датчики незалежно генерують умовні значення. Логіку класів датчиків і вихідних сигналів з ЛР3 залишено без змін; змінено лише їх розташування та простори імен. Реального промислового керування обладнанням немає.
