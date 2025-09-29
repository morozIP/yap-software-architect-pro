```puml
@startuml
title Warmhouse Diagram

left to right direction

!includeurl https://raw.githubusercontent.com/RicardoNiepel/C4-PlantUML/master/C4_Component.puml
!define DEVICONS https://raw.githubusercontent.com/tupadr3/plantuml-icon-font-sprites/master/devicons
!include DEVICONS/postgresql.puml
!include DEVICONS/go.puml

Person(user, "User", "Пользователь\n(веб/мобильный UI)")

System_Boundary(UserHome, "Дом пользователя") {
    left to right direction
    Container(devices, "Devices", "Датчики и реле\n(в домах)") 
    Person(installer, "Installer", "Специалист\n(установка/подключение)") 
}

System_Ext(partners, "Partners", "Партнёры\n(производители устройств)")

System_Boundary(LegacySystem, "Монолитное приложение\n(Go + PostgreSQL)") {
    Container(monolith, "Монолит", "golang", ": API + Бизнес-логика\n(управление отоплением,\nпросмотр температуры)", $sprite="go")
    ContainerDb(db, "Database", "Postgres", "общая БД)", $sprite="postgresql")
}


Rel(user,monolith,"HTTP(S) (просмотр температуры,\nкоманды управления)")
Rel(installer, monolith, "Дополнительные манипуляции")
Rel(installer, devices, "Ручная регистрация\nи настройка устройств")
Rel_U(monolith, devices, "Синхронные запросы / \n(запрос температуры, команды) \n Ответы / измерения\n(температура)")
Rel(monolith, db, "SQL (чтение / запись конфигов,\nлоги, телеметрия)")
Rel(monolith, partners, "Partners : Интеграция (REST)")
note right of installer
  Требуется выезд специалиста
  → рост стоимости продукта
end note
note right of LegacySystem
Текущая модель (As-Is):
- Монолит (всё в одной БД)
- Синхронное общение с устройствами
- Нет самообслуживания (онбординга)
- Ограниченное масштабирование
end note
@enduml
```