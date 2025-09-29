```puml
@startuml
title Device Service - Code Level (C4 Level 4)

class DeviceController {
  +createDevice(dto: DeviceDTO): Device
  +getDevice(id: UUID): Device
  +sendCommand(id: UUID, command: Command): void
}

class DeviceManager {
  -repository: DeviceRepository
  -publisher: CommandPublisher
  +register(dto: DeviceDTO): Device
  +updateStatus(id: UUID, status: Status): void
  +executeCommand(id: UUID, command: Command): void
}

class DeviceRepository {
  +findById(id: UUID): Device
  +save(device: Device): void
  +updateStatus(id: UUID, status: Status): void
}

class CommandPublisher {
  +publish(command: Command, deviceId: UUID): void
}

class Device {
  -id: UUID
  -type: String
  -status: Status
  -firmwareVersion: String
}

class Command {
  -type: String
  -payload: String
}

enum Status {
  ONLINE
  OFFLINE
  ERROR
}

DeviceController --> DeviceManager
DeviceManager --> DeviceRepository
DeviceManager --> CommandPublisher
DeviceRepository --> Device
DeviceManager --> Device
CommandPublisher --> Command
Device --> Status
@enduml

```