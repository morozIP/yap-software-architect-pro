```puml
@startuml
title WarmHouse – ER Diagram (To-Be, без сценариев)

entity User {
  * uid : UUID <<PK>>
  --
  email : varchar
  first_name : varchar
  last_name : varchar
  password_hash : varchar
}

entity Home {
  * uid : UUID <<PK>>
  --
  user_id : UUID <<FK>>
  name : varchar
  location : varchar
}

entity Room {
  * uid : UUID <<PK>>
  --
  home_id : UUID <<FK>>
  name : varchar
  type : varchar
}

entity Device {
  * uid : UUID <<PK>>
  --
  room_id : UUID <<FK>>
  partner_id : UUID <<FK>>
  serial_number : varchar
  model : varchar
  name : varchar
  description : varchar
  status : varchar
  settings : json
  registered_at : datetime
  last_seen : datetime
}

entity Partner {
  * uid : UUID <<PK>>
  --
  name : varchar
  api_url : varchar
  contact : varchar
}

entity TelemetryData {
  * id : UUID <<PK>>
  --
  device_id : UUID <<FK>>
  metric : varchar
  value : float
  unit : varchar
  timestamp : datetime
  received_at : datetime
}

entity Command {
  * id : UUID <<PK>>
  --
  device_id : UUID <<FK>>
  type : varchar
  payload : json
  status : varchar
  created_at : datetime
  executed_at : datetime
}

User ||--o{ Home : owns
Home ||--o{ Room : has
Room ||--o{ Device : has
Partner ||--o{ Device : provides
Device ||--o{ TelemetryData : sends
Device ||--o{ Command : receives

@enduml

```