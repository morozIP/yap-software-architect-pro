```puml
@startuml
title Warmhouse To-Be Container Diagram

top to bottom direction

!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Context.puml
!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Component.puml

Person(user, "User", "Пользователь\n(веб/мобильный UI)")

System_Boundary(UserHome, "Дом пользователя") {

    System_Boundary(device, "Smart Device") {
        Container(device_deviceModule, "Device Module + DB", "????", "Модуль управления устройствам")
    }    
}

System_Ext(partners, "Partners", "Партнёры\n(производители устройств)")

System_Boundary(warmhouse, "Warmhouse SaaS") {
    Container(warmhouse_webUi, "Web UI", "React SPA","Web UI Пользователя для управления устройствами")
    Container(warmhouse_authService, "Auth Service", ".Net IdentityServer", "Auth server")
    Container(warmhouse_deviceService, "Device Service", "????", "Управление устройствами")
    Container(warmhouse_telemetryService, "Telemetry Service", "????", "Сервис работы с телеметрией")
    Container(warmhouse_gateWay, "API Gateway", "????", "Входная точка в систему + IoT Hub?")
    Container(warmhouse_messageBroker, "Message Broker", "????", "Очередь для асинхронного взаимодействия")
    Container(db, "DB any", "????", "Свои базы данных под каждый микросервис")
}

Rel(user, warmhouse_webUi, "Управление устройствами, сценариями,\nпросмотр телеметрии через Web/Mobile UI")
Rel(device, warmhouse_gateWay, "Автоматическая авторизация и передача телеметрии\nчерез интернет")
Rel_L(warmhouse_webUi, warmhouse_gateWay,"")
Rel(warmhouse_webUi, warmhouse_authService,"")
Rel(warmhouse_gateWay, warmhouse_authService,"")
Rel(warmhouse_gateWay, warmhouse_deviceService,"")
Rel(warmhouse_authService, db,"")
Rel(warmhouse_gateWay, warmhouse_telemetryService,"")
Rel(warmhouse_telemetryService, warmhouse_messageBroker,"")
Rel(warmhouse_telemetryService, db,"")
Rel(warmhouse_deviceService, warmhouse_messageBroker,"")
Rel(warmhouse_deviceService, db,"")
Rel(warmhouse_deviceService, partners, "Интеграция (REST)")

@enduml
```