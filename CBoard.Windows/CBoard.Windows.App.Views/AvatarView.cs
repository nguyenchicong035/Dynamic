using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.Core.Storage;

namespace CBoard.Windows.App.Views;

internal sealed class AvatarView : Border
{
	[Serializable]
	[CompilerGenerated]
	private sealed class A
	{
		public static readonly A A = new A();

		internal void A(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AvatarView)P_0).A();
		}

		internal void a(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AvatarView)P_0).A();
		}

		internal void B(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AvatarView)P_0).A();
		}

		internal void b(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
		{
			((AvatarView)P_0).A();
		}

		internal string A(string P_0)
		{
			return P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BQ();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public (Uri Origin, LocalFiles Files) A;

		public string A;

		public string a;

		internal async Task A()
		{
			ImageSource imageSource = null;
			try
			{
				byte[] array = await AvatarView.m_A.GetByteArrayAsync(new Uri(this.A.Origin, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aTU() + this.A + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW()));
				BitmapSource bitmapSource = AvatarView.A(array);
				if (bitmapSource != null)
				{
					Directory.CreateDirectory(this.A.Files.PathFor(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aw()));
					this.A.Files.WriteAllBytesAtomic(a, array);
					ImageSource imageSource2 = (AvatarView.m_A[this.A] = bitmapSource);
					imageSource = imageSource2;
				}
			}
			catch (Exception ex) when (((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
			AvatarView.m_A.Remove(this.A, out List<WeakReference<AvatarView>> value);
			foreach (WeakReference<AvatarView> item in value ?? new List<WeakReference<AvatarView>>())
			{
				if (imageSource != null && item.TryGetTarget(out var target) && target.Avatar == this.A)
				{
					target.A();
				}
			}
		}
	}

	public static readonly DependencyProperty A = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ax(), typeof(string), typeof(AvatarView), new PropertyMetadata(null, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AvatarView)P_0).A();
	}));

	public static readonly DependencyProperty a = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aY(), typeof(string), typeof(AvatarView), new PropertyMetadata(null, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AvatarView)P_0).A();
	}));

	public static readonly DependencyProperty B = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ay(), typeof(string), typeof(AvatarView), new PropertyMetadata(null, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AvatarView)P_0).A();
	}));

	public static readonly DependencyProperty b = DependencyProperty.Register(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aZ(), typeof(double), typeof(AvatarView), new PropertyMetadata(40.0, delegate(DependencyObject P_0, DependencyPropertyChangedEventArgs P_1)
	{
		((AvatarView)P_0).A();
	}));

	private static readonly (Color, Color)[] m_A = new(Color, Color)[6]
	{
		(A(9684477), A(3900150)),
		(A(16361684), A(10980346)),
		(A(16639626), A(16096779)),
		(A(8843180), A(1096065)),
		(A(12891645), A(6514417)),
		(A(16628340), A(15680580))
	};

	private static readonly Dictionary<string, ImageSource?> m_A = new Dictionary<string, ImageSource>();

	private static readonly string[] m_A = new string[12]
	{
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.az(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BA(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ba(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BB(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bb(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BC(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bc(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BD(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Bd(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BE(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Be(),
		_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BF()
	};

	[CompilerGenerated]
	private static readonly IReadOnlyList<string> m_A;

	private static readonly string m_A;

	[CompilerGenerated]
	private static (Uri Origin, LocalFiles Files)? m_A;

	private static readonly Dictionary<string, List<WeakReference<AvatarView>>> m_A;

	private static readonly HttpClient m_A;

	public static IReadOnlyList<string> Ids
	{
		[CompilerGenerated]
		get
		{
			return AvatarView.m_A;
		}
	}

	public string? Avatar
	{
		get
		{
			return (string)GetValue(AvatarView.A);
		}
		set
		{
			SetValue(AvatarView.A, value2);
		}
	}

	public string? NameText
	{
		get
		{
			return (string)GetValue(AvatarView.a);
		}
		set
		{
			SetValue(AvatarView.a, value2);
		}
	}

	public string? Seed
	{
		get
		{
			return (string)GetValue(AvatarView.B);
		}
		set
		{
			SetValue(AvatarView.B, value2);
		}
	}

	public double Size
	{
		get
		{
			return (double)GetValue(b);
		}
		set
		{
			SetValue(b, num);
		}
	}

	public static (Uri Origin, LocalFiles Files)? PhotoSource
	{
		[CompilerGenerated]
		get
		{
			return AvatarView.m_A;
		}
		[CompilerGenerated]
		set
		{
			AvatarView.m_A = value;
		}
	}

	public AvatarView()
	{
		base.ClipToBounds = true;
		A();
	}

	public static bool A(string? P_0)
	{
		if (P_0 != null)
		{
			return Regex.IsMatch(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aU());
		}
		return false;
	}

	public static ImageSource? a(string? P_0)
	{
		return A(P_0, null);
	}

	private static ImageSource? A(string? P_0, AvatarView? P_1)
	{
		if (A(P_0))
		{
			if (!AvatarView.m_A.TryGetValue(P_0, out ImageSource value))
			{
				return a(P_0, P_1);
			}
			return value;
		}
		if (P_0 == null || !Regex.IsMatch(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.au()))
		{
			return null;
		}
		if (!AvatarView.m_A.TryGetValue(P_0, out ImageSource value2))
		{
			try
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aV());
				defaultInterpolatedStringHandler.AppendFormatted(AvatarView.m_A);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.av());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
				bitmapImage.UriSource = new Uri(defaultInterpolatedStringHandler.ToStringAndClear());
				bitmapImage.DecodePixelHeight = 128;
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				value2 = bitmapImage;
			}
			catch (IOException)
			{
				value2 = null;
			}
			AvatarView.m_A[P_0] = value2;
		}
		return value2;
	}

	private static ImageSource? a(string id, AvatarView? P_1)
	{
		a a = new a();
		a.A = id;
		if (AvatarView.m_A.TryGetValue(a.A, out List<WeakReference<AvatarView>> value))
		{
			if (P_1 != null)
			{
				value.Add(new WeakReference<AvatarView>(P_1));
			}
			return null;
		}
		(Uri, LocalFiles)? photoSource = PhotoSource;
		if (photoSource.HasValue)
		{
			a.A = photoSource.GetValueOrDefault();
			a.a = Path.Combine(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aw(), a.A + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
			BitmapSource bitmapSource = A(a.A.Files.ReadAllBytesOrNull(a.a));
			if (bitmapSource != null)
			{
				return AvatarView.m_A[a.A] = bitmapSource;
			}
			Dictionary<string, List<WeakReference<AvatarView>>> dictionary = AvatarView.m_A;
			string key = a.A;
			List<WeakReference<AvatarView>> list;
			if (P_1 != null)
			{
				int num = 1;
				list = new List<WeakReference<AvatarView>>(num);
				CollectionsMarshal.SetCount(list, num);
				CollectionsMarshal.AsSpan(list)[0] = new WeakReference<AvatarView>(P_1);
			}
			else
			{
				list = new List<WeakReference<AvatarView>>();
			}
			dictionary[key] = list;
			a.A();
			return null;
		}
		return null;
	}

	private static BitmapSource? A(byte[]? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.StreamSource = new MemoryStream(P_0, writable: false);
			bitmapImage.DecodePixelHeight = 128;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception ex) when (((ex is NotSupportedException || ex is FileFormatException || ex is InvalidOperationException || ex is ArgumentException || ex is IOException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private void A()
	{
		double size = Size;
		double width = (base.Height = size);
		base.Width = width;
		base.CornerRadius = new CornerRadius(size * 0.28);
		base.Clip = new RectangleGeometry(new Rect(0.0, 0.0, size, size), size * 0.28, size * 0.28);
		ImageSource imageSource = A(Avatar, this);
		if (imageSource != null)
		{
			ImageSource source = imageSource;
			if (A(Avatar))
			{
				base.Background = null;
				Child = new Grid
				{
					Children = 
					{
						(UIElement)new Image
						{
							Source = source,
							Width = size,
							Height = size,
							Stretch = Stretch.UniformToFill
						},
						(UIElement)A(size)
					}
				};
				return;
			}
		}
		if (imageSource != null)
		{
			ImageSource source2 = imageSource;
			base.Background = null;
			Child = new Grid
			{
				Children = 
				{
					(UIElement)new Image
					{
						Source = source2,
						Width = size * 1.18,
						Height = size * 1.18,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Top,
						Margin = new Thickness((0.0 - size) * 0.09, (0.0 - size) * 0.03, (0.0 - size) * 0.09, (0.0 - size) * 0.15),
						Stretch = Stretch.Uniform
					},
					(UIElement)A(size)
				}
			};
		}
		else
		{
			(Color, Color) tuple = AvatarView.m_A[(int)((uint)B(Seed ?? NameText ?? string.Empty) % AvatarView.m_A.Length)];
			Color item = tuple.Item1;
			Color item2 = tuple.Item2;
			base.Background = new LinearGradientBrush(item, item2, 45.0);
			string text = (string.IsNullOrWhiteSpace(NameText) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aX() : char.ConvertFromUtf32(char.ConvertToUtf32(NameText.Trim(), 0)).ToUpperInvariant());
			Child = new Grid
			{
				Children = 
				{
					(UIElement)new TextBlock
					{
						Text = text,
						FontSize = size * 0.46,
						FontWeight = FontWeights.Bold,
						Foreground = Brushes.White,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center
					},
					(UIElement)A(size)
				}
			};
		}
	}

	private static Border A(double P_0)
	{
		return new Border
		{
			BorderThickness = new Thickness(1.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(26, 11, 28, 49)),
			CornerRadius = new CornerRadius(P_0 * 0.28),
			IsHitTestVisible = false
		};
	}

	private static int B(string P_0)
	{
		int num = 17;
		foreach (char c in P_0)
		{
			num = num * 31 + c;
		}
		return num;
	}

	private static Color A(int P_0)
	{
		return Color.FromRgb((byte)(P_0 >> 16), (byte)(P_0 >> 8), (byte)P_0);
	}

	static AvatarView()
	{
		List<string> list = new List<string>();
		list.AddRange(AvatarView.m_A);
		list.AddRange(AvatarView.m_A.Select((string P_0) => P_0 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BQ()));
		AvatarView.m_A = new F<string>(list);
		AvatarView.m_A = typeof(AvatarView).Assembly.GetName().Name;
		AvatarView.m_A = new Dictionary<string, List<WeakReference<AvatarView>>>();
		AvatarView.m_A = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(20L)
		};
	}
}
