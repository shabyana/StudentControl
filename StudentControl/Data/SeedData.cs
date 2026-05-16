using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using StudentControl.Models;
using StudentControl.Data;

public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new StudentContext(
            serviceProvider.GetRequiredService<
            DbContextOptions<StudentContext>>()))
            {
                if (context == null || context.Students == null)
                {
                    throw new ArgumentNullException("Null CreditContext");
                }
                // Если в базе данных уже есть кредиты,
                // то возвращается инициализатор заполнения и кредиты не добавляются
                if (context.Students.Any())
                {
                    return;
                }
                context.Students.Add(new Student
                {
                    Name = "Иванов Сергей Дмитриевич",
                    Score = 45
                });
                context.Students.Add(new Student
                {
                    Name = "Петрова Анна Викторовна",
                    Score = 57
                });
                context.Students.Add(new Student
                {
                    Name = "Смирнов Алексей Николаевич",
                    Score = 95
                });
                context.Students.AddRange(
                new Student
                {
                    Name = "Кузнецова Мария Александровна",
                    Score = 67
                },
                new Student
                {
                    Name = "Соколов Дмитрий Андреевич",
                    Score = 56
                }
                );
                context.SaveChanges();
            }
        }
    }

