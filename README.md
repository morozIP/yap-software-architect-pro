# Project_template

Это шаблон для решения проектной работы. Структура этого файла повторяет структуру заданий. Заполняйте его по мере работы над решением.

# Задание 1. Анализ и планирование

<aside>

Чтобы составить документ с описанием текущей архитектуры приложения, можно часть информации взять из описания компании и условия задания. Это нормально.

</aside

### 1. Описание функциональности монолитного приложения

**Управление отоплением:**

- Пользователи могут удалённо включать/выключать отопление в своих домах.

**Мониторинг температуры:**

- Пользователи могут просматривать текущую температуру в своих домах через веб-интерфейс.
- Система поддерживает мониторинг температуры. Система получает данные о температуре с датчиков, установленных в домах.

### 2. Анализ архитектуры монолитного приложения

- Язык программирования: Go
- База данных: PostgreSQL
- Архитектура: Монолитная, все компоненты системы (обработка запросов, бизнес-логика, работа с данными) находятся в рамках одного приложения.
- Взаимодействие: Синхронное, запросы обрабатываются последовательно.
- Масштабируемость: Ограничена, так как монолит сложно масштабировать по частям.
- Развертывание: Требует остановки всего приложения.

### 3. Определение доменов и границы контекстов

1. User & Access Domain
* **Auth Service** (.NET IdentityServer)
* **Web UI** (React SPA)
* **Ответственность:**
    * регистрация и авторизация пользователей,
    * хранение учетных данных,
    * управление доступом к устройствам и данным.

2. Device Management Domain
* **Device Service**
* **Device Module** (в доме)
* **DB (Device DB)**
* **Partners** (интеграция производителей)
* **Ответственность:**
    * автоматическая авторизация устройств,
    * хранение метаданных (модель, серийный номер, статус),
    * отправка команд (ON/OFF, SET VALUE),
    * взаимодействие с API партнёров.

3. Telemetry Domain
* **Telemetry Service**
* **DB (Telemetry DB)**
* **Message Broker** (для получения статусов и метрик от устройств)
* **Ответственность:**
    * сбор показаний (температура, состояние питания, датчики),
    * обработка и сохранение временных рядов,
    * агрегация для UI.

4. Integration Domain
* **API Gateway / IoT Hub**
* **Ответственность:**
    * единая точка входа для устройств и пользователей,
    * маршрутизация запросов к Device Service и Telemetry Service,
    * поддержка протоколов (MQTT, HTTP, WebSockets).

### **4. Проблемы монолитного решения**

- не удовлетворяет бизнесс требованиям планируемым к реализации в будущем
- вся логика в одном приложении что ведет за собой удорожание поддержки и развития жизненого цикла приложения
- текущая система управления устройствами страдает от отсутствия автоматизации, требуя дорогостоящих и неудобных выездов специалистов как для первичной интеграции, так и для последующего обновления, переподключения или устранения сбоев, что негативно влияет на затраты компании и конечную стоимость продукта для пользователя.


### 5. Визуализация контекста системы — диаграмма С4

