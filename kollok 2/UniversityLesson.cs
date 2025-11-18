using System;
using System.Collections.Generic;
using System.Linq;

public class UniversityLesson : IComparable<UniversityLesson>
{
    private static char currentLetter = 'A';
    private static Random random = new Random();
    private static List<UniversityLesson> allLessons = new List<UniversityLesson>();

    public string SubjectName { get; set; }
    public int LessonNumber { get; set; }
    public int WeekType { get; set; }
    public DayOfWeek Day { get; set; }
    public string StudentGroup { get; set; }

    public UniversityLesson()
    {
        do
        {
            SubjectName = currentLetter.ToString();
            LessonNumber = random.Next(1, 7);
            WeekType = random.Next(0, 3);
            Day = (DayOfWeek)random.Next(1, 7);
            StudentGroup = random.Next(11, 14).ToString();

            currentLetter = currentLetter == 'Z' ? 'A' : (char)(currentLetter + 1);

        } while (HasDuplicate());

        allLessons.Add(this);
    }

    private bool HasDuplicate()
    {
        return allLessons.Any(lesson =>
            lesson.LessonNumber == this.LessonNumber &&
            lesson.WeekType == this.WeekType &&
            lesson.Day == this.Day &&
            lesson.StudentGroup == this.StudentGroup);
    }

    public UniversityLesson(string subjectName, int lessonNumber, int weekType, DayOfWeek day, string studentGroup)
    {
        SubjectName = subjectName;
        LessonNumber = lessonNumber;
        WeekType = weekType;
        Day = day;
        StudentGroup = studentGroup;

        allLessons.Add(this);
    }

    public int CompareTo(UniversityLesson other)
    {
        if (other == null) return 1;

        int groupCompare = string.Compare(this.StudentGroup, other.StudentGroup, StringComparison.Ordinal);
        if (groupCompare != 0)
            return groupCompare;

        int dayCompare = this.Day.CompareTo(other.Day);
        if (dayCompare != 0)
            return dayCompare;

        int numberCompare = this.LessonNumber.CompareTo(other.LessonNumber);
        if (numberCompare != 0)
            return numberCompare;

        return this.WeekType.CompareTo(other.WeekType);
    }

    public override string ToString()
    {
        string weekDescription;
        switch (WeekType)
        {
            case 0:
                weekDescription = "каждую неделю";
                break;
            case 1:
                weekDescription = "первая неделя";
                break;
            case 2:
                weekDescription = "вторая неделя";
                break;
            default:
                weekDescription = "неизвестно";
                break;
        }

        return $"{SubjectName}, {LessonNumber} пара {Day.ToString().ToLower()}, {StudentGroup} группа, {weekDescription}";
    }
}
