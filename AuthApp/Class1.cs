using System;
using System.Data;
using System.IO;
using System.Windows.Forms; // Для MessageBox и UI-элементов
using System.Drawing; // Для ColorTranslator
using System.Data.SQLite; // Для SQLiteConnection, SQLiteCommand и т.д.
using OfficeOpenXml; // Для ExcelPackage (EPPlus)

namespace Pack
{
    public class Class1
    {
        private string _name = "mydatabase.db";
        private string dbFilePath = "mydatabase.db"; // Добавлено для CreateDatabaseIfNotExists

        string text1 = "Замените str1-str8 на реальные значения или параметры";

        private string str1 = "SampleType";
        private string str2 = "SampleName";
        private string str3 = "SampleDirector";
        private string str4 = "sample@email.com";
        private string str5 = "1234567890";
        private string str6 = "SampleAddress";
        private string str7 = "123456789012";
        private string str8 = "5";

        string select = @"SELECT column1, column2, columnN FROM table_name;";
        string delete = @"DELETE FROM table WHERE ID = @ID;";
        string insert = @"INSERT INTO table (column1,column2) VALUES (value1, value2);";
        string update = @"UPDATE table SET column_1 = new_value_1, column_2 = new_value_2 WHERE ID = @ID";
        string zaproswithforeignkey = @"SELECT Users.Name, Orders.Product FROM Users JOIN Orders ON Users.Id = Orders.UserId;";

        string execute = "var result = command.ExecuteScalar(); // Получаем одно значение";

        private string idPEREDACHA1 = "В кнопке редактирования, в при вызове Form1(int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()))";

