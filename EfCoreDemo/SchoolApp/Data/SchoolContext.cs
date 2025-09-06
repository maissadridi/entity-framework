using Microsoft.EntityFrameworkCore;
using SchoolApp.Models; // Importation des modèles Student et Course

namespace SchoolApp.Data
{
    // Le contexte EF Core qui représente la session avec la base de données
    public class SchoolContext : DbContext
    {
        // DbSet pour les étudiants (table Students)
        public DbSet<Student> Students { get; set; }
        // DbSet pour les cours (table Courses)
        public DbSet<Course> Courses { get; set; }

        // Configuration de la connexion à la base de données SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Utilisation de SQLite avec le fichier school.db
            optionsBuilder.UseSqlite("Data Source=school.db");
        }
    }
}