using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using C;
using CBoard.Windows.App.Clipboard;

namespace C
{
	internal sealed class B(string Version, List<a> Items, bool Slides = false) : IEquatable<B>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly List<a> m_A;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(B);
			}
		}

		[JsonPropertyName("version")]
		public string Version
		{
			[CompilerGenerated]
			get
			{
				return this.Version;
			}
			[CompilerGenerated]
			init
			{
				this.Version = text;
			}
		}

		[JsonPropertyName("items")]
		public List<a> Items
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = list;
			}
		}

		[JsonPropertyName("slides")]
		public bool Slides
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

		public B(string Version, List<a> Items, bool Slides = false)
		{
			this.m_A = Version;
			this.m_A = Items;
			this.m_A = Slides;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMG());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMg());
			P_0.Append((object?)Version);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMH());
			P_0.Append(Items);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMh());
			P_0.Append(Slides.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(B? P_0, B? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(B? P_0, B? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<List<a>>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as B);
		}

		[CompilerGenerated]
		public bool Equals(B? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<List<a>>.Default.Equals(this.m_A, other.m_A))
				{
					return EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public B A()
		{
			return new B(this);
		}

		[CompilerGenerated]
		private B(B original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out List<a> P_1, out bool P_2)
		{
			P_0 = Version;
			P_1 = Items;
			P_2 = Slides;
		}
	}
	internal abstract class b : IEquatable<b>
	{
		public sealed class A : b, IEquatable<A>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return typeof(A);
				}
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aso());
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
				if (A(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			protected override bool A(StringBuilder P_0)
			{
				return base.A(P_0);
			}

			[CompilerGenerated]
			public static bool operator !=(A? P_0, A? P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(A? P_0, A? P_1)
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
				return base.GetHashCode();
			}

			[CompilerGenerated]
			public override bool Equals(object? obj)
			{
				return Equals(obj as A);
			}

			[CompilerGenerated]
			public sealed override bool Equals(b? other)
			{
				return Equals((object?)other);
			}

			[CompilerGenerated]
			public bool Equals(A? other)
			{
				if ((object)this != other)
				{
					return base.Equals(other);
				}
				return true;
			}

			[CompilerGenerated]
			public override A A()
			{
				return new A(this);
			}

			[CompilerGenerated]
			private A(A original)
				: base(original)
			{
			}

			public A()
			{
			}
		}

		public sealed class a : b, IEquatable<a>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return typeof(a);
				}
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asP());
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
				if (A(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			protected override bool A(StringBuilder P_0)
			{
				return base.A(P_0);
			}

			[CompilerGenerated]
			public static bool operator !=(a? P_0, a? P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(a? P_0, a? P_1)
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
				return base.GetHashCode();
			}

			[CompilerGenerated]
			public override bool Equals(object? obj)
			{
				return Equals(obj as a);
			}

			[CompilerGenerated]
			public sealed override bool Equals(b? other)
			{
				return Equals((object?)other);
			}

			[CompilerGenerated]
			public bool Equals(a? other)
			{
				if ((object)this != other)
				{
					return base.Equals(other);
				}
				return true;
			}

			[CompilerGenerated]
			public override a A()
			{
				return new a(this);
			}

			[CompilerGenerated]
			private a(a original)
				: base(original)
			{
			}

			public a()
			{
			}
		}

		public sealed class B(IReadOnlyList<global::C.B> Releases, Version From) : b, IEquatable<B>
		{
			[CompilerGenerated]
			private new readonly IReadOnlyList<global::C.B> m_A;

			[CompilerGenerated]
			private new readonly Version m_A;

			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return typeof(B);
				}
			}

			public IReadOnlyList<global::C.B> Releases
			{
				[CompilerGenerated]
				get
				{
					return this.Releases;
				}
				[CompilerGenerated]
				init
				{
					this.Releases = readOnlyList;
				}
			}

			public Version From
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
				[CompilerGenerated]
				init
				{
					this.m_A = version;
				}
			}

			public B(IReadOnlyList<global::C.B> Releases, Version From)
			{
				this.m_A = Releases;
				this.m_A = From;
				base._002Ector();
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asp());
				stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
				if (A(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			protected override bool A(StringBuilder P_0)
			{
				if (base.A(P_0))
				{
					P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.CI());
				}
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asQ());
				P_0.Append(Releases);
				P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.asq());
				P_0.Append(From);
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(B? P_0, B? P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(B? P_0, B? P_1)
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
				return (base.GetHashCode() * -1521134295 + EqualityComparer<IReadOnlyList<global::C.B>>.Default.GetHashCode(this.Releases)) * -1521134295 + EqualityComparer<Version>.Default.GetHashCode(this.m_A);
			}

			[CompilerGenerated]
			public override bool Equals(object? obj)
			{
				return Equals(obj as B);
			}

			[CompilerGenerated]
			public sealed override bool Equals(b? other)
			{
				return Equals((object?)other);
			}

			[CompilerGenerated]
			public bool Equals(B? other)
			{
				if ((object)this != other)
				{
					if (base.Equals(other) && EqualityComparer<IReadOnlyList<global::C.B>>.Default.Equals(this.Releases, other.Releases))
					{
						return EqualityComparer<Version>.Default.Equals(this.m_A, other.m_A);
					}
					return false;
				}
				return true;
			}

			[CompilerGenerated]
			public override B A()
			{
				return new B(this);
			}

			[CompilerGenerated]
			private B(B original)
				: base(original)
			{
				this.m_A = original.m_A;
				this.m_A = original.m_A;
			}

			[CompilerGenerated]
			public void A(out IReadOnlyList<global::C.B> P_0, out Version P_1)
			{
				P_0 = Releases;
				P_1 = From;
			}
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(b);
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMI());
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BH());
			if (A(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected virtual bool A(StringBuilder P_0)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator !=(b? P_0, b? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(b? P_0, b? P_1)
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
			return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as b);
		}

		[CompilerGenerated]
		public virtual bool Equals(b? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null)
				{
					return EqualityContract == other.EqualityContract;
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public abstract b A();

		[CompilerGenerated]
		protected b(b original)
		{
		}

		protected b()
		{
		}
	}
}
namespace c
{
	internal static class B
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<string, bool> A;

