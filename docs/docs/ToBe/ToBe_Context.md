```puml
@startuml
title Warmhouse To-Be Context Diagram

!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Context.puml

Person(user, "User", "Пользователь\n(веб/мобильный UI)")

System_Boundary(UserHome, "Дом пользователя") {
    System(devices, "Smart Devices", "Различные устройства умного дома\nАвтоматическая авторизация в системе")
}

System_Ext(partners, "Partners", "Партнёры\n(производители устройств)")

System(warmhouse, "Warmhouse SaaS", "Экосистема умного дома\n*WebUI для пользователя\n*API Управление устройствами\n*Сервис агрегации телеметрии устройств")

Rel(user, warmhouse, "Управление устройствами, сценариями,\nпросмотр телеметрии через Web/Mobile UI")
Rel(devices, warmhouse, "Автоматическая авторизация и передача телеметрии\nчерез интернет")
Rel(warmhouse, partners, "Интеграция (REST)")

@enduml
```