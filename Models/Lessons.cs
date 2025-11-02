namespace TutorChat.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public string? Student { get; set; }
        public string? Teacher { get; set; }
        public string? Subject { get; set; }
        public DateTime Date { get; set; }

        public string? Status { get; set; } // "Pendente", "Aceita", "Recusada"
        public string? Criador { get; set; } // "Aluno" ou "Professor"
    }

}
