# API-тести для JSONPlaceholder

Навчальні автотести на C# (.NET, NUnit) для тестового API
https://jsonplaceholder.typicode.com

## Що перевіряється
1. Існуючі пости (1, 50, 100) повертають статус 200 (OK).
2. Неіснуючий пост (9999) повертає статус 404 (NotFound).
3. Пост 1 містить правильні поля: id дорівнює 1, title не порожній.

## Які файли переглянути
- `PostsTests.cs` усі три автотести
- `ManualTestCase.md` приклад ручного тестування

## Як запустити
1. Встановити .NET SDK.
2. Відкрити `ApiTests.csproj` у Visual Studio.
3. Меню Test, потім Run All Tests.