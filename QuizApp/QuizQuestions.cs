using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizApp
{
	internal class QuizQuestions
	{
		public string _questions;
		public string[] _variants;
		public int _rightVariant;
		public QuizQuestions(string questions, string[] variants, int rightVariant)
		{
			_questions = questions;
			_variants = variants;
			_rightVariant = rightVariant;
		}
	}
}
