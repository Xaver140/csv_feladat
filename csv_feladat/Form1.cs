using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using CsvHelper;
using MySql.Data.MySqlClient;

namespace csv_feladat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click -= button1_Click_1; //valamit elcsesztem a gombokkal
            button1.Click += button1_Click_1;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Adatok tárolása
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public int Age { get; set; }
        }

        //használhatatlan a XAMPP
        string SQLconnect = "Server=localhost;Database=students;Uid=root;Pwd=;";
        public List<Student> Olvasas(string path)
        {
            using (var reader = new StreamReader(path))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                //rekordok beolvasása
                return csv.GetRecords<Student>().ToList();
            }
        }
        public void Adatbazisba(List<Student> students)
        {
            using (MySqlConnection connection = new MySqlConnection(SQLconnect))
            {
                connection.Open();
                foreach (var student in students)
                {
                    //adatok beszúrása
                    string query = "INSERT INTO students (ID, Name, Email, Age) VALUES (@ID, @Name, @Email, @Age)";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", student.Id);
                    command.Parameters.AddWithValue("@Name", student.Name);
                    command.Parameters.AddWithValue("@Email", student.Email);
                    command.Parameters.AddWithValue("@Age", student.Age);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void AdatGridbe(DataGridView dgv)
        {
            using (var connection = new MySqlConnection(SQLconnect))
            {
                connection.Open();
                string query = "SELECT * FROM students";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                DataTable table = new DataTable();

                adapter.Fill(table);
                dgv.DataSource = table;
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                //manuális kiválasztás
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Válaszd ki a CSV-t";
                    ofd.Filter = "CSV fájlok (*.csv)|*.csv";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string path = ofd.FileName;

                        List<Student> students = Olvasas(path);
                        Adatbazisba(students);
                        AdatGridbe(dataGridView1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba:\n" + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