			internal bool A(string P_0)
			{
				if (!File.Exists(P_0))
				{
					return Directory.Exists(P_0);
				}
				return true;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public TimeProvider A;

			internal string A(global::C.V P_0, int P_1)
			{
				return global::c.B.A(P_0.Png, global::c.B.A(this.A.GetUtcNow(), (long)(P_1 + 1)), this.A);
			}
		}

		private static readonly string m_A = Path.Combine(Path.GetTempPath(), _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPK());

		private static readonly TimeSpan m_A = TimeSpan.FromMinutes(10L);

		public static DataObject? A(global::C.x P_0, TimeProvider P_1)
		{
			DataObject dataObject = new DataObject();
			switch (P_0.Kind)
			{
			case ClipboardKind.Text:
			{
				string text2 = P_0.Text;
				if (text2 != null)
				{
					dataObject.SetText(text2, TextDataFormat.UnicodeText);
					return dataObject;
				}
				break;
			}
			case ClipboardKind.Files:
			{
				IReadOnlyList<string> files = P_0.Files;
				if (files != null)
				{
					string[] array = a(files);
					if (array.Length == 0)
					{
						return null;
					}
					dataObject.SetFileDropList(B(array));
					return dataObject;
				}
				break;
			}
			case ClipboardKind.Image:
			{
				byte[] pngBytes = P_0.PngBytes;
				if (pngBytes != null)
				{
					dataObject.SetImage(global::C.W.a(pngBytes));
					string text = A(pngBytes, A(P_0.CopiedAt, P_0.Id), P_1);
					if (text != null)
					{
						dataObject.SetFileDropList(B(new global::A.f<string>(text)));
					}
					return dataObject;
				}
				break;
			}
			case ClipboardKind.Bundle:
				return A(global::C.v.A(P_0), P_1, true);
			}
			return null;
		}

		public static bool a(global::C.x P_0, TimeProvider P_1)
		{
			try
			{
				switch (P_0.Kind)
				{
				case ClipboardKind.Text:
				{
					string text = P_0.Text;
					if (text != null)
					{
						Clipboard.SetDataObject(new DataObject(DataFormats.UnicodeText, text), copy: true);
						return true;
					}
					break;
				}
				case ClipboardKind.Files:
				{
					IReadOnlyList<string> files = P_0.Files;
					if (files != null)
					{
						return A(files);
					}
					break;
				}
				case ClipboardKind.Image:
				{
					byte[] pngBytes = P_0.PngBytes;
					if (pngBytes != null)
					{
						DataObject dataObject = new DataObject();
						dataObject.SetImage(global::C.W.a(pngBytes));
						Clipboard.SetDataObject(dataObject, copy: true);
						return true;
					}
					break;
				}
				case ClipboardKind.Bundle:
					return A(global::C.v.A(P_0), P_1);
				}
				return false;
			}
			catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
			{
				return false;
			}
		}

