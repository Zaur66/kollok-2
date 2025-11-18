using System;

class Program
{
    static void Main()
    {
        UniversityLesson lesson1 = new UniversityLesson();
        UniversityLesson lesson2 = new UniversityLesson();
        UniversityLesson lesson3 = new UniversityLesson();

        UniversityLesson mathLesson = new UniversityLesson("Матан", 1, 0, DayOfWeek.Monday, "11");
        UniversityLesson algebraLesson = new UniversityLesson("Алгебра", 2, 1, DayOfWeek.Monday, "11");
        UniversityLesson algebraPractice = new UniversityLesson("Алгебра", 2, 1, DayOfWeek.Monday, "21");

        UniversitySchedule schedule = new UniversitySchedule("ФМиКН");
        schedule.AddLesson(lesson3);
        schedule.AddLesson(lesson2);
        schedule.AddLesson(lesson1);
        schedule.AddLesson(algebraLesson);
        schedule.AddLesson(algebraPractice);
        schedule.AddLesson(mathLesson);

        Console.WriteLine("До сортировки:");
        Console.WriteLine(schedule);

        schedule.SortLessons();

        Console.WriteLine("После сортировки:");
        Console.WriteLine(schedule);
    }
}