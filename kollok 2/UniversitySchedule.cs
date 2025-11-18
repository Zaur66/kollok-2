using System;
using System.Collections.Generic;

public class UniversitySchedule
{
    public string FacultyName { get; set; }
    public List<UniversityLesson> LessonsList { get; set; }

    public UniversitySchedule(string facultyName)
    {
        FacultyName = facultyName;
        LessonsList = new List<UniversityLesson>();
    }

    public void AddLesson(UniversityLesson lesson)
    {
        LessonsList.Add(lesson);
    }

    public void AddLesson(string subjectName, int lessonNumber, int weekType, DayOfWeek day, string studentGroup)
    {
        LessonsList.Add(new UniversityLesson(subjectName, lessonNumber, weekType, day, studentGroup));
    }

    public void SortLessons()
    {
        LessonsList.Sort();
    }

    public override string ToString()
    {
        if (LessonsList.Count == 0)
            return $"Расписание факультета '{FacultyName}' пустое";

        string output = "";

        for (int i = 0; i < LessonsList.Count; i++)
        {
            output += $"{i + 1}. {LessonsList[i].ToString()}\n";
        }

        return output;
    }
}
