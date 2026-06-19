using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditAppointmentForm : EntityFormBase
    {
        private readonly int? appointmentId;
        private DateTimePicker dtpDate;
        private ComboBox cboStatus;
        private ComboBox cboVacancy;
        private ComboBox cboCandidate;

        public AddEditAppointmentForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Назначение" : "Добавление записи: Назначение", 460, 300)
        {
            appointmentId = id;

            dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Short };
            cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new object[] { "В процессе", "Завершено", "Отменено" });
            cboVacancy = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboCandidate = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddRow("Дата назначения:", dtpDate);
            AddRow("Статус:", cboStatus);
            AddRow("Вакансия:", cboVacancy);
            AddRow("Претендент:", cboCandidate);

            btnSave.Click += BtnSave_Click;

            LoadLookups();
            if (appointmentId.HasValue)
                LoadData();
            else
                cboStatus.SelectedIndex = 0;
        }

        private void LoadLookups()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    var dtVacancies = new DataTable();
                    new SqlDataAdapter(@"SELECT в.ID_Вакансии, д.Название_должности + ' — ' + р.Название_организации AS Отображение
                                          FROM Вакансии в
                                          JOIN Должности д ON в.ID_Должности = д.ID_Должности
                                          JOIN Работодатели р ON в.ID_Работодателя = р.ID_Работодателя
                                          ORDER BY в.ID_Вакансии", conn).Fill(dtVacancies);
                    cboVacancy.DataSource = dtVacancies;
                    cboVacancy.DisplayMember = "Отображение";
                    cboVacancy.ValueMember = "ID_Вакансии";

                    var dtCandidates = new DataTable();
                    new SqlDataAdapter(@"SELECT ID_Претендента, Фамилия + ' ' + Имя AS Отображение
                                          FROM Претенденты ORDER BY Фамилия", conn).Fill(dtCandidates);
                    cboCandidate.DataSource = dtCandidates;
                    cboCandidate.DisplayMember = "Отображение";
                    cboCandidate.ValueMember = "ID_Претендента";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"SELECT Дата_назначения, Статус, ID_Вакансии, ID_Претендента
                                                FROM Назначения WHERE ID_Назначения = @id", conn);
                    cmd.Parameters.AddWithValue("@id", appointmentId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["Дата_назначения"] != DBNull.Value)
                                dtpDate.Value = Convert.ToDateTime(reader["Дата_назначения"]);
                            cboStatus.Text = reader["Статус"].ToString();
                            cboVacancy.SelectedValue = Convert.ToInt32(reader["ID_Вакансии"]);
                            cboCandidate.SelectedValue = Convert.ToInt32(reader["ID_Претендента"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cboVacancy.SelectedValue == null || cboCandidate.SelectedValue == null)
            {
                MessageBox.Show("Выберите вакансию и претендента.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (appointmentId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE Назначения SET Дата_назначения=@date, Статус=@status,
                                                ID_Вакансии=@vac, ID_Претендента=@cand WHERE ID_Назначения=@id", conn);
                        cmd.Parameters.AddWithValue("@id", appointmentId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO Назначения (Дата_назначения, Статус, ID_Вакансии, ID_Претендента)
                                                VALUES (@date, @status, @vac, @cand)", conn);
                    }
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@vac", (int)cboVacancy.SelectedValue);
                    cmd.Parameters.AddWithValue("@cand", (int)cboCandidate.SelectedValue);
                    cmd.ExecuteNonQuery();
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
