using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class MainForm : Form
    {
        private DataGridView dgvEducation;
        private DataGridView dgvPositions;
        private DataGridView dgvEmployers;
        private DataGridView dgvCandidates;
        private DataGridView dgvVacancies;
        private DataGridView dgvAppointments;
        private DataGridView dgvResults;
        private DataGridView dgvReport;
        private ComboBox cboReportSelect;
        private readonly string currentUserLogin;

        public MainForm(string userLogin = null)
        {
            currentUserLogin = string.IsNullOrWhiteSpace(userLogin) ? "пользователь" : userLogin;
            Text = "Агентство по трудоустройству - " + currentUserLogin;
            Width = 1150;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            var tabControl = new TabControl { Dock = DockStyle.Fill };
            Controls.Add(tabControl);

            tabControl.TabPages.Add(BuildEducationTab());
            tabControl.TabPages.Add(BuildPositionsTab());
            tabControl.TabPages.Add(BuildEmployersTab());
            tabControl.TabPages.Add(BuildCandidatesTab());
            tabControl.TabPages.Add(BuildVacanciesTab());
            tabControl.TabPages.Add(BuildAppointmentsTab());
            tabControl.TabPages.Add(BuildResultsTab());
            tabControl.TabPages.Add(BuildReportsTab());

            LoadAllData();
        }

        
        private TabPage CreateCrudTab(string title, out DataGridView grid,
            EventHandler onAdd, EventHandler onEdit, EventHandler onDelete, EventHandler onRefresh)
        {
            var page = new TabPage(title);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6) };
            var btnAdd = new Button { Text = "Добавить", Width = 100 };
            var btnEdit = new Button { Text = "Изменить", Width = 100 };
            var btnDelete = new Button { Text = "Удалить", Width = 100 };
            var btnRefresh = new Button { Text = "Обновить", Width = 100 };
            btnAdd.Click += onAdd;
            btnEdit.Click += onEdit;
            btnDelete.Click += onDelete;
            btnRefresh.Click += onRefresh;
            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);
            panel.Controls.Add(btnRefresh);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            page.Controls.Add(grid);
            page.Controls.Add(panel);
            return page;
        }

        private void LoadAllData()
        {
            LoadEducation();
            LoadPositions();
            LoadEmployers();
            LoadCandidates();
            LoadVacancies();
            LoadAppointments();
            LoadResults();
        }

        
        private TabPage BuildEducationTab()
        {
            return CreateCrudTab("Образование", out dgvEducation,
                (s, e) => { using (var f = new AddEditEducationForm()) if (f.ShowDialog() == DialogResult.OK) LoadEducation(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvEducation, "ID_Образования");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditEducationForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadEducation();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvEducation, "ID_Образования");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранную запись об образовании?"))
                        DeleteById("Образование", "ID_Образования", id.Value, LoadEducation);
                },
                (s, e) => LoadEducation());
        }

        private void LoadEducation()
        {
            RunSelect(dgvEducation, "SELECT ID_Образования, Уровень, Специальность FROM Образование ORDER BY ID_Образования",
                "Образование");
        }

        
        private TabPage BuildPositionsTab()
        {
            return CreateCrudTab("Должности", out dgvPositions,
                (s, e) => { using (var f = new AddEditPositionForm()) if (f.ShowDialog() == DialogResult.OK) LoadPositions(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvPositions, "ID_Должности");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditPositionForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadPositions();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvPositions, "ID_Должности");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранную должность?"))
                        DeleteById("Должности", "ID_Должности", id.Value, LoadPositions);
                },
                (s, e) => LoadPositions());
        }

        private void LoadPositions()
        {
            RunSelect(dgvPositions, "SELECT ID_Должности, Название_должности, Категория FROM Должности ORDER BY ID_Должности",
                "Должности");
        }

        
        private TabPage BuildEmployersTab()
        {
            return CreateCrudTab("Работодатели", out dgvEmployers,
                (s, e) => { using (var f = new AddEditEmployerForm()) if (f.ShowDialog() == DialogResult.OK) LoadEmployers(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvEmployers, "ID_Работодателя");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditEmployerForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadEmployers();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvEmployers, "ID_Работодателя");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранного работодателя?"))
                        DeleteById("Работодатели", "ID_Работодателя", id.Value, LoadEmployers);
                },
                (s, e) => LoadEmployers());
        }

        private void LoadEmployers()
        {
            RunSelect(dgvEmployers, "SELECT ID_Работодателя, Название_организации, Контактное_лицо, Телефон FROM Работодатели ORDER BY ID_Работодателя",
                "Работодатели");
        }

        
        private TabPage BuildCandidatesTab()
        {
            return CreateCrudTab("Претенденты", out dgvCandidates,
                (s, e) => { using (var f = new AddEditCandidateForm()) if (f.ShowDialog() == DialogResult.OK) LoadCandidates(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvCandidates, "ID_Претендента");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditCandidateForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadCandidates();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvCandidates, "ID_Претендента");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранного претендента и все связанные назначения/результаты?"))
                    {
                        try
                        {
                            using (var conn = DbHelper.GetConnection())
                            {
                                conn.Open();
                                var cmd = new SqlCommand(@"DELETE FROM Результаты_отбора WHERE ID_Претендента=@id;
                                                            DELETE FROM Назначения WHERE ID_Претендента=@id;
                                                            DELETE FROM Претенденты WHERE ID_Претендента=@id;", conn);
                                cmd.Parameters.AddWithValue("@id", id.Value);
                                cmd.ExecuteNonQuery();
                            }
                            LoadCandidates(); LoadAppointments(); LoadResults();
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
                    }
                },
                (s, e) => LoadCandidates());
        }

        private void LoadCandidates()
        {
            RunSelect(dgvCandidates, @"SELECT п.ID_Претендента, п.Фамилия, п.Имя, п.Отчество,
                                               п.Желаемый_оклад, п.Контакты,
                                               д.Название_должности AS Должность, о.Уровень AS Образование
                                        FROM Претенденты п
                                        JOIN Должности д ON п.ID_Должности = д.ID_Должности
                                        JOIN Образование о ON п.ID_Образования = о.ID_Образования
                                        ORDER BY п.ID_Претендента", "Претенденты");
        }

        
        private TabPage BuildVacanciesTab()
        {
            return CreateCrudTab("Вакансии", out dgvVacancies,
                (s, e) => { using (var f = new AddEditVacancyForm()) if (f.ShowDialog() == DialogResult.OK) LoadVacancies(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvVacancies, "ID_Вакансии");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditVacancyForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadVacancies();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvVacancies, "ID_Вакансии");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранную вакансию? (возможно при отсутствии назначений)"))
                        DeleteById("Вакансии", "ID_Вакансии", id.Value, LoadVacancies);
                },
                (s, e) => LoadVacancies());
        }

        private void LoadVacancies()
        {
            RunSelect(dgvVacancies, @"SELECT в.ID_Вакансии, в.Оклад, в.Дата_поступления,
                                              д.Название_должности AS Должность, р.Название_организации AS Работодатель
                                       FROM Вакансии в
                                       JOIN Должности д ON в.ID_Должности = д.ID_Должности
                                       JOIN Работодатели р ON в.ID_Работодателя = р.ID_Работодателя
                                       ORDER BY в.ID_Вакансии", "Вакансии");
        }

        
        private TabPage BuildAppointmentsTab()
        {
            return CreateCrudTab("Назначения", out dgvAppointments,
                (s, e) => { using (var f = new AddEditAppointmentForm()) if (f.ShowDialog() == DialogResult.OK) LoadAppointments(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvAppointments, "ID_Назначения");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditAppointmentForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadAppointments();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvAppointments, "ID_Назначения");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранное назначение и связанные результаты отбора?"))
                    {
                        try
                        {
                            using (var conn = DbHelper.GetConnection())
                            {
                                conn.Open();
                                var cmd = new SqlCommand(@"DELETE FROM Результаты_отбора WHERE ID_Назначения=@id;
                                                            DELETE FROM Назначения WHERE ID_Назначения=@id;", conn);
                                cmd.Parameters.AddWithValue("@id", id.Value);
                                cmd.ExecuteNonQuery();
                            }
                            LoadAppointments(); LoadResults();
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
                    }
                },
                (s, e) => LoadAppointments());
        }

        private void LoadAppointments()
        {
            RunSelect(dgvAppointments, @"SELECT н.ID_Назначения, н.Дата_назначения, н.Статус,
                                                 п.Фамилия + ' ' + п.Имя AS Претендент,
                                                 д.Название_должности + ' — ' + р.Название_организации AS Вакансия
                                          FROM Назначения н
                                          JOIN Претенденты п ON н.ID_Претендента = п.ID_Претендента
                                          JOIN Вакансии в ON н.ID_Вакансии = в.ID_Вакансии
                                          JOIN Должности д ON в.ID_Должности = д.ID_Должности
                                          JOIN Работодатели р ON в.ID_Работодателя = р.ID_Работодателя
                                          ORDER BY н.ID_Назначения", "Назначения");
        }

        
        private TabPage BuildResultsTab()
        {
            return CreateCrudTab("Результаты отбора", out dgvResults,
                (s, e) => { using (var f = new AddEditResultForm()) if (f.ShowDialog() == DialogResult.OK) LoadResults(); },
                (s, e) =>
                {
                    int? id = SelectedId(dgvResults, "ID_Результата");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    using (var f = new AddEditResultForm(id)) if (f.ShowDialog() == DialogResult.OK) LoadResults();
                },
                (s, e) =>
                {
                    int? id = SelectedId(dgvResults, "ID_Результата");
                    if (id == null) { MessageBox.Show("Выберите запись."); return; }
                    if (Confirm("Удалить выбранный результат отбора?"))
                        DeleteById("Результаты_отбора", "ID_Результата", id.Value, LoadResults);
                },
                (s, e) => LoadResults());
        }

        private void LoadResults()
        {
            RunSelect(dgvResults, @"SELECT рез.ID_Результата, рез.Дата_результата, рез.Результат,
                                            п.Фамилия + ' ' + п.Имя AS Претендент,
                                            д.Название_должности + ' — ' + раб.Название_организации AS Вакансия
                                     FROM Результаты_отбора рез
                                     JOIN Претенденты п ON рез.ID_Претендента = п.ID_Претендента
                                     JOIN Вакансии в ON рез.ID_Вакансии = в.ID_Вакансии
                                     JOIN Должности д ON в.ID_Должности = д.ID_Должности
                                     JOIN Работодатели раб ON в.ID_Работодателя = раб.ID_Работодателя
                                     ORDER BY рез.ID_Результата", "Результаты_отбора");
        }

        
        private TabPage BuildReportsTab()
        {
            var page = new TabPage("Отчёты");

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
            cboReportSelect = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 480 };
            cboReportSelect.Items.Add("1. Претенденты по должностям и образованию");
            cboReportSelect.Items.Add("2. Вакансии с работодателем и должностью");
            cboReportSelect.Items.Add("3. Количество вакансий по работодателям");
            cboReportSelect.Items.Add("4. Средний желаемый оклад по должностям");
            cboReportSelect.Items.Add("5. Претенденты с более чем 1 назначением");
            cboReportSelect.Items.Add("6. Назначения в статусе \"В процессе\"");
            cboReportSelect.Items.Add("7. Полная информация по результатам отбора");
            cboReportSelect.Items.Add("8. Принятые сотрудники по работодателям");
            cboReportSelect.SelectedIndex = 0;

            var btnRun = new Button { Text = "Сформировать", Width = 120 };
            btnRun.Click += (s, e) => RunReport();
            var btnExport = new Button { Text = "Экспорт в CSV", Width = 120 };
            btnExport.Click += (s, e) => ExportReportToCsv();
            var btnExportWord = new Button { Text = "Экспорт в Word", Width = 130 };
            btnExportWord.Click += (s, e) => ExportReportToWord();

            panel.Controls.Add(cboReportSelect);
            panel.Controls.Add(btnRun);
            panel.Controls.Add(btnExport);
            panel.Controls.Add(btnExportWord);

            dgvReport = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            page.Controls.Add(dgvReport);
            page.Controls.Add(panel);
            return page;
        }

        private void RunReport()
        {
            string query;
            switch (cboReportSelect.SelectedIndex)
            {
                case 0:
                    query = @"SELECT п.Фамилия, п.Имя, п.Отчество, д.Название_должности AS Должность,
                                     о.Уровень + ' (' + о.Специальность + ')' AS Образование,
                                     п.Желаемый_оклад, п.Контакты
                              FROM Претенденты п
                              JOIN Должности д ON п.ID_Должности = д.ID_Должности
                              JOIN Образование о ON п.ID_Образования = о.ID_Образования
                              ORDER BY п.Фамилия";
                    break;
                case 1:
                    query = @"SELECT в.ID_Вакансии, д.Название_должности, р.Название_организации AS Работодатель,
                                     в.Оклад, в.Дата_поступления
                              FROM Вакансии в
                              JOIN Должности д ON в.ID_Должности = д.ID_Должности
                              JOIN Работодатели р ON в.ID_Работодателя = р.ID_Работодателя
                              ORDER BY в.Дата_поступления DESC";
                    break;
                case 2:
                    query = @"SELECT р.Название_организации, COUNT(в.ID_Вакансии) AS Количество_вакансий
                              FROM Работодатели р
                              LEFT JOIN Вакансии в ON в.ID_Работодателя = р.ID_Работодателя
                              GROUP BY р.Название_организации
                              ORDER BY Количество_вакансий DESC";
                    break;
                case 3:
                    query = @"SELECT д.Название_должности, AVG(п.Желаемый_оклад) AS Средний_желаемый_оклад,
                                     COUNT(п.ID_Претендента) AS Количество_претендентов
                              FROM Должности д
                              LEFT JOIN Претенденты п ON п.ID_Должности = д.ID_Должности
                              GROUP BY д.Название_должности";
                    break;
                case 4:
                    query = @"SELECT п.Фамилия, п.Имя, COUNT(н.ID_Назначения) AS Количество_назначений
                              FROM Претенденты п
                              JOIN Назначения н ON н.ID_Претендента = п.ID_Претендента
                              GROUP BY п.Фамилия, п.Имя, п.ID_Претендента
                              HAVING COUNT(н.ID_Назначения) > 1";
                    break;
                case 5:
                    query = @"SELECT н.ID_Назначения, п.Фамилия + ' ' + п.Имя AS Претендент,
                                     д.Название_должности, р.Название_организации AS Работодатель,
                                     н.Дата_назначения, н.Статус
                              FROM Назначения н
                              JOIN Претенденты п ON н.ID_Претендента = п.ID_Претендента
                              JOIN Вакансии в ON н.ID_Вакансии = в.ID_Вакансии
                              JOIN Должности д ON в.ID_Должности = д.ID_Должности
                              JOIN Работодатели р ON в.ID_Работодателя = р.ID_Работодателя
                              WHERE н.Статус = 'В процессе'
                              ORDER BY н.Дата_назначения";
                    break;
                case 6:
                    query = @"SELECT рез.ID_Результата, п.Фамилия + ' ' + п.Имя AS Претендент,
                                     д.Название_должности, раб.Название_организации AS Работодатель,
                                     рез.Дата_результата, рез.Результат
                              FROM Результаты_отбора рез
                              JOIN Претенденты п ON рез.ID_Претендента = п.ID_Претендента
                              JOIN Вакансии в ON рез.ID_Вакансии = в.ID_Вакансии
                              JOIN Должности д ON в.ID_Должности = д.ID_Должности
                              JOIN Работодатели раб ON в.ID_Работодателя = раб.ID_Работодателя
                              ORDER BY рез.Дата_результата DESC";
                    break;
                default:
                    query = @"SELECT раб.Название_организации, COUNT(рез.ID_Результата) AS Принято_сотрудников
                              FROM Работодатели раб
                              JOIN Вакансии в ON в.ID_Работодателя = раб.ID_Работодателя
                              JOIN Результаты_отбора рез ON рез.ID_Вакансии = в.ID_Вакансии AND рез.Результат = 'Принят'
                              GROUP BY раб.Название_организации";
                    break;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выполнения отчёта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportReportToCsv()
        {
            if (dgvReport.DataSource == null || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта. Сначала сформируйте отчёт.");
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "Отчёт.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();
                    var headers = new string[dgvReport.Columns.Count];
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                        headers[i] = dgvReport.Columns[i].HeaderText;
                    sb.AppendLine(string.Join(";", headers));

                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        var cells = new string[dgvReport.Columns.Count];
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                            cells[i] = row.Cells[i].Value?.ToString() ?? "";
                        sb.AppendLine(string.Join(";", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Отчёт сохранён: " + sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message);
                }
            }
        }


        private void ExportReportToWord()
        {
            if (dgvReport.DataSource == null || dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта. Сначала сформируйте отчёт.");
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "Документ Word (*.doc)|*.doc", FileName = "Отчёт.doc" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var html = new StringBuilder();
                    html.AppendLine("<!DOCTYPE html>");
                    html.AppendLine("<html><head><meta charset=\"utf-8\">");
                    html.AppendLine("<style>body{font-family:'Times New Roman';font-size:14pt;} table{border-collapse:collapse;width:100%;} th,td{border:1px solid #000;padding:5px;} th{font-weight:bold;text-align:center;background:#f2f2f2;} h2{text-align:center;}</style>");
                    html.AppendLine("</head><body>");
                    html.AppendLine("<h2>Отчёт информационной системы<br>\"Агентство по трудоустройству\"</h2>");
                    html.AppendLine("<p><b>Пользователь:</b> " + HtmlEncode(currentUserLogin) + "</p>");
                    html.AppendLine("<p><b>Дата формирования:</b> " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "</p>");
                    html.AppendLine("<table>");
                    html.AppendLine("<tr>");
                    foreach (DataGridViewColumn column in dgvReport.Columns)
                        html.AppendLine("<th>" + HtmlEncode(column.HeaderText) + "</th>");
                    html.AppendLine("</tr>");

                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;
                        html.AppendLine("<tr>");
                        foreach (DataGridViewColumn column in dgvReport.Columns)
                        {
                            object value = row.Cells[column.Index].Value;
                            html.AppendLine("<td>" + HtmlEncode(value == null ? "" : value.ToString()) + "</td>");
                        }
                        html.AppendLine("</tr>");
                    }

                    html.AppendLine("</table>");
                    html.AppendLine("</body></html>");

                    File.WriteAllText(sfd.FileName, html.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Отчёт Word сохранён: " + sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта в Word: " + ex.Message);
                }
            }
        }

        private string HtmlEncode(string value)
        {
            if (value == null) return string.Empty;
            return value.Replace("&", "&amp;")
                        .Replace("<", "&lt;")
                        .Replace(">", "&gt;")
                        .Replace("\"", "&quot;");
        }

        
        private void RunSelect(DataGridView grid, string query, string tableLabel)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы \"" + tableLabel + "\": " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? SelectedId(DataGridView grid, string idColumn)
        {
            if (grid.CurrentRow == null) return null;
            object value = grid.CurrentRow.Cells[idColumn].Value;
            if (value == null || value == DBNull.Value) return null;
            return Convert.ToInt32(value);
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void DeleteById(string table, string idColumn, int id, Action reload)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand($"DELETE FROM {table} WHERE {idColumn} = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления (возможно, есть связанные записи): " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
