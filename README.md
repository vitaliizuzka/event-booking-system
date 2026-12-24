
sprint-1

Для запуска

.NET 9

В корне проекта:

dotnet build
dotnet run --project src/EventBooking.Api


В браузере http://localhost:<порт>/swagger

Эндпоинты:

GET /events — получить список всех мероприятий
GET /events/{id} — получить мероприятие по id
POST /events — создать новое мероприятие
PUT /events/{id} — обновить существующее мероприятие
DELETE /events/{id} — удалить мероприятие

Пример тела запроса для POST и PUT:
{
  "title": "Cinema",
  "description": "Avengers",
  "startAt": "2026-12-25T18:00:00Z",
  "endAt": "2026-12-25T21:00:00Z"
}