		public static DataObject? A(global::C.v P_0, TimeProvider P_1, bool P_2 = false)
		{
			string[] array = a(P_0.Files);
			global::C.v v = P_0.A();
			v.Files = array;
			global::C.v v2 = v;
			if (v2.IsEmpty)
			{
				return null;
			}
			DataObject dataObject = new DataObject();
			if (v2.HasText)
			{
				dataObject.SetText(v2.Text, TextDataFormat.UnicodeText);
			}
			else if (v2.Images.Count == 1 && array.Length == 0)
			{
				byte[] png = v2.Images[0].Png;
				dataObject.SetImage(global::C.W.a(png));
				if (P_2)
				{
					string text = A(png, A(P_1.GetUtcNow(), 1L), P_1);
					if (text != null)
					{
						dataObject.SetFileDropList(B(new global::A.f<string>(text)));
					}
				}
			}
			else
			{
				string[] array2 = v2.Images.Select((global::C.V v3, int num) => A(v3.Png, A(P_1.GetUtcNow(), num + 1), P_1)).OfType<string>().Concat(array)
					.ToArray();
				if (array2.Length != 0)
				{
					dataObject.SetFileDropList(B(array2));
				}
			}
			if (v2.Images.Count > 0 || array.Length != 0)
			{
				dataObject.SetData(DataFormats.Html, global::C.u.A(global::C.u.A(v2)));
				dataObject.SetData(DataFormats.Rtf, global::C.u.a(v2));
			}
			return dataObject;
		}

		public static bool A(global::C.v P_0, TimeProvider P_1)
		{
			try
			{
				DataObject dataObject = A(P_0, P_1, false);
				if (dataObject == null)
				{
					return false;
				}
				Clipboard.SetDataObject(dataObject, copy: true);
				return true;
			}
			catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
			{
				return false;
			}
		}

		public static bool A(IEnumerable<string> P_0)
		{
			string[] array = a(P_0);
			if (array.Length == 0)
			{
				return false;
			}
			try
			{
				DataObject dataObject = new DataObject();
				dataObject.SetFileDropList(B(array));
				Clipboard.SetDataObject(dataObject, copy: true);
				return true;
			}
			catch (Exception ex) when (((ex is COMException || ex is InvalidOperationException || ex is ExternalException) ? 1 : 0) != 0)
			{
				return false;
			}
		}

		public static void A(TimeProvider P_0, bool P_1 = false)
		{
			try
			{
				if (!Directory.Exists(global::c.B.m_A))
				{
					return;
				}
				DateTime dateTime = P_0.GetUtcNow().UtcDateTime - global::c.B.m_A;
				foreach (string item in Directory.EnumerateFiles(global::c.B.m_A))
				{
					if (P_1 || File.GetLastWriteTimeUtc(item) < dateTime)
					{
						A(item);
					}
				}
				if (P_1 && !Directory.EnumerateFileSystemEntries(global::c.B.m_A).Any())
				{
					Directory.Delete(global::c.B.m_A);
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}

		private static string A(DateTimeOffset P_0, long P_1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPJ());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.LocalDateTime, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPj());
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bG());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aW());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		private static string? A(byte[] P_0, string P_1, TimeProvider P_2)
		{
			try
			{
				A(P_2);
				Directory.CreateDirectory(global::c.B.m_A);
				string text = Path.Combine(global::c.B.m_A, P_1);
				File.WriteAllBytes(text, P_0);
				return text;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return null;
			}
		}

		private static string[] a(IEnumerable<string> P_0)
		{
			return P_0.Where((string path) => File.Exists(path) || Directory.Exists(path)).ToArray();
		}

		private static StringCollection B(IEnumerable<string> P_0)
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(P_0.ToArray());
			return stringCollection;
		}

		private static void A(string P_0)
		{
			try
			{
				File.Delete(P_0);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
			}
		}
	}
	internal readonly struct b : IEquatable<b>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly Replay m_A;

		[CompilerGenerated]
		private readonly TimeSpan? m_A;

		public bool Swallow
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

		public Replay Replay
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = replay;
			}
		}

		public TimeSpan? Wait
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

		public b(bool Swallow, Replay Replay = Replay.None, TimeSpan? Wait = null)
		{
			this.m_A = Swallow;
			this.m_A = Replay;
			this.m_A = Wait;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPk());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPL());
			P_0.Append(Swallow.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPl());
			P_0.Append(Replay.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPM());
			P_0.Append(Wait.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(b P_0, b P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(b P_0, b P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<bool>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<Replay>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<TimeSpan?>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is b)
			{
				return Equals((b)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(b other)
		{
			if (EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<Replay>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<TimeSpan?>.Default.Equals(this.m_A, other.m_A);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out bool P_0, out Replay P_1, out TimeSpan? P_2)
		{
			P_0 = Swallow;
			P_1 = Replay;
			P_2 = Wait;
		}
	}
}