[Диаграмма контекста](https://www.planttext.com?text=ZLLTJnj757tVNp6n-h1MSVQXVKAgb1HGOuccBeRs9H9QxC6ijDvrTyTjKHK9GmEjY8geUEX3cpRv1GRRnHYR_8MPlz1VqdFlh3-87Ia8QSSxC-UUU-wvTn-boazKinuwAb2X5D_wINqlRgPIh0P-BV7hZXFANILKB9AWjgT4DKXaHGLnv3WFWgWIDgkocOHYJwb6kknvYV_3mrgWzfexm4WgSQHaf1vMuhgt4LJyf1e_3MH3XjxAfuLIw4Tgwyjrh-wdIYPujRqIrnjnH3SQHEb1LUu64QYiVLDS-Uff-GEYg6R3hoQVU0q21qOXm6vX5oSAQIC9b4p7uQhoUzfB9sbCmdYDE5MrHARVXHcFkHErsEuu9PcaSUGIZIMHsy8ZXwV-Mz_fM_DIN-DvfTlcKFVezxF8nS-UllJq43kNki-dHkPKtuYjOZwNTvpoFkZLjp-Fcr7LJ_PTmdmIroN1Nk3IKEYt2z7FSddnaoFmzxwAqTuAfF0XQkAo0385xgfTvMm8u9aJC1leli2_EI1qtMFkGdU90iwy05d1Y9a4GGGhXI7hK1ol6V8r2FVCCI3R0EgRbZa4c3cY1LwDE8k1RdkSM1VBM_CRAFImrTSz3lHy8ipQZyfjmBD8WRYNicKcUziS07Hapl4y9SflmVyECDU8GU1zgnObnWHu-uQfN2tKVrtM_Cg-VKin_iHvedpBKBJg2Ow2MkB7lsFQ2Fv5B3uM9MkcyjVh-Kc1faMenr4Smibpo9HFBOQBQxHQ5ezBHO3fSqvb13rR1OxNuKgrML2cqKQYjsCIGj-1v1s4dRpImwLdaPN5jCY6f85WLOPSg0Dsm149c4ViZspVV0OsaESU-zKTjxf3_l6Ll-EdafXcwTfwmEBcLy2T4V6BUsZJ7WCggkjioD2sqKIIt9FDpP9RpWlt0-bIOWFhJ-JQDQTYNXDpHbMcO3E6dQt21Sj5LHYDpPArADIqo7s07b77iQdxytZJrjB_WDe9xf08t4eTsm7C-vZuW3GQZKvCx4WLNU1F6sXxQyOrCv5UWyl8lE0Bep7XQn3En8CSdg2Mc7dtFY75VHtpk2VqA-A0WuUCn4OSyhrCMFBW0ZZT7Yi-GvjiWvOGhZdXEzQjNaQO9NffIOpCpzZhq92W-cQUNn9P7_UO0yaqKzffe0MJGYmB_GTWwNvdMWRXRgoLDmaXYfNCPcUyAoPbXVVr6yxs4jMdc2qozXK93TfT0N_E3JhTnhN_ZdyNMGqE1R-bYJIqBwZuTaXr0JlWApAg2cBn3fNPKUJeDmWxWC1PWmrvlB5RXViuBHJJ_B9J4FUd2bhf2a7F1OroEayxDxOxwV0x7hB3pNRnk4PacZbd8k6XxXF2NwGCIT5cHdIt1Kv768nzFZUoOdE0IqXmG4CPwmvyGW2lR57udFq6P3I6t26_y3S3NquEdm7gtbIoHrZXq_m_)


# Задание 2. Проектирование микросервисной архитектуры


**[Диаграмма контекстов](https://www.planttext.com?text=dLHDQnfX4BxlhtZhQIs9U-cffpGVKA4fef5S0c7LbxYm7xBxsYIKWacX7bAmXHvwQqlFXOrnoQP6ynVc_KTzvjMa1lJGUfcTsPbdddbcLciZKMwike5lAK_vKkoxST2EkeaKUz7wfXHRKQZaYHBRddiKku5bFV72fjzjoMxiYxPIdUIvuyJkSUd8K-rk0uLnaqj2LMf6WLFrccxSYbvxiYDzP-lPUiLtGrNVVUK4Rg9aZD3Xl4MfmooiYeoJABGPQ4qKwZ05MFf6KnhhZtGDEwHKdrF6_a5emyteqg5RlBcat6HDz0NTY7gvM2XQLkqKdOB3pQWRjjpur6RCbr4W6VOBYcu5tIr57nIAugqby9j1s2tvnclA18Mr0Ag9xPbl27wd5ELZodNVjC-4Vg_FzBdk0VE6dnWPGH2T87H5Kq4ZRa_fGKYVQ8WCuy4oIARFw3UyWG2oUGce73rI_G4920y5Kd83dQ4mmx3l7iRTEL5s1oH3w0b-bVdZNCnKzr0rqPzXBrZ4EyEJuOUm8y0Q3IXVCiQ2glRn_Rq0z-_jr5otPZhzmWZJHonNIl1qNpRgPGwCURWLAq7UYmgoVXh640OSCw3bAmG7TeuQ-W4zUmY02Ejv1IS30QCb3pcRriXe8FAba_FWLUdFhtDnzdyYj8R5eJ6dfTnB3qmKPs3M0Brmp5ouWbVV39FHjO1cpcxKyF3brijWn-GUhlGHl_yvi9pNC6irGhJForj2w21SO8J0X9FWJZXbJcg1oy9LqjTPijd7VLkxkbFRCpUs8SCM_ody0G00)**

**[Диаграмма контейнеров](https://www.planttext.com?text=jLPDRzj64BtpLqnrab77klJKInB5GMCW3WJBHYu6X9Mui8cIN85SrX6A0BO39mS7K1laq4FHekWVa9MebcD9_WlBVzGtIqgs9TfGMvG6l9hbphotRpwaHx4MaKu2tz6UzYMz556mhv9OqhPwK9NqH8LQUA6CQDqJUv4874UhDcb5JQMr2iZr8jdIdWeTvoilRFc9AvF8ftsjs_6tbKea3jRsFBsVD14pQY6Q3FLQImMLBQyb8bUzy6HR-fKdtpoe-IBKEvlFAu68jOomrM1q-KgljPdW_n4-QAkGFIo0KvDHhC8oXrgbqWwM4bRpkvcOo_IzESVQDxtqs0pOtWtBC0Vch696U7DcXlRKE3qr5xIpiL9QSPnw1rX1ewgIq1LHfymndwb0SjYFS1gHkIgCtYsjq8-EGtZcOxZo1w_54Ue1KaVhrhJ7ANzcISlFDh9bKxc9puwP2sKsVKthLRxdGppslh-2oUVq3RCYB5VfeUc1sYM8ZSqmxM8pFKgFiJqn5_o9UPiHxilWh_cVytfszwUlTBaDeg0J8tej_vWhsqiFuJzEVyPwoefUsR13oD5d6i2pWfXX0MgXn0VJ2WR0TJNNXQZFDBhMPtQuSI2REnwxo2QIn-osf6XfgjSUbrRpNRgZ5Be4efTMcANLCiDSho8o8j7xTHdbUNuCYtAJYQsza9esNDIjfpkydzMfFHPdvjsXirAu3fxNmetmiphuS_uoPl1lBgEbBmEfeyurwFPqgn3t3pC0G1_Y7P4bS6Ocm3mbjhDg601pO7c0bBcu1trFQFbIT5YVsWPz1-j0T6x1VKXFRAMDaSyk0qpIT-QBwP7f0v5PMD1H-WQjig6swLdIV7WFOY3ZMEp9QgI-jtDaCxCfsxW5_HkG-Au3zDlxQH611b3H4oTMvZ7-9kQJcO0Fwgw7LoFBTp3Bm937nHmVjyd9hP88EtFYSbyD2QBsp3b4HQGUWwIdwKasZJuJNz_y1L8yoZYzvWjp0QzPPW287j-IVZuk5plf7zNFAgHEtzfZFSvgshMxks4s480yiaLmM5G1c0rJ7Sy9hLhPL4qFamrzl68fJaTcKLcOdqoVauvutCz36-g85R2vo5vQ68WFYjpIhD_LD7FOVOTgAUAr6zuWPdDwRCqn7ycuDPul3g55cgNy8lSSlJap5e_FxliV76wFZaMNMrCBzRTKq8NfiEYrE43kQhPbV0k9pKt5vUFFEIuJ_CQNeVabAmdpYHibBwxorjFwjlrgUoH35pzC_WO0)**

**[Диаграмма компонентов Device Service](https://www.planttext.com?text=jLLDJzj04BtxLsmvEIZWGpbnA1G2j6g045Br66tiRR1mx6YzXYA414bf3rIgMhNg3THJUmmKn6VIlx3-HvrPsx7pKVNKNEoTRDvxC_DcCkyBoaNGS3HX2uUH0jknJKOs6LVFHQ_Hz5pc2bAmQPtJ1j4NPqYHxJ27FCvfsYFRDPt0OW5to9OGJN_MC3ZTdQxROYke1JxZfkSA-FsqwJMCicrIRdbhDcionrYScIevr1KlLuj6W_g2SGXL5_7-6p7TH4t_0pvEA2BGDEIZjikuNgU2xTAzF9buMdfELgBJ11pdvkRm8R_AItaZk-69l2No8ZoMFNavaSiW2EQm1XCSCIh9UrBBBDAfF0yFPKUUorxOadUoGm2w8xi87XvdCJS25Z2zmNoVrbcDUzkC0y1gT2OBAe2GB-ZhRMgKQQrcYzKDHV8JnG9qU0H2pm6u1O5ReWDVJpuekilmn0YFu8jEs0hRy7QIov8NQhfLYnm1WB4r2Wk8Nl9yKUTiSwEek3u1tFLG6WH8hX1x8AXeMf1zJzugwWjWJ2ch2rxWMfJlwH5TNBoKFd6c3hK4iMHV8_3fjrMdJJkzZ8r4QEuvJbIdyj9cPIWapq3DJVX9Fc2fiC77IbwY-5cbKfh2xEHlZAjoNi0Sb5yMyaZSeAxbOzq6XK0OMiHJCQjH02aN0X-IzNrIzEgs6La2SBk8Z3qBFn9v3uTV80VSCKk0-0fFSUqwuJju_vWdsDduP_Tmemltho2gX4Bi2fvtoW9fZsLdHAeP9L5j1ZN7zhUKw3WnKafYg79f1rV1G6Xo4khN1XNtaTP86ScQR78IneKCUNPO0-mX4VXL08PvLWesLOGKuqZAduq0_UWm3QGBTG01-hXAGQ4WS0zo8tQK2LR-CjfCpffUsiaod7nRU5ojXm8Lb3mrJSXFTVAxQjqjpa9FzQiDD30QTvdf0A_f6T4ecVJd2-aFDAtCd7GdHRO6x25_ua2ZftD4VaiTEaiCIw7v-VwRiMzR1qRSQfmvn5UmgLFbPq2yLluEtuBkhhp3VW899g44zyi7LHkTPMowaUqzVWLaoDMd6MSty7-hpw0Mui2Mmj9Xd-3AaDVapJ1yt2lv0n3ZHXjHSTJyV23_s4TgG10n0ifiGDXs0sKEJv8wZabfU6UF7PDaodISUWLxexRcOPvKrbTMYalLqlghfNAEJ3r9If1i4yyA79RaFiWrEaloJ1cz7RxlUp_Pfv7pnmWeURkCa_KrOtrvEHSJZI1dl7CwPi065y_VYgtDCzU2l-C_)**

**[Диаграмма кода (Code) Device Service](https://www.planttext.com?text=dLJBReCm4Bpp5JucQhZbnA6AIX89AKqgqlJkuWsrP6na6rfKzT-BiNatbTeJwzdPzUp3R9J6KXSPypJL3D0MIfe0EeDilZuA1G5qW18OMeHhPwsNdfSmh9JZXu9hAHW3YJuzXEuI2LY3zIs85e7ZRPzFozOsl1Iq8r4IeCibsexS2ZW9HPPXJZh22YKM2P1prI6beCJx6cjwn1odJf0l8HUAQY6hDd_S8SQV5w-CgZUGNTQd5Z529AHKQP2_rLBafAxvhB4kr42jQe00MKUhjUR31oI5Xd_NrnTWUtwbd3nK4RdHIbpMasYEBJpGyYVjdOvffwmEryh5j8mLijT7lRoVohBpQZKOMrSv60sIyjISnweCSgKoUySINa0gAdX7dYgrkQVvSbmnWSam2dYHkVnDpEbuY8uxO-ptpjh5yIastDaByFtxyGfwuuNi_OCTd5DcUpWRUv_evWtUR4Q3r2wgWLmpD_MBCp-3Rm00)**


# Задание 3. Разработка ER-диаграммы

**[ER-диаграмма](https://www.planttext.com?text=dLH1Rjim4Bpp5JosHVK18GY2rWqIv184CNeKjkJ6PY2I0hbIQYG5qai-a8-q1OhsqZ_8NyXBifBbsB9KkEX5MCnItDcPNOgZI12ejBaWGpdAZn3iYIyZogVxH_dXGauCp09O-UhI9-_mhQo_rp_hNtBvTVd0mP_ws_A-_itHZzT2eEDB5d8QCSXR8UKRMHejKpcTdaxamS7vsU4Xeqd27xHWSavL4DGS0YDN9aJA75ZimJcCeGN4UEE3pkOGvrkPBoyaJZp_ieS4jncoxUJnAZaauHMGyMwqqeNtTb-bERFvfqgqA72qoWGhe_Ps59ZBM9s2JNRZpR861lBCbVOJsxRDnNgDVOy6T3L65KonemrVIa1bx4D8PDoi0Q-ZTmrPd9b8651dG0nh82HZSUrwH7JRy4QCyrKx-zGOq8N2P6NezwIy8r0qAlebvcYHmc8215srlnNJhK5Z2ZSt6DKhMa5UDjIkSW_KJA8pr9y3RfX5j4LVbu0AJJKGRCFulRSMdFvlhZlprqpEWZdgZMiZrgg0p6Je8dv6LGuJpBPz8kxkaiJVhZOrbVx6HT767TxkLIfvmqKRTd2t2Al4UX1sSqNmbU7X51tIvVj-fZoJJk-UMIkOhiMEGXpnkUQDV0O0)**

# Задание 4. Создание и документирование API

### 1. Тип API

1. Синхронное взаимодействие (REST API)
* REST API используется для управления ресурсами и запросов, требующих немедленного ответа, в основном в домене Device Management.
* Пример: Web UI вызывает Device Service (Device API Controller) для регистрации нового устройства или получения его текущего статуса.
* Обоснование: Обеспечивает унификацию внешнего и внутреннего взаимодействия, идеально подходит для CRUD-операций над сущностями вроде Device и Home (как показано на ER-диаграмме).

2. Асинхронное взаимодействие (Message Broker)
* Message Broker используется для высокочастотных потоков и неблокирующей коммуникации между сервисами, как показано на Component Diagram (C4 L3).
* Пример 1 (Команды): Device Service (Command Publisher) публикует команду (Command Entity) в Message Broker, которую затем потребляет Device Module (или IoT Hub) для исполнения.
* Пример 2 (Телеметрия/Статусы): Telemetry Service и Status Listener в Device Service подписываются на Message Broker для сбора данных, что позволяет сервису быть неблокирующим и устойчивым к пиковым нагрузкам.
* Обоснование: Критически важно для масштабирования потока телеметрии и обеспечения надежной, асинхронной доставки команд, не заставляя отправителя ждать ответа устройства.

### 2. Документация API

**Device Service** [API](schemas/deviceServiceOpenApi.yml)

# Задание 5. Работа с docker и docker-compose

Перейдите в apps.

Там находится приложение-монолит для работы с датчиками температуры. В README.md описано как запустить решение.

Вам нужно:

1) сделать простое приложение temperature-api на любом удобном для вас языке программирования, которое при запросе /temperature?location= будет отдавать рандомное значение температуры.

Locations - название комнаты, sensorId - идентификатор названия комнаты

```
	// If no location is provided, use a default based on sensor ID
	if location == "" {
		switch sensorID {
		case "1":
			location = "Living Room"
		case "2":
			location = "Bedroom"
		case "3":
			location = "Kitchen"
		default:
			location = "Unknown"
		}
	}

	// If no sensor ID is provided, generate one based on location
	if sensorID == "" {
		switch location {
		case "Living Room":
			sensorID = "1"
		case "Bedroom":
			sensorID = "2"
		case "Kitchen":
			sensorID = "3"
		default:
			sensorID = "0"
		}
	}
```

2) Приложение следует упаковать в Docker и добавить в docker-compose. Порт по умолчанию должен быть 8081

3) Кроме того для smart_home приложения требуется база данных - добавьте в docker-compose файл настройки для запуска postgres с указанием скрипта инициализации ./smart_home/init.sql

Для проверки можно использовать Postman коллекцию smarthome-api.postman_collection.json и вызвать:

- Create Sensor
- Get All Sensors

Должно при каждом вызове отображаться разное значение температуры

Ревьюер будет проверять точно так же.


# **Задание 6. Разработка MVP**

Необходимо создать новые микросервисы и обеспечить их интеграции с существующим монолитом для плавного перехода к микросервисной архитектуре. 

### **Что нужно сделать**

1. Создайте новые микросервисы для управления телеметрией и устройствами (с простейшей логикой), которые будут интегрированы с существующим монолитным приложением. Каждый микросервис на своем ООП языке.
2. Обеспечьте взаимодействие между микросервисами и монолитом (при желании с помощью брокера сообщений), чтобы постепенно перенести функциональность из монолита в микросервисы. 

В результате у вас должны быть созданы Dockerfiles и docker-compose для запуска микросервисов. 