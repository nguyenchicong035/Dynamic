using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using B;
using CBoard.Windows.App.Infrastructure;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Diagnostics;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Windows.Devices.Radios;

namespace B
{
	internal sealed class O : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static Func<Radio, bool> A;

			public static Func<UnicastIPAddressInformation, bool> A;

			public static Func<string> A;

			public static Func<string> a;

			internal bool A(Radio P_0)
			{
				RadioKind kind = P_0.Kind;
				if (kind == RadioKind.WiFi || kind == RadioKind.Bluetooth)
				{
					return true;
				}
				return false;
			}

			internal bool A(UnicastIPAddressInformation P_0)
			{
				return O.A(P_0.Address);
			}

			internal string A()
			{
				return BluetoothDevice.GetDeviceSelectorFromPairingState(pairingState: true);
			}

			internal string a()
			{
				return BluetoothLEDevice.GetDeviceSelectorFromPairingState(pairingState: true);
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public O A;

			public IReadOnlyList<Radio> A;

			internal void A()
			{
				if (this.A.m_a)
				{
					return;
				}
				foreach (Radio item in this.A.Where(O.A.A.A))
				{
					item.StateChanged += this.A.OnRadioStateChanged;
					this.A.m_A.Add(item);
				}
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public O A;

			public RadioKind A;

			public bool A;

			internal void A()
			{
				if (!this.A.m_a)
				{
					if (this.A == RadioKind.WiFi)
					{
						this.A.B();
					}
					else if (this.A && this.A.m_a.A())
					{
						this.A.m_A = false;
						this.A.m_a.Stop();
						this.A.m_a.Start();
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public O A;

			public string A;

			internal void A()
			{
				this.A.m_a.A(this.A);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public O A;

			public string A;

			public bool A;

			internal void A()
			{
				if (!this.A.m_a)
				{
					bool? flag = this.A.m_a.A(this.A, this.A);
					if (flag.HasValue)
					{
						bool valueOrDefault = flag == true;
						this.A.m_A = valueOrDefault;
						this.A.m_a.Stop();
						this.A.m_a.Start();
					}
				}
			}
		}

		private const string m_A = "wifi";

		private const string m_a = "System.Devices.Aep.IsConnected";

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(1500L);

		private static readonly TimeSpan m_a = TimeSpan.FromMilliseconds(700L);

		private readonly Dispatcher m_A;

		private readonly ICompanionLog m_A;

		private readonly n m_A = new n();

		private readonly n m_a = new n();

		private readonly DispatcherTimer m_A;

		private readonly DispatcherTimer m_a;

		private readonly List<DeviceWatcher> m_A = new List<DeviceWatcher>();

		private readonly List<Radio> m_A = new List<Radio>();

		private bool? m_A;

		private bool m_A;

		private bool m_a;

		[CompilerGenerated]
		private Action<N>? m_A;

		public event Action<N>? Changed
		{
			[CompilerGenerated]
			add
			{
				Action<N> action = this.m_A;
				Action<N> action2;
				do
				{
					action2 = action;
					Action<N> value2 = (Action<N>)Delegate.Combine(action2, action3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<N> action = this.m_A;
				Action<N> action2;
				do
				{
					action2 = action;
					Action<N> value2 = (Action<N>)Delegate.Remove(action2, value3);
					action = Interlocked.CompareExchange(ref this.m_A, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public O(Dispatcher dispatcher, ICompanionLog log)
		{
			this.m_A = dispatcher;
			this.m_A = log;
			this.m_A = new DispatcherTimer(O.m_A, DispatcherPriority.Background, delegate
			{
				OnWifiSettled();
			}, dispatcher);
			this.m_a = new DispatcherTimer(O.m_a, DispatcherPriority.Background, delegate
			{
				OnBluetoothSettled();
			}, dispatcher);
			this.m_A.Stop();
			this.m_a.Stop();
		}

		public void A()
		{
			if (!this.m_A && !this.m_a)
			{
				this.m_A = true;
				this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aex(), b());
				NetworkChange.NetworkAddressChanged += OnNetworkChanged;
				NetworkChange.NetworkAvailabilityChanged += OnNetworkChanged;
				C();
				a();
				this.m_A.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeY());
			}
		}

		public void Dispose()
		{
			if (this.m_a)
			{
				return;
			}
			this.m_a = true;
			NetworkChange.NetworkAddressChanged -= OnNetworkChanged;
			NetworkChange.NetworkAvailabilityChanged -= OnNetworkChanged;
			this.m_A.Stop();
			this.m_a.Stop();
			foreach (DeviceWatcher item in this.m_A)
			{
				item.Added -= OnDeviceAdded;
				item.Updated -= OnDeviceUpdated;
				item.Removed -= OnDeviceRemoved;
				A(item);
			}
			this.m_A.Clear();
			foreach (Radio item2 in this.m_A)
			{
				item2.StateChanged -= OnRadioStateChanged;
			}
			this.m_A.Clear();
		}

		private async Task a()
		{
			try
			{
				if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed)
				{
					return;
				}
				IReadOnlyList<Radio> A = await Radio.GetRadiosAsync();
				await this.m_A.InvokeAsync(delegate
				{
					if (this.m_a)
					{
						return;
					}
					foreach (Radio item in A.Where(O.A.A.A))
					{
						item.StateChanged += OnRadioStateChanged;
						this.m_A.Add(item);
					}
				});
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aLw(), exception);
			}
		}

		private void OnRadioStateChanged(Radio radio, object args)
		{
			RadioKind A = radio.Kind;
			RadioState state = radio.State;
			bool flag = (uint)(state - 2) <= 1u;
			bool A2 = flag;
			this.m_A.BeginInvoke((Action)delegate
			{
				if (!this.m_a)
				{
					if (A == RadioKind.WiFi)
					{
						B();
					}
					else if (A2 && this.m_a.A())
					{
						this.m_A = false;
						this.m_a.Stop();
						this.m_a.Start();
					}
				}
			});
		}

		private void OnNetworkChanged(object? sender, EventArgs e)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				if (!this.m_a)
				{
					B();
				}
			});
		}

		private void B()
		{
			this.m_A.Stop();
			this.m_A.Start();
		}

		private void OnWifiSettled()
		{
			this.m_A.Stop();
			if (!this.m_a)
			{
				bool? flag = this.m_A.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aex(), b());
				if (flag.HasValue)
				{
					bool valueOrDefault = flag == true;
					this.m_A?.Invoke(new N(ConnectivityKind.Wifi, valueOrDefault));
				}
			}
		}

		private static bool b()
		{
			try
			{
				NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
				foreach (NetworkInterface networkInterface in allNetworkInterfaces)
				{
					if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && networkInterface.OperationalStatus == OperationalStatus.Up && !networkInterface.Description.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aey(), StringComparison.OrdinalIgnoreCase) && networkInterface.GetIPProperties().UnicastAddresses.Any((UnicastIPAddressInformation P_0) => A(P_0.Address)))
					{
						return true;
					}
				}
			}
			catch (NetworkInformationException)
			{
			}
			return false;
		}

		private static bool A(IPAddress P_0)
		{
			if (P_0.AddressFamily == AddressFamily.InterNetwork)
			{
				return !P_0.ToString().StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeZ(), StringComparison.Ordinal);
			}
			return false;
		}

