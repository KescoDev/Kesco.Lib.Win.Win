using Kesco.Lib.Log;
using System;
using System.Threading;
using System.Windows.Forms;

namespace Kesco.Lib.Win.ExtraLog
{
	/// <summary>
	/// класс для перенаправления вывода консоли в файл
	/// управление типом логирования из реестра (см. статический конструктор)
	/// </summary>
	public static class ConsoleLogger
	{
		private readonly static ConsoleLogType consoleLogType = ConsoleLogType.DoEventsLogging;

		static ConsoleLogger()
		{
			var settings = new Options.Root("DocView");
			var options = settings.Folders.Add("ConsoleLog");
			options.LoadStringOption("ConsoleLogTypeInfo", "0 regular console, 1 console to file, 2 doevents to console");
			var opt = options.LoadIntOption("ConsoleLogType", 0);
			opt = opt < 0 || opt > 2 ? 0 : opt;
			consoleLogType = (ConsoleLogType)opt;
		}

		/// <summary>
		/// перенаправляет вывод консоли в файл.
		/// </summary>
		/// <param name="operationLoggerFileName">имя файла логирования операций</param>
		/// <param name="operationLoggerFileName">имя файла логирования операций</param>
		public static void SetupConsole(string operationLoggerFileName, string dumpLoggerFileName)
		{
			if (consoleLogType == ConsoleLogType.JustRedirectToFile)
			{
				try
				{
					var oldOut = Console.Out;
					var dumper = new DumpToFileTextWriter(dumpLoggerFileName, 1000);
					var writer = new ConsoleToFileTextWriter(operationLoggerFileName, 1000, dumper);
					Console.SetOut(writer);
				}
				catch (Exception ex)
				{
					Logger.WriteEx(ex);
				}
			}
		}

		/// <summary>
		/// вывод в консоль параметров выполнения меода DoEvents. Не запускать, если идёт перенаправление консоли в файл!
		/// </summary>
		/// <param name="className">Имя класса, в котором вызывается DoEvents</param>
		/// <param name="methodName">Метод, в котором вызывается DoEvents</param>
		/// <param name="depth">Счётчик глубины вызовов. Должен быть полем класса, 
		/// в котором происходит вызов DoEvents. Если DoEvents вызывается вследствие
		/// уже вызванного DoEvents, значение счётчика увеличивается на 1</param>
		public static void DoEventsConsoled(string className, string methodName, ref int depth)
		{
			if(consoleLogType == ConsoleLogType.DoEventsLogging)
			{
				var id = 0;

				try
				{
					id = Thread.CurrentThread.ManagedThreadId;
					depth++;
					Console.WriteLine($"{DateTime.Now:HH:mm:ss fff}: DOEVENTS ENTER C:{className} M:{methodName} ThID:{id} D:{depth}");

					Application.DoEvents();
				}
				finally
				{
					Console.WriteLine($"{DateTime.Now:HH:mm:ss fff}: DOEVENTS EXIT C:{className} M:{methodName} ThID:{id} D:{depth}");
					depth--;
				}
			}
			else
			{
				Application.DoEvents();
			}
		}

		public enum ConsoleLogType
		{
			None = 0,
			JustRedirectToFile = 1,
			DoEventsLogging = 2,
		}
	}
}