using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Kesco.Lib.Win
{
	/// <summary>
	/// костыль, который предотвращает зависание, которое лечится щелчком по иконке в трее
	/// </summary>
	public static class ThreadReanimator
	{
		// Импорт необходимых функций WinAPI
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll")]
		private static extern bool IsHungAppWindow(IntPtr hWnd);

		private const uint WM_NULL = 0x0000;
		private const uint WM_ACTIVATE = 0x0006;
		private const uint WA_CLICKACTIVE = 2; // Имитация активации кликом мыши

		private static Thread watchdogThread;
		private static bool isRunning;

		// Флаг-индикатор ответа главного потока
		private static bool isMainThreadResponding = true;

		/// <summary>
		/// Запускает фоновый мониторинг окна на предмет зависания.
		/// </summary>
		/// <param name="windowHandle">Дескриптор главного окна приложения (Form.Handle)</param>
		/// <param name="checkIntervalMs">Интервал проверки в миллисекундах (по умолчанию 2000)</param>
		public static void Start(Form mainForm, Action logAction, int checkIntervalMs = 2000)
		{
			// Защита от повторного запуска
			if (isRunning)
			{
				return;
			}

			isRunning = true;

			IntPtr windowHandle = mainForm.Handle;

			watchdogThread = new Thread(() =>
			{
				while (isRunning)
				{
					Thread.Sleep(checkIntervalMs);

					isMainThreadResponding = false;

					try
					{
						// Пытаемся заставить главный поток переставить флаг в true.
						// Если он занят или висит, BeginInvoke встанет в очередь и не выполнится сразу.
						mainForm.BeginInvoke(new Action(() => isMainThreadResponding = true));
					}
					catch { break; }

					// Ждем еще полсекунды выполнения этой задачи
					Thread.Sleep(500);

					// Если флаг остался false — главный поток реально занят или завис!
					if (!isMainThreadResponding)
					{
						logAction();

						// 1. Посылаем WM_NULL (базовый пинок очереди)
						PostMessage(windowHandle, WM_NULL, IntPtr.Zero, IntPtr.Zero);

						// 2. Имитируем, что по окну кликнули (это то, что происходит при клике на трей)
						// Шлем сообщение активации окна через клик
						PostMessage(windowHandle, WM_ACTIVATE, (IntPtr)WA_CLICKACTIVE, IntPtr.Zero);

						// 3. Если у формы есть NotifyIcon, можно принудительно вызвать его обновление,
						// но для этого трекеру пришлось бы знать о форме. Вызова WM_ACTIVATE обычно более чем достаточно.

						logAction();
					}
				}
			});

			watchdogThread.IsBackground = true; // Поток умрет при закрытии приложения
			watchdogThread.Name = "UI_Watchdog_Heavy";
			watchdogThread.Start();
		}

		/// <summary>
		/// Принудительно останавливает трекер (например, при контролируемом выходе).
		/// </summary>
		public static void Stop() => isRunning = false;
	}
}