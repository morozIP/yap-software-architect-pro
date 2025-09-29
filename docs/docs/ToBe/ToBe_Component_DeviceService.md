```puml
@startuml
title Device Service Component Diagram (C4 Level 3)

!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Context.puml
!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Component.puml


Container(gateway, "API Gateway", "???", "Единый вход")
Container(telemetry, "Telemetry Service", "???", "Обработка данных")
ContainerQueue(messagebroker, "Message Broker", "Kafka/RabbitMQ", "Шина событий (команды/статусы)")
ContainerDb(dbDevice, "Device DB", "PostgreSQL", "База данных метаданных устройств")

Container_Boundary(DeviceService, "Device Service (???)") {
    Component(api, "Device API Controller", "REST Controller", "Приём синхронных HTTP-запросов (CRUD, Commands)")
    Component(manager, "Device Manager", "Business Logic", "Основная логика: регистрация, обновление, проверка статуса")
    Component(command_publisher, "Command Publisher", "Event Publisher", "**Публикация команд** в Message Broker")
    Component(status_listener, "Status Listener", "Event Listener", "**Обработка статусов** (обновление поля status в БД)")
    Component(repo, "Device Repository", "Data Access", "Слой доступа к данным (работа с Device DB)")
}

Rel(gateway, api, "Синхронный (REST) Запрос: /devices, /devices/{id}/command")

Rel(api, manager, "Вызов функций управления устройством/командой")
Rel(manager, command_publisher, "Отправка команды для публикации")
Rel(manager, repo, "Чтение/Запись данных устройства")
Rel(repo, dbDevice, "SQL Запросы")

Rel(command_publisher, messagebroker, "Публикация Command (например, TOGGLE_POWER) -> для Device Module")
Rel(messagebroker, status_listener, "Получение Device Status (например, Power ON/OFF)")
Rel(status_listener, manager, "Обновление статуса устройства")

@enduml
```