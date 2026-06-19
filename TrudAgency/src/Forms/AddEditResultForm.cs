using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditResultForm : EntityFormBase
    {
        private readonly int? resultId;
        private DateTimePicker dtpDate;
        private ComboBox cboResult;
        private ComboBox cboAppointment;
        private DataTable appointmentsTable;

        public AddEditResultForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Результат отбора" : "Добавление записи: Результат отбора", 480, 280)
        {
            resultId = id;

            dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Short };
            cboResult = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboResult.Items.AddRange(new object[] { "Принят", "Отказано", "На рассмотрении" });
            cboAppointment = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddRow("Дата результата:", dtpDate);
            AddRow("Результат:", cboResult);
            AddRow("Назначение:", cboAppointment);

            btnSave.Click += BtnSave_Click;

            LoadLookups();
            if (resultId.HasValue)
                LoadData();
            else
                cboResult.SelectedIndex = 2;
        }

        private void LoadLookups()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    appointmentsTable = new DataTable();
                    new SqlDataAdapter(@"SELECT н.ID_Назначения, н.ID_Вакансии, н.ID_Претендента,
                                                 п.Фамилия + ' ' + п.Имя + ' — ' + д.Название_должности + ' (' + CONVERT(varchar(10), н.Дата_назначения, 104) + ')' AS Отображение
                                          FROM Назначения н
                                          JOIN Претенденты п ON н.ID_Претендента = п.ID_Претендента
                                          JOIN Вакансии в ON н.ID_Вакансии = в.ID_Вакансии
                                          JOIN Должности д ON в.ID_Должности = д.ID_Должности
                                          ORDER BY н.ID_Назначения", conn).Fill(appointmentsTable);
                    cboAppointment.DataSource = appointmentsTable;
                    cboAppointment.DisplayMember = "Отображение";
                    cboAppointment.ValueMember = "ID_Назначения";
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
                    var cmd = new SqlCommand(@"SELECT Дата_результата, Результат, ID_Назначения
                                                FROM Результаты_отбора WHERE ID_Результата = @id", conn);
                    cmd.Parameters.AddWithValue("@id", resultId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["Дата_результата"] != DBNull.Value)
                                dtpDate.Value = Convert.ToDateTime(reader["Дата_результата"]);
                            cboResult.Text = reader["Результат"].ToString();
                            cboAppointment.SelectedValue = Convert.ToInt32(reader["ID_Назначения"]);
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
            if (cboAppointment.SelectedValue == null)
            {
                MessageBox.Show("Выберите назначение.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            DataRow selectedRow = ((DataRowView)cboAppointment.SelectedItem).Row;
            int vacancyId = Convert.ToInt32(selectedRow["ID_Вакансии"]);
            int candidateId = Convert.ToInt32(selectedRow["ID_Претендента"]);
            int appointmentId = (int)cboAppointment.SelectedValue;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (resultId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE Результаты_отбора SET Дата_результата=@date, Результат=@res,
                                                ID_Назначения=@app, ID_Вакансии=@vac, ID_Претендента=@cand
                                                WHERE ID_Результата=@id", conn);
                        cmd.Parameters.AddWithValue("@id", resultId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO Результаты_отбора (Дата_результата, Результат, ID_Назначения, ID_Вакансии, ID_Претендента)
                                                VALUES (@date, @res, @app, @vac, @cand)", conn);
                    }
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
                    cmd.Parameters.AddWithValue("@res", cboResult.Text);
                    cmd.Parameters.AddWithValue("@app", appointmentId);
                    cmd.Parameters.AddWithValue("@vac", vacancyId);
                    cmd.Parameters.AddWithValue("@cand", candidateId);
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
