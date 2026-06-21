using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Parik1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Поля класса (данные, общие для всех методов)

        // Длительность одной записи (1 час)
        private TimeSpan worktime = TimeSpan.FromHours(1);
        // Конец рабочего дня (18:00)
        private TimeSpan workend = new(18, 0, 0);
        // Начало рабочего дня (9:00)
        private TimeSpan workstart = new(9, 0, 0);
        // Флаг для сортировки: false - по возрастанию, true - по убыванию
        private bool sortprice = false;
        public MainWindow()
        {
            InitializeComponent();
            LoadData(); // Загружаем данные из БД сразу при старте
        }
        /// <summary>
        /// Загружает списки причёсок и мастеров из базы данных
        /// </summary>
        private void LoadData()
        {
            // Создаём контекст БД (using - автоматическое освобождение ресурсов)
            using (Zad1ParikDbContext context = new Zad1ParikDbContext())
            {
                // Получаем все причёски из таблицы Hairstyles и сохраняем в список
                List<Hairstyle> hairstyles = context.Hairstyles.ToList();
                // Привязываем список к DataGrid (отображение на вкладке "Прическа")
                dg_Hairstyle.ItemsSource = hairstyles;

                // Получаем всех мастеров
                List<Master> masters = context.Masters.ToList();
                // Привязываем к ListBox (вкладка "Мастера")
                lb_Masters.ItemsSource = masters;
                // И к ComboBox (выбор мастера на вкладке "Прическа")
                cb_Masters.ItemsSource = masters;
            }
        }

        /// <summary>
        /// Рассчитывает свободные слоты для выбранного мастера и даты
        /// и заполняет переданный ComboBox.
        /// </summary>
        /// <param name="comboBox">Комбобокс, который нужно заполнить</param>
        /// <param name="master">Выбранный мастер (может быть null)</param>
        /// <param name="dateTime">Выбранная дата (может быть null)</param>
        private void FreshSlots(ComboBox comboBox, Master? master, DateTime? dateTime)
        {
            // Очищаем комбобокс, чтобы не осталось старых данных
            comboBox.ItemsSource = null;
            // Если мастер не выбран или дата не выбрана — выходим (нечего показывать)
            if (master == null || dateTime == null)
            {
                return;
            }
            // Извлекаем только дату (без времени) из переданного DateTime
            var date = dateTime.Value.Date;
            // Если дата в прошлом (раньше сегодня) — выходим, нельзя записаться назад
            if (date < DateTime.Today)
            {
                return;
            }

            // Подключаемся к БД
            using (Zad1ParikDbContext context = new Zad1ParikDbContext())
            {
                // Запрос: все записи (Appointments) для данного мастера и данной даты.
                // Из каждой записи берём только время (TimeOfDay) и сохраняем в HashSet.
                // HashSet — коллекция без дубликатов, обеспечивает быстрый поиск O(1).
                var ordersoflists = context.Appointments.Where(l => l.MasterId == master.Id & l.DateTime.Date == date)
                    .Select(s => s.DateTime.TimeOfDay).ToHashSet();
                // Создаём список строк для свободных слотов
                List<string> TimeSlots = new List<string>();
                // Цикл от начала до конца рабочего дня с шагом worktime (1 час)
                for (var i = workstart; i < workend; i += worktime)
                {
                    // Если сегодняшняя дата и время уже прошло — пропускаем (нельзя записаться в прошлое)
                    if (date == DateTime.Today & i <= DateTime.Now.TimeOfDay)
                    {
                        continue;
                    }
                    // Если текущее время НЕ занято (нет в HashSet) — добавляем в список
                    if (!ordersoflists.Contains(i))
                    {
                        // Форматируем TimeSpan в строку "HH:mm"
                        TimeSlots.Add(i.ToString(@"hh\:mm"));
                    }
                }
                // Привязываем список свободных слотов к комбобоксу
                comboBox.ItemsSource = TimeSlots;
                // Если есть хотя бы один слот, выбираем первый по умолчанию
                if (TimeSlots.Count > 0 )
                {
                    comboBox.SelectedIndex = 0;
                }
            }
        }


        /// <summary>
        /// Обработчик нажатия кнопки "Записаться" (с выбором причёски)
        /// </summary>
        private void btn_order_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбрана ли причёска в DataGrid
            if (dg_Hairstyle.SelectedItem is not Hairstyle hairstyle)
            {
                // Если нет — показываем предупреждение и выходим
                MessageBox.Show("Выберите причёску", "Запись", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Вызываем метод сохранения, передавая все данные из полей
            SaveOrdersTime(cb_Masters.SelectedItem as Master, // Выбранный мастер
                ca_Calendar.SelectedDate, // Выбранная дата
                FreshSlotsForClients.SelectedItem as string, // Выбранное время (строка)
                tb_YourName.Text, // Имя клиента
                hairstyle.Id); // ID причёски
        }


        /// <summary>
        /// Сохраняет запись в базу данных после всех проверок
        /// </summary>
        private void SaveOrdersTime(Master? master, DateTime? datetime, string? timestr, string clientname, int? hairstyleid)
        {
            // Проверка: мастер выбран?
            if (master == null)
            {
                MessageBox.Show("Выберите мастера", "Запись", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Проверка: дата и время выбраны?
            if (datetime == null || string.IsNullOrEmpty(timestr))
            {
                MessageBox.Show("Выберите день и свободное время", "Запись", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Проверка: имя введено?
            if (string.IsNullOrEmpty(clientname))
            {
                MessageBox.Show("Введите имя", "Запись", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Пытаемся преобразовать строку времени в TimeSpan (например, "09:00")
            if (!TimeSpan.TryParse(timestr, out var time))
            {
                // Если не удалось — выходим (это ошибка, но мы просто возвращаемся)
                return;
            }
            // Собираем полную дату и время: дата + время
            var dateorders = datetime.Value.Date + time;

            // Подключаемся к БД
            using (Zad1ParikDbContext context = new Zad1ParikDbContext())
            {
                // Создаём новую запись (Appointment)
                context.Appointments.Add(new Appointment
                {
                    MasterId = master.Id, // ID мастера
                    HairstyleId = hairstyleid, // ID причёски (может быть null)
                    ClientName = clientname, // Имя клиента
                    DateTime = dateorders // Дата и время записи
                });
                // Сохраняем изменения в БД
                context.SaveChanges();
                // Уведомляем пользователя об успехе
                MessageBox.Show("Запись успешно прошла");
            }
        }


        /// <summary>
        /// Обработчик кнопки сортировки причёсок по цене
        /// </summary>
        private void btn_SortPrice_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что источник данных DataGrid — это список Hairstyle
            if (dg_Hairstyle.ItemsSource is List<Hairstyle> hairstyles)
            {
                // Если флаг sortprice = true, сортируем по убыванию, иначе по возрастанию
                if (sortprice)
                {
                    hairstyles = hairstyles.OrderByDescending(x => x.Price).ToList();
                    sortprice = false;
                }
                else
                {
                    hairstyles = hairstyles.OrderBy(x => x.Price).ToList();
                    sortprice = true;
                }
                // Обновляем источник данных DataGrid, чтобы отобразить отсортированный список
                dg_Hairstyle.ItemsSource = hairstyles;
            }               
        }
        /// <summary>
        /// Обработчик выбора строки в DataGrid (причёски) — отображает название выбранной причёски
        /// </summary>
        private void dg_Hairstyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Если выбран элемент типа Hairstyle
            if (dg_Hairstyle.SelectedItem is Hairstyle hairstyle)
            {
                tb_SelectedHairstyle.Text = hairstyle.Name;
                
            }
            else
            {
                // Если ничего не выбрано — очищаем текст
                tb_SelectedHairstyle.Text = " ";
            }
        }

        /// <summary>
        /// Обработчик изменения выбора мастера в ComboBox на вкладке "Прическа"
        /// Пересчитывает свободные слоты
        /// </summary>
        private void cb_Masters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FreshSlots(FreshSlotsForClients, cb_Masters.SelectedItem as Master, ca_Calendar.SelectedDate);
        }
        /// <summary>
        /// Обработчик изменения выбора слота (пустой, но можно добавить логику)
        /// </summary>
        private void FreshSlotsForClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Пока ничего не делаем, но метод нужен, чтобы не было ошибок привязки
        }

        /// <summary>
        /// Обработчик изменения выбранной даты в календаре (вкладка "Прическа")
        /// Пересчитывает свободные слоты
        /// </summary>
        private void ca_Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            FreshSlots(FreshSlotsForClients, cb_Masters.SelectedItem as Master, ca_Calendar.SelectedDate);
        }
        /// <summary>
        /// Обработчик кнопки "Записаться" на вкладке "Мастера" (без причёски)
        /// </summary>
        private void btn_OrderByMaster_Click(object sender, RoutedEventArgs e)
        {
            // Вызываем тот же метод сохранения, но передаём null для причёски
            SaveOrdersTime(lb_Masters.SelectedItem as Master, // Выбранный мастер из ListBox
                ca_Calendar2.SelectedDate, // Дата из второго календаря
                cb_FreeTime.SelectedItem as string, // Выбранное время
                tb_MyName.Text, // Имя
                null); // Причёска не выбрана
        }
        /// <summary>
        /// Обработчик выбора мастера в ListBox (вкладка "Мастера")
        /// Отображает имя мастера и пересчитывает свободные слоты
        /// </summary>
        private void lb_Masters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lb_Masters.SelectedItem is Master master)
            {
                tb_NameOfMaster.Text = master.Name;
                FreshSlots(cb_FreeTime, master, ca_Calendar2.SelectedDate);
            }
        }
        /// <summary>
        /// Обработчик изменения даты во втором календаре (вкладка "Мастера")
        /// Пересчитывает свободные слоты
        /// </summary>
        private void ca_Calendar2_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            FreshSlots(cb_FreeTime, lb_Masters.SelectedItem as Master, ca_Calendar2.SelectedDate);
        }
    }
}