using System.Data;
using System.Data.OleDb;
using System.Text;

namespace CRUD_win_forms
{
    public partial class Form1 : Form
    {
        // Конструктор — метод, который запускается при создании экземпляра класса формы.
        // В случае с Windows Forms и данным классом запускается фреймворком "под капотом".
        public Form1()
        {
            InitializeComponent();
            RefreshData();
        }

        private static string GenerateSerialNumber()
        {
            Random random = new Random();

            // Генерация первой части (3 цифры)
            string part1 = string.Concat(Enumerable.Range(0, 3)
                .Select(_ => random.Next(0, 10).ToString()));

            // Генерация второй части (6 цифр)
            string part2 = string.Concat(Enumerable.Range(0, 6)
                .Select(_ => random.Next(0, 10).ToString()));

            return $"{part1}-{part2}";
        }

        private void RefreshData()
        {
            var conn = OpenConnection();

            try
            {
                conn.Open();
                // Установть данные из БД вкачестве источника данных для элемента DataGridView в форме
                studentsGridView.DataSource = ReadDataFromDb(conn);
                studentsGridView.ClearSelection();
                firstName.Text = "";
                lastName.Text = "";
                birthDate.Text = "";
                serialNumber.Text = "";
            }
            catch (Exception e)
            {
                // В случае ошибки показать сообщение об ошибке
                MessageBox.Show("Ошибка поключения к БД: " + e);
            }
            finally
            {
                conn.Close();
            }
        }

        private OleDbConnection OpenConnection()
        {
            return new("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:/projects/CRUD-win-forms/students-db.accdb;Persist Security Info=False;");
        }

        private DataTable ReadDataFromDb(OleDbConnection conn)
        {
            // Создать переменную для хранения данных из таблицы
            DataTable table = new();
            // С помощью адаптера данных для MS Access достать данные студентов из таблицы students
            OleDbDataAdapter adapter = new("select * from students", conn);

            // Заполнить таблицу данными и вернуть
            adapter.Fill(table);

            return table;
        }

        private void studentsGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверка на то, что клик был по строке с данными, а не по строке с заголовками таблицы,
            // иначе возникает ошибка, что в данных не найдена нужная строка
            if (e.RowIndex < 0)
            {
                return;
            }

            // Берем индекс строки, по ячейке которой кликнули, и достаем по этому индексу строку данных из DataGridView
            var studentRow = studentsGridView.Rows[e.RowIndex];

            // Вывод в поле "Имя" значения из столбца 1
            firstName.Text = studentRow.Cells[1].Value.ToString();
            // Вывод в поле "Фамилия" значения из столбца 2
            lastName.Text = studentRow.Cells[2].Value.ToString();
            // Вывод в поле "Дата рождения" значения из столбца 3
            birthDate.Text = studentRow.Cells[3].Value.ToString();
            // Вывод в поле "Номер" значения из столбца 4
            serialNumber.Text = studentRow.Cells[4].Value.ToString();
        }

        private void saveStudentButton_Click(object sender, EventArgs e)
        {
            // Открыть соединение с БД
            var conn = OpenConnection();
            conn.Open();

            // Берем первую строку из выбранных в таблице. Предполагается, что всегда будет только одна выбранная строка
            var studentRow = studentsGridView.SelectedRows[0];
            // Берем значение ID выбранной строки из 0 ячейки
            var updatingStudentId = studentRow.Cells[0].Value;

            // Создать комманду для обновления студента в БД
            OleDbCommand cmd = new("update students set FirstName=@1, LastName=@2, Birthday=@3 where ID=@4", conn);
            cmd.Parameters.AddWithValue("@1", firstName.Text);
            cmd.Parameters.AddWithValue("@2", lastName.Text);
            // Если тип значения не является простым текстом, а, например, является датой,
            // то берем у поля не преобразованное в текст значение из свойства Text, а оригинальное значение из свойства Value,
            // так оно преобразуется в корректное значение для БД без ошибок.
            cmd.Parameters.AddWithValue("@3", birthDate.Value.Date);
            // Устанавливаем значение параметра ID в команде из найденного выше
            cmd.Parameters.AddWithValue("@4", updatingStudentId);

            // Выполнить команду
            cmd.ExecuteNonQuery();

            // Закрыть соединение с БД
            conn.Close();

            // Обновить данные в DataGridView
            RefreshData();
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            // Открыть соединение с БД
            var conn = OpenConnection();
            conn.Open();

            // Генерируем рандомный серийный номер
            var generatedStudentSerialNumber = GenerateSerialNumber();

            // Создать комманду для обновления студента в БД
            OleDbCommand cmd = new("insert into students (FirstName, LastName, Birthday, SerialNumber) values(@1, @2, @3, @4)", conn);
            cmd.Parameters.AddWithValue("@1", createStudentFirstName.Text);
            cmd.Parameters.AddWithValue("@2", createStudentLastName.Text);
            cmd.Parameters.AddWithValue("@3", createStudentBirthDate.Value.Date);
            cmd.Parameters.AddWithValue("@4", generatedStudentSerialNumber);

            // Выполнить команду
            cmd.ExecuteNonQuery();

            // Закрыть соединение с БД
            conn.Close();

            // Обновить данные в DataGridView
            RefreshData();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // Открыть соединение с БД
            var conn = OpenConnection();
            conn.Open();

            // Убедимся, что пользователь выбрал строку для удаления. Если ни одна строка не выбрана, покажем уведомление
            // и выйдем из метода, не выполняя дальнейших действий
            if (studentsGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента для удаления");
                return;
            }

            // Берем первую строку из выбранных в таблице. Предполагается, что всегда будет только одна выбранная строка
            var studentRow = studentsGridView.SelectedRows[0];
            // Берем значение ID выбранной строки из 0 ячейки
            var deletingStudentId = studentRow.Cells[0].Value;

            // Создать комманду для обновления студента в БД
            OleDbCommand cmd = new("delete from students where ID=@1", conn);
            // Устанавливаем значение параметра ID в команде из найденного выше
            cmd.Parameters.AddWithValue("@1", deletingStudentId);

            // Добавить диалоговое окно подтверждения удаления
            var answer = MessageBox.Show(
                "Вы уверены, что хотите удалить этого студента?", 
                "Подтверждение удаления", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning
                );
            if (answer == DialogResult.Yes)
            {
                // Если пользователь ответил "Да", то выполнить команду
                cmd.ExecuteNonQuery();
            }

            // Закрыть соединение с БД
            conn.Close();

            // Обновить данные в DataGridView
            RefreshData();
        }
    }
}