		private void C()
		{
			Func<string>[] array = new Func<string>[2]
			{
				() => BluetoothDevice.GetDeviceSelectorFromPairingState(pairingState: true),
				() => BluetoothLEDevice.GetDeviceSelectorFromPairingState(pairingState: true)
			};
			foreach (Func<string> func in array)
			{
				try
				{
					DeviceWatcher deviceWatcher = DeviceInformation.CreateWatcher(func(), new global::A.f<string>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeS()), DeviceInformationKind.AssociationEndpoint);
					deviceWatcher.Added += OnDeviceAdded;
					deviceWatcher.Updated += OnDeviceUpdated;
					deviceWatcher.Removed += OnDeviceRemoved;
					deviceWatcher.Start();
					this.m_A.Add(deviceWatcher);
				}
				catch (Exception exception)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aez(), exception);
				}
			}
		}

		private static void A(DeviceWatcher P_0)
		{
			try
			{
				DeviceWatcherStatus status = P_0.Status;
				if ((uint)(status - 1) <= 1u)
				{
					P_0.Stop();
				}
			}
			catch (Exception)
			{
			}
		}

		private void OnDeviceAdded(DeviceWatcher sender, DeviceInformation device)
		{
			bool? flag = A(device.Properties);
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				A(device.Id, valueOrDefault);
			}
		}

		private void OnDeviceUpdated(DeviceWatcher sender, DeviceInformationUpdate update)
		{
			bool? flag = A(update.Properties);
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				A(update.Id, valueOrDefault);
			}
		}

		private void OnDeviceRemoved(DeviceWatcher sender, DeviceInformationUpdate update)
		{
			string A = update.Id;
			this.m_A.BeginInvoke((Action)delegate
			{
				this.m_a.A(A);
			});
		}

		private static bool? A(IReadOnlyDictionary<string, object> P_0)
		{
			if (!P_0.TryGetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeS(), out object value) || !(value is bool))
			{
				return null;
			}
			return (bool)value;
		}

		private void A(string P_0, bool P_1)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				if (!this.m_a)
				{
					bool? flag = this.m_a.A(P_0, P_1);
					if (flag.HasValue)
					{
						bool valueOrDefault = flag == true;
						this.m_A = valueOrDefault;
						this.m_a.Stop();
						this.m_a.Start();
					}
				}
			});
		}

		private void OnBluetoothSettled()
		{
			this.m_a.Stop();
			if (!this.m_a)
			{
				bool? flag = this.m_A;
				if (flag.HasValue)
				{
					bool valueOrDefault = flag == true;
					this.m_A = null;
					this.m_A?.Invoke(new N(ConnectivityKind.Bluetooth, valueOrDefault));
				}
			}
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			OnWifiSettled();
		}

		[CompilerGenerated]
		private void a(object? _, EventArgs P_1)
		{
			OnBluetoothSettled();
		}

		[CompilerGenerated]
		private void c()
		{
			if (!this.m_a)
			{
				B();
			}
		}
	}
	internal static class o
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class A
		{
			public static readonly A A = new A();

			public static ConditionalWeakTable<Button, DispatcherTimer>.CreateValueCallback A;

			internal DispatcherTimer A(Button P_0)
			{
				a a2 = new a();
				a2.A = P_0;
				a2.A = a2.A.Content;
				a2.a = a2.A.ReadLocalValue(Control.ForegroundProperty);
				a2.A = new DispatcherTimer(DispatcherPriority.Normal, a2.A.Dispatcher)
				{
					Interval = o.m_A
				};
				a2.A.Tick += a2.A;
				return a2.A;
			}
		}

		[CompilerGenerated]
		private sealed class a
		{
			public DispatcherTimer A;

			public Button A;

			public object A;

			public object a;

			internal void A(object? _, EventArgs P_1)
			{
				this.A.Stop();
				this.A.Content = this.A;
				if (a == DependencyProperty.UnsetValue)
				{
					this.A.ClearValue(Control.ForegroundProperty);
				}
				else
				{
					this.A.SetValue(Control.ForegroundProperty, a);
				}
			}
		}

		private static readonly TimeSpan m_A = TimeSpan.FromMilliseconds(1500L);

		private static readonly ConditionalWeakTable<Button, DispatcherTimer> m_A = new ConditionalWeakTable<Button, DispatcherTimer>();

		public static void A(Button P_0, Brush? tint = null)
		{
			DispatcherTimer value = o.m_A.GetValue(P_0, delegate(Button button)
			{
				a a2 = new a();
				a2.A = button;
				a2.A = a2.A.Content;
				a2.a = a2.A.ReadLocalValue(Control.ForegroundProperty);
				a2.A = new DispatcherTimer(DispatcherPriority.Normal, a2.A.Dispatcher)
				{
					Interval = o.m_A
				};
				a2.A.Tick += a2.A;
				return a2.A;
			});
			P_0.Content = global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.adz());
			if (tint != null)
			{
				P_0.Foreground = tint;
			}
			value.Stop();
			value.Start();
		}

		public static void A(bool P_0, object P_1)
		{
			if (P_0 && P_1 is Button button)
			{
				A(button);
			}
		}
	}
}
namespace b
{
	internal sealed class O(Color Sky, Color A, Color B, Color Bulb, Color Star, Color Bolt, double Strength) : IEquatable<O>
	{
		[CompilerGenerated]
		private readonly Color m_A;

		[CompilerGenerated]
		private readonly Color a;

		[CompilerGenerated]
		private readonly Color m_B;

		[CompilerGenerated]
		private readonly Color b;

		[CompilerGenerated]
		private readonly Color C;

		[CompilerGenerated]
		private readonly Color c;

