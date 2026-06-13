using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using UniversitySchedule.Data;
using UniversitySchedule.Models;

namespace UniversitySchedule.Forms
{
    public class MainForm : Form
    {
        private readonly ScheduleRepository _repo;

        // ── Tab pages ─────────────────────────────────────────────────
        private TabControl tabControl = null!;
        private TabPage tabAll = null!, tabSearch = null!, tabStats = null!, tabGenerate = null!;

        // ── "Всі заняття" tab ─────────────────────────────────────────
        private ListView lvAll = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!;

        // ── "Пошук" tab ───────────────────────────────────────────────
        private RadioButton rbByTime = null!, rbByTeacher = null!, rbByGroup = null!, rbBySubject = null!;
        private ComboBox cmbSearchDay = null!;
        private DateTimePicker dtpSearchTime = null!;
        private TextBox txtSearchTeacher = null!, txtSearchGroup = null!, txtSearchSubject = null!;
        private Button btnSearch = null!;
        private ListView lvSearch = null!;
        private Panel pnlSearchTime = null!, pnlSearchTeacher = null!, pnlSearchGroup = null!, pnlSearchSubject = null!;

        // ── "Статистика" tab ──────────────────────────────────────────
        private ListView lvStats = null!;
        private ComboBox cmbStatsMode = null!;
        private Button btnRefreshStats = null!;

        // ── "Генерація" tab ───────────────────────────────────────────
        private RadioButton rbGenGroup = null!, rbGenTeacher = null!, rbGenWeek = null!;
        private TextBox txtGenParam = null!;
        private Button btnGenerate = null!;
        private RichTextBox rtbSchedule = null!;

        public MainForm()
        {
            _repo = new ScheduleRepository();
            InitializeComponents();
            LoadAllLessons();
        }

