using System;
using System.Collections.Generic;
using System.Linq;
using TutorChat.Models;

namespace TutorChat.Services
{
    public class LessonService
    {
        private static List<Lesson> Lessons = new List<Lesson>();

        public void AddLesson(Lesson lesson) => Lessons.Add(lesson);

        public List<Lesson> GetLessonsForUser(string username)
        {
            return Lessons.Where(l => l.Student == username || l.Teacher == username).ToList();
        }

        public Dictionary<DateTime, int> GetLessonCountByDate(string username, string subject)
        {
            return Lessons
                .Where(l => (l.Student == username || l.Teacher == username) && l.Subject == subject)
                .GroupBy(l => l.Date.Date)
                .ToDictionary(g => g.Key, g => g.Count());
        }
        public void ConfirmLesson(int id, bool accepted)
        {
            var lesson = Lessons.FirstOrDefault(l => l.Id == id);
            if (lesson != null)
            {
                lesson.Status = accepted ? "Aceita" : "Recusada";
            }
        }

    }
}
