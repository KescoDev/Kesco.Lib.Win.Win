using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Kesco.Lib.Win
{
	/// <summary>
	/// Класс-обёртка над Bitmap, позволяющий безопасно читать и писать некоторые свойства и выполнять некоторые методы при краткосрочной блокировке Bitmap.
	/// Объекты Bitmap небезопасны даже для чтения свойств при многопоточной работе
	/// </summary>
	public class BitmapSafe : IDisposable
	{
		private readonly Bitmap baseBitmap;
		private readonly int attamptsCount = 20;

		public BitmapSafe(Bitmap bm)
		{
			this.baseBitmap = bm;
		}

		public BitmapSafe(Image image)
		{
			this.baseBitmap = new Bitmap(image);
		}

		public BitmapSafe(string fileName)
		{
			this.baseBitmap = new Bitmap(fileName);
		}

		public BitmapSafe(BitmapSafe bms)
		{
			this.baseBitmap = new Bitmap(bms.BaseBitmap);
		}

		public BitmapSafe(MemoryStream ms)
		{
			this.baseBitmap = new Bitmap(ms);
		}

		public BitmapSafe(int width, int height)
		{
			this.baseBitmap = new Bitmap(width, height);
		}

		public BitmapSafe(int width, int height, PixelFormat format)
		{
			this.baseBitmap = new Bitmap(width, height, format);
		}

		public BitmapSafe(BitmapSafe bms, int width, int height)
		{
			this.baseBitmap = new Bitmap(bms.BaseBitmap, width, height);
		}

		public Bitmap BaseBitmap => baseBitmap;

		public int Width
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? 0 : baseBitmap.Width;
						return res;
					}
					catch (Exception ex)
					{
						return 0;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public int Height
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? 0 : baseBitmap.Height;
						return res;
					}
					catch (Exception ex)
					{
						return 0;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public Size Size
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? new Size() : baseBitmap.Size;
						return res;
					}
					catch (Exception ex)
					{
						return new Size();
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public float HorizontalResolution
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? 0 : baseBitmap.HorizontalResolution;
						return res;
					}
					catch (Exception ex)
					{
						return 0;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public float VerticalResolution
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? 0 : baseBitmap.VerticalResolution;
						return res;
					}
					catch (Exception ex)
					{
						return 0;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public PixelFormat PixelFormat
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? PixelFormat.DontCare : baseBitmap.PixelFormat;
						return res;
					}
					catch (Exception ex)
					{
						return PixelFormat.DontCare;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public ImageFormat RawFormat
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? null : baseBitmap.RawFormat;
						return res;
					}
					catch (Exception ex)
					{
						return null;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public ColorPalette Palette
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? null : baseBitmap.Palette;
						return res;
					}
					catch (Exception ex)
					{
						return null;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
			set
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						if (!(baseBitmap is null))
						{
							baseBitmap.Palette = value;
						}
						return;
					}
					catch (Exception ex)
					{
						return;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public Guid[] FrameDimensionsList
		{
			get
			{
				var count = 0;
				while (true)
				{
					count++;
					try
					{
						var res = baseBitmap is null ? null : baseBitmap.FrameDimensionsList;
						return res;
					}
					catch (Exception ex)
					{
						return null;
						//if (count >= attamptsCount)
						//{
						//	throw ex;
						//}
					}
				}
			}
		}

		public void SetResolution(float xDpi, float yDpi)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.SetResolution(xDpi, yDpi);
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public void RotateFlip(RotateFlipType rotateFlipType)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.RotateFlip(rotateFlipType);
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public void MakeTransparent()
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.MakeTransparent();
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public void MakeTransparent(Color color)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.MakeTransparent(color);
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public int GetFrameCount(FrameDimension dimension)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					var res = baseBitmap is null ? 0 : baseBitmap.GetFrameCount(dimension);
					return res;
				}
				catch (Exception ex)
				{
					return 0;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public void SelectActiveFrame(FrameDimension dimension, int frameIndex)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.SelectActiveFrame(dimension, frameIndex);
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public void UnlockBits(BitmapData bitmapdata)
		{
			var count = 0;
			while (true)
			{
				count++;
				try
				{
					if (!(baseBitmap is null))
					{
						baseBitmap.UnlockBits(bitmapdata);
					}
					return;
				}
				catch (Exception ex)
				{
					return;
					//if (count >= attamptsCount)
					//{
					//	throw ex;
					//}
				}
			}
		}

		public override bool Equals(object obj)
		{
			if (baseBitmap is null)
			{
				return false;
			}

			if (obj is BitmapSafe bs)
			{
				return baseBitmap.Equals(bs.baseBitmap);
			}

			return baseBitmap.Equals(obj);
		}

		public override int GetHashCode()
		{
			return baseBitmap.GetHashCode();
		}

		public void Dispose()
		{
			if (!(baseBitmap is null))
			{
				((IDisposable)this.baseBitmap).Dispose();
			}
		}
	}
}