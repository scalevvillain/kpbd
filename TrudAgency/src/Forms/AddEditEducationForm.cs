using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    

        public class AddEditEducationForm : EntityFormBase
        {
            private readonly int? educationId;
            private TextBox txtLevel;
            private TextBox txtSpecialty;
            public AddEditEducationForm(int? id = null)
                : base(id.HasValue ? "Изменение записи: Образование" : "Добавление записи: Образование")
            {
                educationId = id;
                txtLevel = new TextBox();
                txtSpecialty = new TextBox();
                AddRow("Уровень образования:", txtLevel);
                AddRow("Специальность:", txtSpecialty);
                btnSave.Click += BtnSave_Click;
                if (educationId.HasValue)
                    LoadData();
            }

            private void LoadData()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Уровень, Специальность FROM Образование WHERE ID_Образования = @id", conn);
                    cmd.Parameters.AddWithValue("@id", educationId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtLevel.Text = reader["Уровень"].ToString();
                            txtSpecialty.Text = reader["Специальность"].ToString();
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
            if (string.IsNullOrWhiteSpace(txtLevel.Text))
            {
                MessageBox.Show("Укажите уровень образования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (educationId.HasValue)
                    {
                        cmd = new SqlCommand("UPDATE Образование SET Уровень = @level, Специальность = @spec WHERE ID_Образования = @id", conn);
                        cmd.Parameters.AddWithValue("@id", educationId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO Образование (Уровень, Специальность) VALUES (@level, @spec)", conn);
                    }
                    cmd.Parameters.AddWithValue("@level", txtLevel.Text.Trim());
                    cmd.Parameters.AddWithValue("@spec", string.IsNullOrWhiteSpace(txtSpecialty.Text) ? (object)DBNull.Value : txtSpecialty.Text.Trim());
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
