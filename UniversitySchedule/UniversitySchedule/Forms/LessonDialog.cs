using System;
using System.Drawing;
using System.Windows.Forms;
using UniversitySchedule.Models;

namespace UniversitySchedule.Forms
{
    public class LessonDialog : Form
    {
        public Lesson? Result { get; private set; }

        // Controls
        private TextBox txtSubject = null!, txtTeacher = null!, txtRoom = null!, txtGroup = null!;
        private ComboBox cmbDay = null!, cmbType = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private Button btnOk = null!, btnCancel = null!;

        public LessonDialog(Lesson? existing = null)
        {
            InitializeComponents();
            if (existing != null) PopulateFromLesson(existing);
        }

        private void InitializeComponents()
        {
            Text = "Заняття";
            Size = new Size(420, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 10f);
            BackColor = Color.FromArgb(245, 248, 255);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 9,
                Padding = new Padding(15),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 9; i++)
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            void AddRow(int row, string label, Control ctrl)
            {
                var lbl = new Label
                {
                    Text = label,
                    Anchor = AnchorStyles.Right,
                    TextAlign = ContentAlignment.MiddleRight,
                    ForeColor = Color.FromArgb(50, 70, 120)
                };
                panel.Controls.Add(lbl, 0, row);
                ctrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                panel.Controls.Add(ctrl, 1, row);
            }

            txtSubject = new TextBox(); AddRow(0, "Предмет:", txtSubject);
            txtTeacher = new TextBox(); AddRow(1, "Викладач:", txtTeacher);

            cmbDay = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDay.Items.AddRange(new object[]
                { "Понеділок","Вівторок","Середа","Четвер","П'ятниця","Субота","Неділя" });
            cmbDay.SelectedIndex = 0;
            AddRow(2, "День тижня:", cmbDay);

            dtpStart = new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true };
            dtpStart.Value = DateTime.Today.AddHours(8).AddMinutes(30);
            AddRow(3, "Початок:", dtpStart);

            dtpEnd = new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true };
            dtpEnd.Value = DateTime.Today.AddHours(10).AddMinutes(5);
            AddRow(4, "Кінець:", dtpEnd);

            txtRoom = new TextBox(); AddRow(5, "Аудиторія:", txtRoom);

            cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Лекція","Практика","Лабораторна","Семінар" });
            cmbType.SelectedIndex = 0;
            AddRow(6, "Тип:", cmbType);

            txtGroup = new TextBox(); AddRow(7, "Група:", txtGroup);

            // Buttons row
            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Fill
            };
            btnOk = new Button
            {
                Text = "Зберегти", Width = 110, Height = 34,
                BackColor = Color.FromArgb(65, 105, 225),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button
            {
                Text = "Скасувати", Width = 110, Height = 34,
                BackColor = Color.FromArgb(200, 210, 230),
                ForeColor = Color.FromArgb(50, 70, 120), FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            btnPanel.Controls.Add(btnOk);
            btnPanel.Controls.Add(btnCancel);
            panel.Controls.Add(btnPanel, 0, 8);
            panel.SetColumnSpan(btnPanel, 2);

            Controls.Add(panel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) ||
                string.IsNullOrWhiteSpace(txtTeacher.Text) ||
                string.IsNullOrWhiteSpace(txtRoom.Text) ||
                string.IsNullOrWhiteSpace(txtGroup.Text))
            {
                MessageBox.Show("Заповніть усі поля!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = new Lesson
            {
                SubjectName = txtSubject.Text.Trim(),
                TeacherName = txtTeacher.Text.Trim(),
                DayOfWeek   = (DayOfWeek)(cmbDay.SelectedIndex == 6 ? 0 : cmbDay.SelectedIndex + 1),
                StartTime   = dtpStart.Value.TimeOfDay,
                EndTime     = dtpEnd.Value.TimeOfDay,
                Room        = txtRoom.Text.Trim(),
                Type        = (LessonType)cmbType.SelectedIndex,
                Group       = txtGroup.Text.Trim()
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private void PopulateFromLesson(Lesson l)
        {
            Text = "Редагувати заняття";
            txtSubject.Text = l.SubjectName;
            txtTeacher.Text = l.TeacherName;
            // DayOfWeek: Sun=0 Mon=1 … Sat=6 → ComboBox: Mon=0 … Sun=6
            cmbDay.SelectedIndex = l.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)l.DayOfWeek - 1;
            dtpStart.Value = DateTime.Today.Add(l.StartTime);
            dtpEnd.Value   = DateTime.Today.Add(l.EndTime);
            txtRoom.Text   = l.Room;
            cmbType.SelectedIndex = (int)l.Type;
            txtGroup.Text  = l.Group;
        }
    }
}