		[CompilerGenerated]
		private readonly double m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(O);
			}
		}

		public Color Sky
		{
			[CompilerGenerated]
			get
			{
				return this.Sky;
			}
			[CompilerGenerated]
			init
			{
				this.Sky = color;
			}
		}

		public Color A
		{
			[CompilerGenerated]
			get
			{
				return a;
			}
			[CompilerGenerated]
			init
			{
				a = color;
			}
		}

		public Color B
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
			[CompilerGenerated]
			init
			{
				this.m_B = color;
			}
		}

		public Color Bulb
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = color;
			}
		}

		public Color Star
		{
			[CompilerGenerated]
			get
			{
				return C;
			}
			[CompilerGenerated]
			init
			{
				C = color;
			}
		}

		public Color Bolt
		{
			[CompilerGenerated]
			get
			{
				return c;
			}
			[CompilerGenerated]
			init
			{
				c = color;
			}
		}

		public double Strength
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

		public O(Color Sky, Color A, Color B, Color Bulb, Color Star, Color Bolt, double Strength)
		{
			this.m_A = Sky;
			a = A;
			this.m_B = B;
			b = Bulb;
			C = Star;
			c = Bolt;
			this.m_A = Strength;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJw());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJX());
			P_0.Append(Sky.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJx());
			P_0.Append(this.A.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJY());
			P_0.Append(B.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJy());
			P_0.Append(Bulb.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJZ());
			P_0.Append(Star.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJz());
			P_0.Append(Bolt.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajA());
			P_0.Append(Strength.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(O? P_0, O? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(O? P_0, O? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.Sky)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(this.m_B)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(b)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(C)) * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(c)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as O);
		}

		[CompilerGenerated]
		public bool Equals(O? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<Color>.Default.Equals(this.Sky, other.Sky) && EqualityComparer<Color>.Default.Equals(a, other.a) && EqualityComparer<Color>.Default.Equals(this.m_B, other.m_B) && EqualityComparer<Color>.Default.Equals(b, other.b) && EqualityComparer<Color>.Default.Equals(C, other.C) && EqualityComparer<Color>.Default.Equals(c, other.c))
				{
					return EqualityComparer<double>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public O A()
		{
			return new O(this);
		}

		[CompilerGenerated]
		private O(O original)
		{
			this.m_A = original.m_A;
			a = original.a;
			this.m_B = original.m_B;
			b = original.b;
			C = original.C;
			c = original.c;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out Color P_0, out Color P_1, out Color P_2, out Color P_3, out Color P_4, out Color P_5, out double P_6)
		{
			P_0 = Sky;
			P_1 = this.A;
			P_2 = B;
			P_3 = Bulb;
			P_4 = Star;
			P_5 = Bolt;
			P_6 = Strength;
		}
	}
	internal sealed class o
	{
		private sealed class A(Canvas canvas, double length, bool left)
		{
			[CompilerGenerated]
			private readonly Canvas m_A = canvas;

			[CompilerGenerated]
			private readonly double m_A = length;

			[CompilerGenerated]
			private readonly bool m_A = left;

			[CompilerGenerated]
			private readonly Dictionary<string, object> m_A = new Dictionary<string, object>();

			public Canvas Canvas
			{
				[CompilerGenerated]
				get
				{
					return this.canvas;
				}
			}

			public double Length
			{
				[CompilerGenerated]
				get
				{
					return this.length;
				}
			}

			public bool Left
			{
				[CompilerGenerated]
				get
				{
					return this.left;
				}
			}

			public Dictionary<string, object> Parts
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
			}

			public T A<T>(string P_0)
			{
				return (T)Parts[P_0];
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Action<A, double> A;

			internal void A(A P_0, double P_1)
			{
				F f2 = new F
				{
					A = P_0
				};
				List<double> list = f2.A.A<List<double>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajn());
				List<(Path, TranslateTransform)> list2 = f2.A.A<List<(Path, TranslateTransform)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajN());
				for (int num = 0; num < list.Count; num++)
				{
					list[num] += P_1 * 140.0;
				}
				list.RemoveAll(f2.A);
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					if (num2 < list.Count)
					{
						list2[num2].Item2.X = list[num2];
						double num3 = f2.A.Length * 0.4;
						list2[num2].Item1.Opacity = ((list[num2] < num3) ? 1.0 : Math.Max(0.0, 1.0 - (list[num2] - num3) / (f2.A.Length * 0.35 + 1.0)));
					}
					else
					{
						list2[num2].Item1.Opacity = 0.0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public double A;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				this.A = (P_1 ? 1.0 : Math.Max(this.A, 0.3 * P_0));
			}

			internal void A(A P_0, double P_1)
			{
				List<(ScaleTransform, double)> list = P_0.A<List<(ScaleTransform, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajB());
				for (int num = 0; num < list.Count; num++)
				{
					double num2 = ((list.Count < 2) ? 0.0 : ((double)num / (double)(list.Count - 1)));
					double num3 = ((num2 < 0.5) ? (this.A.m_D + (this.A.m_d - this.A.m_D) * num2 * 2.0) : (this.A.m_d + (this.A.m_E - this.A.m_d) * ((num2 - 0.5) * 2.0)));
					double num4 = 0.72 + 0.28 * Math.Sin(this.A.m_C * (double)(5 + num % 5) + list[num].Item2);
					double scaleY = Math.Clamp(0.1 + num3 * this.A.m_c * 1.5 * num4, 0.1, 1.0) + this.A * 0.25 * (1.0 - num2);
					list[num].Item1.ScaleY = scaleY;
				}
				P_0.Canvas.Opacity = ((this.A > 0.5) ? 0.9 : ((this.A.m_c > 0.8) ? 0.75 : 0.55));
				if (!P_0.Left)
				{
					this.A = Math.Max(0.0, this.A - P_1 / 0.45);
				}
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public double A;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				this.A = ((P_1 || P_0 > 0.3) ? 1.0 : this.A);
			}

			internal void A(A P_0, double P_1)
			{
				P_0.A<ScaleTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()).ScaleX = 0.55 + 0.45 * Math.Min(1.0, this.A.m_c * 1.2);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajE()).Opacity = 0.2 + 0.35 * this.A.m_c;
				P_0.A<ScaleTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajf()).ScaleX = 0.3 + 1.1 * (1.0 - this.A);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajF()).Opacity = this.A * 0.6 * this.A.m_c;
				if (P_0.Left)
				{
					this.A = Math.Max(0.0, this.A - P_1 / 0.9);
				}
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public o A;

			public double A;

			public double a;

			public double B;

			public double b;

			internal void A(double P_0, bool P_1)
			{
				if (this.A.m_D > 0.35 || P_1)
				{
					this.A = 0.06;
				}
				if (P_1)
				{
					double num = this.A.m_c;
					a = num;
					B = 0.0;
				}
			}

			internal void A(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					b = ((this.A > 0.0) ? Math.Min(1.0, b + P_1 / 0.06) : Math.Max(0.0, b - P_1 / 0.4));
					this.A = Math.Max(0.0, this.A - P_1);
					B = Math.Min(1.0, B + P_1 / 0.5);
				}
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajG()).Opacity = b * 0.55 * this.A.m_c;
				double num = Motion.EaseOut.Ease(B);
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajH()).X = num * (P_0.Length - 92.0);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajg()).Opacity = ((B >= 1.0) ? 0.0 : (a * (1.0 - B)));
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public double A;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				this.A = Math.Max(this.A, P_0);
			}

			internal void A(A P_0, double P_1)
			{
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aji()).X = -120.0 + 280.0 * (0.5 - 0.5 * Math.Cos(Math.PI * this.A.m_C / 9.0));
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajJ()).X = 160.0 - 280.0 * (0.5 - 0.5 * Math.Cos(Math.PI * this.A.m_C / 13.0));
				double num = 0.22 + 0.25 * this.A.m_c + this.A * (0.13 + 0.15 * this.A.m_c);
				Ellipse ellipse = P_0.A<Ellipse>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajh());
				double opacity = (P_0.A<Ellipse>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()).Opacity = num);
				ellipse.Opacity = opacity;
				if (P_0.Left)
				{
					this.A = Math.Max(0.0, this.A - P_1 / 0.5);
				}
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public bool A;

			public double A;

			public double a;

			public int A;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				if (P_1)
				{
					this.A = !this.A;
					this.A = 0.0;
					a = 0.0;
					this.A = this.A % 997 + 1;
					A a2 = (this.A ? this.A.m_A : this.A.m_a);
					(Geometry Main, Geometry Twigs) tuple = global::b.C.A(this.A, Math.Clamp(a2.Length - 92.0, 40.0, 600.0), 37.0);
					Geometry item = tuple.Main;
					Geometry item2 = tuple.Twigs;
					UIElementCollection children = a2.A<Canvas>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()).Children;
					Path obj = (Path)children[0];
					Geometry data = (((Path)children[1]).Data = item);
					obj.Data = data;
					Path obj2 = (Path)children[2];
					data = (((Path)children[3]).Data = item2);
					obj2.Data = data;
				}
			}

			internal void A(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					this.A += P_1;
					a += P_1;
				}
				P_0.A<Canvas>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()).Opacity = ((P_0 == (this.A ? this.A.m_A : this.A.m_a)) ? global::b.C.b(this.A) : 0.0);
				double num = a * 1000.0;
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajj()).Opacity = ((num < 20.0) ? (num / 20.0) : ((num < 100.0) ? (1.0 - (num - 20.0) / 80.0) : 0.0)) * 0.1 * this.A.m_c;
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public o A;

			public double A;

			public double a;

			public double B;

			public double b;

			internal DrawingBrush A(double P_0, double P_1, double P_2)
			{
				EllipseGeometry geometry = new EllipseGeometry(new Point(P_0 / 2.0, P_1), P_0 / 2.0, P_1 * 0.62);
				DrawingBrush drawingBrush = new DrawingBrush(new GeometryDrawing(o.A(this.A.m_A.Sky, P_2), null, geometry));
				drawingBrush.TileMode = TileMode.Tile;
				drawingBrush.Viewport = new Rect(0.0, 0.0, P_0, P_1);
				drawingBrush.ViewportUnits = BrushMappingMode.Absolute;
				drawingBrush.Viewbox = new Rect(0.0, 0.0, P_0, P_1);
				drawingBrush.ViewboxUnits = BrushMappingMode.Absolute;
				drawingBrush.Freeze();
				return drawingBrush;
			}

			internal void A(double P_0, bool P_1)
			{
				if (P_0 > 0.3 && this.A >= 0.6)
				{
					double num = this.A.m_c;
					a = num;
					this.A = 0.0;
				}
			}

			internal void A(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					B = (B + P_1 * 80.0 / (3.0 / (0.5 + this.A.m_c))) % 80.0;
					b = (b + P_1 * 56.0 / (2.0 / (0.5 + this.A.m_c))) % 56.0;
					this.A = Math.Min(1.0, this.A + P_1 / 1.2);
				}
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()).X = B;
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajK()).X = 0.0 - b;
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajk()).X = Motion.EaseOut.Ease(this.A) * Math.Min(640.0, P_0.Length);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()).Opacity = ((this.A >= 1.0) ? 0.0 : (a * (1.0 - this.A)));
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public double A;

			public double a;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				this.A = (P_1 ? 1.0 : this.A);
			}

			internal void A(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					a = (a + P_1 * 600.0 / (3.6 / (0.4 + this.A.m_c))) % 600.0;
					this.A = Math.Max(0.0, this.A - P_1 / 0.15);
				}
				double num = Math.Floor(a / 12.0) * 12.0;
				double opacity = 0.25 + 0.5 * this.A.m_c * this.A;
				foreach (var item4 in P_0.A<List<(Ellipse, Ellipse, Ellipse, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajL()))
				{
					Ellipse item = item4.Item1;
					Ellipse item2 = item4.Item2;
					Ellipse item3 = item4.Item3;
					double num2 = o.A(((item4.Item4 - num) % 600.0 + 600.0) % 600.0);
					item.Opacity = opacity;
					item2.Opacity = num2;
					item3.Opacity = num2 * 0.6;
				}
			}
		}

		[CompilerGenerated]
		private sealed class e
		{
			public double A;

			public int A;

			public o A;

			internal void A(double P_0, bool P_1)
			{
				if (P_0 > 0.3)
				{
					this.A = 0.0;
					this.A = 4 + this.A.m_A % 3;
				}
			}

			internal void A(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					this.A = Math.Min(1.0, this.A + P_1 / 0.5);
				}
				List<(Path, ScaleTransform, double)> list = P_0.A<List<(Path, ScaleTransform, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajM());
				for (int num = 0; num < list.Count; num++)
				{
					double num2 = 0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * (this.A.m_C / 1.4 + list[num].Item3));
					double num3 = Math.Max(this.A.m_E, this.A.m_c * 0.6);
					double num4 = 0.6 + 0.4 * num2;
					double num5 = 0.25 + 0.2 * num3 + num2 * (0.25 + 0.2 * num3);
					if (num < this.A / 2 + 1 && this.A < 1.0)
					{
						num4 = Math.Max(num4, 0.6 + (1.0 + 0.8 * this.A.m_c - 0.6) * (1.0 - this.A));
						num5 = Math.Max(num5, 1.0 - 0.65 * this.A);
					}
					ScaleTransform item = list[num].Item2;
					double scaleX = (list[num].Item2.ScaleY = num4);
					item.ScaleX = scaleX;
					list[num].Item1.Opacity = num5;
				}
			}
		}

		[CompilerGenerated]
		private sealed class F
		{
			public A A;

			internal bool A(double P_0)
			{
				return P_0 > this.A.Length * 0.75;
			}
		}

		private const double m_A = 37.0;

		private readonly Canvas m_A = new Canvas
		{
			IsHitTestVisible = false
		};

		private readonly Canvas m_a = new Canvas
		{
			IsHitTestVisible = false,
			RenderTransform = new ScaleTransform(-1.0, 1.0)
		};

		private readonly List<Action<A, double>> m_A = new List<Action<A, double>>();

		private A? m_A;

		private A? m_a;

		private string m_A = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl();

		private O m_A = new O(Colors.White, Colors.White, Colors.White, Colors.White, Colors.White, Colors.White, 1.0);

		private double m_a;

		private double m_B;

		private double m_b;

		private double m_C;

		private double m_c;

		private double m_D;

		private double m_d;

		private double m_E;

		private double m_e;

		private double m_F;

		private int m_A;

		[CompilerGenerated]
		private readonly Canvas m_B = new Canvas
		{
			IsHitTestVisible = false,
			ClipToBounds = true
		};

		[CompilerGenerated]
		private bool m_A = true;

		private readonly q m_A = new q();

		private readonly P m_A = new P();

		[CompilerGenerated]
		private double f = 230.0;

		[CompilerGenerated]
		private (double Left, double Right)? m_A;

		private Action<double, bool>? m_A;

		public Canvas Root
		{
			[CompilerGenerated]
			get
			{
				return this.m_B;
			}
		}

		public bool Settled
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = flag;
			}
		}

		public double NotchWidth
		{
			[CompilerGenerated]
			get
			{
				return f;
			}
			[CompilerGenerated]
			set
			{
				f = num;
			}
		}

		public (double Left, double Right)? Lyrics
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			set
			{
				this.m_A = value;
			}
		}

		public o()
		{
			Root.Children.Add(this.m_A);
			Root.Children.Add(this.m_a);
			Root.Children.Add(this.m_A);
			Root.Opacity = 0.0;
		}

		internal static int A(string P_0)
		{
			if ((!(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf()) && !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE()) && !(P_0 == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())) || 1 == 0)
			{
				return 20;
			}
			return 30;
		}

		public void A(double P_0, double P_1)
		{
			P_0 = Math.Max(0.0, P_0);
			P_1 = Math.Clamp(P_1, 0.0, P_0);
			bool num = Math.Abs(P_0 - this.m_a) > 0.5 || Math.Abs(Math.Max(P_1, P_0 - P_1) - Math.Max(this.m_B, this.m_a - this.m_B)) > 40.0;
			this.m_a = P_0;
			this.m_B = P_1;
			Root.Width = P_0;
			Root.Height = 37.0;
			Canvas.SetLeft(this.m_A, P_1);
			Canvas.SetLeft(this.m_a, P_1);
			if (num)
			{
				A();
			}
		}

		public void A(string P_0, O P_1)
		{
			if (!(P_0 == this.m_A) || !(P_1 == this.m_A))
			{
				this.m_A = P_0;
				this.m_A = P_1;
				A();
			}
		}

		public void A(double P_0, global::B.I P_1, StripPlay P_2, bool P_3)
		{
			if (this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl())
			{
				Root.Opacity = 0.0;
				Settled = true;
				return;
			}
			bool flag = P_1.Fake || !Motion.Enabled;
			if (this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR())
			{
				this.m_e = A(this.m_e, (P_2 != StripPlay.Stopped) ? 1 : 0, P_0, 0.8);
				Root.Opacity = this.m_e;
				if (P_2 == StripPlay.Stopped)
				{
					Settled = this.m_e <= 0.0;
					return;
				}
				if (this.m_A.A(P_0, P_1, P_2 == StripPlay.Playing, flag))
				{
					this.m_A.Scale = VisualTreeHelper.GetDpi(this.m_A).PixelsPerDip;
					this.m_A.A(this.m_A.A(this.m_a, this.m_B, NotchWidth, Lyrics, flag, P_3));
				}
				Settled = this.m_A.Settled;
				return;
			}
			double num = ((P_2 != StripPlay.Playing) ? 0.08 : (flag ? (0.32 * (0.75 + 0.25 * Math.Sin(this.m_C * Math.PI * 2.0 / 2.4))) : P_1.Level));
			this.m_c = A(this.m_c, num, P_0);
			this.m_D = A(this.m_D, (P_2 == StripPlay.Playing && !flag) ? P_1.Bass : this.m_c, P_0);
			this.m_d = A(this.m_d, (P_2 == StripPlay.Playing && !flag) ? P_1.Mid : this.m_c, P_0);
			this.m_E = A(this.m_E, (P_2 == StripPlay.Playing && !flag) ? P_1.Treble : this.m_c, P_0);
			double num2 = P_2 switch
			{
				StripPlay.Stopped => 0.0, 
				StripPlay.Paused => 0.38, 
				_ => (!P_3) ? this.m_A.Strength : ((this.m_A.Strength < 1.0) ? 0.3 : 0.35), 
			};
			this.m_e = A(this.m_e, num2, P_0, 0.6);
			Root.Opacity = this.m_e;
			this.m_F = ((P_2 == StripPlay.Playing) ? 0.0 : (this.m_F + P_0));
			Settled = P_2 != StripPlay.Playing && this.m_F > 0.6 && Math.Abs(this.m_e - num2) < 0.01;
			if (Settled)
			{
				return;
			}
			this.m_C += P_0;
			this.m_b += P_0;
			bool flag2 = P_2 == StripPlay.Playing && !flag && !P_3 && P_1.Beat > 0.6;
			if (P_2 == StripPlay.Playing && P_1.Beat > 0.0)
			{
				this.m_A++;
				A(P_1.Fake ? Math.Min(P_1.Beat, 0.55) : P_1.Beat, flag2);
			}
			if (this.m_b < 1.0 / (double)A(this.m_A))
			{
				return;
			}
			foreach (Action<A, double> item in this.m_A)
			{
				item(this.m_A, this.m_b);
				item(this.m_a, this.m_b);
			}
			this.m_b = 0.0;
		}

		private static double A(double P_0, double P_1, double P_2)
		{
			return P_0 + (P_1 - P_0) * (1.0 - Math.Exp((0.0 - P_2) / ((P_1 > P_0) ? 0.05 : 0.45)));
		}

		private static double A(double P_0, double P_1, double P_2, double P_3)
		{
			double num = P_2 / P_3;
			if (!(Math.Abs(P_1 - P_0) <= num))
			{
				return P_0 + (double)Math.Sign(P_1 - P_0) * num;
			}
			return P_1;
		}

		private void A(double P_0, bool P_1)
		{
			this.m_A?.Invoke(P_0, P_1);
		}

		private void A()
		{
			this.m_A.Children.Clear();
			this.m_a.Children.Clear();
			this.m_A.Clear();
			this.m_A = null;
			this.m_A.A(null);
			if (this.m_a <= 0.0 || this.m_A == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bl())
			{
				return;
			}
			this.m_A = new A(this.m_A, this.m_a - this.m_B, left: false);
			this.m_a = new A(this.m_a, this.m_B, left: true);
			string text = this.m_A;
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
					switch (text[0])
					{
					case 'r':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFf())
						{
							B();
						}
						break;
					case 's':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFd())
						{
							e();
						}
						break;
					case 'p':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFG())
						{
							F();
						}
						break;
					}
					break;
				case 7:
					switch (text[0])
					{
					case 'b':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFC())
						{
							b();
						}
						break;
					case 'm':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFD())
						{
							E();
						}
						break;
					}
					break;
				case 4:
					switch (text[0])
					{
					case 'd':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFE())
						{
							C();
						}
						break;
					case 'n':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bR())
						{
							this.m_A.A(this.m_A.A, this.m_A.B);
						}
						break;
					case 'b':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb())
						{
							D();
						}
						break;
					case 'w':
						if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFe())
						{
							d();
						}
						break;
					}
					break;
				case 2:
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFF())
					{
						a();
					}
					break;
				case 6:
					if (text == _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFc())
					{
						c();
					}
					break;
				}
			}
			foreach (Action<A, double> item in this.m_A)
			{
				item(this.m_A, 0.0);
				item(this.m_a, 0.0);
			}
		}

		private static T A<T>(A P_0, T P_1, double P_2, double P_3) where T : UIElement
		{
			Canvas.SetLeft(P_1, P_2);
			Canvas.SetTop(P_1, P_3);
			P_0.Canvas.Children.Add(P_1);
			return P_1;
		}

		private static SolidColorBrush A(Color P_0, double P_1 = 1.0)
		{
			return A(new SolidColorBrush(Color.FromArgb((byte)Math.Round((double)(int)P_0.A * P_1), P_0.R, P_0.G, P_0.B)));
		}

		private static T A<T>(T P_0) where T : Freezable
		{
			P_0.Freeze();
			return P_0;
		}

		private static Color A(Color P_0, Color P_1, double P_2)
		{
			return Color.FromArgb((byte)Math.Round((double)(int)P_0.A + (double)(P_1.A - P_0.A) * P_2), (byte)Math.Round((double)(int)P_0.R + (double)(P_1.R - P_0.R) * P_2), (byte)Math.Round((double)(int)P_0.G + (double)(P_1.G - P_0.G) * P_2), (byte)Math.Round((double)(int)P_0.B + (double)(P_1.B - P_0.B) * P_2));
		}

		private static Color a(Color P_0, double P_1)
		{
			return Color.FromArgb((byte)Math.Round(255.0 * P_1), P_0.R, P_0.G, P_0.B);
		}

		private void a()
		{
			double A = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				List<(ScaleTransform, double)> list = new List<(ScaleTransform, double)>();
				for (double num2 = 104.0; num2 < a2.Length; num2 += 24.0)
				{
					ScaleTransform scaleTransform = new ScaleTransform(1.0, 0.1, 0.0, 20.0);
					Rectangle value = o.A(a2, new Rectangle
					{
						Width = 22.0,
						Height = 20.0,
						Fill = o.A(o.A(this.m_A.A, this.m_A.B, num2 / a2.Length)),
						RenderTransform = scaleTransform
					}, num2, 17.0);
					list.Add((scaleTransform, num2 * 0.37 % (Math.PI * 2.0)));
					a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aja() + list.Count] = value;
				}
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajB()] = list;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				A = (P_1 ? 1.0 : Math.Max(A, 0.3 * P_0));
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				List<(ScaleTransform, double)> list2 = P_0.A<List<(ScaleTransform, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajB());
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					double num4 = ((list2.Count < 2) ? 0.0 : ((double)num3 / (double)(list2.Count - 1)));
					double num5 = ((num4 < 0.5) ? (this.m_D + (this.m_d - this.m_D) * num4 * 2.0) : (this.m_d + (this.m_E - this.m_d) * ((num4 - 0.5) * 2.0)));
					double num6 = 0.72 + 0.28 * Math.Sin(this.m_C * (double)(5 + num3 % 5) + list2[num3].Item2);
					double scaleY = Math.Clamp(0.1 + num5 * this.m_c * 1.5 * num6, 0.1, 1.0) + A * 0.25 * (1.0 - num4);
					list2[num3].Item1.ScaleY = scaleY;
				}
				P_0.Canvas.Opacity = ((A > 0.5) ? 0.9 : ((this.m_c > 0.8) ? 0.75 : 0.55));
				if (!P_0.Left)
				{
					A = Math.Max(0.0, A - P_1 / 0.45);
				}
			});
		}

		private void B()
		{
			DrawingBrush drawingBrush = new DrawingBrush(new GeometryDrawing(Brushes.Black, null, new RectangleGeometry(new Rect(0.0, 0.0, 10.0, 5.0))))
			{
				TileMode = TileMode.Tile,
				Viewport = new Rect(0.0, 0.0, 13.0, 5.0),
				ViewportUnits = BrushMappingMode.Absolute,
				Viewbox = new Rect(0.0, 0.0, 13.0, 5.0),
				ViewboxUnits = BrushMappingMode.Absolute
			};
			drawingBrush.Freeze();
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				double num2 = Math.Max(13.0, a2.Length - 112.0);
				LinearGradientBrush fill = A(new LinearGradientBrush
				{
					StartPoint = new Point(0.0, 0.0),
					EndPoint = new Point(1.0, 0.0),
					GradientStops = 
					{
						new GradientStop(Color.FromRgb(52, 199, 89), 0.0),
						new GradientStop(Color.FromRgb(52, 199, 89), 0.55),
						new GradientStop(Color.FromRgb(byte.MaxValue, 214, 10), 0.55),
						new GradientStop(Color.FromRgb(byte.MaxValue, 214, 10), 0.8),
						new GradientStop(Color.FromRgb(byte.MaxValue, 69, 58), 0.8),
						new GradientStop(Color.FromRgb(byte.MaxValue, 69, 58), 1.0)
					}
				});
				A(a2, new Rectangle
				{
					Width = num2,
					Height = 5.0,
					Fill = fill,
					OpacityMask = drawingBrush,
					Opacity = 0.14
				}, 104.0, 28.0);
				RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(0.0, 0.0, 0.0, 5.0));
				A(a2, new Rectangle
				{
					Width = num2,
					Height = 5.0,
					Fill = fill,
					OpacityMask = drawingBrush,
					Opacity = 0.9,
					Clip = rectangleGeometry
				}, 104.0, 28.0);
				TranslateTransform translateTransform = new TranslateTransform();
				A(a2, new Rectangle
				{
					Width = 10.0,
					Height = 5.0,
					Fill = A(Color.FromRgb(byte.MaxValue, 69, 58), 1.0),
					RenderTransform = translateTransform
				}, 104.0, 28.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajb()] = rectangleGeometry;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajC()] = translateTransform;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajc()] = num2;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajD()] = 0.0;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajd()] = 0.0;
			}
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				double num3 = Math.Floor(P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajc()) / 13.0);
				double num4 = Math.Round(Math.Clamp(this.m_c * (P_0.Left ? 0.97 : 1.0) * (0.9 + 0.1 * Math.Sin(this.m_C * 7.3 + (double)(P_0.Left ? 1 : 0))), 0.0, 1.0) * 0.95 * num3);
				P_0.A<RectangleGeometry>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajb()).Rect = new Rect(0.0, 0.0, num4 * 13.0, 5.0);
				double num5 = P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajD());
				double num6 = P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajd()) + P_1;
				if (num4 >= num5)
				{
					num6 = 0.0;
					num5 = num4;
				}
				else if (num6 > 0.6)
				{
					num5 = Math.Max(num4, num5 - 1.0);
				}
				P_0.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajD()] = num5;
				P_0.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajd()] = num6;
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajC()).X = Math.Max(0.0, num5 - 1.0) * 13.0;
				P_0.Canvas.Children[2].Opacity = ((num5 > 0.0) ? 1 : 0);
			});
		}

		private void b()
		{
			RadialGradientBrush fill = o.A(new RadialGradientBrush(a(this.m_A.A, 0.7), Colors.Transparent));
			LinearGradientBrush fill2 = o.A(new LinearGradientBrush(new GradientStopCollection
			{
				new GradientStop(a(this.m_A.A, 0.55), 0.0),
				new GradientStop(Colors.Transparent, 0.7)
			}, 0.0));
			double A = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				ScaleTransform scaleTransform = new ScaleTransform(0.55, 1.0, 0.0, 0.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajE()] = o.A(a2, new Rectangle
				{
					Width = 900.0,
					Height = 77.0,
					Fill = fill,
					RenderTransform = scaleTransform
				}, -320.0, -20.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()] = scaleTransform;
				ScaleTransform scaleTransform2 = new ScaleTransform(0.3, 1.0, 0.0, 0.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajF()] = o.A(a2, new Rectangle
				{
					Width = 700.0,
					Height = 37.0,
					Fill = fill2,
					RenderTransform = scaleTransform2,
					Opacity = 0.0
				}, 0.0, 0.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajf()] = scaleTransform2;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				A = ((P_1 || P_0 > 0.3) ? 1.0 : A);
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				P_0.A<ScaleTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()).ScaleX = 0.55 + 0.45 * Math.Min(1.0, this.m_c * 1.2);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajE()).Opacity = 0.2 + 0.35 * this.m_c;
				P_0.A<ScaleTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajf()).ScaleX = 0.3 + 1.1 * (1.0 - A);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajF()).Opacity = A * 0.6 * this.m_c;
				if (P_0.Left)
				{
					A = Math.Max(0.0, A - P_1 / 0.9);
				}
			});
		}

		private void C()
		{
			LinearGradientBrush fill = o.A(new LinearGradientBrush(new GradientStopCollection
			{
				new GradientStop(a(this.m_A.Sky, 0.8), 1.0),
				new GradientStop(Colors.Transparent, 0.15)
			}, 90.0));
			LinearGradientBrush fill2 = o.A(new LinearGradientBrush(new GradientStopCollection
			{
				new GradientStop(Colors.Transparent, 0.0),
				new GradientStop(o.A(a(this.m_A.Sky, 0.9), Colors.White, 0.3), 0.7),
				new GradientStop(Colors.Transparent, 1.0)
			}, 0.0));
			double b2 = 0.0;
			double A = 0.0;
			double B = 1.0;
			double a2 = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a3 in array)
			{
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajG()] = o.A(a3, new Rectangle
				{
					Width = a3.Length,
					Height = 37.0,
					Fill = fill,
					Opacity = 0.0
				}, 0.0, 0.0);
				TranslateTransform translateTransform = new TranslateTransform();
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajg()] = o.A(a3, new Rectangle
				{
					Width = 60.0,
					Height = 37.0,
					Fill = fill2,
					RenderTransform = translateTransform,
					Opacity = 0.0
				}, 92.0, 0.0);
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajH()] = translateTransform;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				if (this.m_D > 0.35 || P_1)
				{
					A = 0.06;
				}
				if (P_1)
				{
					double num2 = this.m_c;
					a2 = num2;
					B = 0.0;
				}
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					b2 = ((A > 0.0) ? Math.Min(1.0, b2 + P_1 / 0.06) : Math.Max(0.0, b2 - P_1 / 0.4));
					A = Math.Max(0.0, A - P_1);
					B = Math.Min(1.0, B + P_1 / 0.5);
				}
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajG()).Opacity = b2 * 0.55 * this.m_c;
				double num2 = Motion.EaseOut.Ease(B);
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajH()).X = num2 * (P_0.Length - 92.0);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajg()).Opacity = ((B >= 1.0) ? 0.0 : (a2 * (1.0 - B)));
			});
		}

		private void c()
		{
			double A = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				TranslateTransform translateTransform = new TranslateTransform();
				TranslateTransform translateTransform2 = new TranslateTransform();
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajh()] = o.A(a2, new Ellipse
				{
					Width = 620.0,
					Height = 100.0,
					Fill = o.A(new RadialGradientBrush(a(this.m_A.A, 0.85), Colors.Transparent)),
					RenderTransform = translateTransform
				}, 40.0, -30.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()] = o.A(a2, new Ellipse
				{
					Width = 620.0,
					Height = 100.0,
					Fill = o.A(new RadialGradientBrush(a(this.m_A.B, 0.8), Colors.Transparent)),
					RenderTransform = translateTransform2
				}, 420.0, -30.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aji()] = translateTransform;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajJ()] = translateTransform2;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				A = Math.Max(A, P_0);
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aji()).X = -120.0 + 280.0 * (0.5 - 0.5 * Math.Cos(Math.PI * this.m_C / 9.0));
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajJ()).X = 160.0 - 280.0 * (0.5 - 0.5 * Math.Cos(Math.PI * this.m_C / 13.0));
				double num2 = 0.22 + 0.25 * this.m_c + A * (0.13 + 0.15 * this.m_c);
				Ellipse ellipse = P_0.A<Ellipse>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajh());
				double opacity = (P_0.A<Ellipse>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()).Opacity = num2);
				ellipse.Opacity = opacity;
				if (P_0.Left)
				{
					A = Math.Max(0.0, A - P_1 / 0.5);
				}
			});
		}

		private void D()
		{
			bool A = false;
			double A2 = 9.0;
			double a2 = 1.0;
			int A3 = 0;
			SolidColorBrush solidColorBrush = o.A(this.m_A.Bolt, 1.0);
			SolidColorBrush solidColorBrush2 = o.A(this.m_A.Sky, 1.0);
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a3 in array)
			{
				Canvas canvas = new Canvas
				{
					Opacity = 0.0,
					Children = 
					{
						(UIElement)o.A(solidColorBrush2, 5.0, 0.35),
						(UIElement)o.A(solidColorBrush, 1.5, 1.0),
						(UIElement)o.A(solidColorBrush2, 2.5, 0.3),
						(UIElement)o.A(solidColorBrush, 0.8, 0.9)
					}
				};
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()] = o.A(a3, canvas, 92.0, 0.0);
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajj()] = o.A(a3, new Rectangle
				{
					Width = a3.Length,
					Height = 37.0,
					Fill = Brushes.White,
					Opacity = 0.0
				}, 0.0, 0.0);
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				if (P_1)
				{
					A = !A;
					A2 = 0.0;
					a2 = 0.0;
					A3 = A3 % 997 + 1;
					A a4 = (A ? this.m_A : this.m_a);
					(Geometry Main, Geometry Twigs) tuple = global::b.C.A(A3, Math.Clamp(a4.Length - 92.0, 40.0, 600.0), 37.0);
					Geometry item = tuple.Main;
					Geometry item2 = tuple.Twigs;
					UIElementCollection children = a4.A<Canvas>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()).Children;
					Path obj = (Path)children[0];
					Geometry data = (((Path)children[1]).Data = item);
					obj.Data = data;
					Path obj2 = (Path)children[2];
					data = (((Path)children[3]).Data = item2);
					obj2.Data = data;
				}
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					A2 += P_1;
					a2 += P_1;
				}
				P_0.A<Canvas>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aFb()).Opacity = ((P_0 == (A ? this.m_A : this.m_a)) ? global::b.C.b(A2) : 0.0);
				double num2 = a2 * 1000.0;
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajj()).Opacity = ((num2 < 20.0) ? (num2 / 20.0) : ((num2 < 100.0) ? (1.0 - (num2 - 20.0) / 80.0) : 0.0)) * 0.1 * this.m_c;
			});
		}

		private void d()
		{
			d CS_0024_003C_003E8__locals25 = new d();
			CS_0024_003C_003E8__locals25.A = this;
			DrawingBrush fill = CS_0024_003C_003E8__locals25.A(80.0, 16.0, 0.45);
			DrawingBrush fill2 = CS_0024_003C_003E8__locals25.A(56.0, 11.0, 0.75);
			RadialGradientBrush fill3 = A(new RadialGradientBrush(A(a(this.m_A.Sky, 0.7), Colors.White, 0.1), Colors.Transparent)
			{
				Center = new Point(0.5, 1.0),
				GradientOrigin = new Point(0.5, 1.0),
				RadiusX = 0.5,
				RadiusY = 1.0
			});
			CS_0024_003C_003E8__locals25.B = 0.0;
			CS_0024_003C_003E8__locals25.b = 0.0;
			CS_0024_003C_003E8__locals25.A = 1.0;
			CS_0024_003C_003E8__locals25.a = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				TranslateTransform translateTransform = new TranslateTransform();
				TranslateTransform translateTransform2 = new TranslateTransform();
				TranslateTransform translateTransform3 = new TranslateTransform();
				A(a2, new Rectangle
				{
					Width = a2.Length + 400.0,
					Height = 16.0,
					Fill = fill,
					RenderTransform = translateTransform
				}, -200.0, 21.0);
				A(a2, new Rectangle
				{
					Width = a2.Length + 400.0,
					Height = 11.0,
					Fill = fill2,
					RenderTransform = translateTransform2
				}, -200.0, 26.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()] = A(a2, new Rectangle
				{
					Width = 180.0,
					Height = 24.0,
					Fill = fill3,
					RenderTransform = translateTransform3,
					Opacity = 0.0
				}, 60.0, 13.0);
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()] = translateTransform;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajK()] = translateTransform2;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajk()] = translateTransform3;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				if (P_0 > 0.3 && CS_0024_003C_003E8__locals25.A >= 0.6)
				{
					double num2 = CS_0024_003C_003E8__locals25.A.m_c;
					CS_0024_003C_003E8__locals25.a = num2;
					CS_0024_003C_003E8__locals25.A = 0.0;
				}
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					CS_0024_003C_003E8__locals25.B = (CS_0024_003C_003E8__locals25.B + P_1 * 80.0 / (3.0 / (0.5 + CS_0024_003C_003E8__locals25.A.m_c))) % 80.0;
					CS_0024_003C_003E8__locals25.b = (CS_0024_003C_003E8__locals25.b + P_1 * 56.0 / (2.0 / (0.5 + CS_0024_003C_003E8__locals25.A.m_c))) % 56.0;
					CS_0024_003C_003E8__locals25.A = Math.Min(1.0, CS_0024_003C_003E8__locals25.A + P_1 / 1.2);
				}
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajI()).X = CS_0024_003C_003E8__locals25.B;
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajK()).X = 0.0 - CS_0024_003C_003E8__locals25.b;
				P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajk()).X = Motion.EaseOut.Ease(CS_0024_003C_003E8__locals25.A) * Math.Min(640.0, P_0.Length);
				P_0.A<Rectangle>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aje()).Opacity = ((CS_0024_003C_003E8__locals25.A >= 1.0) ? 0.0 : (CS_0024_003C_003E8__locals25.a * (1.0 - CS_0024_003C_003E8__locals25.A)));
			});
		}

		private void E()
		{
			SolidColorBrush fill = o.A(this.m_A.Bulb, 1.0);
			SolidColorBrush fill2 = o.A((this.m_A.Strength < 1.0) ? this.m_A.Bulb : Color.FromRgb(byte.MaxValue, 244, 200), 1.0);
			RadialGradientBrush fill3 = o.A(new RadialGradientBrush(a(Color.FromRgb(byte.MaxValue, 216, 107), 0.8), Colors.Transparent));
			double a2 = 0.0;
			double A = 0.0;
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a3 in array)
			{
				List<(Ellipse, Ellipse, Ellipse, double)> list = new List<(Ellipse, Ellipse, Ellipse, double)>();
				for (double num2 = 102.0; num2 < a3.Length; num2 += 12.0)
				{
					Ellipse item = o.A(a3, new Ellipse
					{
						Width = 9.0,
						Height = 9.0,
						Fill = fill3,
						Opacity = 0.0
					}, num2 - 4.5, 27.5);
					Ellipse item2 = o.A(a3, new Ellipse
					{
						Width = 3.2,
						Height = 3.2,
						Fill = fill,
						Opacity = 0.25
					}, num2 - 1.6, 30.4);
					Ellipse item3 = o.A(a3, new Ellipse
					{
						Width = 3.2,
						Height = 3.2,
						Fill = fill2,
						Opacity = 0.0
					}, num2 - 1.6, 30.4);
					list.Add((item2, item3, item, num2 - 102.0));
				}
				a3.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajL()] = list;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				A = (P_1 ? 1.0 : A);
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					a2 = (a2 + P_1 * 600.0 / (3.6 / (0.4 + this.m_c))) % 600.0;
					A = Math.Max(0.0, A - P_1 / 0.15);
				}
				double num3 = Math.Floor(a2 / 12.0) * 12.0;
				double opacity = 0.25 + 0.5 * this.m_c * A;
				foreach (var item7 in P_0.A<List<(Ellipse, Ellipse, Ellipse, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajL()))
				{
					Ellipse item4 = item7.Item1;
					Ellipse item5 = item7.Item2;
					Ellipse item6 = item7.Item3;
					double num4 = o.A(((item7.Item4 - num3) % 600.0 + 600.0) % 600.0);
					item4.Opacity = opacity;
					item5.Opacity = num4;
					item6.Opacity = num4 * 0.6;
				}
			});
		}

		internal static double A(double P_0)
		{
			return Math.Max(a(P_0, 40.0, 90.0), a(P_0, 340.0, 390.0));
		}

		private void e()
		{
			Geometry geometry = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajl());
			geometry.Freeze();
			SolidColorBrush fill = o.A(this.m_A.Star, 1.0);
			double[] array = new double[8] { 9.0, 22.0, 14.0, 27.0, 11.0, 19.0, 25.0, 8.0 };
			double A = 1.0;
			int A2 = 5;
			A[] array2 = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array2)
			{
				List<(Path, ScaleTransform, double)> list = new List<(Path, ScaleTransform, double)>();
				int num2 = 0;
				for (double num3 = 110.0; num3 < a2.Length; num3 += 60.0)
				{
					ScaleTransform scaleTransform = new ScaleTransform(0.6, 0.6, 3.5, 3.5);
					Path item = o.A(a2, new Path
					{
						Data = geometry,
						Fill = fill,
						Width = 7.0,
						Height = 7.0,
						RenderTransform = scaleTransform
					}, num3 - 3.5, array[num2 % array.Length] - 3.5);
					list.Add((item, scaleTransform, (double)num2 * 0.37 % 1.0));
					num2++;
				}
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajM()] = list;
			}
			this.m_A = delegate(double P_0, bool P_1)
			{
				if (P_0 > 0.3)
				{
					A = 0.0;
					A2 = 4 + this.m_A % 3;
				}
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				if (!P_0.Left)
				{
					A = Math.Min(1.0, A + P_1 / 0.5);
				}
				List<(Path, ScaleTransform, double)> list2 = P_0.A<List<(Path, ScaleTransform, double)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajM());
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					double num5 = 0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * (this.m_C / 1.4 + list2[num4].Item3));
					double num6 = Math.Max(this.m_E, this.m_c * 0.6);
					double num7 = 0.6 + 0.4 * num5;
					double num8 = 0.25 + 0.2 * num6 + num5 * (0.25 + 0.2 * num6);
					if (num4 < A2 / 2 + 1 && A < 1.0)
					{
						num7 = Math.Max(num7, 0.6 + (1.0 + 0.8 * this.m_c - 0.6) * (1.0 - A));
						num8 = Math.Max(num8, 1.0 - 0.65 * A);
					}
					ScaleTransform item2 = list2[num4].Item2;
					double scaleX = (list2[num4].Item2.ScaleY = num7);
					item2.ScaleX = scaleX;
					list2[num4].Item1.Opacity = num8;
				}
			});
		}

		private void F()
		{
			Geometry geometry = Geometry.Parse(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajm());
			geometry.Freeze();
			SolidColorBrush stroke = A(this.m_A.Sky, 1.0);
			A[] array = new A[2] { this.m_A, this.m_a };
			foreach (A a2 in array)
			{
				A(a2, new Rectangle
				{
					Width = Math.Max(0.0, a2.Length - 96.0),
					Height = 1.5,
					Fill = A(this.m_A.Sky, 0.3)
				}, 96.0, 25.0);
				List<(Path, TranslateTransform)> list = new List<(Path, TranslateTransform)>();
				for (int num2 = 0; num2 < 12; num2++)
				{
					TranslateTransform translateTransform = new TranslateTransform();
					list.Add((A(a2, new Path
					{
						Data = geometry,
						Stroke = stroke,
						StrokeThickness = 1.6,
						StrokeLineJoin = PenLineJoin.Round,
						RenderTransform = translateTransform,
						Opacity = 0.0
					}, 96.0, 13.0), translateTransform));
				}
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajN()] = list;
				a2.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajn()] = new List<double>();
			}
			this.m_A = delegate
			{
				A[] array2 = new A[2] { this.m_A, this.m_a };
				for (int num3 = 0; num3 < array2.Length; num3++)
				{
					List<double> list2 = array2[num3].A<List<double>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajn());
					if (list2.Count < 12)
					{
						if (list2.Count != 0)
						{
							if (!(list2[list2.Count - 1] > 30.0))
							{
								continue;
							}
						}
						list2.Add(0.0);
					}
				}
			};
			this.m_A.Add(delegate(A P_0, double P_1)
			{
				F f2 = new F();
				f2.A = P_0;
				List<double> list2 = f2.A.A<List<double>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajn());
				List<(Path, TranslateTransform)> list3 = f2.A.A<List<(Path, TranslateTransform)>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajN());
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					list2[num3] += P_1 * 140.0;
				}
				list2.RemoveAll(f2.A);
				for (int num4 = 0; num4 < list3.Count; num4++)
				{
					if (num4 < list2.Count)
					{
						list3[num4].Item2.X = list2[num4];
						double num5 = f2.A.Length * 0.4;
						list3[num4].Item1.Opacity = ((list2[num4] < num5) ? 1.0 : Math.Max(0.0, 1.0 - (list2[num4] - num5) / (f2.A.Length * 0.35 + 1.0)));
					}
					else
					{
						list3[num4].Item1.Opacity = 0.0;
					}
				}
			});
		}

		[CompilerGenerated]
		internal static Brush A(Color P_0)
		{
			return A(new LinearGradientBrush
			{
				MappingMode = BrushMappingMode.Absolute,
				StartPoint = new Point(0.0, 0.0),
				EndPoint = new Point(4.0, 0.0),
				SpreadMethod = GradientSpreadMethod.Repeat,
				GradientStops = 
				{
					new GradientStop(P_0, 0.0),
					new GradientStop(P_0, 0.5),
					new GradientStop(a(P_0, 0.0), 0.5),
					new GradientStop(a(P_0, 0.0), 1.0)
				}
			});
		}

		[CompilerGenerated]
		private void A(A P_0, double P_1)
		{
			double num = Math.Floor(P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajc()) / 13.0);
			double num2 = Math.Round(Math.Clamp(this.m_c * (P_0.Left ? 0.97 : 1.0) * (0.9 + 0.1 * Math.Sin(this.m_C * 7.3 + (double)(P_0.Left ? 1 : 0))), 0.0, 1.0) * 0.95 * num);
			P_0.A<RectangleGeometry>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajb()).Rect = new Rect(0.0, 0.0, num2 * 13.0, 5.0);
			double num3 = P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajD());
			double num4 = P_0.A<double>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajd()) + P_1;
			if (num2 >= num3)
			{
				num4 = 0.0;
				num3 = num2;
			}
			else if (num4 > 0.6)
			{
				num3 = Math.Max(num2, num3 - 1.0);
			}
			P_0.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajD()] = num3;
			P_0.Parts[_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajd()] = num4;
			P_0.A<TranslateTransform>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajC()).X = Math.Max(0.0, num3 - 1.0) * 13.0;
			P_0.Canvas.Children[2].Opacity = ((num3 > 0.0) ? 1 : 0);
		}

		[CompilerGenerated]
		internal static Path A(Brush P_0, double P_1, double P_2)
		{
			return new Path
			{
				Stroke = P_0,
				StrokeThickness = P_1,
				Opacity = P_2,
				StrokeLineJoin = PenLineJoin.Round,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			};
		}

		[CompilerGenerated]
		internal static double a(double P_0, double P_1, double P_2)
		{
			if (!(P_0 < P_1 - 40.0) && !(P_0 > P_2 + 40.0))
			{
				if (!(P_0 < P_1))
				{
					if (!(P_0 > P_2))
					{
						return 1.0;
					}
					return 1.0 - (P_0 - P_2) / 40.0;
				}
				return (P_0 - (P_1 - 40.0)) / 40.0;
			}
			return 0.0;
		}

		[CompilerGenerated]
		private void a(double P_0, bool P_1)
		{
			A[] array = new A[2] { this.m_A, this.m_a };
			for (int num = 0; num < array.Length; num++)
			{
				List<double> list = array[num].A<List<double>>(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ajn());
				if (list.Count >= 12)
				{
					continue;
				}
				if (list.Count != 0)
				{
					if (!(list[list.Count - 1] > 30.0))
					{
						continue;
					}
				}
				list.Add(0.0);
			}
		}
	}
}