        // ═══════════════════════════════════════════════════════════════
        //  UI INIT
        // ═══════════════════════════════════════════════════════════════
        private void InitializeComponents()
        {
            Text = "Розклад занять в університеті";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 550);
            Font = new Font("Segoe UI", 10f);
            BackColor = Color.FromArgb(240, 244, 255);

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top, Height = 52,
                BackColor = Color.FromArgb(65, 105, 225)
            };
            var lblTitle = new Label
            {
                Text = "📅  Розклад занять в університеті",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblTitle);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                Padding = new Point(14, 6)
            };

            BuildTabAll();
            BuildTabSearch();
            BuildTabStats();
            BuildTabGenerate();

            tabControl.TabPages.AddRange(new[] { tabAll, tabSearch, tabStats, tabGenerate });

            Controls.Add(tabControl);
            Controls.Add(header);
        }

        // ───────────────────────────── Tab 1: Всі заняття ─────────────
        private void BuildTabAll()
        {
            tabAll = new TabPage("📋  Всі заняття");
            tabAll.BackColor = Color.FromArgb(245, 248, 255);

            lvAll = CreateListView();
            lvAll.Dock = DockStyle.Fill;

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(235, 240, 255) };

            btnAdd    = MakeBtn("➕ Додати",   Color.FromArgb(40, 160, 100));
            btnEdit   = MakeBtn("✏️ Редагувати", Color.FromArgb(65, 105, 225));
            btnDelete = MakeBtn("🗑️ Видалити",  Color.FromArgb(200, 60, 60));

            btnAdd.Click    += BtnAdd_Click;
            btnEdit.Click   += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(8, 8, 0, 0)
            };
            flow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            toolbar.Controls.Add(flow);

            tabAll.Controls.Add(lvAll);
            tabAll.Controls.Add(toolbar);
        }

        // ───────────────────────────── Tab 2: Пошук ───────────────────
        private void BuildTabSearch()
        {
            tabSearch = new TabPage("🔍  Пошук");
            tabSearch.BackColor = Color.FromArgb(245, 248, 255);

            // Criteria panel
            var pnlCrit = new Panel { Dock = DockStyle.Top, Height = 160, BackColor = Color.FromArgb(235, 240, 255), Padding = new Padding(12) };

            rbByTime    = new RadioButton { Text = "За часом",    Checked = true, AutoSize = true, Location = new Point(12, 12) };
            rbByTeacher = new RadioButton { Text = "За викладачем", AutoSize = true,                Location = new Point(130, 12) };
            rbByGroup   = new RadioButton { Text = "За групою",   AutoSize = true,                Location = new Point(290, 12) };
            rbBySubject = new RadioButton { Text = "За предметом", AutoSize = true,               Location = new Point(420, 12) };

            // Panels for each criterion
            pnlSearchTime = new Panel { Location = new Point(12, 45), Width = 500, Height = 60 };
            var lblDay = new Label { Text = "День:", AutoSize = true, Location = new Point(0, 8) };
            cmbSearchDay = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(50, 4), Width = 130 };
            cmbSearchDay.Items.AddRange(new object[] { "Понеділок","Вівторок","Середа","Четвер","П'ятниця","Субота","Неділя" });
            cmbSearchDay.SelectedIndex = 0;
            var lblTime = new Label { Text = "Час:", AutoSize = true, Location = new Point(200, 8) };
            dtpSearchTime = new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true, Location = new Point(240, 4), Width = 100 };
            dtpSearchTime.Value = DateTime.Today.AddHours(10);
            pnlSearchTime.Controls.AddRange(new Control[] { lblDay, cmbSearchDay, lblTime, dtpSearchTime });

            pnlSearchTeacher = MakeSearchPanel("Прізвище викладача:", out txtSearchTeacher);
            pnlSearchGroup   = MakeSearchPanel("Назва групи:", out txtSearchGroup);
            pnlSearchSubject = MakeSearchPanel("Назва предмета:", out txtSearchSubject);

            pnlSearchTeacher.Visible = pnlSearchGroup.Visible = pnlSearchSubject.Visible = false;

            rbByTime.CheckedChanged    += (_, _) => ShowSearchPanel(pnlSearchTime);
            rbByTeacher.CheckedChanged += (_, _) => ShowSearchPanel(pnlSearchTeacher);
            rbByGroup.CheckedChanged   += (_, _) => ShowSearchPanel(pnlSearchGroup);
            rbBySubject.CheckedChanged += (_, _) => ShowSearchPanel(pnlSearchSubject);

            btnSearch = MakeBtn("🔍 Знайти", Color.FromArgb(65, 105, 225));
            btnSearch.Location = new Point(12, 110);
            btnSearch.Click += BtnSearch_Click;

            pnlCrit.Controls.AddRange(new Control[]
                { rbByTime, rbByTeacher, rbByGroup, rbBySubject,
                  pnlSearchTime, pnlSearchTeacher, pnlSearchGroup, pnlSearchSubject, btnSearch });

            lvSearch = CreateListView();
            lvSearch.Dock = DockStyle.Fill;

            tabSearch.Controls.Add(lvSearch);
            tabSearch.Controls.Add(pnlCrit);
        }

        private Panel MakeSearchPanel(string label, out TextBox txt)
        {
            var p = new Panel { Location = new Point(12, 45), Width = 500, Height = 60 };
            var lbl = new Label { Text = label, AutoSize = true, Location = new Point(0, 8) };
            txt = new TextBox { Location = new Point(lbl.PreferredWidth + 10, 4), Width = 260 };
            p.Controls.AddRange(new Control[] { lbl, txt });
            return p;
        }

        private void ShowSearchPanel(Panel which)
        {
            foreach (var p in new[] { pnlSearchTime, pnlSearchTeacher, pnlSearchGroup, pnlSearchSubject })
                p.Visible = p == which;
        }

        // ───────────────────────────── Tab 3: Статистика ──────────────
        private void BuildTabStats()
        {
            tabStats = new TabPage("📊  Статистика");
            tabStats.BackColor = Color.FromArgb(245, 248, 255);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(235, 240, 255) };
            var lbl = new Label { Text = "Режим:", AutoSize = true, Location = new Point(12, 14) };
            cmbStatsMode = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(75, 10), Width = 220
            };
            cmbStatsMode.Items.AddRange(new object[] { "За типом занять","За викладачем","За групою" });
            cmbStatsMode.SelectedIndex = 0;

            btnRefreshStats = MakeBtn("Оновити", Color.FromArgb(65, 105, 225));
            btnRefreshStats.Location = new Point(310, 8);
            btnRefreshStats.Click += (_, _) => LoadStats();

            pnlTop.Controls.AddRange(new Control[] { lbl, cmbStatsMode, btnRefreshStats });

            lvStats = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White
            };
            lvStats.Columns.Add("Категорія", 350);
            lvStats.Columns.Add("Кількість", 120);

            tabStats.Controls.Add(lvStats);
            tabStats.Controls.Add(pnlTop);
            cmbStatsMode.SelectedIndexChanged += (_, _) => LoadStats();
        }

        // ───────────────────────────── Tab 4: Генерація ───────────────
        private void BuildTabGenerate()
        {
            tabGenerate = new TabPage("📄  Генерація розкладу");
            tabGenerate.BackColor = Color.FromArgb(245, 248, 255);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(235, 240, 255), Padding = new Padding(12, 8, 0, 0) };

            rbGenGroup   = new RadioButton { Text = "Для групи",      Checked = true, AutoSize = true, Location = new Point(12, 10) };
            rbGenTeacher = new RadioButton { Text = "Для викладача",  AutoSize = true,                Location = new Point(140, 10) };
            rbGenWeek    = new RadioButton { Text = "Весь тижневий",  AutoSize = true,                Location = new Point(290, 10) };

            txtGenParam = new TextBox { Location = new Point(12, 42), Width = 250, PlaceholderText = "Введіть групу або викладача…" };

            btnGenerate = MakeBtn("📄 Сформувати", Color.FromArgb(40, 160, 100));
            btnGenerate.Location = new Point(275, 38);
            btnGenerate.Click += BtnGenerate_Click;

            rbGenWeek.CheckedChanged += (_, _) => txtGenParam.Enabled = !rbGenWeek.Checked;

            pnlTop.Controls.AddRange(new Control[] { rbGenGroup, rbGenTeacher, rbGenWeek, txtGenParam, btnGenerate });

            rtbSchedule = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10f),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            tabGenerate.Controls.Add(rtbSchedule);
            tabGenerate.Controls.Add(pnlTop);
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════
        private static ListView CreateListView()
        {
            var lv = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            lv.Columns.Add("ID",       45);
            lv.Columns.Add("Предмет",  170);
            lv.Columns.Add("Викладач", 150);
            lv.Columns.Add("День",     100);
            lv.Columns.Add("Час",      110);
            lv.Columns.Add("Ауд.",      55);
            lv.Columns.Add("Тип",       95);
            lv.Columns.Add("Група",     90);
            return lv;
        }

        private static Button MakeBtn(string text, Color color)
            => new Button
            {
                Text = text, Height = 34, Width = 140, AutoSize = false,
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Margin = new Padding(4)
            };

        private static ListViewItem ToListViewItem(Lesson l)
        {
            var item = new ListViewItem(l.Id.ToString());
            item.SubItems.AddRange(new[]
            {
                l.SubjectName, l.TeacherName, l.DayName,
                l.TimeRange, l.Room, l.TypeName, l.Group
            });
            // Color by type
            item.BackColor = l.Type switch
            {
                LessonType.Lecture  => Color.FromArgb(235, 245, 255),
                LessonType.Practice => Color.FromArgb(235, 255, 240),
                LessonType.Lab      => Color.FromArgb(255, 250, 235),
                LessonType.Seminar  => Color.FromArgb(255, 240, 245),
                _ => Color.White
            };
            return item;
        }

        private static void FillListView(ListView lv, IEnumerable<Lesson> lessons)
        {
            lv.BeginUpdate();
            lv.Items.Clear();
            foreach (var l in lessons)
                lv.Items.Add(ToListViewItem(l));
            lv.EndUpdate();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DATA LOADING
        // ═══════════════════════════════════════════════════════════════
        private void LoadAllLessons() => FillListView(lvAll, _repo.GetAll());

        private void LoadStats()
        {
            lvStats.Items.Clear();
            switch (cmbStatsMode.SelectedIndex)
            {
                case 0:
                    foreach (var kv in _repo.CountByType())
                        lvStats.Items.Add(new ListViewItem(new[] { kv.Key switch
                        {
                            LessonType.Lecture  => "Лекція",
                            LessonType.Practice => "Практика",
                            LessonType.Lab      => "Лабораторна",
                            LessonType.Seminar  => "Семінар",
                            _ => kv.Key.ToString()
                        }, kv.Value.ToString() }));
                    break;
                case 1:
                    foreach (var kv in _repo.CountByTeacher().OrderByDescending(x => x.Value))
                        lvStats.Items.Add(new ListViewItem(new[] { kv.Key, kv.Value.ToString() }));
                    break;
                case 2:
                    foreach (var kv in _repo.CountByGroup().OrderByDescending(x => x.Value))
                        lvStats.Items.Add(new ListViewItem(new[] { kv.Key, kv.Value.ToString() }));
                    break;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  EVENT HANDLERS
        // ═══════════════════════════════════════════════════════════════
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var dlg = new LessonDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
            {
                _repo.AddLesson(dlg.Result);
                LoadAllLessons();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (lvAll.SelectedItems.Count == 0) { Warn("Оберіть заняття для редагування."); return; }
            int id = int.Parse(lvAll.SelectedItems[0].Text);
            var lesson = _repo.GetAll().FirstOrDefault(l => l.Id == id);
            if (lesson == null) return;

            using var dlg = new LessonDialog(lesson);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
            {
                dlg.Result.Id = id;
                _repo.UpdateLesson(dlg.Result);
                LoadAllLessons();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (lvAll.SelectedItems.Count == 0) { Warn("Оберіть заняття для видалення."); return; }
            int id = int.Parse(lvAll.SelectedItems[0].Text);
            var r = MessageBox.Show("Видалити це заняття?", "Підтвердження",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                _repo.DeleteLesson(id);
                LoadAllLessons();
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            IEnumerable<Lesson> results;

            if (rbByTime.Checked)
            {
                int dayIdx = cmbSearchDay.SelectedIndex; // 0=Mon … 6=Sun
                var day = (DayOfWeek)(dayIdx == 6 ? 0 : dayIdx + 1);
                results = _repo.SearchByTime(day, dtpSearchTime.Value.TimeOfDay);
            }
            else if (rbByTeacher.Checked)
            {
                results = _repo.SearchByTeacher(txtSearchTeacher.Text);
            }
            else if (rbByGroup.Checked)
            {
                results = _repo.SearchByGroup(txtSearchGroup.Text);
            }
            else
            {
                results = _repo.SearchBySubject(txtSearchSubject.Text);
            }

            var list = results.ToList();
            FillListView(lvSearch, list);
            if (list.Count == 0)
                MessageBox.Show("Занять за вказаним критерієм не знайдено.", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            IEnumerable<Lesson> lessons;
            string title;

            if (rbGenWeek.Checked)
            {
                lessons = _repo.GenerateWeeklySchedule();
                title = "ТИЖНЕВИЙ РОЗКЛАД ЗАНЯТЬ";
            }
            else if (rbGenGroup.Checked)
            {
                var g = txtGenParam.Text.Trim();
                if (string.IsNullOrEmpty(g)) { Warn("Введіть назву групи."); return; }
                lessons = _repo.GenerateScheduleForGroup(g);
                title = $"РОЗКЛАД ЗАНЯТЬ ДЛЯ ГРУПИ: {g.ToUpper()}";
            }
            else
            {
                var t = txtGenParam.Text.Trim();
                if (string.IsNullOrEmpty(t)) { Warn("Введіть прізвище викладача."); return; }
                lessons = _repo.GenerateScheduleForTeacher(t);
                title = $"РОЗКЛАД ЗАНЯТЬ ВИКЛАДАЧА: {t.ToUpper()}";
            }

            var sb = new StringBuilder();
            sb.AppendLine(new string('═', 72));
            sb.AppendLine($"  {title}");
            sb.AppendLine($"  Сформовано: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine(new string('═', 72));

            DayOfWeek? lastDay = null;
            foreach (var l in lessons)
            {
                if (l.DayOfWeek != lastDay)
                {
                    sb.AppendLine();
                    sb.AppendLine($"  ▌ {l.DayName.ToUpper()}");
                    sb.AppendLine(new string('─', 72));
                    lastDay = l.DayOfWeek;
                }
                sb.AppendLine($"  {l.TimeRange,-15} {l.SubjectName,-28} {l.TypeName,-14} {l.Room,-6} {l.TeacherName}");
                sb.AppendLine($"  {"",15} Група: {l.Group}");
            }

            if (!lessons.Any())
                sb.AppendLine("\n  (Занять не знайдено)");

            sb.AppendLine();
            sb.AppendLine(new string('═', 72));

            rtbSchedule.Text = sb.ToString();
        }

        private static void Warn(string msg)
            => MessageBox.Show(msg, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadStats();
        }
    }
}
