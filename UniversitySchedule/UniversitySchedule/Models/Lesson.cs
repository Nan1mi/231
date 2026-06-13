using System;

namespace UniversitySchedule.Models
{
    public enum LessonType
    {
        Lecture,    // Лекція
        Practice,   // Практика
        Lab,        // Лабораторна
        Seminar     // Семінар
    }

    public class Lesson
    {
        public int Id { get; set; }
        public string SubjectName { get; set; } = "";
        public string TeacherName { get; set; } = "";
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; } = "";
        public LessonType Type { get; set; }
        public string Group { get; set; } = "";

        public Lesson() { }

        public Lesson(int id, string subject, string teacher, DayOfWeek day,
                      TimeSpan start, TimeSpan end, string room, LessonType type, string group)
        {
            Id = id;
            SubjectName = subject;
            TeacherName = teacher;
            DayOfWeek = day;
            StartTime = start;
            EndTime = end;
            Room = room;
            Type = type;
            Group = group;
        }

        public string DayName => DayOfWeek switch
        {
            DayOfWeek.Monday    => "Понеділок",
            DayOfWeek.Tuesday   => "Вівторок",
            DayOfWeek.Wednesday => "Середа",
            DayOfWeek.Thursday  => "Четвер",
            DayOfWeek.Friday    => "П'ятниця",
            DayOfWeek.Saturday  => "Субота",
            DayOfWeek.Sunday    => "Неділя",
            _ => DayOfWeek.ToString()
        };

        public string TypeName => Type switch
        {
            LessonType.Lecture  => "Лекція",
            LessonType.Practice => "Практика",
            LessonType.Lab      => "Лабораторна",
            LessonType.Seminar  => "Семінар",
            _ => Type.ToString()
        };

        public string TimeRange => $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm}";

        public override string ToString()
            => $"[{Id}] {DayName} {TimeRange} | {SubjectName} ({TypeName}) | {TeacherName} | Ауд.{Room} | Гр.{Group}";
    }
}
