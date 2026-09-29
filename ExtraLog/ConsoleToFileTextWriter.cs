namespace Kesco.Lib.Win.ExtraLog
{
	/// <summary>
	/// класс для подмены потока вывода консооли
	/// </summary>
	internal class ConsoleToFileTextWriter : LogToFileTextWriter
	{
		private readonly DumpToFileTextWriter dumper;

		internal ConsoleToFileTextWriter(string path, int linesCount, DumpToFileTextWriter dumper) : base(path, linesCount)
		{
			this.dumper = dumper;
		}

		public override void WriteLine(string value)
		{
			dumper?.CheckDumpAsyncStart();
			base.WriteLine(value);
		}
	}
}