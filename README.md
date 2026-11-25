# МАГАЗИН МЕБЕЛИ «УЮТ» (WPF, C#, .NET 10, POSTGRESQL 18)

Десктопное приложение для автоматизации каталога, подбора и продажи мебели (диваны, столы, шкафы, кресла и пуфы).

## 1. ОБЩИЕ СВЕДЕНИЯ О ПРОЕКТЕ

- **Студент:** Бедин Владислав Алексеевич
- **Группа:** 3-ИСП-11-41
- **Дисциплина:** УП-11, учебная практика (неделя №3)
- **Руководитель практики:** Смирнова Юлия Анатольевна
- **Стек технологий:** C#, WPF (.NET 10), PostgreSQL 18, Npgsql 9.0.3, Docker Desktop, PgAdmin 4

## 2. ТЕСТОВЫЕ УЧЕТНЫЕ ЗАПИСИ

| Роль | Логин | Пароль | Доступный функционал |
| --- | --- | --- | --- |
| Администратор | `admin` | `admin123` | Каталог, корзина, заказы, панель администратора (CRUD товаров, статусы заказов) |
| Клиент | `client` | `client123` | Каталог, поиск и подбор по габаритам, карточка товара, корзина, история заказов, профиль |
| Клиент 2 | `smirnova` | `client123` | Покупатель с предзаполненным заказом в истории |

## 3. РАЗВЕРТЫВАНИЕ БАЗЫ ДАННЫХ И ЗАПУСК ПРИЛОЖЕНИЯ

1. Скопируйте `.env.example` в `.env` и при необходимости задайте параметры PostgreSQL и PgAdmin:

   ```powershell
   Copy-Item .env.example .env
   ```

2. Запустите контейнеры PostgreSQL 18 и PgAdmin 4 через Docker Desktop:

   ```powershell
   docker compose up -d
   ```

3. Примените SQL-скрипты в pgAdmin (адрес `http://localhost:5050`) или через `psql`:
   - сначала выполните `db/create.sql` (создание 5 таблиц и индексов);
   - затем выполните `db/seed.sql` (3 пользователя, 4 категории, 24 позиции мебели, 3 заказа).

4. Соберите и запустите проект:

   ```powershell
   dotnet test UyutFurnitureStore_Bedin.slnx
   dotnet run --project UyutFurnitureStore.Bedin.WPF
   ```

## 4. СТРУКТУРА ПРОЕКТА

```text
UyutFurnitureStore_Bedin/
├── db/
│   ├── create.sql                         # Схема из 5 таблиц: users, categories, products, orders, order_items
│   └── seed.sql                           # Начальное наполнение (24 товара, 4 категории, 3 пользователя, 3 заказа)
├── docker-compose.yml                     # Контейнеры PostgreSQL 18 и PgAdmin 4
├── .env.example                           # Шаблон переменных окружения без секретов
├── UyutFurnitureStore.Bedin.WPF/          # Основное WPF-приложение
│   ├── Assets/
│   │   ├── Fonts/                         # Шрифт Montserrat (Regular, Medium, SemiBold, Bold)
│   │   └── Images/                        # Фотографии товаров и logo.png
│   ├── Data/Db.cs                         # Подключение к PostgreSQL, чтение .env, транзакции и SHA-256
│   ├── Helpers/                           # AppSession, ImageHelper, UiHelper, конвертеры XAML
│   ├── Models/                            # User, Category, Product, CartItem, OrderRecord
│   ├── Services/                          # AuthService, CategoryService, ProductService, OrderService
│   ├── Styles/Theme.xaml                  # Цвета ТЗ (#144E88, #BEDAF4, #FF6E00, #FFFFFF), шрифт, скругления, тени
│   └── Views/                             # 9 окон (<Function>WindowBedin) и BrandLogoControl
└── UyutFurnitureStore.Bedin.Tests/        # Интеграционные тесты сервисов и БД
```

## 5. ОКНА ПРИЛОЖЕНИЯ

1. `LoginWindowBedin` — авторизация по логину и паролю.
2. `RegisterWindowBedin` — регистрация нового покупателя с проверкой уникальности логина.
3. `MainWindowBedin` — витрина каталога с поиском, фильтрацией по категориям, подбором по габаритам и ролевой кнопкой админ-панели.
4. `ProductDetailsWindowBedin` — детальная карточка товара с увеличенным фото, материалом, габаритами и выбором количества.
5. `CartWindowBedin` — корзина с изменением количества позиций, итоговой суммой и транзакционным оформлением заказа.
6. `HistoryWindowBedin` — история заказов текущего пользователя (SQL `JOIN` по таблицам `orders`, `order_items`, `products`).
7. `ProfileWindowBedin` — просмотр статистики заказов и редактирование данных профиля.
8. `AdminWindowBedin` — панель администратора с таблицами товаров (`DataGrid`) и заказов клиентов.
9. `ProductEditWindowBedin` — форма добавления и редактирования характеристик товара с загрузкой фото в `Assets/Images`.

## 6. ИНДИВИДУАЛЬНОЕ ЗАДАНИЕ («ИЗЮМИНКА»)

В коде отмечена комментарием `// ИЗЮМИНКА:` и включает два элемента:

1. **Подбор мебели по габаритам комнаты и бюджету** (`MainWindowBedin.xaml`, `ProductService.GetFiltered`): раскрывающаяся панель фильтрации по максимальной ширине (см), максимальной глубине (см), максимальному бюджету (₽) и наличию на складе.
2. **Анимация карточек каталога при наведении курсора** (`Styles/Theme.xaml`, `ProductCardBorder`): плавное масштабирование карточки (`ScaleTransform` за `150 мс`) и выделение рамки цветом `#144E88`.
