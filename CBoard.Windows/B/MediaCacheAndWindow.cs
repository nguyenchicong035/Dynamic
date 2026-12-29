using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Island;

namespace B
{
	internal sealed class G(HttpClient http, string cacheDirectory)
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<char, bool> A;

			public static Func<f, TimeSpan> A;

			internal bool A(char P_0)
			{
				return CharUnicodeInfo.GetUnicodeCategory(P_0) != UnicodeCategory.NonSpacingMark;
			}

			internal TimeSpan A(f P_0)
			{
				return P_0.At;
			}
		}

		[CompilerGenerated]
		private HttpClient m_A = http;

		[CompilerGenerated]
		private string m_A = cacheDirectory;

		private const string m_a = "https://lrclib.net/api/";

		public async Task<IReadOnlyList<f>> A(string P_0, string P_1, TimeSpan P_2, CancellationToken P_3 = default(CancellationToken))
		{
			string text = System.IO.Path.Combine(this.cacheDirectory, A(P_0, P_1, P_2) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqJ());
			if (File.Exists(text))
			{
				return B(await File.ReadAllTextAsync(text, P_3));
			}
			string text2 = (await a(P_0, P_1, P_2, P_3)) ?? string.Empty;
			Directory.CreateDirectory(this.cacheDirectory);
			await File.WriteAllTextAsync(text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP(), text2, P_3);
			File.Move(text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adP(), text, overwrite: true);
			return B(text2);
		}

		private async Task<string?> a(string P_0, string P_1, TimeSpan P_2, CancellationToken P_3)
		{
			(string, string) tuple = A(P_0, P_1);
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			List<(string, string)> list = new List<(string, string)>();
			if (item2.Length > 0)
			{
				list.Add((item, item2));
			}
			(string, string)? tuple2 = a(item);
			if (tuple2.HasValue)
			{
				var (text, item3) = tuple2.GetValueOrDefault();
				list.Add((item3, text));
				if (item2.Length > 0)
				{
					list.Add((text, item2));
				}
			}
			foreach (var item6 in list)
			{
				string item4 = item6.Item1;
				string item5 = item6.Item2;
				string text2 = await B(item4, item5, P_2, P_3);
				if (text2 != null)
				{
					return text2;
				}
			}
			string text3 = (item2 + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA() + item).Trim();
			string text4 = await b(text3, item, P_2, P_3);
			if (text4 == null)
			{
				string text5 = A(text3);
				string text6 = ((!(text5 != text3)) ? null : (await b(text5, item, P_2, P_3)));
				text4 = text6;
			}
			return text4;
		}

		internal static string A(string P_0)
		{
			return new string(new ReadOnlySpan<char>((from ch in P_0.Normalize(NormalizationForm.FormD)
				where CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark
				select ch).ToArray())).Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormC);
		}

		private async Task<string?> B(string P_0, string P_1, TimeSpan P_2, CancellationToken P_3)
		{
			string text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqj() + Uri.EscapeDataString(P_0) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqK() + Uri.EscapeDataString(P_1);
			if (P_2 > TimeSpan.Zero)
			{
				text = text + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqk() + (int)Math.Round(P_2.TotalSeconds);
			}
			using HttpResponseMessage httpResponseMessage = await this.http.GetAsync(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqL() + text, P_3);
			if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
			{
				return null;
			}
			httpResponseMessage.EnsureSuccessStatusCode();
			using JsonDocument jsonDocument = JsonDocument.Parse(await httpResponseMessage.Content.ReadAsStringAsync(P_3));
			return A(jsonDocument.RootElement);
		}

		private async Task<string?> b(string P_0, string P_1, TimeSpan P_2, CancellationToken P_3)
		{
			using HttpResponseMessage httpResponseMessage = await this.http.GetAsync(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aql() + Uri.EscapeDataString(P_0), P_3);
			httpResponseMessage.EnsureSuccessStatusCode();
			using JsonDocument jsonDocument = JsonDocument.Parse(await httpResponseMessage.Content.ReadAsStringAsync(P_3));
			string text = A(P_1).ToLowerInvariant();
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				JsonElement value;
				string text2 = ((item.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqM(), out value) && value.ValueKind == JsonValueKind.String) ? A(value.GetString()).ToLowerInvariant() : string.Empty);
				if (text2.Length == 0 || (!text.Contains(text2) && !text2.Contains(text)))
				{
					continue;
				}
				JsonElement value2;
				double num = ((item.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqm(), out value2) && value2.ValueKind == JsonValueKind.Number) ? value2.GetDouble() : 0.0);
				if (!(P_2 > TimeSpan.Zero) || !(Math.Abs(num - P_2.TotalSeconds) > 3.0))
				{
					string text3 = A(item);
					if (text3 != null)
					{
						return text3;
					}
				}
			}
			return null;
		}

		private static string? A(JsonElement P_0)
		{
			if (!P_0.TryGetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEC(), out var value) || value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
			{
				return null;
			}
			return value.GetString();
		}

		internal static (string Song, string Singer) A(string P_0, string P_1)
		{
			string text = A().Replace(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA());
			text = text.Split('|')[0];
			string input = a().Replace(P_1, string.Empty);
			return (Song: B().Replace(text, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()).Trim(), Singer: B().Replace(input, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()).Trim());
		}

		private static (string Left, string Right)? a(string P_0)
		{
			string[] array = P_0.Split(new string[3]
			{
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEc(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aCh(),
				_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.dC()
			}, 2, StringSplitOptions.TrimEntries);
			if (array != null && array.Length == 2)
			{
				string text = array[0];
				if (text != null && text.Length > 0)
				{
					string text2 = array[1];
					if (text2 != null && text2.Length > 0)
					{
						return (text, text2);
					}
				}
			}
			return null;
		}

		internal static IReadOnlyList<f> B(string P_0)
		{
			List<f> list = new List<f>();
			string[] array = P_0.Split('\n');
			foreach (string text in array)
			{
				MatchCollection matchCollection = b().Matches(text);
				if (matchCollection.Count == 0)
				{
					continue;
				}
				string text2 = text.Substring(matchCollection[matchCollection.Count - 1].Index + matchCollection[matchCollection.Count - 1].Length).Trim();
				foreach (Match item in matchCollection)
				{
					TimeSpan at = TimeSpan.FromMinutes(int.Parse(item.Groups[1].Value, CultureInfo.InvariantCulture)) + TimeSpan.FromSeconds(double.Parse(item.Groups[2].Value.Replace(':', '.'), CultureInfo.InvariantCulture));
					list.Add(new f(at, (text2.Length > 0) ? text2 : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CM()));
				}
			}
			List<f> list2 = new List<f>();
			list2.AddRange(list.OrderBy((f f2) => f2.At));
			return new F<f>(list2);
		}

		internal static int A(IReadOnlyList<f> P_0, TimeSpan P_1)
		{
			int num;
			for (num = -1; num + 1 < P_0.Count && P_0[num + 1].At <= P_1; num++)
			{
			}
			return num;
		}

		private static string A(string P_0, string P_1, TimeSpan P_2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq());
			defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(P_2.TotalSeconds));
			string text = defaultInterpolatedStringHandler.ToStringAndClear().ToLowerInvariant();
			return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).Substring(0, 24);
		}

		[GeneratedRegex("\\s*[\\(\\[【（][^\\)\\]】）]*[\\)\\]】）]")]
		[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
		private static Regex A()
		{
			return global::A.G.A;
		}

		[GeneratedRegex("\\s*(-\\s*Topic|VEVO|Official)\\s*$", RegexOptions.IgnoreCase)]
		[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
		private static Regex a()
		{
			return global::A.g.A;
		}

		[GeneratedRegex("\\s+")]
		[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
		private static Regex B()
		{
			return global::A.H.A;
		}

		[GeneratedRegex("\\[(\\d{1,3}):(\\d{1,2}(?:[.:]\\d{1,3})?)\\]")]
		[GeneratedCode("System.Text.RegularExpressions.Generator", "10.0.14.42308")]
		private static Regex b()
		{
			return global::A.h.A;
		}
	}
	internal sealed class g(string Title, string Artist, string Source, BitmapSource? Artwork, bool IsPlaying, bool CanTogglePlayPause, bool CanNext, bool CanPrevious, TimeSpan Position, TimeSpan Duration, DateTimeOffset PositionUpdatedAt, DateTimeOffset? PausedAt) : IEquatable<g>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string B;

		[CompilerGenerated]
		private readonly BitmapSource? m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool a;

		[CompilerGenerated]
		private readonly bool B;

		[CompilerGenerated]
		private readonly bool b;

		[CompilerGenerated]
		private readonly TimeSpan m_A;

		[CompilerGenerated]
		private readonly TimeSpan a;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private readonly DateTimeOffset? m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(g);
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return this.Title;
			}
			[CompilerGenerated]
			init
			{
				this.Title = text;
			}
		}

		public string Artist
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = text;
			}
		}

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return this.B;
			}
			[CompilerGenerated]
			init
			{
				this.B = text;
			}
		}

		public BitmapSource? Artwork
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = bitmapSource;
			}
		}

		public bool IsPlaying
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public bool CanTogglePlayPause
		{
			[CompilerGenerated]
			get
			{
				return this.a;
			}
			[CompilerGenerated]
			init
			{
				this.a = flag;
			}
		}

		public bool CanNext
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = flag;
			}
		}

		public bool CanPrevious
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = flag;
			}
		}

		public TimeSpan Position
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = timeSpan;
			}
		}

		public TimeSpan Duration
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = timeSpan;
			}
		}

		public DateTimeOffset PositionUpdatedAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public DateTimeOffset? PausedAt
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = dateTimeOffset;
			}
		}

		public g(string Title, string Artist, string Source, BitmapSource? Artwork, bool IsPlaying, bool CanTogglePlayPause, bool CanNext, bool CanPrevious, TimeSpan Position, TimeSpan Duration, DateTimeOffset PositionUpdatedAt, DateTimeOffset? PausedAt)
		{
			this.m_A = Title;
			this.a = Artist;
			this.B = Source;
			this.m_A = Artwork;
			this.m_A = IsPlaying;
			this.a = CanTogglePlayPause;
			B = CanNext;
			b = CanPrevious;
			this.m_A = Position;
			a = Duration;
			this.m_A = PositionUpdatedAt;
			this.m_A = PausedAt;
			base._002Ector();
		}

		public TimeSpan A(DateTimeOffset P_0)
		{
			TimeSpan timeSpan = (IsPlaying ? (Position + (P_0 - PositionUpdatedAt)) : Position);
			if (timeSpan < TimeSpan.Zero)
			{
				return TimeSpan.Zero;
			}
			if (!(Duration > TimeSpan.Zero) || !(timeSpan > Duration))
			{
				return timeSpan;
			}
			return Duration;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aED());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.EV());
			P_0.Append((object?)Title);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEd());
			P_0.Append((object?)Artist);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEE());
			P_0.Append((object?)Source);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEe());
			P_0.Append(Artwork);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEF());
			P_0.Append(IsPlaying.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEf());
			P_0.Append(CanTogglePlayPause.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEG());
			P_0.Append(CanNext.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEg());
			P_0.Append(CanPrevious.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEH());
			P_0.Append(Position.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEh());
			P_0.Append(Duration.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEI());
			P_0.Append(PositionUpdatedAt.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aEi());
			P_0.Append(PausedAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(g? P_0, g? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(g? P_0, g? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.B)) * -1521134295 + EqualityComparer<BitmapSource>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as g);
		}

		[CompilerGenerated]
		public bool Equals(g? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Title, other.Title) && EqualityComparer<string>.Default.Equals(this.a, other.a) && EqualityComparer<string>.Default.Equals(this.B, other.B) && EqualityComparer<BitmapSource>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.a, other.a) && EqualityComparer<bool>.Default.Equals(B, other.B) && EqualityComparer<bool>.Default.Equals(b, other.b) && EqualityComparer<TimeSpan>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<TimeSpan>.Default.Equals(a, other.a) && EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public g A()
		{
			return new g(this);
		}

		[CompilerGenerated]
		private g(g original)
		{
			this.m_A = original.m_A;
			this.a = original.a;
			this.B = original.B;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.a = original.a;
			B = original.B;
			b = original.b;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string P_2, out BitmapSource? Artwork, out bool P_4, out bool P_5, out bool P_6, out bool P_7, out TimeSpan P_8, out TimeSpan P_9, out DateTimeOffset P_10, out DateTimeOffset? P_11)
		{
			P_0 = Title;
			P_1 = Artist;
			P_2 = Source;
			Artwork = this.Artwork;
			P_4 = IsPlaying;
			P_5 = CanTogglePlayPause;
			P_6 = CanNext;
			P_7 = CanPrevious;
			P_8 = Position;
			P_9 = Duration;
			P_10 = PositionUpdatedAt;
			P_11 = PausedAt;
		}
	}
}
namespace b
{
	internal readonly struct G : IEquatable<G>
	{
		[CompilerGenerated]
		private readonly Rect m_A;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly double a;

		public Rect Bounds
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = rect;
			}
		}

		public double CornerRadius
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = num;
			}
		}

		public bool Morphing
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = flag;
			}
		}

		public double Size
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = num;
			}
		}

		public G(Rect Bounds, double CornerRadius, bool Morphing = false, double Size = 1.0)
		{
			this.m_A = Bounds;
			this.m_A = CornerRadius;
			this.m_A = Morphing;
			a = Size;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIY());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A(StringBuilder P_0)
		{
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIy());
			P_0.Append(Bounds.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIZ());
			P_0.Append(CornerRadius.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aIz());
			P_0.Append(Morphing.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ads());
			P_0.Append(Size.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(G P_0, G P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(G P_0, G P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Rect>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is G)
			{
				return Equals((G)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(G other)
		{
			if (EqualityComparer<Rect>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<double>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<double>.Default.Equals(a, other.a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out Rect P_0, out double P_1, out bool P_2, out double P_3)
		{
			P_0 = Bounds;
			P_1 = CornerRadius;
			P_2 = Morphing;
			P_3 = Size;
		}
	}
	internal sealed class g : Window
	{
		private enum Phase
		{
			Hidden,
			Emerge,
			Beside,
			Return,
			Hop,
			LeaveBubble,
			Roam
		}

		private enum RoamMode
		{
			Idle,
			Walk,
			Chase
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class B
		{
			public static readonly B A = new B();

			public static Func<Rect, double> A;

			public static Func<Rect, double> a;

			public static Func<Rect, double> B;

			internal double A(Rect P_0)
			{
				return P_0.Left;
			}

			internal double a(Rect P_0)
			{
				return P_0.Left;
			}

			internal double B(Rect P_0)
			{
				return P_0.Right;
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public double A;

			internal double A(Rect P_0)
			{
				if (!(this.A < P_0.Left))
				{
					if (!(this.A >= P_0.Right))
					{
						return 0.0;
					}
					return this.A - P_0.Right + 1.0;
				}
				return P_0.Left - this.A;
			}
		}

		private const double m_A = 40.0;

		private const double m_a = 30.0;

		private const double m_B = 140.0;

		private const double m_b = 10.0;

		private const double m_C = 20.0;

		private const double m_c = 8.0;

		private const double m_D = 5.0;

		private const double m_d = 12.0;

		private const double m_E = 17.0;

		private const double e = 0.35;

		private const double F = 0.9;

		private const double f = 0.7;

		private const double G = 0.75;

		private const double m_g = 0.3;

		private const double H = 0.15;

		private const double h = 1.8;

		private static readonly TimeSpan m_A = TimeSpan.FromSeconds(3L);

		private const double I = 0.35;

		private readonly Func<G> m_A;

		private readonly F m_A = new F();

		private readonly Ellipse m_A;

		private readonly DropShadowEffect m_A = new DropShadowEffect
		{
			BlurRadius = 10.0,
			ShadowDepth = 2.0,
			Opacity = 0.35
		};

		private readonly ScaleTransform m_A = new ScaleTransform(0.0, 0.0);

		private readonly RotateTransform m_A = new RotateTransform(0.0);

		private readonly PetView m_A = new PetView
		{
			Width = 30.0,
			Height = 30.0
		};

		private readonly ScaleTransform m_a = new ScaleTransform(1.0, 1.0);

		private readonly ScaleTransform m_B = new ScaleTransform(1.0, 1.0);

		private readonly DropShadowEffect m_a = new DropShadowEffect
		{
			Color = Colors.White,
			BlurRadius = 8.0,
			ShadowDepth = 0.0,
			Opacity = 0.0
		};

		private readonly Stopwatch m_A = Stopwatch.StartNew();

		private nint m_A;

		private double i = 1.0;

		private double J = 1.0;

		private Phase m_A;

		private TimeSpan m_a;

		private TimeSpan m_B;

		private PetGoal m_A;

		private PetStyle m_A = PetStyle.Roaming;

		private bool m_A;

		private System.Windows.Point m_A;

		private System.Windows.Point m_a;

		private double j = 1.0;

		private double m_K = 1.0;

		private double k;

		private double L = 1.0;

		private double l;

		private double M;

		private bool m_a;

		private bool m_B;

		private double m;

		private bool m_b;

		private bool m_C;

		private RoamMode m_A;

		private TimeSpan m_b;

		private TimeSpan m_C;

		private System.Windows.Point m_B;

		private Vector m_A;

		private double N = 1.0;

		private double n = 1.0;

		private TimeSpan m_c;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action? m_a;

		private bool m_c;

		[CompilerGenerated]
		private Action? m_B;

		[CompilerGenerated]
		private Action? m_b;

		[CompilerGenerated]
		private Action? m_C;

		public bool IsAway => this.m_A != Phase.Hidden;

		private double K => i * J;

		public event Action? Departed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_A;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? Returning
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_a;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_a, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? Arrived
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_B;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_B, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? Touched
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_b;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_b, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action? Snapped
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_C;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_C, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public g(Func<G> anchor)
		{
			this.m_A = anchor;
			base.WindowStyle = WindowStyle.None;
			base.AllowsTransparency = true;
			base.Background = System.Windows.Media.Brushes.Transparent;
			base.Topmost = true;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.ResizeMode = ResizeMode.NoResize;
			base.Width = 140.0;
			base.Height = 140.0;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			this.m_A = new Ellipse
			{
				Width = 40.0,
				Height = 40.0,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				RenderTransform = new TransformGroup
				{
					Children = 
					{
						(Transform)this.m_A,
						(Transform)this.m_A
					}
				},
				Effect = this.m_A
			};
			this.m_A.SetResourceReference(Shape.FillProperty, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeV());
			Canvas.SetLeft(this.m_A, 50.0);
			Canvas.SetTop(this.m_A, 50.0);
			this.m_A.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
			this.m_A.RenderTransform = this.m_a;
			this.m_A.Effect = this.m_a;
			this.m_A.IsHitTestVisible = true;
			this.m_A.Cursor = System.Windows.Input.Cursors.Hand;
			this.m_A.MouseLeftButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
			{
				if (this.m_A == Phase.Roam)
				{
					N = Math.Min(1.8, N + 0.15);
					this.m_c = this.m_A.Elapsed;
					P_1.Handled = true;
				}
			};
			Canvas.SetLeft(this.m_A, 55.0);
			Canvas.SetTop(this.m_A, 55.0);
			base.Content = new Canvas
			{
				Width = 140.0,
				Height = 140.0,
				RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
				RenderTransform = this.m_B,
				Children = 
				{
					(UIElement)this.m_A.Element,
					(UIElement)this.m_A,
					(UIElement)this.m_A
				}
			};
			base.SourceInitialized += delegate
			{
				global::b.f.A(new WindowInteropHelper(this).Handle, true, false);
			};
		}

		public void A(PetGoal P_0)
		{
			this.m_A = P_0;
			if (P_0 != PetGoal.Docked)
			{
				this.m_A = ((P_0 != PetGoal.Beside) ? PetStyle.Roaming : PetStyle.Listening);
			}
			if (this.m_A != Phase.Hidden)
			{
				C();
			}
			B();
		}

		public void A()
		{
			this.m_A.a();
		}

		public void A(double P_0)
		{
			this.m_A.A(P_0);
		}

		public void a()
		{
			this.m_A = PetGoal.Docked;
			if (this.m_A != Phase.Hidden)
			{
				this.m_A = Phase.Hidden;
				this.m_c = false;
				D();
				Hide();
				this.m_B?.Invoke();
			}
		}

		private void B()
		{
			switch (this.m_A)
			{
			case Phase.Hidden:
				if (this.m_A != PetGoal.Docked)
				{
					b();
				}
				break;
			case Phase.Beside:
				if (this.m_A == PetGoal.Docked)
				{
					if (!this.m_c)
					{
						this.m_c = true;
						this.m_a?.Invoke();
					}
					if (!this.m_A().Morphing)
					{
						this.m_c = false;
						A(Phase.Return);
						this.m_b = false;
						this.m_C = false;
					}
				}
				else if (this.m_A == PetGoal.Roam)
				{
					A(Phase.LeaveBubble);
				}
				break;
			case Phase.Roam:
				if (this.m_A != PetGoal.Roam)
				{
					this.m_a = this.m_A;
					A(Phase.Hop);
				}
				break;
			}
		}

		private void A(Phase P_0)
		{
			this.m_A = P_0;
			this.m_a = this.m_A.Elapsed;
			global::b.f.B(this.m_A, P_0 != Phase.Roam);
		}

		private void b()
		{
			this.m_A = global::b.f.A(this);
			if (global::b.f.A(this.m_A, out var size))
			{
				i = Math.Max(0.5, size.Width / 140.0);
			}
			this.m_B = false;
			this.m_c = false;
			this.m_a = false;
			j = (this.m_K = 0.0);
			L = 0.0;
			l = 0.0;
			n = (N = 1.0);
			this.m_A.Walking = false;
			C();
			G g2 = this.m_A();
			J = g2.Size;
			System.Windows.Point item = B(g2).Edge;
			this.m_A = item;
			global::b.f.A(this.m_A, this.m_A, true);
			A(Phase.Emerge);
			Show();
			global::b.f.A(this.m_A, this.m_A, true);
			c();
			this.m_A?.Invoke();
		}

		private void C()
		{
			this.m_A.Mood = ((this.m_A == PetStyle.Listening) ? PetMood.Listening : PetMood.Roaming);
		}

		private void c()
		{
			if (!this.m_A)
			{
				this.m_A = true;
				this.m_B = this.m_A.Elapsed;
				CompositionTarget.Rendering += OnFrame;
			}
		}

		private void D()
		{
			if (this.m_A)
			{
				this.m_A = false;
				CompositionTarget.Rendering -= OnFrame;
			}
		}

		protected override void OnClosed(EventArgs e)
		{
			this.m_A = Phase.Hidden;
			D();
			base.OnClosed(e);
		}

		private void OnFrame(object? sender, EventArgs e)
		{
			if (this.m_A == Phase.Hidden)
			{
				D();
				return;
			}
			TimeSpan elapsed = this.m_A.Elapsed;
			double num = Math.Clamp((elapsed - this.m_B).TotalSeconds, 0.001, 0.05);
			this.m_B = elapsed;
			double totalSeconds = (elapsed - this.m_a).TotalSeconds;
			G g2 = this.m_A();
			J = g2.Size;
			this.m_a = false;
			switch (this.m_A)
			{
			case Phase.Emerge:
				a(g2, totalSeconds);
				break;
			case Phase.Beside:
				B(g2, num);
				break;
			case Phase.Return:
				b(g2, totalSeconds);
				break;
			case Phase.Hop:
				C(g2, totalSeconds);
				break;
			case Phase.LeaveBubble:
				a(totalSeconds);
				break;
			case Phase.Roam:
				A(elapsed, num);
				break;
			}
			if (this.m_A != Phase.Hidden)
			{
				E();
			}
		}

		private System.Windows.Point A(G P_0)
		{
			return new System.Windows.Point(P_0.Bounds.Left - 30.0 * K, A(P_0.Bounds.Top, Math.Min(a(P_0).Top, P_0.Bounds.Top) / i, i, J));
		}

		private static Rect a(G P_0)
		{
			return global::b.f.A(new System.Windows.Point(P_0.Bounds.Left + P_0.Bounds.Width / 2.0, P_0.Bounds.Top + P_0.Bounds.Height / 2.0));
		}

		internal static double A(double P_0, double P_1, double P_2, double P_3)
		{
			return Math.Max(P_0 + 20.0 * P_2 * P_3, (P_1 + 8.0 + 20.0 * P_3) * P_2);
		}

		private System.Windows.Point A(G P_0, double P_1)
		{
			double num = P_0.Bounds.Top + 4.0 * K;
			double max = Math.Max(num, P_0.Bounds.Bottom - 4.0 * K);
			return new System.Windows.Point(P_0.Bounds.Left + 5.0 * K, Math.Clamp(P_1, num, max));
		}

		private (System.Windows.Point Edge, Vector Out, double Length) B(G P_0)
		{
			System.Windows.Point point = A(P_0);
			System.Windows.Point point2 = A(P_0, point.Y);
			Vector vector = point - point2;
			double length = vector.Length;
			if (!(length > 1.0))
			{
				return (Edge: point2, Out: new Vector(-1.0, 0.0), Length: 1.0);
			}
			return (Edge: point2, Out: vector / length, Length: length);
		}

		private void a(G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.9);
			(System.Windows.Point Edge, Vector Out, double Length) tuple = B(P_0);
			System.Windows.Point item = tuple.Edge;
			Vector item2 = tuple.Out;
			double item3 = tuple.Length;
			double num2 = 20.0 * K;
			double num3 = ((num < 0.6) ? (1.4 * B(num / 0.6)) : (1.4 - 0.4 * b((num - 0.6) / 0.4)));
			double num4 = item3 * num3;
			double num5 = B(num / 0.35);
			this.m_A = item + item2 * num4;
			double num8;
			if (!this.m_B)
			{
				double num6 = num4 - num2 * num5;
				double num7 = Math.Clamp(num6 / (17.0 * K), 0.0, 1.0);
				num8 = 1.0 + 0.3 * num7;
				M = 1.0 - B(num7);
				if (num > 0.2 && num6 > 17.0 * K)
				{
					this.m_B = true;
					m = P_1;
					this.m_C?.Invoke();
				}
			}
			else
			{
				num8 = 1.0 + 0.3 * Math.Exp((0.0 - (P_1 - m)) * 9.0);
				M = 0.0;
			}
			j = num5 * num8;
			this.m_K = num5 / Math.Sqrt(num8);
			k = Math.Atan2(item2.Y, item2.X) * 180.0 / Math.PI;
			L = num5;
			l = 0.0;
			if (!this.m_B && num5 > 0.04)
			{
				this.m_a = this.m_A.A(this.m_A, 140.0, K, this.m_A, num2 * this.m_K, num2 * j, item, item2, c(P_0, num2 * this.m_K), M, num2, 6.0 * K);
			}
			if (num >= 1.0)
			{
				A(Phase.Beside);
				B();
			}
		}

		private void B(G P_0, double P_1)
		{
			System.Windows.Point point = A(P_0);
			double num = 1.0 - Math.Exp((0.0 - P_1) * 16.0);
			this.m_A = new System.Windows.Point(this.m_A.X + (point.X - this.m_A.X) * num, this.m_A.Y + (point.Y - this.m_A.Y) * num);
			j = (this.m_K = 1.0);
			k = 0.0;
			L = 1.0;
			l = 0.0;
			M = 0.0;
			B();
		}

		private void b(G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.7);
			(System.Windows.Point Edge, Vector Out, double Length) tuple = B(P_0);
			System.Windows.Point item = tuple.Edge;
			Vector item2 = tuple.Out;
			double num2 = 20.0 * K;
			double num3 = 10.0 * K;
			double num4 = 1.0 + 0.1 * Math.Sin(Math.PI * Math.Min(1.0, num / 0.8));
			double num5 = 1.0 - 0.95 * B((num - 0.4) / 0.45);
			j = num4 * num5;
			this.m_K = num5 / Math.Sqrt(num4);
			double num6 = num2 * j;
			double num7 = ((num < 0.55) ? (num3 * (1.0 - 0.6 * B(num / 0.55))) : (num3 * 0.4 + (0.0 - 0.3 * num2 - num6 - num3 * 0.4) * B((num - 0.55) / 0.4)));
			System.Windows.Point point = new System.Windows.Point(P_0.Bounds.Left, item.Y);
			this.m_A = point + item2 * (num6 + num7);
			k = Math.Atan2(item2.Y, item2.X) * 180.0 / Math.PI;
			L = num5;
			l = 0.0;
			M = B(num / 0.7);
			this.m_a = this.m_A.A(this.m_A, 140.0, K, this.m_A, num2 * this.m_K, num6, item, item2, c(P_0, num2 * this.m_K), M, num2, 6.0 * K);
			if (!this.m_b)
			{
				this.m_b = true;
				this.m_b?.Invoke();
			}
			if (!this.m_C && num >= 0.8)
			{
				this.m_C = true;
				this.m_B?.Invoke();
			}
			if (num >= 1.0)
			{
				this.m_A = Phase.Hidden;
				D();
				Hide();
				if (!this.m_C)
				{
					this.m_B?.Invoke();
				}
				B();
			}
		}

		private void C(G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.75);
			System.Windows.Point point = A(P_0);
			double num2 = 0.7 * B(num) + 0.3 * num;
			Vector vector = point - this.m_a;
			System.Windows.Point point2 = new System.Windows.Point((this.m_a.X + point.X) / 2.0, Math.Min(this.m_a.Y, point.Y) - (0.25 * vector.Length + 70.0 * K));
			this.m_A = A(this.m_a, point2, point, num2);
			Vector vector2 = a(this.m_a, point2, point, num2);
			if (vector2.LengthSquared > 1E-06)
			{
				k = Math.Atan2(vector2.Y, vector2.X) * 180.0 / Math.PI;
			}
			double num3 = B(num / 0.55);
			double num4 = Math.Sin(Math.PI * num);
			j = num3 * (1.0 + 0.2 * num4);
			this.m_K = num3 / (1.0 + 0.12 * num4);
			L = 1.0 + (n - 1.0) * (1.0 - num3);
			l = 1.0 - num3;
			M = 0.0;
			this.m_A.Walking = false;
			if (num >= 1.0)
			{
				n = (N = 1.0);
				A(Phase.Beside);
				B();
			}
		}

		private void a(double P_0)
		{
			double num = Math.Min(1.0, P_0 / 0.3);
			double num2 = 1.0 - B(num);
			j = (this.m_K = num2);
			k = 0.0;
			L = 1.0;
			l = B(num);
			M = 0.0;
			if (num >= 1.0)
			{
				A(Phase.Roam);
				this.m_A = RoamMode.Idle;
				this.m_b = this.m_A.Elapsed + TimeSpan.FromSeconds(1.2);
				this.m_A = default(Vector);
				this.m_A.Walking = false;
			}
		}

		private void A(TimeSpan P_0, double P_1)
		{
			j = (this.m_K = 0.0);
			k = 0.0;
			if (P_0 - this.m_c > global::b.g.m_A)
			{
				N = Math.Max(1.0, N - 0.35 * P_1);
			}
			n += (N - n) * (1.0 - Math.Exp((0.0 - P_1) * 10.0));
			L = n;
			l = 1.0;
			M = 0.0;
			List<Rect> list = d();
			double num = 15.0 * K;
			double num2 = K;
			switch (this.m_A)
			{
			case RoamMode.Idle:
				this.m_A *= Math.Exp((0.0 - P_1) * 10.0);
				if (P_0 >= this.m_b)
				{
					if (Random.Shared.NextDouble() < 0.3)
					{
						this.m_A = RoamMode.Chase;
						this.m_C = P_0 + TimeSpan.FromSeconds(6.0 + Random.Shared.NextDouble() * 6.0);
					}
					else
					{
						Rect rect = list[Random.Shared.Next(list.Count)];
						this.m_A = RoamMode.Walk;
						this.m_B = A(list, new System.Windows.Point(rect.Left + Random.Shared.NextDouble() * rect.Width, rect.Top + Random.Shared.NextDouble() * rect.Height), num);
					}
				}
				break;
			case RoamMode.Walk:
			{
				Vector vector2 = this.m_B - this.m_A;
				double length2 = vector2.Length;
				if (length2 < 8.0 * num2)
				{
					this.m_A = RoamMode.Idle;
					this.m_b = P_0 + TimeSpan.FromSeconds(1.5 + Random.Shared.NextDouble() * 3.0);
				}
				else
				{
					double num4 = 130.0 * num2 * Math.Min(1.0, 0.25 + length2 / (60.0 * num2));
					A(vector2 / length2 * num4, P_1, 6.0);
				}
				break;
			}
			case RoamMode.Chase:
			{
				if (!global::b.f.A(out System.Windows.Point point) || P_0 >= this.m_C)
				{
					this.m_A = RoamMode.Idle;
					this.m_b = P_0 + TimeSpan.FromSeconds(1.5);
					break;
				}
				Vector vector = new System.Windows.Point(point.X + 46.0 * num2, point.Y + 40.0 * num2) - this.m_A;
				double length = vector.Length;
				double num3 = ((length < 30.0 * num2) ? 0.0 : Math.Min(360.0 * num2, length * 3.2));
				A((length > 0.5) ? (vector / length * num3) : default(Vector), P_1, 9.0);
				break;
			}
			}
			this.m_A += this.m_A * P_1;
			this.m_A = A(list, this.m_A, num);
			bool walking = this.m_A.Length > 14.0 * num2;
			this.m_A.Walking = walking;
			if (Math.Abs(this.m_A.X) > 8.0 * num2)
			{
				this.m_A.Facing = this.m_A.X;
			}
			B();
		}

		private void A(Vector P_0, double P_1, double P_2)
		{
			double num = 1.0 - Math.Exp((0.0 - P_1) * P_2);
			this.m_A += (P_0 - this.m_A) * num;
		}

		private List<Rect> d()
		{
			return Screen.AllScreens.Select(delegate(Screen P_0)
			{
				System.Drawing.Rectangle workingArea = P_0.WorkingArea;
				double num = (double)workingArea.Top + 90.0 * i;
				return new Rect(workingArea.Left, num, workingArea.Width, Math.Max(1.0, (double)workingArea.Bottom - num));
			}).ToList();
		}

		internal static System.Windows.Point A(IReadOnlyList<Rect> P_0, System.Windows.Point P_1, double P_2)
		{
			double A = Math.Clamp(P_1.X, P_0.Min((Rect rect2) => rect2.Left) + P_2, Math.Max(P_0.Min((Rect rect2) => rect2.Left) + P_2, P_0.Max((Rect rect2) => rect2.Right) - P_2));
			Rect rect = P_0.MinBy((Rect rect2) => (!(A < rect2.Left)) ? ((!(A >= rect2.Right)) ? 0.0 : (A - rect2.Right + 1.0)) : (rect2.Left - A));
			return new System.Windows.Point(A, Math.Clamp(P_1.Y, rect.Top, Math.Max(rect.Top, rect.Bottom - P_2)));
		}

		private void E()
		{
			if (!this.m_a)
			{
				this.m_A.A();
			}
			this.m_A.Opacity = 0.35 * (1.0 - (this.m_a ? Math.Min(1.0, M * 3.0) : 0.0));
			this.m_A.ScaleX = Math.Max(0.0, j);
			this.m_A.ScaleY = Math.Max(0.0, this.m_K);
			this.m_A.Angle = k;
			ScaleTransform scaleTransform = this.m_B;
			double scaleX = (this.m_B.ScaleY = J);
			scaleTransform.ScaleX = scaleX;
			double num2 = Math.Max(0.0, L);
			ScaleTransform scaleTransform2 = this.m_a;
			scaleX = (this.m_a.ScaleY = num2);
			scaleTransform2.ScaleX = scaleX;
			this.m_a.Opacity = Math.Clamp(l, 0.0, 1.0) * 0.85;
			global::b.f.A(this.m_A, this.m_A, false);
		}

		private double c(G P_0, double P_1)
		{
			return Math.Min(b(P_0), Math.Max(1.5 * K, P_1));
		}

		private double b(G P_0)
		{
			return Math.Max(12.0 * K, Math.Max(0.0, P_0.Bounds.Height / 2.0 - P_0.CornerRadius) + 6.0 * K);
		}

		private static double B(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return P_0 * P_0 * (3.0 - 2.0 * P_0);
		}

		private static double b(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return 1.0 - (1.0 - P_0) * (1.0 - P_0);
		}

		private static System.Windows.Point A(System.Windows.Point P_0, System.Windows.Point P_1, System.Windows.Point P_2, double P_3)
		{
			double num = 1.0 - P_3;
			return new System.Windows.Point(num * num * P_0.X + 2.0 * num * P_3 * P_1.X + P_3 * P_3 * P_2.X, num * num * P_0.Y + 2.0 * num * P_3 * P_1.Y + P_3 * P_3 * P_2.Y);
		}

		private static Vector a(System.Windows.Point P_0, System.Windows.Point P_1, System.Windows.Point P_2, double P_3)
		{
			return 2.0 * (1.0 - P_3) * (P_1 - P_0) + 2.0 * P_3 * (P_2 - P_1);
		}

		[CompilerGenerated]
		private void A(object P_0, MouseButtonEventArgs P_1)
		{
			if (this.m_A == Phase.Roam)
			{
				N = Math.Min(1.8, N + 0.15);
				this.m_c = this.m_A.Elapsed;
				P_1.Handled = true;
			}
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			global::b.f.A(new WindowInteropHelper(this).Handle, true, false);
		}

		[CompilerGenerated]
		private Rect A(Screen P_0)
		{
			System.Drawing.Rectangle workingArea = P_0.WorkingArea;
			double num = (double)workingArea.Top + 90.0 * i;
			return new Rect(workingArea.Left, num, workingArea.Width, Math.Max(1.0, (double)workingArea.Bottom - num));
		}
	}
}
