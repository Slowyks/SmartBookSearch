using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartBookNavigator
{
    public partial class MainForm : Form
    {
        private List<Book> _allBooks;
        private FlowLayoutPanel _flowPanel;
        private TextBox _txtSearch;
        private ComboBox _cbGenre;
        private ComboBox _cbRating; // Фильтр рейтинга
        private NumericUpDown _numAge;

        public MainForm()
        {
            this.Text = "Умный навигатор книг";
            this.Size = new Size(1150, 850);
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeLibrary();
            SetupUI();
            UpdateDisplay();
        }

        private void InitializeLibrary()
        {
            _allBooks = new List<Book>
            {
                // КЛАССИКА (Толстой, Достоевский, Оруэлл, Ремарк, Гюго и др.)
                new Book { Title = "Война и мир", Author = "Лев Толстой", Genre = "Классика", Rating = 4.9, AgeRestriction = 12, Description = "Масштабное исследование русской души на фоне войн с Наполеоном." },
                new Book { Title = "Преступление и наказание", Author = "Федор Достоевский", Genre = "Классика", Rating = 4.8, AgeRestriction = 16, Description = "Психологическая драма о грехе, совести и искуплении в Петербурге." },
                new Book { Title = "1984", Author = "Джордж Оруэлл", Genre = "Классика", Rating = 4.9, AgeRestriction = 16, Description = "Роман-предупреждение о тоталитарном строе и абсолютном контроле." },
                new Book { Title = "На западном фронте без перемен", Author = "Эрих Мария Ремарк", Genre = "Классика", Rating = 4.7, AgeRestriction = 16, Description = "Самая знаменитая книга о Первой мировой войне, написанная солдатом." },
                new Book { Title = "Анна Каренина", Author = "Лев Толстой", Genre = "Классика", Rating = 4.8, AgeRestriction = 16, Description = "Трагическая история любви и борьбы с общественным мнением." },
                new Book { Title = "Идиот", Author = "Федор Достоевский", Genre = "Классика", Rating = 4.9, AgeRestriction = 16, Description = "История о прекрасном человеке, оказавшемся в жестоком мире страстей." },
                new Book { Title = "Скотный двор", Author = "Джордж Оруэлл", Genre = "Классика", Rating = 4.6, AgeRestriction = 12, Description = "Сатирическая притча о перерождении революционных идей." },
                new Book { Title = "Три товарища", Author = "Эрих Мария Ремарк", Genre = "Классика", Rating = 4.9, AgeRestriction = 16, Description = "История дружбы и любви на фоне разрухи в послевоенной Германии." },
                new Book { Title = "Отверженные", Author = "Виктор Гюго", Genre = "Классика", Rating = 5.0, AgeRestriction = 12, Description = "Эпическое полотно о борьбе добра и зла в человеческой душе." },
                new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Genre = "Классика", Rating = 5.0, AgeRestriction = 16, Description = "Мистическая история визита дьявола в советскую Москву." },
                new Book { Title = "Герой нашего времени", Author = "Михаил Лермонтов", Genre = "Классика", Rating = 4.7, AgeRestriction = 12, Description = "Портрет поколения в лице Печорина — лишнего человека своего времени." },
                new Book { Title = "Мертвые души", Author = "Николай Гоголь", Genre = "Классика", Rating = 4.8, AgeRestriction = 12, Description = "Бессмертная сатира на нравы и пороки российского общества." },
                new Book { Title = "Сто лет одиночества", Author = "Габриэль Гарсиа Маркес", Genre = "Классика", Rating = 4.7, AgeRestriction = 16, Description = "Магический реализм в истории нескольких поколений семьи Буэндиа." },
                new Book { Title = "Великий Гэтсби", Author = "Фрэнсис Скотт Фицджеральд", Genre = "Классика", Rating = 4.6, AgeRestriction = 16, Description = "История о недосягаемой мечте и блеске эпохи джаза." },
                new Book { Title = "Гамлет", Author = "Уильям Шекспир", Genre = "Классика", Rating = 4.9, AgeRestriction = 12, Description = "Величайшая трагедия о мести, долге и поиске истины." },

                // ФЭНТЕЗИ (Толкин, Роулинг, Сапковский, Пратчетт)
                new Book { Title = "Братство кольца", Author = "Дж. Р. Р. Толкин", Genre = "Фэнтези", Rating = 5.0, AgeRestriction = 6, Description = "Начало эпического пути к Роковой горе для спасения Средиземья." },
                new Book { Title = "Две крепости", Author = "Дж. Р. Р. Толкин", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 6, Description = "Герои разделены, но борьба против Саурона набирает силу." },
                new Book { Title = "Возвращение короля", Author = "Дж. Р. Р. Толкин", Genre = "Фэнтези", Rating = 5.0, AgeRestriction = 6, Description = "Финальная битва за Гондор и судьбу всего живого." },
                new Book { Title = "Философский камень", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 6, Description = "Мальчик-сирота узнает о своем магическом происхождении." },
                new Book { Title = "Тайная комната", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.8, AgeRestriction = 6, Description = "В Хогвартсе начинают происходить таинственные нападения." },
                new Book { Title = "Узник Азкабана", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 6, Description = "Опасный преступник сбегает из магической тюрьмы ради Гарри." },
                new Book { Title = "Кубок огня", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.8, AgeRestriction = 12, Description = "Турнир Трех Волшебников оборачивается смертельной опасностью." },
                new Book { Title = "Орден Феникса", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.7, AgeRestriction = 12, Description = "Темные времена настали, и героям приходится объединяться тайно." },
                new Book { Title = "Принц-полукровка", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 12, Description = "Гарри находит старый учебник и узнает о прошлом Волан-де-Морта." },
                new Book { Title = "Дары Смерти", Author = "Джоан Роулинг", Genre = "Фэнтези", Rating = 5.0, AgeRestriction = 12, Description = "Последняя битва света и тьмы в мире магии." },
                new Book { Title = "Последнее желание", Author = "Анджей Сапковский", Genre = "Фэнтези", Rating = 4.8, AgeRestriction = 18, Description = "Приключения ведьмака Геральта в мире, полном чудовищ и интриг." },
                new Book { Title = "Меч Предназначения", Author = "Анджей Сапковский", Genre = "Фэнтези", Rating = 4.8, AgeRestriction = 18, Description = "Геральт ищет свое место в меняющемся мире." },
                new Book { Title = "Кровь эльфов", Author = "Анджей Сапковский", Genre = "Фэнтези", Rating = 4.7, AgeRestriction = 16, Description = "Начало большой войны и обучение Цири в Каэр Морхене." },
                new Book { Title = "Цвет волшебства", Author = "Терри Пратчетт", Genre = "Фэнтези", Rating = 4.6, AgeRestriction = 12, Description = "Безумное путешествие по Плоскому миру на спине великого А'Туина." },
                new Book { Title = "Мор, ученик Смерти", Author = "Терри Пратчетт", Genre = "Фэнтези", Rating = 4.8, AgeRestriction = 12, Description = "Что будет, если Смерть решит взять себе помощника?" },
                new Book { Title = "Игра престолов", Author = "Джордж Р. Р. Мартин", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 18, Description = "Жестокая борьба великих домов за Железный трон Вестероса." },
                new Book { Title = "Дюна", Author = "Фрэнк Герберт", Genre = "Фэнтези", Rating = 4.9, AgeRestriction = 12, Description = "Борьба за пустынную планету Арракис и её ценный ресурс." },
                new Book { Title = "Американские боги", Author = "Нил Гейман", Genre = "Фэнтези", Rating = 4.6, AgeRestriction = 18, Description = "Противостояние старых и новых богов в современной Америке." },

                // ДЕТЕКТИВЫ (Кристи, Конан Дойл)
                new Book { Title = "Убийство Роджера Экройда", Author = "Агата Кристи", Genre = "Детектив", Rating = 4.9, AgeRestriction = 12, Description = "Один из самых неожиданных финалов в истории детектива." },
                new Book { Title = "Убийство в Восточном экспрессе", Author = "Агата Кристи", Genre = "Детектив", Rating = 4.8, AgeRestriction = 12, Description = "Поезд застрял в снегу, а в вагоне произошло загадочное убийство." },
                new Book { Title = "Десять негритят", Author = "Агата Кристи", Genre = "Детектив", Rating = 5.0, AgeRestriction = 16, Description = "Шедевр герметичного детектива о правосудии и страхе." },
                new Book { Title = "Собака Баскервилей", Author = "Артур Конан Дойл", Genre = "Детектив", Rating = 4.8, AgeRestriction = 12, Description = "Легенда о призрачном псе на туманных болотах." },
                new Book { Title = "Смерть на Ниле", Author = "Агата Кристи", Genre = "Детектив", Rating = 4.7, AgeRestriction = 12, Description = "Круиз по великой реке прерывается выстрелом." },
                new Book { Title = "Приключения Шерлока Холмса", Author = "Артур Конан Дойл", Genre = "Детектив", Rating = 4.9, AgeRestriction = 12, Description = "Классические расследования великого сыщика." },
                new Book { Title = "Этюд в багровых тонах", Author = "Артур Конан Дойл", Genre = "Детектив", Rating = 4.8, AgeRestriction = 12, Description = "Первое знакомство Холмса и Ватсона." },
                new Book { Title = "Знак четырех", Author = "Артур Конан Дойл", Genre = "Детектив", Rating = 4.7, AgeRestriction = 12, Description = "История о похищенных сокровищах и клятве преступников." },
                new Book { Title = "Снеговик", Author = "Ю Несбё", Genre = "Детектив", Rating = 4.5, AgeRestriction = 18, Description = "Харри Холе охотится на серийного убийцу в Осло." },
                new Book { Title = "Молчание ягнят", Author = "Томас Харрис", Genre = "Детектив", Rating = 4.8, AgeRestriction = 18, Description = "Интеллектуальная дуэль Клариссы Старлинг и Ганнибала Лектера." },

                // НАУЧПОП (Хокинг, Харари, Докинз)
                new Book { Title = "Краткая история времени", Author = "Стивен Хокинг", Genre = "Научпоп", Rating = 4.9, AgeRestriction = 12, Description = "Популярное объяснение квантовой механики и происхождения Вселенной." },
                new Book { Title = "Sapiens: Краткая история человечества", Author = "Юваль Ной Харари", Genre = "Научпоп", Rating = 4.8, AgeRestriction = 16, Description = "Исследование пути человека от пещер до хозяина планеты." },
                new Book { Title = "Homo Deus", Author = "Юваль Ной Харари", Genre = "Научпоп", Rating = 4.7, AgeRestriction = 16, Description = "Взгляд на будущее человечества и угрозы со стороны технологий." },
                new Book { Title = "Эгоистичный ген", Author = "Ричард Докинз", Genre = "Научпоп", Rating = 4.8, AgeRestriction = 16, Description = "Взгляд на эволюцию с точки зрения выживания генов." },
                new Book { Title = "Космос", Author = "Карл Саган", Genre = "Научпоп", Rating = 4.9, AgeRestriction = 12, Description = "Увлекательное путешествие по истории науки и Вселенной." },
                new Book { Title = "Черные дыры и молодые вселенные", Author = "Стивен Хокинг", Genre = "Научпоп", Rating = 4.7, AgeRestriction = 12, Description = "Сборник эссе о границах науки и физике будущего." },
                new Book { Title = "Бог как иллюзия", Author = "Ричард Докинз", Genre = "Научпоп", Rating = 4.5, AgeRestriction = 18, Description = "Критический разбор религиозных концепций с позиции науки." },
                new Book { Title = "Краткая история почти всего", Author = "Билл Брайсон", Genre = "Научпоп", Rating = 4.9, AgeRestriction = 12, Description = "Все, что мы знаем о мире, в одной невероятно живой книге." },
                new Book { Title = "Высший замысел", Author = "Стивен Хокинг", Genre = "Научпоп", Rating = 4.6, AgeRestriction = 16, Description = "Размышления о том, нужна ли Вселенной внешняя сила." },
                new Book { Title = "21 урок для XXI века", Author = "Юваль Ной Харари", Genre = "Научпоп", Rating = 4.6, AgeRestriction = 18, Description = "Анализ насущных проблем: от фейк-ньюс до экологии." },

                // --- УЖАСЫ И СОВРЕМЕННАЯ ПРОЗА (Кинг и др.) ---
                new Book { Title = "Оно", Author = "Стивен Кинг", Genre = "Ужасы", Rating = 4.8, AgeRestriction = 18, Description = "Монстр в облике клоуна терроризирует город Дерри десятилетиями." },
                new Book { Title = "Зеленая миля", Author = "Стивен Кинг", Genre = "Классика", Rating = 5.0, AgeRestriction = 16, Description = "История о чуде и жестокости в блоке смертников тюрьмы." },
                new Book { Title = "Сияние", Author = "Стивен Кинг", Genre = "Ужасы", Rating = 4.8, AgeRestriction = 18, Description = "Отель «Оверлук» медленно сводит с ума своего смотрителя." },
                new Book { Title = "Мизери", Author = "Стивен Кинг", Genre = "Ужасы", Rating = 4.9, AgeRestriction = 18, Description = "Писатель попадает в плен к безумной поклоннице." },
                new Book { Title = "Противостояние", Author = "Стивен Кинг", Genre = "Ужасы", Rating = 4.7, AgeRestriction = 18, Description = "Мир после эпидемии и битва за души выживших." },
                new Book { Title = "Кладбище домашних животных", Author = "Стивен Кинг", Genre = "Ужасы", Rating = 4.7, AgeRestriction = 18, Description = "Иногда мертвым лучше оставаться мертвыми." },
                new Book { Title = "Парфюмер", Author = "Патрик Зюскинд", Genre = "Классика", Rating = 4.7, AgeRestriction = 18, Description = "История гениального убийцы с абсолютным обонянием." },
                new Book { Title = "Бойцовский клуб", Author = "Чак Паланик", Genre = "Классика", Rating = 4.6, AgeRestriction = 18, Description = "Радикальный протест против общества потребления." },
                new Book { Title = "Цветы для Элджернона", Author = "Дэниел Киз", Genre = "Классика", Rating = 4.9, AgeRestriction = 16, Description = "Трагическая история эксперимента над интеллектом." },
                new Book { Title = "Марсианин", Author = "Энди Вейер", Genre = "Научпоп", Rating = 4.8, AgeRestriction = 16, Description = "Робинзонада на Марсе с научным подходом к выживанию." },

                // --- ЕЩЕ КЛАССИКА ---
                new Book { Title = "451 градус по Фаренгейту", Author = "Рэй Брэдбери", Genre = "Классика", Rating = 4.8, AgeRestriction = 12, Description = "Мир, где книги сжигают, а чтение под запретом." },
                new Book { Title = "Убить пересмешника", Author = "Харпер Ли", Genre = "Классика", Rating = 5.0, AgeRestriction = 12, Description = "Урок мужества и справедливости глазами маленькой девочки." },
                new Book { Title = "Над пропастью во ржи", Author = "Дж. Д. Сэлинджер", Genre = "Классика", Rating = 4.5, AgeRestriction = 16, Description = "Исповедь подростка о фальши взрослого мира." },
                new Book { Title = "Пролетая над гнездом кукушки", Author = "Кен Кизи", Genre = "Классика", Rating = 4.9, AgeRestriction = 18, Description = "Борьба свободной личности против подавляющей системы." },
                new Book { Title = "Вино из одуванчиков", Author = "Рэй Брэдбери", Genre = "Классика", Rating = 4.8, AgeRestriction = 6, Description = "Светлая история о лете и детстве." },
                new Book { Title = "Марсианские хроники", Author = "Рэй Брэдбери", Genre = "Фэнтези", Rating = 4.7, AgeRestriction = 12, Description = "История колонизации Марса человечеством." },
                new Book { Title = "Лолита", Author = "Владимир Набоков", Genre = "Классика", Rating = 4.6, AgeRestriction = 18, Description = "Виртуозная проза о всепоглощающей страсти." },
                new Book { Title = "Дракула", Author = "Брэм Стокер", Genre = "Классика", Rating = 4.7, AgeRestriction = 16, Description = "Родоначальник всех историй о вампирах." },
                new Book { Title = "Пикник на обочине", Author = "Братья Стругацкие", Genre = "Классика", Rating = 4.9, AgeRestriction = 12, Description = "Загадочные Зоны Посещения и судьбы сталкеров." },
                new Book { Title = "Трудно быть богом", Author = "Братья Стругацкие", Genre = "Классика", Rating = 4.8, AgeRestriction = 12, Description = "Землянин на средневековой планете." }
            };
        }

        private void SetupUI()
        {
            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.FromArgb(45, 45, 48), Padding = new Padding(20) };

            // Поиск
            Label lblS = new Label { Text = "Поиск:", ForeColor = Color.White, Location = new Point(20, 15), AutoSize = true };
            _txtSearch = new TextBox { Location = new Point(20, 40), Width = 180, BackColor = Color.FromArgb(32, 32, 32), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            _txtSearch.TextChanged += (s, e) => UpdateDisplay();

            // Жанр
            Label lblG = new Label { Text = "Жанр:", ForeColor = Color.White, Location = new Point(220, 15), AutoSize = true };
            _cbGenre = new ComboBox { Location = new Point(220, 40), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(32, 32, 32), ForeColor = Color.White };
            _cbGenre.Items.Add("Все жанры");
            _cbGenre.Items.AddRange(_allBooks.Select(b => b.Genre).Distinct().ToArray());
            _cbGenre.SelectedIndex = 0;
            _cbGenre.SelectedIndexChanged += (s, e) => UpdateDisplay();

            // РЕЙТИНГ
            Label lblR = new Label { Text = "Рейтинг от:", ForeColor = Color.White, Location = new Point(380, 15), AutoSize = true };
            _cbRating = new ComboBox { Location = new Point(380, 40), Width = 80, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(32, 32, 32), ForeColor = Color.White };
            _cbRating.Items.AddRange(new object[] { "Любой", "4.0+", "4.5+", "4.8+" });
            _cbRating.SelectedIndex = 0;
            _cbRating.SelectedIndexChanged += (s, e) => UpdateDisplay();

            // Возраст
            Label lblA = new Label { Text = "Ваш возраст:", ForeColor = Color.White, Location = new Point(480, 15), AutoSize = true };
            _numAge = new NumericUpDown { Location = new Point(480, 40), Width = 60, Value = 18, BackColor = Color.FromArgb(32, 32, 32), ForeColor = Color.White };
            _numAge.ValueChanged += (s, e) => UpdateDisplay();

            // Кнопка рекомендаций
            Button btnRec = new Button
            {
                Text = "Рекомендовать лучшие",
                Location = new Point(570, 35),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnRec.Click += (s, e) => ShowRecommendations();

            topPanel.Controls.AddRange(new Control[] { lblS, _txtSearch, lblG, _cbGenre, lblR, _cbRating, lblA, _numAge, btnRec });

            _flowPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20), BackColor = Color.FromArgb(32, 32, 32) };
            this.Controls.Add(_flowPanel);
            this.Controls.Add(topPanel);
        }

        private void UpdateDisplay(List<Book> customList = null)
        {
            _flowPanel.Controls.Clear();
            _flowPanel.SuspendLayout();

            double minRating = 0;
            if (_cbRating?.SelectedIndex == 1) minRating = 4.0;
            if (_cbRating?.SelectedIndex == 2) minRating = 4.5;
            if (_cbRating?.SelectedIndex == 3) minRating = 4.8;

            var filtered = customList ?? _allBooks.Where(b =>
                (b.Title.ToLower().Contains(_txtSearch.Text.ToLower()) || b.Author.ToLower().Contains(_txtSearch.Text.ToLower())) &&
                (_cbGenre.SelectedIndex == 0 || b.Genre == _cbGenre.SelectedItem.ToString()) &&
                (b.AgeRestriction <= (int)_numAge.Value) &&
                (b.Rating >= minRating)
            ).ToList();

            foreach (var book in filtered)
                _flowPanel.Controls.Add(new BookCard(book, OpenDetails));

            _flowPanel.ResumeLayout();
        }

        private void OpenDetails(Book book)
        {
            Form details = new Form
            {
                Text = book.Title,
                Size = new Size(500, 350),
                BackColor = Color.FromArgb(45, 45, 48),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            Label content = new Label
            {
                Text = $"Название: {book.Title}\nАвтор: {book.Author}\nЖанр: {book.Genre}\nРейтинг: {book.Rating}\n\nАннотация:\n{book.Description}",
                ForeColor = Color.WhiteSmoke,
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                Font = new Font("Segoe UI", 11)
            };

            details.Controls.Add(content);
            details.ShowDialog();
        }

        private void ShowRecommendations()
        {
            var currentGenre = _cbGenre.SelectedItem.ToString();
            var recs = _allBooks
                .Where(b => b.Rating >= 4.5 &&
                            b.AgeRestriction <= (int)_numAge.Value &&
                            (currentGenre == "Все жанры" || b.Genre == currentGenre))
                .OrderBy(x => Guid.NewGuid())
                .Take(3)
                .ToList();

            if (recs.Any())
            {
                UpdateDisplay(recs);
            }
            else
            {
                MessageBox.Show("по вашему запросу ничего не найдено", "Рекомендация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
