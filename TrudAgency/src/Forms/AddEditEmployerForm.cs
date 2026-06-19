using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditEmployerForm : EntityFormBase
    {
        private readonly int? employerId;
        private TextBox txtOrganization;
        private TextBox txtContactPerson;
        private TextBox txtPhone;

        public AddEditEmployerForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Работодатель" : "Добавление записи: Работодатель")
        {
            employerId = id;

            txtOrganization = new TextBox();
            txtContactPerson = new TextBox();
            txtPhone = new TextBox();

            AddRow("Название организации:", txtOrganization);
            AddRow("Контактное лицо:", txtContactPerson);
            AddRow("Телефон (цифры):", txtPhone);

            btnSave.Click += BtnSave_Click;

            if (employerId.HasValue)
                LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Название_организации, Контактное_лицо, Телефон FROM Работодатели WHERE ID_Работодателя = @id", conn);
                    cmd.Parameters.AddWithValue("@id", employerId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtOrganization.Text = reader["Название_организации"].ToString();
                            txtContactPerson.Text = reader["Контактное_лицо"].ToString();
                            txtPhone.Text = reader["Телефон"] == DBNull.Value ? "" : reader["Телефон"].ToString();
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
            if (string.IsNullOrWhiteSpace(txtOrganization.Text))
            {
                MessageBox.Show("Укажите название организации.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long? phone = null;
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                string digits = new string(System.Linq.Enumerable.ToArray(
                    System.Linq.Enumerable.Where(txtPhone.Text, char.IsDigit)));
                if (digits.Length == 0 || !long.TryParse(digits, out long parsed))
                {
                    MessageBox.Show("Телефон должен содержать только цифры.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                phone = parsed;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (employerId.HasValue)
                    {
                        cmd = new SqlCommand("UPDATE Работодатели SET Название_организации = @org, Контактное_лицо = @cp, Телефон = @phone WHERE ID_Работодателя = @id", conn);
                        cmd.Parameters.AddWithValue("@id", employerId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO Работодатели (Название_организации, Контактное_лицо, Телефон) VALUES (@org, @cp, @phone)", conn);
                    }
                    cmd.Parameters.AddWithValue("@org", txtOrganization.Text.Trim());
                    cmd.Parameters.AddWithValue("@cp", string.IsNullOrWhiteSpace(txtContactPerson.Text) ? (object)DBNull.Value : txtContactPerson.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", phone.HasValue ? (object)phone.Value : DBNull.Value);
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
