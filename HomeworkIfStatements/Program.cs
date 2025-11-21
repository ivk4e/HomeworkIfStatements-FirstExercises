namespace MainExecutions
{
	public class Program
	{
		private static void Main()
		{
			while (true)
			{
				Console.WriteLine("===========================");
				Console.WriteLine("~Menu~\n0. Exit\n1. Age Classifier\n2. Student Performance");
				Console.WriteLine("===========================\n");
				Console.Write("Choose option: ");

				if (int.TryParse(Console.ReadLine(), out int num) && (num == 0 || num == 1 || num == 2))
				{
					switch (num)
					{
						case 0: return;
						case 1:
							AgeClassifier();
							break;

						case 2:
							StudentPerformance();
							break;
					}
				}
				else Console.WriteLine("Invalid input!");
			}
		}

		#region AgeClassifier

		private static void AgeClassifier()
		{
			Console.WriteLine("===========================");
			Console.WriteLine("~Age classifier~\nEnter 0 to exit");
			Console.WriteLine("===========================\n");

			while (true)
			{
				Console.Write("Enter age: ");
				bool valid = int.TryParse(Console.ReadLine(), out int age) && age >= 0;

				if (!valid) Console.WriteLine("Invalid input!\n");
				else if (age == 0) break;
				else Console.WriteLine(age < 18 ? "Minor" : "Adult");
			}
		}

		#endregion AgeClassifier

		#region StudentPerformance

		private static void StudentPerformance()
		{
			Console.WriteLine("===========================");
			Console.WriteLine("~Student Performance~\nEnter 0 to exit");
			Console.WriteLine("===========================\n");

			while (true)
			{
				Console.Write("Enter student's grade (0-100): ");
				if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
				{
					if (grade == 0) break;

					if (grade >= 90)
					{
						Console.WriteLine("Excellent");
					}
					else
					{
						if (grade >= 75)
						{
							Console.WriteLine("Very Good");
						}
						else
						{
							if (grade >= 60)
							{
								Console.WriteLine("Good");
							}
							else
							{
								Console.WriteLine("Poor");
							}
						}
					}
				}
				else
				{
					Console.WriteLine("Invalid grade!\n");
				}
			}
		}

		#endregion StudentPerformance
	}
}