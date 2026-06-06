using System;
using System.Collections.Generic;

namespace QuizApp
{
	public class QuizManager
	{
		private FileManager _fileManager;
		private UserManager _userManager;
		private int _countOfRightAnswers;
		public QuizManager(FileManager fileManager, UserManager userManager)
		{
			_fileManager = fileManager;
			_userManager = userManager;
		}
		public void ShowQuiz()
		{
			List<QuizQuestions> quizdata = _fileManager.GetQuestions();
			if (!ValidateQuizData(quizdata))
			{
				return;
			}
			int questionNumber = 1;
			foreach (var question in quizdata)
			{
				DisplayQuestion(questionNumber, question);
				ProcessAnswer(question);
				questionNumber++;
			}
		}

		private bool ValidateQuizData(List<QuizQuestions> quizdata)
		{
			if (quizdata == null || quizdata.Count == 0)
			{
				Console.WriteLine("Вопросы для квиза отсутствуют!");
				Console.WriteLine("Проверьте файл questions.txt");
				return false;
			}
			return true;
		}

		private void DisplayQuestion(int questionNumber, QuizQuestions question)
		{
			Console.WriteLine($"Вопрос №{questionNumber}: {question._questions}");
			Console.WriteLine($"Варианты ответа: ");
			for (int j = 0; j < question._variants.Length; j++)
			{
				Console.WriteLine($"{j + 1}.{question._variants[j]}");
			}
		}

		private void ProcessAnswer(QuizQuestions question)
		{
			Console.Write("Ваш ответ: ");
			if (int.TryParse(_userManager.UserInputFromKbd(), out int userInput))
			{
				CheckAnswer(userInput, question);
			}
			else
			{
				Console.WriteLine("Пожалуйста, введите число!");
			}
		}

		private void CheckAnswer(int userInput, QuizQuestions question)
		{
			if (userInput - 1 == question._rightVariant)
			{
				DisplaySuccessMessage();
				_countOfRightAnswers++;
			}
			else
			{
				DisplayErrorMessage(question);
			}
		}

		private void DisplaySuccessMessage()
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("Правильно!");
			Console.ForegroundColor = ConsoleColor.White;
		}

		private void DisplayErrorMessage(QuizQuestions question)
		{
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine($"Неверно! Правильный ответ: {question._rightVariant + 1}");
			Console.ForegroundColor = ConsoleColor.White;
		}

		public int CountOfRightAnswers()
		{
			return _countOfRightAnswers; 
		}
	}
}
