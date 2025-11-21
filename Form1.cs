using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly IStudentRepository studentRepository;
        private readonly IStudentService studentService;

        private TextBox txtFirstName = null!;
        private TextBox txtMiddleName = null!;
        private TextBox txtLastName = null!;
        private TextBox txtFacultyNumber = null!;
        private TextBox txtSpecialty = null!;
        private NumericUpDown numCourse = null!;
        private NumericUpDown numAverageGrade = null!;
        private DataGridView dgvStudents = null!;
        private TextBox txtSearch = null!;
        private Button btnAdd = null!;
        private Button btnRemove = null!;
        private Button btnSearch = null!;
        private Button btnShowExcellent = null!;
        private Button btnShowAll = null!;
        private Button btnSortByGrade = null!;
        private Button btnStatistics = null!;
        private Label lblInfo = null!;
        private Label lblTitle = null!;

        public Form1()
        {
            var manager = new StudentManager();
            studentRepository = manager;
            studentService = manager;

            InitializeComponent();
            InitializeCustomComponents();
            LoadPredefinedData();
        }

        public Form1(IStudentRepository repository, IStudentService service)
        {
            studentRepository = repository ?? throw new ArgumentNullException(nameof(repository));
            studentService = service ?? throw new ArgumentNullException(nameof(service));

            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.SuspendLayout();

            lblTitle = new Label
            {
                Text = "СИСТЕМА ЗА УПРАВЛЕНИЕ НА СТУДЕНТИ",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 30),
                Location = new Point(25, 10)
            };
            this.Controls.Add(lblTitle);

            lblInfo = new Label
            {
                Text = "Разработено от: Даниел Мануилов Димитров | Факултетен номер: F91619",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 20),
                Location = new Point(25, 40)
            };
            this.Controls.Add(lblInfo);

            Label lblFirstName = new Label
            {
                Text = "Първо име:",
                Location = new Point(25, 70),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblFirstName);

            txtFirstName = new TextBox
            {
                Location = new Point(130, 68),
                Size = new Size(200, 20)
            };
            this.Controls.Add(txtFirstName);

            Label lblMiddleName = new Label
            {
                Text = "Презиме:",
                Location = new Point(25, 95),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblMiddleName);

            txtMiddleName = new TextBox
            {
                Location = new Point(130, 93),
                Size = new Size(200, 20)
            };
            this.Controls.Add(txtMiddleName);

            Label lblLastName = new Label
            {
                Text = "Фамилия:",
                Location = new Point(25, 120),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblLastName);

            txtLastName = new TextBox
            {
                Location = new Point(130, 118),
                Size = new Size(200, 20)
            };
            this.Controls.Add(txtLastName);

            Label lblFacultyNumber = new Label
            {
                Text = "Факултетен номер:",
                Location = new Point(25, 145),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblFacultyNumber);

            txtFacultyNumber = new TextBox
            {
                Location = new Point(130, 143),
                Size = new Size(200, 20)
            };
            this.Controls.Add(txtFacultyNumber);

            Label lblSpecialty = new Label
            {
                Text = "Специалност:",
                Location = new Point(25, 170),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblSpecialty);

            txtSpecialty = new TextBox
            {
                Location = new Point(130, 168),
                Size = new Size(200, 20)
            };
            this.Controls.Add(txtSpecialty);

            Label lblCourse = new Label
            {
                Text = "Курс:",
                Location = new Point(25, 195),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblCourse);

            numCourse = new NumericUpDown
            {
                Location = new Point(130, 193),
                Size = new Size(200, 20),
                Minimum = 1,
                Maximum = 6,
                Value = 1
            };
            this.Controls.Add(numCourse);

            Label lblAverageGrade = new Label
            {
                Text = "Среден успех:",
                Location = new Point(25, 220),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblAverageGrade);

            numAverageGrade = new NumericUpDown
            {
                Location = new Point(130, 218),
                Size = new Size(200, 20),
                Minimum = 2.00m,
                Maximum = 6.00m,
                DecimalPlaces = 2,
                Increment = 0.01m,
                Value = 3.00m
            };
            this.Controls.Add(numAverageGrade);

            btnAdd = new Button
            {
                Text = "Добави студент",
                Location = new Point(25, 250),
                Size = new Size(150, 25)
            };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnRemove = new Button
            {
                Text = "Премахни студент",
                Location = new Point(180, 250),
                Size = new Size(150, 25)
            };
            btnRemove.Click += BtnRemove_Click;
            this.Controls.Add(btnRemove);

            Label lblSearch = new Label
            {
                Text = "Търсене по име:",
                Location = new Point(25, 285),
                Size = new Size(120, 20)
            };
            this.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(150, 283),
                Size = new Size(180, 20)
            };
            this.Controls.Add(txtSearch);

            btnSearch = new Button
            {
                Text = "Търси",
                Location = new Point(340, 281),
                Size = new Size(80, 25)
            };
            btnSearch.Click += BtnSearch_Click;
            this.Controls.Add(btnSearch);

            btnShowExcellent = new Button
            {
                Text = "Покажи отлични",
                Location = new Point(430, 281),
                Size = new Size(120, 25)
            };
            btnShowExcellent.Click += BtnShowExcellent_Click;
            this.Controls.Add(btnShowExcellent);

            btnShowAll = new Button
            {
                Text = "Покажи всички",
                Location = new Point(430, 281),
                Size = new Size(120, 25),
                Visible = false
            };
            btnShowAll.Click += BtnShowAll_Click;
            this.Controls.Add(btnShowAll);

            btnSortByGrade = new Button
            {
                Text = "Сортирай по успех",
                Location = new Point(560, 281),
                Size = new Size(120, 25)
            };
            btnSortByGrade.Click += BtnSortByGrade_Click;
            this.Controls.Add(btnSortByGrade);

            btnStatistics = new Button
            {
                Text = "Статистика",
                Location = new Point(690, 281),
                Size = new Size(100, 25)
            };
            btnStatistics.Click += BtnStatistics_Click;
            this.Controls.Add(btnStatistics);

            Label lblStudents = new Label
            {
                Text = "Списък със студенти:",
                Location = new Point(25, 315),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblStudents);

            dgvStudents = new DataGridView
            {
                Location = new Point(25, 340),
                Size = new Size(850, 280),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            dgvStudents.CellDoubleClick += DgvStudents_CellDoubleClick;
            this.Controls.Add(dgvStudents);

            this.ResumeLayout(false);
            RefreshStudentList();
        }

        private void LoadPredefinedData()
        {
            var students = new List<Student>
            {
                new Student("Даниел", "Мануилов", "Димитров", "F91619", "Компютърни науки", 3, 5.75),
                new Student("Иван", "Петров", "Георгиев", "F91234", "Информатика", 2, 4.50),
                new Student("Мария", "Иванова", "Стоянова", "F91567", "Софтуерно инженерство", 4, 5.90),
                new Student("Петър", "", "Николов", "F91890", "Компютърни науки", 1, 3.25),
                new Student("Анна", "Георгиева", "Димитрова", "F91123", "Информатика", 3, 5.60),
                new Student("Георги", "Стоянов", "Петров", "F91456", "Софтуерно инженерство", 2, 4.80),
                new Student("Елена", "Николова", "Иванова", "F91789", "Компютърни науки", 5, 5.95)
            };

            foreach (var student in students)
            {
                studentRepository.AddStudent(student);
            }

            RefreshStudentList();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Моля, въведете първо име!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Моля, въведете фамилия!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFacultyNumber.Text))
                {
                    MessageBox.Show("Моля, въведете факултетен номер!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Student newStudent = new Student(
                    txtFirstName.Text.Trim(),
                    txtMiddleName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    txtFacultyNumber.Text.Trim(),
                    txtSpecialty.Text.Trim(),
                    (int)numCourse.Value,
                    (double)numAverageGrade.Value
                );

                bool success = studentRepository.AddStudent(newStudent);

                if (success)
                {
                    MessageBox.Show("Студентът е добавен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    RefreshStudentList();
                }
                else
                {
                    MessageBox.Show("Студент с този факултетен номер вече съществува!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Грешка при валидация", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Възникна неочаквана грешка: {ex.Message}", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Моля, изберете студент от таблицата за премахване!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? facultyNumber = dgvStudents.SelectedRows[0].Cells["FacultyNumber"].Value?.ToString();
            
            if (!string.IsNullOrEmpty(facultyNumber))
            {
                DialogResult result = MessageBox.Show(
                    $"Сигурни ли сте, че искате да премахнете студента с факултетен номер {facultyNumber}?",
                    "Потвърждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    bool success = studentRepository.RemoveStudent(facultyNumber);
                    if (success)
                    {
                        MessageBox.Show("Студентът е премахнат успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshStudentList();
                    }
                    else
                    {
                        MessageBox.Show("Грешка при премахване на студента!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                RefreshStudentList();
                return;
            }

            var searchResults = studentRepository.SearchStudentsByName(searchTerm);
            DisplayStudents(searchResults);

            if (searchResults.Count == 0)
            {
                MessageBox.Show("Не са намерени студенти с това име.", "Резултати от търсенето", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnShowExcellent_Click(object? sender, EventArgs e)
        {
            var excellentStudents = studentService.GetExcellentStudents();
            DisplayStudents(excellentStudents);
            btnShowExcellent.Visible = false;
            btnShowAll.Visible = true;

            if (excellentStudents.Count == 0)
            {
                MessageBox.Show("Няма отлични студенти в системата.", "Резултати", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Намерени са {excellentStudents.Count} отлични студента.", "Резултати", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnShowAll_Click(object? sender, EventArgs e)
        {
            RefreshStudentList();
            btnShowExcellent.Visible = true;
            btnShowAll.Visible = false;
        }

        private void BtnSortByGrade_Click(object? sender, EventArgs e)
        {
            var sortedStudents = studentService.GetStudentsSortedByGrade();
            DisplayStudents(sortedStudents);
            MessageBox.Show("Студентите са сортирани по среден успех (низходящо).", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnStatistics_Click(object? sender, EventArgs e)
        {
            string statistics = studentService.GetStatistics();
            MessageBox.Show(statistics, "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvStudents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string? facultyNumber = dgvStudents.Rows[e.RowIndex].Cells["FacultyNumber"].Value?.ToString();

            if (!string.IsNullOrEmpty(facultyNumber))
            {
                Student? student = studentRepository.FindStudentByFacultyNumber(facultyNumber);

                if (student != null)
                {
                    MessageBox.Show(student.GetStudentInfo(), "Информация за студента", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void RefreshStudentList()
        {
            DisplayStudents(studentRepository.GetAllStudents());
        }

        private void DisplayStudents(System.Collections.Generic.List<Student> students)
        {
            dgvStudents.DataSource = null;
            dgvStudents.Columns.Clear();

            dgvStudents.AutoGenerateColumns = false;

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FirstName",
                HeaderText = "Първо име",
                DataPropertyName = "FirstName",
                Width = 120
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MiddleName",
                HeaderText = "Презиме",
                DataPropertyName = "MiddleName",
                Width = 120
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LastName",
                HeaderText = "Фамилия",
                DataPropertyName = "LastName",
                Width = 120
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FacultyNumber",
                HeaderText = "Факултетен номер",
                DataPropertyName = "FacultyNumber",
                Width = 130
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Specialty",
                HeaderText = "Специалност",
                DataPropertyName = "Specialty",
                Width = 180
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Course",
                HeaderText = "Курс",
                DataPropertyName = "Course",
                Width = 60
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AverageGrade",
                HeaderText = "Среден успех",
                DataPropertyName = "AverageGrade",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }
            });

            dgvStudents.DataSource = students;
        }

        private void ClearInputFields()
        {
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtFacultyNumber.Clear();
            txtSpecialty.Clear();
            numCourse.Value = 1;
            numAverageGrade.Value = 3.00m;
            txtSearch.Clear();
        }
    }
}
