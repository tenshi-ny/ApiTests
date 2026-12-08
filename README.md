# API-тести для JSONPlaceholder

Навчальні автотести на C# (.NET, NUnit) для тестового API
https://jsonplaceholder.typicode.com

## Що перевіряється
1. Існуючі пости (1, 50, 100) повертають статус 200.
2. Неіснуючий пост (9999) повертає статус 404.
3. Пост 1 містить правильні поля: id дорівнює 1, title не порожній.

## Які файли переглянути
- `PostsTests.cs`: усі три автотести
- `ManualTestCase.md`: приклад ручного тестування

## Як запустити

### У Visual Studio
1. Завантажити репозиторій (`git clone https://github.com/tenshi-ny/ApiTests.git`) або скачати ZIP.
2. Відкрити файл `ApiTests.slnx` (або `ApiTests.csproj`) у Visual Studio.
3. Зібрати проєкт: `Ctrl + Shift + B`.
4. Відкрити Test Explorer: меню Test, потім Test Explorer.
5. Натиснути Run All Tests.

Очікуваний результат: 5 пройдених тестів (перший тест запускається тричі з різними номерами постів).

## Вимоги
- .NET SDK 11
- Доступ до інтернету, бо тести звертаються до https://jsonplaceholder.typicode.com