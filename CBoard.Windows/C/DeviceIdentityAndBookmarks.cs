using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.Core.Storage;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace C
{
	internal static class F
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<JsonElement, bool> A;

			internal bool A(JsonElement P_0)
			{
				return P_0.GetString() == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amG();
			}
		}

		internal const string A = "BMdj0Q7GJ3HaA9nX505B15AK6C1_KoZRlrOWDNvzwgg71cgfA-GrHRP3j3IFBKkEmwz_ORMq-I_sPBMIPkJ4vJg";

		private const string a = "https://share.ciiboard.com";

		private const string B = "ciiboard-ios-premium";

		private static readonly Lazy<string> m_A = new Lazy<string>(A);

		public static string DeviceId => F.m_A.Value;

		public static DateTimeOffset? A(string? token, string P_1, DateTimeOffset P_2, string P_3 = "BMdj0Q7GJ3HaA9nX505B15AK6C1_KoZRlrOWDNvzwgg71cgfA-GrHRP3j3IFBKkEmwz_ORMq-I_sPBMIPkJ4vJg")
		{
			string[] array = token?.Split('.');
			if (array == null || array.Length != 3)
			{
				return null;
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(Base64Url.DecodeFromChars(array[0].AsSpan()));
				if (jsonDocument.RootElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ame()).GetString() != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amF())
				{
					return null;
				}
				byte[] array2 = Base64Url.DecodeFromChars(P_3.AsSpan());
				using ECDsa eCDsa = ECDsa.Create(new ECParameters
				{
					Curve = ECCurve.NamedCurves.nistP256,
					Q = new ECPoint
					{
						X = array2[1..33],
						Y = array2[33..65]
					}
				});
				byte[] bytes = Encoding.ASCII.GetBytes(array[0] + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB() + array[1]);
				if (!eCDsa.VerifyData(bytes, Base64Url.DecodeFromChars(array[2].AsSpan()), HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation))
				{
					return null;
				}
				using JsonDocument jsonDocument2 = JsonDocument.Parse(Base64Url.DecodeFromChars(array[1].AsSpan()));
				JsonElement rootElement = jsonDocument2.RootElement;
				JsonElement property = rootElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amf());
				bool flag = ((property.ValueKind == JsonValueKind.Array) ? property.EnumerateArray().Any((JsonElement jsonElement) => jsonElement.GetString() == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amG()) : (property.GetString() == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amG()));
				if (rootElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amg()).GetString() != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amH() || !flag || rootElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amh()).GetString() != P_1)
				{
					return null;
				}
				DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(rootElement.GetProperty(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amI()).GetInt64());
				return (dateTimeOffset > P_2) ? new DateTimeOffset?(dateTimeOffset) : ((DateTimeOffset?)null);
			}
			catch (Exception ex) when (((ex is FormatException || ex is JsonException || ex is CryptographicException || ex is KeyNotFoundException || ex is InvalidOperationException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				return null;
			}
		}

		private static string A()
		{
			string text = null;
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ami());
				text = registryKey?.GetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amJ()) as string;
			}
			catch (Exception ex) when (((ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) ? 1 : 0) != 0)
			{
			}
			string text2 = WindowsIdentity.GetCurrent().User?.Value ?? Environment.UserName;
			return Base64Url.EncodeToString(SHA256.HashData(Encoding.UTF8.GetBytes(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amj() + (text ?? Environment.MachineName) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Cf() + text2)));
		}
	}
	internal sealed class f : IDisposable
	{
		[CompilerGenerated]
		private sealed class A
		{
			public Action A;

			internal void A(object? P_0, bool P_1)
			{
				this.A();
			}
		}

		private static readonly string m_A;

		private static readonly string a;

		internal static readonly string B;

		private const int m_A = 65536;

		private readonly Mutex m_A;

		private readonly EventWaitHandle m_A;

		private readonly RegisteredWaitHandle? m_A;

		private readonly CancellationTokenSource m_A = new CancellationTokenSource();

		private static int A()
		{
			using Process process = Process.GetCurrentProcess();
			return process.SessionId;
		}

		private f(Mutex mutex, EventWaitHandle showEvent, Action onShowRequested, Action<string> onOpenRequested)
		{
			this.m_A = mutex;
			this.m_A = showEvent;
			this.m_A = ThreadPool.RegisterWaitForSingleObject(showEvent, delegate
			{
				onShowRequested();
			}, null, -1, executeOnlyOnce: false);
			A(B, onOpenRequested, this.m_A.Token);
		}

		public static f? A(Action P_0, Action<string> P_1, IReadOnlyList<string> P_2)
		{
			bool createdNew;
			Mutex mutex = new Mutex(initiallyOwned: true, f.m_A, out createdNew);
			EventWaitHandle eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, f.a);
			if (!createdNew)
			{
				if (P_2.Count == 0 || !A(B, P_2))
				{
					eventWaitHandle.Set();
				}
				eventWaitHandle.Dispose();
				mutex.Dispose();
				return null;
			}
			return new f(mutex, eventWaitHandle, P_0, P_1);
		}

		internal static bool A(string P_0, IReadOnlyList<string> P_1)
		{
			try
			{
				using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB(), P_0, PipeDirection.Out, PipeOptions.CurrentUserOnly);
				namedPipeClientStream.Connect(5000);
				if (A(namedPipeClientStream.SafePipeHandle, out var num))
				{
					A((int)num);
				}
				byte[] bytes = Encoding.UTF8.GetBytes(string.Join(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aaq(), P_1));
				namedPipeClientStream.Write(bytes);
				return true;
			}
			catch (Exception ex) when (((ex is TimeoutException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return false;
			}
		}

		internal static async Task A(string P_0, Action<string> P_1, CancellationToken P_2)
		{
			int count = default(int);
			while (!P_2.IsCancellationRequested)
			{
				try
				{
					await using NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream(P_0, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
					await namedPipeServerStream.WaitForConnectionAsync(P_2).ConfigureAwait(continueOnCapturedContext: false);
					using MemoryStream memoryStream = new MemoryStream();
					byte[] array = new byte[4096];
					while (true)
					{
						bool flag = memoryStream.Length < 65536;
						if (flag)
						{
							int num;
							count = (num = await namedPipeServerStream.ReadAsync(array, P_2).ConfigureAwait(continueOnCapturedContext: false));
							flag = num > 0;
						}
						if (!flag)
						{
							break;
						}
						memoryStream.Write(array, 0, count);
					}
					string[] array2 = Encoding.UTF8.GetString(memoryStream.ToArray()).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					foreach (string text in array2)
					{
						if (c.A(text))
						{
							P_1(Path.GetFullPath(text));
						}
					}
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					try
					{
						await Task.Delay(1000, P_2).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException)
					{
						break;
					}
				}
			}
		}

		public void Dispose()
		{
			this.m_A.Cancel();
			this.m_A?.Unregister(null);
			this.m_A.Dispose();
			this.m_A.ReleaseMutex();
			this.m_A.Dispose();
			this.m_A.Dispose();
		}

		[DllImport("user32.dll", EntryPoint = "AllowSetForegroundWindow")]
		private static extern bool A(int P_0);

		[DllImport("kernel32.dll", EntryPoint = "GetNamedPipeServerProcessId")]
		private static extern bool A(SafePipeHandle P_0, out uint P_1);

		static f()
		{
			string text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amK();
			string profile = LocalFiles.Profile;
			f.m_A = text + ((profile != null) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB() + profile) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j());
			f.a = f.m_A + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amk();
			string text2 = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.amL();
			string text3 = A().ToString();
			string profile2 = LocalFiles.Profile;
			B = text2 + text3 + ((profile2 != null) ? (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aMB() + profile2) : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.j()) + _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aml();
		}
	}
}
namespace c
{
	internal sealed class F(string Id, string Path, bool IsDirectory, string? FolderId, DateTimeOffset AddedAt) : IEquatable<F>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly DateTimeOffset m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(F);
			}
		}

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return this.Id;
			}
			[CompilerGenerated]
			init
			{
				this.Id = text;
			}
		}

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = text;
			}
		}

		public bool IsDirectory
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

		public string? FolderId
		{
			[CompilerGenerated]
			get
			{
				return B;
			}
			[CompilerGenerated]
			init
			{
				B = text;
			}
		}

		public DateTimeOffset AddedAt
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

		public F(string Id, string Path, bool IsDirectory, string? FolderId, DateTimeOffset AddedAt)
		{
			this.m_A = Id;
			a = Path;
			this.m_A = IsDirectory;
			B = FolderId;
			this.m_A = AddedAt;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPo());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Dl());
			P_0.Append((object?)Id);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPP());
			P_0.Append((object?)Path);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPp());
			P_0.Append(IsDirectory.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adj());
			P_0.Append((object?)FolderId);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPQ());
			P_0.Append(AddedAt.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(F? P_0, F? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(F? P_0, F? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as F);
		}

		[CompilerGenerated]
		public bool Equals(F? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<bool>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<DateTimeOffset>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public F A()
		{
			return new F(this);
		}

		[CompilerGenerated]
		private F(F original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
			B = original.B;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out bool P_2, out string? FolderId, out DateTimeOffset P_4)
		{
			P_0 = Id;
			P_1 = Path;
			P_2 = IsDirectory;
			FolderId = this.FolderId;
			P_4 = AddedAt;
		}
	}
	internal readonly struct f : IEquatable<f>
	{
		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private readonly int a;

		public int Added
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

		public int Refused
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

		public f(int Added, int Refused)
		{
			this.m_A = Added;
			a = Refused;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPq());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPR());
			P_0.Append(Added.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aPr());
			P_0.Append(Refused.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(f P_0, f P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(f P_0, f P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(this.m_A) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(a);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is f)
			{
				return Equals((f)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(f other)
		{
			if (EqualityComparer<int>.Default.Equals(this.m_A, other.m_A))
			{
				return EqualityComparer<int>.Default.Equals(a, other.a);
			}
			return false;
		}

		[CompilerGenerated]
		public void A(out int P_0, out int P_1)
		{
			P_0 = Added;
			P_1 = Refused;
		}
	}
}
