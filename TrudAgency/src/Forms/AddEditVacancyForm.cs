using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditVacancyForm : EntityFormBase
    {
        private readonly int? vacancyId;
        private NumericUpDown numSalary;
        private DateTimePicker dtpReceived;
        private ComboBox cboPosition;
        private ComboBox cboEmployer;

        public AddEditVacancyForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Вакансия" : "Добавление записи: Вакансия", 440, 300)
        {
            vacancyId = id;

            numSalary = new NumericUpDown { Minimum = 0, Maximum = 10000000, Increment = 1000, ThousandsSeparator = true };
            dtpReceived = new DateTimePicker { Format = DateTimePickerFormat.Short };
            cboPosition = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboEmployer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddRow("Оклад:", numSalary);
            AddRow("Дата поступления:", dtpReceived);
            AddRow("Должность:", cboPosition);
            AddRow("Работодатель:", cboEmployer);

            btnSave.Click += BtnSave_Click;

            LoadLookups();
            if (vacancyId.HasValue)
                LoadData();
        }

        private void LoadLookups()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    var dtPositions = new DataTable();
                    new SqlDataAdapter("SELECT ID_Должности, Название_должности FROM Должности ORDER BY Название_должности", conn).Fill(dtPositions);
                    cboPosition.DataSource = dtPositions;
                    cboPosition.DisplayMember = "Название_должности";
                    cboPosition.ValueMember = "ID_Должности";

                    var dtEmployers = new DataTable();
                    new SqlDataAdapter("SELECT ID_Работодателя, Название_организации FROM Работодатели ORDER BY Название_организации", conn).Fill(dtEmployers);
                    cboEmployer.DataSource = dtEmployers;
                    cboEmployer.DisplayMember = "Название_организации";
                    cboEmployer.ValueMember = "ID_Работодателя";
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
                    var cmd = new SqlCommand(@"SELECT Оклад, Дата_поступления, ID_Должности, ID_Работодателя
                                                FROM Вакансии WHERE ID_Вакансии = @id", conn);
                    cmd.Parameters.AddWithValue("@id", vacancyId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            numSalary.Value = reader["Оклад"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Оклад"]);
                            if (reader["Дата_поступления"] != DBNull.Value)
                                dtpReceived.Value = Convert.ToDateTime(reader["Дата_поступления"]);
                            cboPosition.SelectedValue = Convert.ToInt32(reader["ID_Должности"]);
                            cboEmployer.SelectedValue = Convert.ToInt32(reader["ID_Работодателя"]);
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
            if (cboPosition.SelectedValue == null || cboEmployer.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность и работодателя.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (vacancyId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE Вакансии SET Оклад=@sal, Дата_поступления=@date,
                                                ID_Должности=@pos, ID_Работодателя=@emp WHERE ID_Вакансии=@id", conn);
                        cmd.Parameters.AddWithValue("@id", vacancyId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO Вакансии (Оклад, Дата_поступления, ID_Должности, ID_Работодателя)
                                                VALUES (@sal, @date, @pos, @emp)", conn);
                    }
                    cmd.Parameters.AddWithValue("@sal", (int)numSalary.Value);
                    cmd.Parameters.AddWithValue("@date", dtpReceived.Value.Date);
                    cmd.Parameters.AddWithValue("@pos", (int)cboPosition.SelectedValue);
                    cmd.Parameters.AddWithValue("@emp", (int)cboEmployer.SelectedValue);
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
