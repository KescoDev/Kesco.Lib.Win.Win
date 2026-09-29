using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kesco.Lib.Win.ExtraLog
{
	/// <summary>
	/// райтер сохраняет в отдельный файл информацию об открытых файлах и состоянии памяти
	/// </summary>
	/// <param name="path">путь к файлу логирования</param>
	/// <param name="linesCount">минимальное число строк файла</param>
	public class DumpToFileTextWriter(string path, int linesCount) : LogToFileTextWriter(path, linesCount)
	{
		/// <summary>
		/// запускает задачу сбора информации об открытых файлах и памяти
		/// </summary>
		public void CheckDumpAsyncStart() => new Task(Check).Start();

		private void Check()
		{
			var time = DateTime.Now;
			var openFiles = OpenFileLister.GetOpenFiles(true);
			using Process currentProcess = Process.GetCurrentProcess();
			currentProcess.Refresh(); // Обновляем счетчики процесса
			// Физическая оперативная память, выделенная процессу ОС
			long workingSetMemory = currentProcess.WorkingSet64;
			// Память, которая принадлежит только этому процессу (без разделяемых DLL)
			long privateMemory = currentProcess.PrivateMemorySize64;

			if (openFiles.Any())
			{
				WriteLine(GetLogText(time, workingSetMemory, privateMemory, openFiles));
			}
		}

		private string GetLogText(DateTime time, long workingSetMemory, long privateMemory, List<string> openFiles)
		{
			var sb = new StringBuilder();
			sb.AppendLine($"{time:HH:mm:ss fff}: Working memory: {workingSetMemory / 1024.0 / 1024.0:F2} MB; Private memory: {privateMemory / 1024.0 / 1024.0:F2} MB");

			foreach (var file in openFiles)
			{
				sb.AppendLine($"{time:HH:mm:ss fff}: Has been opened: {file}");
			}

			if (sb.Length >= Environment.NewLine.Length)
			{
				sb.Length -= Environment.NewLine.Length;
			}

			return $"{sb}";
		}
	}
}