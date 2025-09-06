using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using SchoolApp.Data;    
using SchoolApp.Models; 

namespace SchoolApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Création d'une instance du contexte EF Core
            using (var context = new SchoolContext())
            {
                // 1. Création de la base de données si elle n'existe pas
                context.Database.EnsureCreated();

                // 2. Insertion de données : ajout de 2 étudiants si la table est vide
                if (!context.Students.Any())
                {
                    context.Students.AddRange(
                        new Student { FirstName = "John", LastName = "Doe", Age = 20 },
                        new Student { FirstName = "Jane", LastName = "Smith", Age = 22 }
                    );
                    context.SaveChanges(); // Sauvegarde des changements
                }

                // 3. Lecture des données : récupération et affichage de tous les étudiants
                var students = context.Students.ToList();
                Console.WriteLine("Students:");
                foreach (var student in students)
                {
                    Console.WriteLine($"Id: {student.Id}, Name: {student.FirstName} {student.LastName}, Age: {student.Age}");
                }

                // 4. Mise à jour : modification de l'âge du premier étudiant
                var studentToUpdate = context.Students.First();
                studentToUpdate.Age = 21;
                context.SaveChanges();

                // 5. Suppression : suppression du dernier étudiant
                var studentToDelete = context.Students.Last();
                context.Students.Remove(studentToDelete);
                context.SaveChanges();
            }
        }
    }
}