using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class AddEditPositionForm : EntityFormBase
    {
        private readonly int? positionId;
        private TextBox txtName;
        private TextBox txtCategory;

        public AddEditPositionForm(int? id = null)
            : base(id.HasValue ? "Изменение записи: Должность" : "Добавление записи: Должность")
        {
            positionId = id;

            txtName = new TextBox();
            txtCategory = new TextBox();

            AddRow("Название должности:", txtName);
            AddRow("Категория:", txtCategory);

            btnSave.Click += BtnSave_Click;

            if (positionId.HasValue)
                LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Название_должности, Категория FROM Должности WHERE ID_Должности = @id", conn);
                    cmd.Parameters.AddWithValue("@id", positionId.Value);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text = reader["Название_должности"].ToString();
                            txtCategory.Text = reader["Категория"].ToString();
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Укажите название должности.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd;
                    if (positionId.HasValue)
                    {
                        cmd = new SqlCommand("UPDATE Должности SET Название_должности = @name, Категория = @cat WHERE ID_Должности = @id", conn);
                        cmd.Parameters.AddWithValue("@id", positionId.Value);
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO Должности (Название_должности, Категория) VALUES (@name, @cat)", conn);
                    }
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", string.IsNullOrWhiteSpace(txtCategory.Text) ? (object)DBNull.Value : txtCategory.Text.Trim());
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
