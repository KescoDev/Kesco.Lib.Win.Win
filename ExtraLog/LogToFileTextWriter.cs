using Kesco.Lib.Log;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;

namespace Kesco.Lib.Win.ExtraLog
{
	/// <summary>
	/// райтер, которые перенаправляет консольный вывод в текстовый файл
	/// </summary>
	public class LogToFileTextWriter : TextWriter
	{
		protected readonly string path;
		private readonly int linesCount;
		protected readonly ConcurrentQueue<ToFileLog> logs = new ConcurrentQueue<ToFileLog>();
		private readonly System.Timers.Timer timer = new System.Timers.Timer(100);

		public override Encoding Encoding => throw new NotImplementedException();

		/// <summary>
		/// райтер, которые перенаправляет консольный вывод в текстовый файл
		/// </summary>
		/// <param name="path">путь к файлу логирования</param>
		/// <param name="linesCount">минимальное число строк файла</param>
		public LogToFileTextWriter(string path, int linesCount)
		{
			using var fs = File.AppendText(path);
			fs.WriteLine($"{DateTime.Now:HH:mm:ss fff}: {this.GetType().Name} srarted on {DateTime.Now:dd:MM:yyyy}");

			this.linesCount = linesCount < 10 ? 10 : linesCount;
			this.path = path;

			if (!new FileInfo(path).Exists)
			{
				File.Create(path).Close();
			}

			var canDequeue = true;

			timer.Elapsed += (o, e) =>
			{
				if (canDequeue)
				{
					canDequeue = false;

					while (logs.TryDequeue(out ToFileLog log))
					{
						try
						{
							WriteLogToTheFile(log);
						}
						catch (Exception ex)
						{
							Logger.WriteEx(ex);
						}
					}

					canDequeue = true;
				}
			};

			timer.Start();
		}

		private void WriteLogToTheFile(ToFileLog log)
		{
			var lines = File.ReadAllLines(path);
			var count = lines.Length;

			if (count < linesCount * 2)
			{
				using var sr = File.AppendText(path);

				if (log.IsNewLine)
				{
					sr.WriteLine(log.Log);
				}
				else
				{
					sr.Write(log.Log);
				}
			}
			else
			{
				var sb = new StringBuilder();

				for (int i = count > linesCount ? count - linesCount : 0; i < count; i++)
				{
					sb.AppendLine(lines[i]);
				}

				if (log.IsNewLine)
				{
					sb.AppendLine(log.Log);
				}
				else
				{
					sb.Append(log.Log);
				}

				File.WriteAllText(path, $"{sb}");
			}
		}

		public override void Write(string value)
		{
			logs.Enqueue(new ToFileLog(value, false));
		}

		public override void WriteLine(string value)
		{
			logs.Enqueue(new ToFileLog(value, true));
		}
	}
}