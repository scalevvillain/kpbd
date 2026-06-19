using System.Drawing;
using System.Windows.Forms;

namespace TrudAgency.Forms
{
    
    public class EntityFormBase : Form
    {
        protected TableLayoutPanel layout;
        protected FlowLayoutPanel buttonPanel;
        protected Button btnSave;
        protected Button btnCancel;

        public EntityFormBase(string title, int width = 460, int height = 360)
        {
            Text = title;
            Width = width;
            Height = height;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(14),
                AutoSize = false
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

            buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 54,
                Padding = new Padding(10)
            };
            btnCancel = new Button { Text = "Отмена", Width = 95, Height = 30, DialogResult = DialogResult.Cancel };
            btnSave = new Button { Text = "Сохранить", Width = 105, Height = 30 };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);

            Controls.Add(layout);
            Controls.Add(buttonPanel);
            CancelButton = btnCancel;
        }

        
        protected void AddRow(string label, Control control)
        {
            int row = layout.RowCount;
            layout.RowCount = row + 1;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            var lbl = new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                AutoSize = false,
                Padding = new Padding(0, 0, 8, 0),
                Margin = new Padding(3, 4, 3, 4)
            };
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 5, 3, 5);
            layout.Controls.Add(lbl, 0, row);
            layout.Controls.Add(control, 1, row);
        }
    }
}