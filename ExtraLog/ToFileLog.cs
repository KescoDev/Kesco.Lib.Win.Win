namespace Kesco.Lib.Win.ExtraLog
{
	public class ToFileLog(string log, bool isNewLine)
	{
		public string Log => log;
		public bool IsNewLine => isNewLine;
	}
}