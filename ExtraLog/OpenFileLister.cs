using Kesco.Lib.Log;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Kesco.Lib.Win.ExtraLog
{
	/// <summary>
	/// собирает информацию о файлах, открытых данным процессом
	/// </summary>
	internal static class OpenFileLister
	{
		[DllImport("ntdll.dll")]
		private static extern int NtQuerySystemInformation(
		    int systemInformationClass,
		    IntPtr systemInformation,
		    int systemInformationLength,
		    out int returnLength);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool DuplicateHandle(
		    IntPtr hSourceProcessHandle,
		    IntPtr hSourceHandle,
		    IntPtr hTargetProcessHandle,
		    out IntPtr lpTargetHandle,
		    uint dwDesiredAccess,
		    bool bInheritHandle,
		    uint dwOptions);

		[DllImport("kernel32.dll")]
		private static extern IntPtr GetCurrentProcess();

		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		private static extern int GetFinalPathNameByHandle(
		    IntPtr hFile,
		    [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpszFilePath,
		    uint cchFilePath,
		    uint dwFlags);

		[DllImport("kernel32.dll")]
		private static extern bool CloseHandle(IntPtr hObject);

		// Явное указание смещений для x64 и x86 систем
		[StructLayout(LayoutKind.Explicit)]
		private struct SYSTEM_HANDLE_TABLE_ENTRY_INFO
		{
			[FieldOffset(0)] public ushort UniqueProcessId;
			[FieldOffset(2)] public ushort CreatorBackTraceIndex;
			[FieldOffset(4)] public byte ObjectTypeIndex;
			[FieldOffset(5)] public byte HandleAttributes;
			[FieldOffset(6)] public ushort HandleValue;
			[FieldOffset(8)] public IntPtr Object;
			[FieldOffset(16)] public uint GrantedAccess;
		}

		public static List<string> GetOpenFiles(bool justPictures)
		{
			var list = new List<string>();

			// Начальный буфер большего размера во избежание частых перевыделений
			int size = 0x20000;
			IntPtr ptr = Marshal.AllocHGlobal(size);

			try
			{
				int currentPid = Process.GetCurrentProcess().Id;

				// 0xC0000004 = STATUS_INFO_LENGTH_MISMATCH
				while (NtQuerySystemInformation(16, ptr, size, out int retLen) == -1073741820)
				{
					size = retLen + 0x10000;
					Marshal.FreeHGlobal(ptr);
					ptr = Marshal.AllocHGlobal(size);
				}

				// Количество дескрипторов в начале буфера всегда имеет тип IntPtr/Int64
				long handleCount = Marshal.ReadIntPtr(ptr).ToInt64();

				// Смещение до первого элемента массива зависит от разрядности ОС
				int offset = IntPtr.Size;

				// Размер одной структуры на x64 системах с учетом выравнивания равен 24 байтам
				int structSize = IntPtr.Size == 8 ? 24 : 16;

				for (long i = 0; i < handleCount; i++)
				{
					long currentEntryPtr = ptr.ToInt64() + offset + (i * structSize);

					// Безопасное чтение структуры из выровненного участка памяти
					var handleInfo = Marshal.PtrToStructure<SYSTEM_HANDLE_TABLE_ENTRY_INFO>(new IntPtr(currentEntryPtr));

					if (handleInfo.UniqueProcessId != currentPid)
						continue;

					IntPtr hLocal = IntPtr.Zero;
					if (DuplicateHandle(GetCurrentProcess(), new IntPtr(handleInfo.HandleValue),
							    GetCurrentProcess(), out hLocal, 0, false, 0x2)) // DUPLICATE_SAME_ACCESS
					{
						StringBuilder sb = new StringBuilder(1024);
						// Получаем реальное имя файла по его дескриптору
						if (GetFinalPathNameByHandle(hLocal, sb, (uint)sb.Capacity, 0) > 0)
						{
							string path = sb.ToString();

							// 1. Обработка сетевых (UNC) путей: префикс "\\?\UNC\" заменяем на классический "\\"
							if (path.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
							{
								path = @"\\" + path.Substring(8);
							}
							// 2. Обработка локальных путей: просто удаляем префикс "\\?\"
							else if (path.StartsWith(@"\\?\", StringComparison.OrdinalIgnoreCase))
							{
								path = path.Substring(4);
							}

							// 3. Безопасная проверка: File.Exists теперь корректно обработает сетевой путь
							if (!list.Contains(path) && File.Exists(path))
							{
								if (!justPictures || IsPicture(path))
								{
									list.Add(path);
								}
							}
						}

						CloseHandle(hLocal);
					}
				}
			}
			catch (Exception ex) 
			{
				Logger.WriteEx(ex);
			}
			finally
			{
				Marshal.FreeHGlobal(ptr);
			}

			return list;
		}

		private static bool IsPicture(string path)
		{
			var res = false;
			var fi = new FileInfo(path);
			
			if (fi.Exists && fi.Extension is string ext)
			{
				ext = ext.Trim('.').ToLower();
				res =
					ext == "pdf" ||
					ext == "tif" ||
					ext == "tiff" ||
					ext == "jpg" ||
					ext == "jpeg" ||
					ext == "png" ||
					ext == "gif" ||
					ext == "bmp" ||
					ext == "webp";
			}

			return res;
		}
	}
}