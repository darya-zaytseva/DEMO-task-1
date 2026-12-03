ComfortProducts - подсистема работы с продукцией компании «Комфорт»
Автор: <Зайцева Дарья>, группа <23ит18>

СОСТАВ ПАПКИ
1_Исходный_код\       Проект Visual Studio (откройте файл ComfortProducts.sln)
2_Исполняемые_файлы\  Готовое приложение (запуск: ComfortProducts.exe)
3_База_данных\        FurnitureCompanyDB.sql - скрипт БД (схема и данные)
                      ER_диаграмма.pdf - ER-диаграмма базы данных
4_Алгоритмы\          Блок-схема.pdf - блок-схемы алгоритмов (ГОСТ 19.701-90)
5_Скриншоты\          Скриншоты работы приложения

ЗАПУСК
1. Установите SQL Server (экземпляр .\SQLEXPRESS).
2. Выполните скрипт 3_База_данных\FurnitureCompanyDB.sql в SSMS.
3. Запустите 2_Исполняемые_файлы\ComfortProducts.exe.
Строка подключения находится в файле Database.cs
(Server=.\SQLEXPRESS; Database=FurnitureCompanyDB; встроенная проверка подлинности Windows).

СРЕДА РАЗРАБОТКИ
Visual Studio, C#, Windows Forms (.NET Framework), SQL Server, SSMS.
