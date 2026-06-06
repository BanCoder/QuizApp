using System;
using System.Collections.Generic;
using System.IO;

namespace QuizApp
{
	public class FileManager
	{
		private List<QuizQuestions> _questions;
		public FileManager(string filePath)
		{
			if (!File.Exists(filePath))
			{
				throw new FileNotFoundException($"Файл {filePath} не найден!"); 
			}
			_questions = ReadDataFromFile(filePath); 
		}
		public List<QuizQuestions> ReadDataFromFile(string filePath)
		{
			_questions = new List<QuizQuestions>();
			string[] lines = File.ReadAllLines(filePath);
			foreach (var line in lines)
			{
				string[] parts = line.Split(',');
				if (parts.Length < 5)
				{
					continue;
				}
				try
				{
					string questions = parts[0];
					string[] variants = new string[] { parts[1], parts[2], parts[3] };

					if (int.TryParse(parts[4].Trim(), out int rightVariant))
					{
						_questions.Add(new QuizQuestions(questions, variants, rightVariant));
					}
				}
				catch(Exception ex)
				{
					Console.WriteLine($"Ошибка: {ex.Message}"); 
				}
			}
			return _questions;
		}
		public List<QuizQuestions> GetQuestions()
		{
			return _questions;
		}
	}
}
