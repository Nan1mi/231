using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using UniversitySchedule.Models;

namespace UniversitySchedule.Data
{
    /// <summary>
    /// Репозиторій для зберігання та управління розкладом занять.
    /// Підтримує пошук, реєстрацію, облік і генерацію розкладів.
    /// </summary>
    public class ScheduleRepository
    {
        private List<Lesson> _lessons = new();
        private int _nextId = 1;
        private readonly string _filePath;

        public ScheduleRepository(string filePath = "schedule.xml")
        {
            _filePath = filePath;
            Load();
        }

        // ─── РЕЄСТРАЦІЯ ───────────────────────────────────────────────
        public void AddLesson(Lesson lesson)
        {
            lesson.Id = _nextId++;
            _lessons.Add(lesson);
            Save();
        }

        public bool UpdateLesson(Lesson lesson)
        {
            var idx = _lessons.FindIndex(l => l.Id == lesson.Id);
            if (idx < 0) return false;
            _lessons[idx] = lesson;
            Save();
            return true;
        }

        public bool DeleteLesson(int id)
        {
            var removed = _lessons.RemoveAll(l => l.Id == id) > 0;
            if (removed) Save();
            return removed;
        }

        // ─── ПОШУК ────────────────────────────────────────────────────
        public IEnumerable<Lesson> SearchByTime(DayOfWeek day, TimeSpan time)
            => _lessons.Where(l => l.DayOfWeek == day &&
                                   l.StartTime <= time && time <= l.EndTime);

        public IEnumerable<Lesson> SearchByTeacher(string teacherName)
            => _lessons.Where(l => l.TeacherName
                                    .Contains(teacherName, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Lesson> SearchByGroup(string group)
            => _lessons.Where(l => l.Group
                                    .Contains(group, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Lesson> SearchBySubject(string subject)
            => _lessons.Where(l => l.SubjectName
                                    .Contains(subject, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Lesson> SearchByDay(DayOfWeek day)
            => _lessons.Where(l => l.DayOfWeek == day)
                       .OrderBy(l => l.StartTime);

        // ─── ОБЛІК ЗА ТИПОМ ───────────────────────────────────────────
        public Dictionary<LessonType, int> CountByType()
            => _lessons.GroupBy(l => l.Type)
                       .ToDictionary(g => g.Key, g => g.Count());

        public Dictionary<string, int> CountByTeacher()
            => _lessons.GroupBy(l => l.TeacherName)
                       .ToDictionary(g => g.Key, g => g.Count());

        public Dictionary<string, int> CountByGroup()
            => _lessons.GroupBy(l => l.Group)
                       .ToDictionary(g => g.Key, g => g.Count());

        // ─── ГЕНЕРАЦІЯ РОЗКЛАДУ ───────────────────────────────────────
        public IEnumerable<Lesson> GenerateScheduleForGroup(string group)
            => _lessons.Where(l => l.Group.Equals(group, StringComparison.OrdinalIgnoreCase))
                       .OrderBy(l => l.DayOfWeek)
                       .ThenBy(l => l.StartTime);

        public IEnumerable<Lesson> GenerateScheduleForTeacher(string teacher)
            => _lessons.Where(l => l.TeacherName
                                    .Contains(teacher, StringComparison.OrdinalIgnoreCase))
                       .OrderBy(l => l.DayOfWeek)
                       .ThenBy(l => l.StartTime);

        public IEnumerable<Lesson> GenerateWeeklySchedule()
            => _lessons.OrderBy(l => l.DayOfWeek).ThenBy(l => l.StartTime);

        public IEnumerable<Lesson> GetAll()
            => _lessons.AsReadOnly();

        // ─── XML ЗБЕРЕЖЕННЯ ───────────────────────────────────────────
        private void Save()
        {
            var doc = new XDocument(
                new XElement("Schedule",
                    _lessons.Select(l => new XElement("Lesson",
                        new XElement("Id",          l.Id),
                        new XElement("SubjectName", l.SubjectName),
                        new XElement("TeacherName", l.TeacherName),
                        new XElement("DayOfWeek",   (int)l.DayOfWeek),
                        new XElement("StartTime",   l.StartTime.ToString()),
                        new XElement("EndTime",     l.EndTime.ToString()),
                        new XElement("Room",        l.Room),
                        new XElement("Type",        (int)l.Type),
                        new XElement("Group",       l.Group)
                    ))
                )
            );
            doc.Save(_filePath);
        }

        private void Load()
        {
            if (!File.Exists(_filePath)) { SeedDemoData(); return; }
            try
            {
                var doc = XDocument.Load(_filePath);
                _lessons = doc.Root!.Elements("Lesson").Select(x => new Lesson
                {
                    Id          = int.Parse(x.Element("Id")!.Value),
                    SubjectName = x.Element("SubjectName")!.Value,
                    TeacherName = x.Element("TeacherName")!.Value,
                    DayOfWeek   = (DayOfWeek)int.Parse(x.Element("DayOfWeek")!.Value),
                    StartTime   = TimeSpan.Parse(x.Element("StartTime")!.Value),
                    EndTime     = TimeSpan.Parse(x.Element("EndTime")!.Value),
                    Room        = x.Element("Room")!.Value,
                    Type        = (LessonType)int.Parse(x.Element("Type")!.Value),
                    Group       = x.Element("Group")!.Value
                }).ToList();

                _nextId = _lessons.Count > 0 ? _lessons.Max(l => l.Id) + 1 : 1;
            }
            catch { SeedDemoData(); }
        }

        private void SeedDemoData()
        {
            _lessons.Clear();
            _nextId = 1;
            var demos = new[]
            {
                new Lesson(0,"Алгоритми та структури даних","Іваненко О.В.", DayOfWeek.Monday,
                    new TimeSpan(8,30,0), new TimeSpan(10,5,0), "301", LessonType.Lecture,"ІПЗ-24-1"),
                new Lesson(0,"ООП","Котов І.А.", DayOfWeek.Monday,
                    new TimeSpan(10,25,0), new TimeSpan(12,0,0), "302", LessonType.Lab,"ІПЗ-24-1"),
                new Lesson(0,"Вища математика","Петренко М.С.", DayOfWeek.Tuesday,
                    new TimeSpan(8,30,0), new TimeSpan(10,5,0), "201", LessonType.Lecture,"ІПЗ-24-1"),
                new Lesson(0,"Бази даних","Сидоренко В.К.", DayOfWeek.Tuesday,
                    new TimeSpan(10,25,0), new TimeSpan(12,0,0), "401", LessonType.Practice,"ІПЗ-24-1"),
                new Lesson(0,"Взаємодія людини з комп'ютером","Мороз Н.Л.", DayOfWeek.Wednesday,
                    new TimeSpan(12,20,0), new TimeSpan(13,55,0), "303", LessonType.Seminar,"ІПЗ-24-2"),
                new Lesson(0,"ООП","Котов І.А.", DayOfWeek.Wednesday,
                    new TimeSpan(8,30,0), new TimeSpan(10,5,0), "302", LessonType.Lecture,"ІПЗ-24-2"),
                new Lesson(0,"Алгоритми та структури даних","Іваненко О.В.", DayOfWeek.Thursday,
                    new TimeSpan(10,25,0), new TimeSpan(12,0,0), "301", LessonType.Practice,"ІПЗ-24-2"),
                new Lesson(0,"Бази даних","Сидоренко В.К.", DayOfWeek.Friday,
                    new TimeSpan(8,30,0), new TimeSpan(10,5,0), "401", LessonType.Lab,"ІПЗ-24-2"),
            };
            foreach (var d in demos) AddLesson(d);
        }
    }
}
