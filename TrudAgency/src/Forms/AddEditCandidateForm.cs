using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditCandidateForm : EntityFormBase
    {
        private readonly int? candidateId;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private NumericUpDown numSalary;
        private TextBox txtContacts;
        private ComboBox cboPosition;
        private ComboBox cboEducation;

        public AddEditCandidateForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Претендент" : "Добавление записи: Претендент", 460, 420)
        {
            candidateId = id;

            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtMiddleName = new TextBox();
            numSalary = new NumericUpDown { Minimum = 0, Maximum = 10000000, Increment = 1000, ThousandsSeparator = true };
            txtContacts = new TextBox();
            cboPosition = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboEducation = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddRow("Фамилия:", txtLastName);
            AddRow("Имя:", txtFirstName);
            AddRow("Отчество:", txtMiddleName);
            AddRow("Желаемый оклад:", numSalary);
            AddRow("Контакты:", txtContacts);
            AddRow("Желаемая должность:", cboPosition);
            AddRow("Образование:", cboEducation);

            btnSave.Click += BtnSave_Click;

            LoadLookups();
            if (candidateId.HasValue)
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

                    var dtEducation = new DataTable();
                    new SqlDataAdapter("SELECT ID_Образования, Уровень, Специальность FROM Образование ORDER BY Уровень", conn).Fill(dtEducation);
                    dtEducation.Columns.Add("Отображение", typeof(string));
                    foreach (DataRow row in dtEducation.Rows)
                        row["Отображение"] = row["Уровень"] + " - " + row["Специальность"];
                    cboEducation.DataSource = dtEducation;
                    cboEducation.DisplayMember = "Отображение";
                    cboEducation.ValueMember = "ID_Образования";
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
                    var cmd = new SqlCommand(@"SELECT Фамилия, Имя, Отчество, Желаемый_оклад, Контакты, ID_Должности, ID_Образования
                                                FROM Претенденты WHERE ID_Претендента = @id", conn);
                    cmd.Parameters.AddWithValue("@id", candidateId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtLastName.Text = reader["Фамилия"].ToString();
                            txtFirstName.Text = reader["Имя"].ToString();
                            txtMiddleName.Text = reader["Отчество"].ToString();
                            numSalary.Value = reader["Желаемый_оклад"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Желаемый_оклад"]);
                            txtContacts.Text = reader["Контакты"].ToString();
                            cboPosition.SelectedValue = Convert.ToInt32(reader["ID_Должности"]);
                            cboEducation.SelectedValue = Convert.ToInt32(reader["ID_Образования"]);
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
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Укажите фамилию и имя претендента.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboPosition.SelectedValue == null || cboEducation.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность и образование.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (candidateId.HasValue)
                    {
                        cmd = new SqlCommand(@"UPDATE Претенденты SET Фамилия=@ln, Имя=@fn, Отчество=@mn,
                                                Желаемый_оклад=@sal, Контакты=@con, ID_Должности=@pos, ID_Образования=@edu
                                                WHERE ID_Претендента=@id", conn);
                        cmd.Parameters.AddWithValue("@id", candidateId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"INSERT INTO Претенденты (Фамилия, Имя, Отчество, Желаемый_оклад, Контакты, ID_Должности, ID_Образования)
                                                VALUES (@ln, @fn, @mn, @sal, @con, @pos, @edu)", conn);
                    }
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", string.IsNullOrWhiteSpace(txtMiddleName.Text) ? (object)DBNull.Value : txtMiddleName.Text.Trim());
                    cmd.Parameters.AddWithValue("@sal", (int)numSalary.Value);
                    cmd.Parameters.AddWithValue("@con", string.IsNullOrWhiteSpace(txtContacts.Text) ? (object)DBNull.Value : txtContacts.Text.Trim());
                    cmd.Parameters.AddWithValue("@pos", (int)cboPosition.SelectedValue);
                    cmd.Parameters.AddWithValue("@edu", (int)cboEducation.SelectedValue);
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
