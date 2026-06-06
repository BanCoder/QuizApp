using System;
namespace QuizApp
{
	public class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Добро пожаловить в квиз!");
			FileManager fileManager = new FileManager("questions.txt");
			UserManager userManager = new UserManager(); 
			QuizManager quizManager = new QuizManager(fileManager, userManager);
			quizManager.ShowQuiz();
			int countOfRight= quizManager.CountOfRightAnswers();
			Console.WriteLine($"Количество правильных ответов: {countOfRight}");
			Console.ReadLine(); 
		}
	}
}
