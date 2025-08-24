using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizApp
{
	internal class FileManager
	{
		private List<QuizQuestions> _questions;
		public FileManager(string filePath)
		{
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
				string questions = parts[0];
				string[] variants = new string[] { parts[1], parts[2], parts[3] };

				if (int.TryParse(parts[4].Trim(), out int rightVariant))
				{
					_questions.Add(new QuizQuestions(questions, variants, rightVariant));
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