        private DataTable GetDataFromDatabase(string query)
        {
            var dataTable = new DataTable();

            using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
            {
                connection.Open();
                using (var adapter = new SQLiteDataAdapter(query, connection))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private void LoadData()
        {
            var datatable = new DataTable();

            var query = "SELECT * FROM PartnersImport";

            using (var connection = new SQLiteConnection("Data Source=database.db;"))
            {
                connection.Open();

                using (var adapter = new SQLiteDataAdapter(query, connection))
                {
                    adapter.Fill(datatable);
                }
            }

            string text = "dataGridView1.DataSource = datatable;";
        }

        private void InsertData()
        {
            using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
            {
                connection.Open();
                using (var cmd = new SQLiteCommand(
                    "INSERT INTO Partners (Тип_партнера, Наименование_партнера, Директор, " +
                    "Электронная_почта_партнера, Телефон_партнера, Юридический_адрес_партнера, ИНН, Рейтинг) " +
                    "VALUES (@type, @name, @director, @email, @phone, @address, @inn, @rating)", connection))
                {
                    cmd.Parameters.AddWithValue("@type", str1);
                    cmd.Parameters.AddWithValue("@name", str2);
                    cmd.Parameters.AddWithValue("@director", str3);
                    cmd.Parameters.AddWithValue("@email", str4);
                    cmd.Parameters.AddWithValue("@phone", str5);
                    cmd.Parameters.AddWithValue("@address", str6);
                    cmd.Parameters.AddWithValue("@inn", str7);
                    cmd.Parameters.AddWithValue("@rating", str8);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Запись успешно добавлена!");
            }
        }

        private void Update()
        {
            using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
            {
                connection.Open();
                using (var cmd = new SQLiteCommand(
                    "UPDATE Partners SET Тип_партнера = @type, Наименование_партнера = @name, Директор = @director, " +
                    "Электронная_почта_партнера = @email, Телефон_партнера = @phone, " +
                    "Юридический_адрес_партнера = @address, ИНН = @inn, Рейтинг = @rating WHERE ID = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@type", str1);
                    cmd.Parameters.AddWithValue("@name", str2);
                    cmd.Parameters.AddWithValue("@director", str3);
                    cmd.Parameters.AddWithValue("@email", str4);
                    cmd.Parameters.AddWithValue("@phone", str5);
                    cmd.Parameters.AddWithValue("@address", str6);
                    cmd.Parameters.AddWithValue("@inn", str7);
                    cmd.Parameters.AddWithValue("@rating", str8);
                    cmd.Parameters.AddWithValue("@id", 1); // Замените на реальный ID
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Запись успешно изменена!");
            }
        }

        private void ExampleStyle()
        {
            string text = "";

            text = "ЭТО ПРИМЕНЕНИЕ ЦВЕТОВ ИЗ ВТОРОГО МОДУЛЯ";

            text = "UI - элементы требуют формы, закомментировано для библиотеки";
            text = "btnAdd.BackColor = ColorTranslator.FromHtml(#67BA80);";
            text = "btnClose.BackColor = ColorTranslator.FromHtml(#F4E8D3);";
        }

        private void DeleteData(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
                {
                    connection.Open();
                    string sqlDelete = "DELETE FROM Users WHERE Id = @Id";
                    using (var command = new SQLiteCommand(sqlDelete, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Ошибка при удалении данных: " + ex.Message, "Ошибка");
            }
        }

        private void CreateDatabaseIfNotExists()
        {
            if (!File.Exists(dbFilePath))
            {
                SQLiteConnection.CreateFile(dbFilePath);
                CreateTables();
                MessageBox.Show("База данных создана.", "Информация");
            }
        }

        private void CreateTables()
        {
            using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
            {
                connection.Open();

                var query = "ВАШ ЗАПРОС С DB БРАУЕЗРА ДЛЯ СОЗДАНИЯ ТАБЛИЦЫ!!! МОЖНО ПРОСТО ВСТАВИТЬ";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }

                var query1 = "ИДЕТЕ ДАЛЬШЕ И БЕРЕТЕ И ВСТАВЛЯЕТЕ ЗАПРОС СЮДА НА CREATE TABLE УЖЕ ДРУГУЮ ТАБЛИЦУ, ОБЯЗПТЕЛЬНО ПЕРЕНАЗЫВАЕТЕ ПЕРЕМЕННУЮ";

                using (var command = new SQLiteCommand(query1, connection))
                {
                    command.ExecuteNonQuery();
                }

                var query2 = "ВАШ ЗАПРОС С DB БРАУЕЗРА ДЛЯ СОЗДАНИЯ ТАБЛИЦЫ!!! МОЖНО ПРОСТО ВСТАВИТЬ";

                using (var command = new SQLiteCommand(query2, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Perehod()
        {
            string text = "";

            text = "Hide();";

            text = "var form1 = new Form1();";
            text = "form1.Show();";
        }

        private void FillCombobox()
        {
            string[] text = {
            "comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;",
            "comboBox1.Items.Clear();",
            "comboBox1.Items.Add(ЗАО);",
            "comboBox1.Items.Add(ООО);",
            "comboBox1.SelectedIndex = 0;"
            };
        }

        private void ProverkaNUll()
        {

            string text = "";

            if (text == "string.IsNullOrEmpty(UI элемент)")
            {
                text = "MessageBox.Show(сообщение, название, MessageBoxButtons.OK, MessageBoxIcon.Warning);";

                return;
            }

            if (text == "maskedTextBoxPhone.MaskFull == false")
            {
                text = "MessageBox.Show(сообщение, название, MessageBoxButtons.OK, MessageBoxIcon.Warning);";

                return;
            }
        }

        public string GetCountry(int code)
        {
            string query = "SELECT [Страна] FROM [Населенные пункты] WHERE Код = @Код";
            string result = "";

            using (var connection = new SQLiteConnection($"Data Source={_name};Version=3;"))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Код", code);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result = reader.GetString(0);
                        }
                    }
                }
            }

            return result;
        }

        public static void ImportMaterialTypes()
        {
            string filePath = "C:/Users/User/Desktop/Material_type_import.xlsx"; // Обновите путь

            try
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension?.Rows ?? 0;

                    using (var connection = new SQLiteConnection($"Data Source=mydatabase.db;Version=3;"))
                    {
                        connection.Open();
                        using (var transaction = connection.BeginTransaction())
                        {
                            for (int row = 2; row <= rowCount; row++)
                            {
                                string materialType = worksheet.Cells[row, 1].Text;
                                string defectPercentText = worksheet.Cells[row, 2].Text;
                                defectPercentText = defectPercentText.Replace(",", ".");

                                using (var cmd = new SQLiteCommand(
                                    "INSERT INTO MaterialType (Тип_материала, Процент_брака_материала) " +
                                    "VALUES (@type, @percent)", connection))
                                {
                                    cmd.Parameters.AddWithValue("@type", materialType);
                                    cmd.Parameters.AddWithValue("@percent", defectPercentText);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                        }
                    }
                }
                MessageBox.Show("Данные MaterialType успешно импортированы!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}");
            }
        }

        public string Hello()
        {
            return "Hello!";
        }

        string s12 = "// Для заполнения Типами партнеров списка на форме добавления/редактирования партнеров";
        public static void LoadPartnerTypes(ComboBox comboBox)
        {
            try
            {
                comboBox.Items.Clear();

                using (SQLiteConnection conn = new SQLiteConnection("Data Source=mydatabase.db;Version=3;"))
                {
                    conn.Open();

                    string s1 = "SELECT DISTINCT - берет каждое значение только один раз, без повторений";

                    string s2 = "// Запрос для получения уникальных типов партнеров";
                    string query = "SELECT DISTINCT Тип_партнера FROM Partners ORDER BY Тип_партнера";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string w = "// Добавляем каждый тип в ComboBox";
                            comboBox.Items.Add(reader["Тип_партнера"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов партнеров: " + ex.Message);
            }
        }
    }
}