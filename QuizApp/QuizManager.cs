using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace QuizApp
{
	internal class QuizManager
	{
		private int _countOfRightAnswers;
		private FileManager _fileManager;
		UserManager _userManager;
		public QuizManager(FileManager fileManager, UserManager userManager)
		{
			_fileManager = fileManager;
			_userManager = userManager;
		}
		public void ShowQuiz()
		{
			List<QuizQuestions> quizdata = _fileManager.GetQuestions(); 
			if (quizdata == null || quizdata.Count == 0)
			{
				Console.WriteLine("Вопросов для квиза нет!");
			}
			int questionNumber = 1; 
			foreach (var line in quizdata)
			{
				Console.WriteLine($"Вопрос №{questionNumber}: {line._questions}");
				Console.WriteLine($"Варианты ответа: ");
				for (int j = 0; j < line._variants.Length; j++)
				{
					Console.WriteLine($"{j+1}.{line._variants[j]}");
				}

				Console.Write("Ваш ответ: ");
				if (int.TryParse(_userManager.UserInputFromKbd(), out int userInput))
				{
					if (userInput-1== line._rightVariant)
					{
						Console.ForegroundColor = ConsoleColor.Green; 
						Console.WriteLine("Правильно!");
						Console.ForegroundColor = ConsoleColor.White;
						_countOfRightAnswers++;
					}
					else
					{
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine($"Неверно! Правильный ответ: {line._rightVariant + 1}");
						Console.ForegroundColor = ConsoleColor.White;
					}
				}
				else
				{
					Console.WriteLine("Пожалуйста, введите число!");
				}
				questionNumber++;
			}
		}
		public int CountOfRightAnswers()
		{
			return _countOfRightAnswers; 
		}
	}
}
