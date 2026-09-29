using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kesco.Lib.Win
{
	/// <summary>
	/// Summary description for FreeDialog.
	/// </summary>
	public class FreeDialog : Form
	{
		public event DialogEventHandler DialogEvent;
		public event DialogResultHandler ResultEvent;

		public FreeDialog() : this(null) { }

		public FreeDialog(DialogEventHandler dialogEvent)
		{
			InitializeComponent();

			if(dialogEvent != null)
				DialogEvent += dialogEvent;

			//Activated += On_Activated; //в методе нет необходимости, если для дочерней формы на текущей форме
			//вызван метод ShowSubForm или метод расширения OpenFormAsPseudoModelDialog, вызванный на контроле
			Closed += On_Closed;
		}

		protected virtual void End(DialogResult result)
		{
			DialogResult = result;
			Owner = null;
			Close();
		}

		protected virtual void EndWithParent(DialogResult result)
		{
			DialogResult = result;
			if(Parent != null)
				Parent = null;
			Close();
			if(Owner != null)
				Owner = null;
		}

		protected virtual void End(DialogResult result, object[] param)
		{
			DialogResult = result;
			if(ResultEvent != null)
				ResultEvent.DynamicInvoke(new object[] { this, new DialogResultEvent(result, param) });
			Close();
		}

		private void On_Closed(object sender, EventArgs e)
		{
			try
			{
				if(DialogEvent != null)
					DialogEvent(this, new DialogEventArgs(this));
			}
			catch(Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// имитация модальности сабформы. устаревший метод.
		/// вместо данного испольщовать Kesco.Lib.Win.Document.Extentions.OpenFormAsPseudoModalDialog
		/// </summary>
		/// <param name="sub">сабформа</param>
		[Obsolete]
		public void ShowSubForm(Form sub)
		{
			if(sub != null)
			{
				this.Enabled = false;
				sub.Owner = this;
				sub.FormClosed += (o, e) => this.Enabled = true;
				sub.Show();
			}
		}

		/// <summary>
		/// возвращает фокус на дочернюю форму при обращении к текущей.
		/// в методе нет необходимости, достаточно метода Kesco.Lib.Win.Document.Extentions.OpenFormAsPseudoModalDialog
		/// </summary>
		[Obsolete]
		private void On_Activated(object _, EventArgs __)
		{
			if (!Enabled)
			{
				OwnedForms.FirstOrDefault(x => x.Enabled)?.Activate();
			}
		}

		public void InvokeIfRequired(MethodInvoker action)
		{
			if(InvokeRequired)
			{
				Invoke(action);
			}
			else
			{
				action();
			}
		}

		private void InitializeComponent()
		{
			SuspendLayout();
			ClientSize = new Size(284, 262);
			DoubleBuffered = true;
			Name = "FreeDialog";
			ResumeLayout(false);
		}
	}
}