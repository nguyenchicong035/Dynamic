using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using A;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Diagnostics;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Advertisement;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Devices.Enumeration;
using Windows.Devices.Radios;
using Windows.Foundation;
using Windows.Storage.Streams;
using b;

namespace B
{
	internal sealed class M : IDisposable
	{
		private sealed class A : IDisposable
		{
			[Serializable]
			[CompilerGenerated]
			private sealed class A
			{
				public static readonly A A = new A();

				public static Func<GattDeviceServicesResult, IReadOnlyList<GattDeviceService>?> A;

				public static Func<GattCharacteristicsResult, IReadOnlyList<GattCharacteristic>?> A;

				internal IReadOnlyList<GattDeviceService>? A(GattDeviceServicesResult P_0)
				{
					if (P_0.Status != GattCommunicationStatus.Success)
					{
						return null;
					}
					return P_0.Services;
				}

				internal IReadOnlyList<GattCharacteristic>? A(GattCharacteristicsResult P_0)
				{
					if (P_0.Status != GattCommunicationStatus.Success)
					{
						return null;
					}
					return P_0.Characteristics;
				}
			}

			[CompilerGenerated]
			private sealed class a
			{
				public BluetoothLEDevice A;

				public GattDeviceService A;

				internal IAsyncOperation<GattDeviceServicesResult> A(BluetoothCacheMode P_0)
				{
					return this.A.GetGattServicesForUuidAsync(GattServiceUuids.Battery, P_0);
				}

				internal IAsyncOperation<GattCharacteristicsResult> a(BluetoothCacheMode P_0)
				{
					return this.A.GetCharacteristicsForUuidAsync(GattCharacteristicUuids.BatteryLevel, P_0);
				}
			}

			private readonly BluetoothLEDevice m_A;

			private readonly GattDeviceService m_A;

			private readonly GattCharacteristic m_A;

			private readonly Action<int> m_A;

			[CompilerGenerated]
			private int? m_A;

			public int? Level
			{
				[CompilerGenerated]
				get
				{
					return this.m_A;
				}
				[CompilerGenerated]
				set
				{
					this.m_A = num;
				}
			}

			private A(BluetoothLEDevice device, GattDeviceService service, GattCharacteristic characteristic, Action<int> onLevel)
			{
				this.m_A = device;
				this.m_A = service;
				this.m_A = characteristic;
				this.m_A = onLevel;
				this.m_A.ValueChanged += OnValueChanged;
			}

			public static async Task<M.A?> A(string P_0, TimeSpan P_1, Action<int> P_2)
			{
				BluetoothLEDevice A = await M.A.A(BluetoothLEDevice.FromIdAsync(P_0), P_1);
				if ((object)A == null)
				{
					return null;
				}
				GattDeviceService A2 = null;
				try
				{
					A2 = await M.A.A((BluetoothCacheMode cacheMode) => A.GetGattServicesForUuidAsync(GattServiceUuids.Battery, cacheMode), (GattDeviceServicesResult gattDeviceServicesResult) => (gattDeviceServicesResult.Status != GattCommunicationStatus.Success) ? null : gattDeviceServicesResult.Services, P_1);
					GattCharacteristic gattCharacteristic = (((object)A2 != null) ? (await M.A.A((BluetoothCacheMode cacheMode) => A2.GetCharacteristicsForUuidAsync(GattCharacteristicUuids.BatteryLevel, cacheMode), (GattCharacteristicsResult gattCharacteristicsResult) => (gattCharacteristicsResult.Status != GattCommunicationStatus.Success) ? null : gattCharacteristicsResult.Characteristics, P_1)) : null);
					GattCharacteristic gattCharacteristic2 = gattCharacteristic;
					if ((object)A2 == null || (object)gattCharacteristic2 == null)
					{
						A2?.Dispose();
						A.Dispose();
						return null;
					}
					M.A a2 = new M.A(A, A2, gattCharacteristic2, P_2);
					if (gattCharacteristic2.CharacteristicProperties.HasFlag(GattCharacteristicProperties.Notify))
					{
						await M.A.A(gattCharacteristic2.WriteClientCharacteristicConfigurationDescriptorAsync(GattClientCharacteristicConfigurationDescriptorValue.Notify), P_1);
					}
					GattReadResult gattReadResult = await M.A.A(gattCharacteristic2.ReadValueAsync(BluetoothCacheMode.Uncached), P_1);
					if (gattReadResult.Status == GattCommunicationStatus.Success)
					{
						int? num = M.A.A(gattReadResult.Value);
						if (num.HasValue)
						{
							int valueOrDefault = num.GetValueOrDefault();
							a2.Level = valueOrDefault;
						}
					}
					return a2;
				}
				catch
				{
					A2?.Dispose();
					A.Dispose();
					throw;
				}
			}

			public void Dispose()
			{
				this.m_A.ValueChanged -= OnValueChanged;
				this.m_A.Dispose();
				this.m_A.Dispose();
			}

			private void OnValueChanged(GattCharacteristic sender, GattValueChangedEventArgs args)
			{
				int? num = A(args.CharacteristicValue);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					this.m_A(valueOrDefault);
				}
			}

			private static int? A(IBuffer P_0)
			{
				if (P_0.Length < 1)
				{
					return null;
				}
				using DataReader dataReader = DataReader.FromBuffer(P_0);
				byte b2 = dataReader.ReadByte();
				return (b2 <= 100) ? new int?(b2) : ((int?)null);
			}

			private static async Task<A?> A<TResult, A>(Func<BluetoothCacheMode, IAsyncOperation<TResult>> P_0, Func<TResult, IReadOnlyList<A>?> items, TimeSpan P_2) where A : class
			{
				BluetoothCacheMode[] array = new BluetoothCacheMode[2]
				{
					BluetoothCacheMode.Cached,
					BluetoothCacheMode.Uncached
				};
				foreach (BluetoothCacheMode arg in array)
				{
					IReadOnlyList<A> readOnlyList = items(await M.A.A(P_0(arg), P_2));
					if (readOnlyList != null && readOnlyList.Count >= 1)
					{
						return readOnlyList[0];
					}
				}
				return null;
			}

			private static Task<T> A<T>(IAsyncOperation<T> P_0, TimeSpan P_1)
			{
				return P_0.AsTask().WaitAsync(P_1);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string> A;

			public static Func<string> a;

			public static Func<string, string[]> A;

			public static Func<string[], bool> A;

			public static Func<string[], L> A;

			public static Func<int, bool> A;

			public static Func<Radio, bool> A;

			public static Func<KeyValuePair<string, DeviceInformation>, string> A;

			public static Func<int?, bool> A;

			public static Func<KeyValuePair<string, DeviceInformation>, IEnumerable<string>> A;

			public static Comparison<L> A;

			internal string A()
			{
				return BluetoothDevice.GetDeviceSelectorFromPairingState(pairingState: true);
			}

			internal string a()
			{
				return BluetoothLEDevice.GetDeviceSelectorFromPairingState(pairingState: true);
			}

			internal string[] A(string P_0)
			{
				return P_0.Split(':');
			}

			internal bool A(string[] P_0)
			{
				int result;
				if (P_0.Length >= 3)
				{
					return int.TryParse(P_0[1], out result);
				}
				return false;
			}

			internal L a(string[] P_0)
			{
				BluetoothDeviceKind result;
				return new L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqQ() + P_0[0], P_0[0], Enum.TryParse<BluetoothDeviceKind>(P_0[2], out result) ? result : BluetoothDeviceKind.Other, int.Parse(P_0[1], CultureInfo.InvariantCulture), P_0.Length < 4 || P_0[3] != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAs());
			}

			internal bool A(int P_0)
			{
				return P_0 <= 10;
			}

			internal bool A(Radio P_0)
			{
				return P_0.Kind == RadioKind.Bluetooth;
			}

			internal string A(KeyValuePair<string, DeviceInformation> P_0)
			{
				return M.A(P_0.Value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aes()) ?? P_0.Key;
			}

			internal bool A(int? P_0)
			{
				return P_0.HasValue;
			}

			internal IEnumerable<string> a(KeyValuePair<string, DeviceInformation> P_0)
			{
				if (!P_0.Value.Properties.TryGetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeT(), out var value))
				{
					return Array.Empty<string>();
				}
				return (value as string[]) ?? Array.Empty<string>();
			}

			internal int A(L P_0, L P_1)
			{
				return string.Compare(P_0.Name, P_1.Name, StringComparison.CurrentCultureIgnoreCase);
			}
		}

		[CompilerGenerated]
		private sealed class B
		{
			public DeviceInformation A;

			public M A;

			internal void A()
			{
				this.A.OnEndpoint(this.A.Id, this.A, null);
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public DeviceInformationUpdate A;

			public M A;

			internal void A()
			{
				this.A.OnEndpoint(this.A.Id, null, this.A);
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public DeviceInformationUpdate A;

			public M A;

			internal void A()
			{
				this.A.OnEndpointRemoved(this.A.Id);
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public M A;

			public string A;

			internal void A(int P_0)
			{
				D d2 = new D
				{
					A = this,
					A = P_0
				};
				this.A.m_A.BeginInvoke(new Action(d2.A));
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public int A;

			public c A;

			internal void A()
			{
				this.A.A.OnGattLevel(this.A.A, this.A);
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public (int Model, int Percent) A;

			public M A;

			internal void A()
			{
				if (!this.A.m_B && this.A.m_A.GetValueOrDefault(this.A.Model, -1) != this.A.Percent)
				{
					this.A.m_A[this.A.Model] = this.A.Percent;
					this.A.c();
				}
			}
		}

		[CompilerGenerated]
		private sealed class E
		{
			public M A;

			public RadioState A;

			internal void A()
			{
				this.A.OnRadioState(this.A);
			}
		}

		private const string m_A = "{104EA319-6EE2-4701-BD47-8DDBF425BBE5} 2";

		private const string m_a = "System.Devices.ContainerId";

		private const string m_B = "System.Devices.Aep.ContainerId";

		private const string m_b = "System.Devices.Aep.IsConnected";

		private const string m_C = "System.Devices.Aep.Category";

		private const string m_c = "System.Devices.DeviceInstanceId:~<\"BTH\"";

		private static readonly TimeSpan m_A = TimeSpan.FromMinutes(1L);

		private static readonly TimeSpan m_a = TimeSpan.FromSeconds(5L);

		private static readonly TimeSpan m_B = TimeSpan.FromSeconds(10L);

		private readonly Dispatcher m_A;

		private readonly ICompanionLog m_A;

		private readonly DispatcherTimer m_A;

		private readonly List<DeviceWatcher> m_A = new List<DeviceWatcher>();

		private readonly Dictionary<string, DeviceInformation> m_A = new Dictionary<string, DeviceInformation>(StringComparer.Ordinal);

		private readonly Dictionary<string, int> m_A = new Dictionary<string, int>(StringComparer.Ordinal);

		private readonly Dictionary<string, int> m_a = new Dictionary<string, int>(StringComparer.Ordinal);

		private readonly Dictionary<int, int> m_A = new Dictionary<int, int>();

		private BluetoothLEAdvertisementWatcher? m_A;

		private readonly Dictionary<string, A?> m_A = new Dictionary<string, A>(StringComparer.Ordinal);

		private readonly string? m_D = Environment.GetEnvironmentVariable(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aer());

		private List<L> m_A = new List<L>();

		private DispatcherTimer? m_a;

		private Radio? m_A;

		private bool m_A;

		private bool m_a;

		private bool m_B;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private IReadOnlyList<L> m_A = Array.Empty<L>();

		public IReadOnlyList<L> Devices
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			private set
			{
				this.m_A = readOnlyList;
			}
		}

		public event Action? Changed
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

		public M(Dispatcher dispatcher, ICompanionLog log)
		{
			this.m_A = dispatcher;
			this.m_A = log;
			this.m_A = new DispatcherTimer(M.m_A, DispatcherPriority.Background, delegate
			{
				OnPoll();
			}, dispatcher);
			this.m_A.Stop();
		}

		public void A()
		{
			if (this.m_B || this.m_A.Count > 0)
			{
				return;
			}
			Func<string>[] array = new Func<string>[2]
			{
				() => BluetoothDevice.GetDeviceSelectorFromPairingState(pairingState: true),
				() => BluetoothLEDevice.GetDeviceSelectorFromPairingState(pairingState: true)
			};
			foreach (Func<string> func in array)
			{
				try
				{
					DeviceWatcher deviceWatcher = DeviceInformation.CreateWatcher(func(), new e<string>(new string[3]
					{
						_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeS(),
						_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aes(),
						_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeT()
					}), DeviceInformationKind.AssociationEndpoint);
					deviceWatcher.Added += delegate(DeviceWatcher P_0, DeviceInformation P_1)
					{
						this.m_A.BeginInvoke((Action)delegate
						{
							OnEndpoint(P_1.Id, P_1, null);
						});
					};
					deviceWatcher.Updated += delegate(DeviceWatcher P_0, DeviceInformationUpdate P_1)
					{
						this.m_A.BeginInvoke((Action)delegate
						{
							OnEndpoint(P_1.Id, null, P_1);
						});
					};
					deviceWatcher.Removed += delegate(DeviceWatcher P_0, DeviceInformationUpdate P_1)
					{
						this.m_A.BeginInvoke((Action)delegate
						{
							OnEndpointRemoved(P_1.Id);
						});
					};
					deviceWatcher.Start();
					this.m_A.Add(deviceWatcher);
				}
				catch (Exception exception)
				{
					this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aet(), exception);
				}
			}
			C();
			B();
			this.m_A.Start();
			if (!string.IsNullOrEmpty(this.m_D))
			{
				this.m_a = new DispatcherTimer(TimeSpan.FromSeconds(2L), DispatcherPriority.Background, delegate
				{
					a();
				}, this.m_A);
				a();
			}
		}

		private void a()
		{
			try
			{
				this.m_A = (from P_0 in File.ReadAllLines(this.m_D)
					select P_0.Split(':') into P_0
					where P_0.Length >= 3 && int.TryParse(P_0[1], out var result)
					select new L(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqQ() + P_0[0], P_0[0], Enum.TryParse<BluetoothDeviceKind>(P_0[2], out result) ? result : BluetoothDeviceKind.Other, int.Parse(P_0[1], CultureInfo.InvariantCulture), P_0.Length < 4 || P_0[3] != _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAs())).ToList();
			}
			catch (IOException)
			{
			}
			c();
		}

		public void Dispose()
		{
			if (this.m_B)
			{
				return;
			}
			this.m_B = true;
			this.m_A.Stop();
			this.m_a?.Stop();
			foreach (DeviceWatcher item in this.m_A)
			{
				try
				{
					DeviceWatcherStatus status = item.Status;
					if ((uint)(status - 1) <= 1u)
					{
						item.Stop();
					}
				}
				catch (Exception)
				{
				}
			}
			this.m_A.Clear();
			Radio radio = this.m_A;
			if ((object)radio != null)
			{
				radio.StateChanged -= OnRadioStateChanged;
			}
			foreach (A value in this.m_A.Values)
			{
				value?.Dispose();
			}
			this.m_A.Clear();
			BluetoothLEAdvertisementWatcher bluetoothLEAdvertisementWatcher = this.m_A;
			if ((object)bluetoothLEAdvertisementWatcher != null)
			{
				this.m_A = null;
				bluetoothLEAdvertisementWatcher.Received -= OnAdvert;
				bluetoothLEAdvertisementWatcher.Stop();
			}
		}

		private void OnEndpoint(string id, DeviceInformation? added, DeviceInformationUpdate? update)
		{
			if (this.m_B)
			{
				return;
			}
			DeviceInformation value;
			bool flag = this.m_A.TryGetValue(id, out value) && A(value);
			if ((object)added != null)
			{
				this.m_A[id] = added;
			}
			else
			{
				if ((object)value == null || (object)update == null)
				{
					return;
				}
				value.Update(update);
			}
			bool flag2 = A(this.m_A[id]);
			if (flag2 != flag)
			{
				if (flag2)
				{
					this.m_A.Stop();
					this.m_A.Interval = M.m_a;
					this.m_A.Start();
					A(id);
				}
				else
				{
					a(id);
				}
			}
			c();
		}

		private void OnEndpointRemoved(string id)
		{
			this.m_A.Remove(id);
			a(id);
			c();
		}

		private bool A(DeviceInformation P_0)
		{
			if (!this.m_A && P_0.Properties.TryGetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeS(), out var value))
			{
				if (value is bool)
				{
					return (bool)value;
				}
				return false;
			}
			return false;
		}

		private static string? A(DeviceInformation P_0, string P_1)
		{
			if (!P_0.Properties.TryGetValue(P_1, out var value) || !(value is Guid guid) || !(guid != Guid.Empty))
			{
				return null;
			}
			return guid.ToString();
		}

		private void OnPoll()
		{
			this.m_A.Stop();
			this.m_A.Interval = M.m_A;
			this.m_A.Start();
			if (this.m_A.Values.Any(A))
			{
				B();
			}
		}

		private async Task B()
		{
			if (this.m_a)
			{
				return;
			}
			this.m_a = true;
			try
			{
				DeviceInformationCollection deviceInformationCollection = await DeviceInformation.FindAllAsync(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqs(), new e<string>(new string[2]
				{
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqT(),
					_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqt()
				}), DeviceInformationKind.Device);
				if (this.m_B)
				{
					return;
				}
				this.m_A.Clear();
				foreach (DeviceInformation item in deviceInformationCollection)
				{
					string text = A(item, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqt());
					if (text != null)
					{
						if (item.Properties.TryGetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqT(), out var value) && value is byte b2 && b2 <= 100)
						{
							this.m_A[text] = b2;
						}
						int? num = B(item.Id);
						if (num.HasValue)
						{
							int valueOrDefault = num.GetValueOrDefault();
							this.m_a[text] = valueOrDefault;
						}
					}
				}
				c();
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqU(), exception);
			}
			finally
			{
				this.m_a = false;
			}
		}

		private async Task A(string P_0)
		{
			if (!P_0.StartsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqq(), StringComparison.OrdinalIgnoreCase) || !this.m_A.TryAdd(P_0, null))
			{
				return;
			}
			try
			{
				c CS_0024_003C_003E8__locals0;
				A a2 = await M.A.A(P_0, M.m_B, delegate(int num)
				{
					D d2 = new D();
					d2.A = CS_0024_003C_003E8__locals0;
					d2.A = num;
					this.m_A.BeginInvoke(new Action(d2.A));
				});
				if (this.m_B || !this.m_A.ContainsKey(P_0) || !this.m_A.TryGetValue(P_0, out DeviceInformation value) || !A(value))
				{
					a2?.Dispose();
					return;
				}
				this.m_A[P_0] = a2;
				this.m_A.Info((a2 == null) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqr() : (_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqR() + (a2.Level?.ToString() ?? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aX())));
				c();
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqS(), exception);
			}
		}

		private void OnGattLevel(string id, int level)
		{
			if (!this.m_B && this.m_A.TryGetValue(id, out A value) && value != null)
			{
				value.Level = level;
				c();
			}
		}

		private void a(string P_0)
		{
			if (this.m_A.Remove(P_0, out A value))
			{
				value?.Dispose();
			}
		}

		internal static int? B(string P_0)
		{
			int num = P_0.IndexOf(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeU(), StringComparison.OrdinalIgnoreCase);
			if (num < 0 || num + 21 > P_0.Length || !int.TryParse(P_0.AsSpan(num + 17, 4), NumberStyles.HexNumber, null, out var result))
			{
				return null;
			}
			return result;
		}

		internal static (int Model, int Percent)? A(byte[] data)
		{
			if (data.Length < 8 || data[0] != 7)
			{
				return null;
			}
			int item = data[3] | (data[4] << 8);
			List<int> list = new int[2]
			{
				data[6] >> 4,
				data[6] & 0xF
			}.Where((int P_0) => P_0 <= 10).ToList();
			if (list.Count != 0)
			{
				return (item, list.Min() * 10);
			}
			return null;
		}

		private void b()
		{
			bool flag = !this.m_A && this.m_A.Any<KeyValuePair<string, DeviceInformation>>(delegate(KeyValuePair<string, DeviceInformation> P_0)
			{
				if (A(P_0.Value))
				{
					string text = A(P_0.Value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aes());
					if (text != null)
					{
						return this.m_a.ContainsKey(text);
					}
				}
				return false;
			});
			try
			{
				if (flag && (object)this.m_A == null)
				{
					this.m_A = new BluetoothLEAdvertisementWatcher
					{
						ScanningMode = BluetoothLEScanningMode.Passive
					};
					this.m_A.Received += OnAdvert;
					this.m_A.Start();
				}
				else if (!flag)
				{
					BluetoothLEAdvertisementWatcher bluetoothLEAdvertisementWatcher = this.m_A;
					if ((object)bluetoothLEAdvertisementWatcher != null)
					{
						this.m_A = null;
						bluetoothLEAdvertisementWatcher.Received -= OnAdvert;
						bluetoothLEAdvertisementWatcher.Stop();
					}
				}
			}
			catch (Exception exception)
			{
				this.m_A = null;
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeu(), exception);
			}
		}

		private void OnAdvert(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
		{
			if (args.RawSignalStrengthInDBm < -70)
			{
				return;
			}
			foreach (BluetoothLEManufacturerData manufacturerDatum in args.Advertisement.ManufacturerData)
			{
				if (manufacturerDatum.CompanyId != 76 || manufacturerDatum.Data.Length < 8)
				{
					continue;
				}
				byte[] array = new byte[manufacturerDatum.Data.Length];
				using (DataReader dataReader = DataReader.FromBuffer(manufacturerDatum.Data))
				{
					dataReader.ReadBytes(array);
				}
				(int, int)? tuple = M.A(array);
				if (!tuple.HasValue)
				{
					continue;
				}
				(int Model, int Percent) A = tuple.GetValueOrDefault();
				this.m_A.BeginInvoke((Action)delegate
				{
					if (!this.m_B && this.m_A.GetValueOrDefault(A.Model, -1) != A.Percent)
					{
						this.m_A[A.Model] = A.Percent;
						c();
					}
				});
			}
		}

		private async Task C()
		{
			_ = 1;
			try
			{
				if (await Radio.RequestAccessAsync() == RadioAccessStatus.Allowed)
				{
					Radio radio = (await Radio.GetRadiosAsync()).FirstOrDefault((Radio P_0) => P_0.Kind == RadioKind.Bluetooth);
					if ((object)radio != null && !this.m_B)
					{
						this.m_A = radio;
						radio.StateChanged += OnRadioStateChanged;
						OnRadioState(radio.State);
					}
				}
			}
			catch (Exception exception)
			{
				this.m_A.Warn(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aqu(), exception);
			}
		}

		private void OnRadioStateChanged(Radio radio, object args)
		{
			RadioState A = radio.State;
			this.m_A.BeginInvoke((Action)delegate
			{
				OnRadioState(A);
			});
		}

		private void OnRadioState(RadioState state)
		{
			bool flag = (uint)(state - 2) <= 1u;
			bool flag2 = flag;
			if (this.m_B || flag2 == this.m_A)
			{
				return;
			}
			this.m_A = flag2;
			foreach (string item in flag2 ? this.m_A.Keys.ToList() : new List<string>())
			{
				a(item);
			}
			foreach (var (text2, deviceInformation2) in (List<KeyValuePair<string, DeviceInformation>>)(flag2 ? ((IList)new List<KeyValuePair<string, DeviceInformation>>()) : ((IList)this.m_A.ToList())))
			{
				if (A(deviceInformation2))
				{
					A(text2);
				}
			}
			c();
		}

		private void c()
		{
			if (this.m_B)
			{
				return;
			}
			List<L> list = new List<L>();
			foreach (IGrouping<string, KeyValuePair<string, DeviceInformation>> item in from P_0 in this.m_A
				group P_0 by A(P_0.Value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aes()) ?? P_0.Key)
			{
				bool flag = item.Any((KeyValuePair<string, DeviceInformation> P_0) => A(P_0.Value));
				int? num = (flag ? item.Select((KeyValuePair<string, DeviceInformation> P_0) => this.m_A.GetValueOrDefault(P_0.Key)?.Level).FirstOrDefault((int? P_0) => P_0.HasValue) : ((int?)null));
				int value;
				int value2;
				int? num2 = ((this.m_a.TryGetValue(item.Key, out value) && this.m_A.TryGetValue(value, out value2)) ? new int?(value2) : ((int?)null));
				int value3;
				int? num3 = num ?? num2 ?? (this.m_A.TryGetValue(item.Key, out value3) ? new int?(value3) : ((int?)null));
				if (num3.HasValue)
				{
					int valueOrDefault = num3.GetValueOrDefault();
					DeviceInformation value4 = item.First().Value;
					object value5;
					string text = item.SelectMany((KeyValuePair<string, DeviceInformation> P_0) => (!P_0.Value.Properties.TryGetValue(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeT(), out value5)) ? ((IEnumerable<string>)Array.Empty<string>()) : ((IEnumerable<string>)((value5 as string[]) ?? Array.Empty<string>()))).FirstOrDefault();
					list.Add(new L(item.Key, value4.Name, L.A(text), valueOrDefault, flag, !num.HasValue && num2.HasValue));
				}
			}
			b();
			list.AddRange(this.m_A);
			list.Sort((L P_0, L P_1) => string.Compare(P_0.Name, P_1.Name, StringComparison.CurrentCultureIgnoreCase));
			if (!list.SequenceEqual(Devices))
			{
				Devices = list;
				this.m_A?.Invoke();
			}
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			OnPoll();
		}

		[CompilerGenerated]
		private void A(DeviceWatcher P_0, DeviceInformation P_1)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				OnEndpoint(P_1.Id, P_1, null);
			});
		}

		[CompilerGenerated]
		private void A(DeviceWatcher P_0, DeviceInformationUpdate P_1)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				OnEndpoint(P_1.Id, null, P_1);
			});
		}

		[CompilerGenerated]
		private void a(DeviceWatcher P_0, DeviceInformationUpdate P_1)
		{
			this.m_A.BeginInvoke((Action)delegate
			{
				OnEndpointRemoved(P_1.Id);
			});
		}

		[CompilerGenerated]
		private void a(object? _, EventArgs P_1)
		{
			a();
		}

		[CompilerGenerated]
		private bool A(KeyValuePair<string, DeviceInformation> P_0)
		{
			if (A(P_0.Value))
			{
				string text = A(P_0.Value, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aes());
				if (text != null)
				{
					return this.m_a.ContainsKey(text);
				}
			}
			return false;
		}

		[CompilerGenerated]
		private bool a(KeyValuePair<string, DeviceInformation> P_0)
		{
			return A(P_0.Value);
		}

		[CompilerGenerated]
		private int? B(KeyValuePair<string, DeviceInformation> P_0)
		{
			return this.m_A.GetValueOrDefault(P_0.Key)?.Level;
		}
	}
	internal sealed class m : Window
	{
		private enum Phase
		{
			Hidden,
			Grow,
			Hold,
			Return,
			Emerge,
			Shrink
		}

		private const double m_A = 38.0;

		private const double m_a = 24.0;

		private const double m_B = 140.0;

		private const double m_b = 10.0;

		private const double m_C = 20.0;

		private const double m_c = 5.0;

		private const double m_D = 12.0;

		private const double d = 17.0;

		private const double E = 0.35;

		private const double e = 0.5;

		private const double F = 1.2;

		private const double f = 0.7;

		private const double G = 0.9;

		private const double g = 0.4;

		private static readonly Brush m_A = A(34, 197, 94);

		private static readonly Brush m_a = A(239, 68, 68);

		private static readonly Brush m_B = A(59, 130, 246);

		private const double H = 2.4;

		private readonly Func<global::b.G> m_A;

		private readonly global::b.F m_A = new global::b.F();

		private readonly Ellipse m_A;

		private readonly DropShadowEffect m_A = new DropShadowEffect
		{
			BlurRadius = 10.0,
			ShadowDepth = 2.0,
			Opacity = 0.35
		};

		private readonly ScaleTransform m_A = new ScaleTransform(0.0, 0.0);

		private readonly RotateTransform m_A = new RotateTransform(0.0);

		private readonly Grid m_A;

		private readonly System.Windows.Shapes.Path m_A;

		private readonly Line m_A;

		private readonly ScaleTransform m_a = new ScaleTransform(0.0, 0.0);

		private readonly Stopwatch m_A = Stopwatch.StartNew();

		private nint m_A;

		private double h = 1.0;

		private Phase m_A;

		private TimeSpan m_A;

		private bool m_A;

		private double I = 1.2;

		private bool m_a;

		private bool m_B;

		private double i;

		private bool m_b;

		private Point m_A;

		private double J;

		private double j;

		private double K;

		private double k;

		private double L;

		private bool m_C;

		[CompilerGenerated]
		private Action? m_A;

		[CompilerGenerated]
		private Action? m_a;

		[CompilerGenerated]
		private Action? m_B;

		public bool IsPlaying => this.m_A != Phase.Hidden;

		public event Action? Touched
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

		public event Action? Snapped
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

		public event Action? Finished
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

		public m(Func<global::b.G> anchor)
		{
			this.m_A = anchor;
			base.WindowStyle = WindowStyle.None;
			base.AllowsTransparency = true;
			base.Background = Brushes.Transparent;
			base.Topmost = true;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.ResizeMode = ResizeMode.NoResize;
			base.Width = 140.0;
			base.Height = 140.0;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			base.IsHitTestVisible = false;
			this.m_A = new Ellipse
			{
				Width = 38.0,
				Height = 38.0,
				RenderTransformOrigin = new Point(0.5, 0.5),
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
			Canvas.SetLeft(this.m_A, 51.0);
			Canvas.SetTop(this.m_A, 51.0);
			this.m_A = new System.Windows.Shapes.Path
			{
				Width = 17.0,
				Height = 17.0,
				Stretch = Stretch.Uniform,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			this.m_A = new Line
			{
				X1 = 4.0,
				Y1 = 20.0,
				X2 = 20.0,
				Y2 = 4.0,
				Stroke = m.m_a,
				StrokeThickness = 2.2,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			};
			this.m_A = new Grid
			{
				Width = 24.0,
				Height = 24.0,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = this.m_a,
				Children = 
				{
					(UIElement)this.m_A,
					(UIElement)this.m_A
				}
			};
			Canvas.SetLeft(this.m_A, 58.0);
			Canvas.SetTop(this.m_A, 58.0);
			base.Content = new Canvas
			{
				Width = 140.0,
				Height = 140.0,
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

		public bool A(N P_0)
		{
			return A(global::A.J.A((P_0.Kind == ConnectivityKind.Wifi) ? _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeW() : _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aev()), P_0.Connected ? m.m_A : m.m_a, P_0.Connected, 1.2);
		}

		public bool A()
		{
			return A(global::A.J.A(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aew()), m.m_B, true, 2.4);
		}

		private bool A(Geometry P_0, Brush P_1, bool P_2, double P_3)
		{
			if (IsPlaying)
			{
				return false;
			}
			this.m_A = global::b.f.A(this);
			if (global::b.f.A(this.m_A, out var size))
			{
				h = Math.Max(0.5, size.Width / 140.0);
			}
			this.m_A = P_2;
			I = P_3;
			this.m_B = false;
			this.m_b = false;
			this.m_C = false;
			J = (j = 0.0);
			k = 0.0;
			L = 0.0;
			K = 0.0;
			this.m_A.Data = P_0;
			this.m_A.Fill = P_1;
			this.m_A.Visibility = (P_2 ? Visibility.Collapsed : Visibility.Visible);
			global::b.G g2 = this.m_A();
			this.m_A = (P_2 ? A(g2) : a(g2).Edge);
			c();
			global::b.f.A(this.m_A, this.m_A, true);
			A(P_2 ? Phase.Grow : Phase.Emerge);
			Show();
			global::b.f.A(this.m_A, this.m_A, true);
			B();
			return true;
		}

		public void a()
		{
			if (this.m_A != Phase.Hidden)
			{
				this.m_A = Phase.Hidden;
				b();
				Hide();
			}
		}

		private void A(Phase P_0)
		{
			this.m_A = P_0;
			this.m_A = this.m_A.Elapsed;
		}

		private void B()
		{
			if (!this.m_a)
			{
				this.m_a = true;
				CompositionTarget.Rendering += OnFrame;
			}
		}

		private void b()
		{
			if (this.m_a)
			{
				this.m_a = false;
				CompositionTarget.Rendering -= OnFrame;
			}
		}

		protected override void OnClosed(EventArgs e)
		{
			this.m_A = Phase.Hidden;
			b();
			base.OnClosed(e);
		}

		private void OnFrame(object? sender, EventArgs e)
		{
			if (this.m_A == Phase.Hidden)
			{
				b();
				return;
			}
			double totalSeconds = (this.m_A.Elapsed - this.m_A).TotalSeconds;
			global::b.G g2 = this.m_A();
			this.m_C = false;
			switch (this.m_A)
			{
			case Phase.Grow:
				B(g2, totalSeconds);
				break;
			case Phase.Hold:
				b(g2, totalSeconds);
				break;
			case Phase.Return:
				C(g2, totalSeconds);
				break;
			case Phase.Emerge:
				c(g2, totalSeconds);
				break;
			case Phase.Shrink:
				D(g2, totalSeconds);
				break;
			}
			if (this.m_A != Phase.Hidden)
			{
				c();
			}
		}

		private Point A(global::b.G P_0)
		{
			double num = Math.Min(20.0 * h, P_0.Bounds.Height / 2.0);
			return new Point(P_0.Bounds.Right + 29.0 * h, P_0.Bounds.Top + num);
		}

		private Point A(global::b.G P_0, double P_1)
		{
			double num = P_0.Bounds.Top + 4.0 * h;
			double max = Math.Max(num, P_0.Bounds.Bottom - 4.0 * h);
			return new Point(P_0.Bounds.Right - 5.0 * h, Math.Clamp(P_1, num, max));
		}

		private (Point Edge, Vector Out, double Length) a(global::b.G P_0)
		{
			Point point = A(P_0);
			Point point2 = A(P_0, point.Y);
			Vector vector = point - point2;
			double length = vector.Length;
			if (!(length > 1.0))
			{
				return (Edge: point2, Out: new Vector(1.0, 0.0), Length: 1.0);
			}
			return (Edge: point2, Out: vector / length, Length: length);
		}

		private double a(global::b.G P_0, double P_1)
		{
			return Math.Min(B(P_0), Math.Max(1.5 * h, P_1));
		}

		private double B(global::b.G P_0)
		{
			return Math.Max(12.0 * h, Math.Max(0.0, P_0.Bounds.Height / 2.0 - P_0.CornerRadius) + 3.0 * h);
		}

		private void B(global::b.G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.5);
			this.m_A = A(P_0);
			K = 0.0;
			J = (j = B(num));
			k = B((num - 0.45) / 0.55);
			if (num >= 1.0)
			{
				A(Phase.Hold);
			}
		}

		private void b(global::b.G P_0, double P_1)
		{
			this.m_A = A(P_0);
			K = 0.0;
			L = 0.0;
			J = (j = 1.0 + 0.035 * Math.Sin(P_1 * 2.0 * Math.PI / 1.1));
			k = 1.0;
			if (P_1 >= I)
			{
				A(this.m_A ? Phase.Return : Phase.Shrink);
			}
		}

		private void C(global::b.G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.7);
			(Point Edge, Vector Out, double Length) tuple = a(P_0);
			Point item = tuple.Edge;
			Vector item2 = tuple.Out;
			double num2 = 19.0 * h;
			double num3 = 10.0 * h;
			double num4 = 1.0 + 0.1 * Math.Sin(Math.PI * Math.Min(1.0, num / 0.8));
			double num5 = 1.0 - 0.95 * A((num - 0.4) / 0.45);
			J = num4 * num5;
			j = num5 / Math.Sqrt(num4);
			double num6 = num2 * J;
			double num7 = ((num < 0.55) ? (num3 * (1.0 - 0.6 * A(num / 0.55))) : (num3 * 0.4 + (0.0 - 0.3 * num2 - num6 - num3 * 0.4) * A((num - 0.55) / 0.4)));
			Point point = new Point(P_0.Bounds.Right, item.Y);
			this.m_A = point + item2 * (num6 + num7);
			K = Math.Atan2(item2.Y, item2.X) * 180.0 / Math.PI;
			k = num5;
			L = A(num / 0.7);
			this.m_C = this.m_A.A(this.m_A, 140.0, h, this.m_A, num2 * j, num6, item, item2, a(P_0, num2 * j), L, num2, 6.0 * h);
			if (!this.m_b)
			{
				this.m_b = true;
				this.m_A?.Invoke();
			}
			if (num >= 1.0)
			{
				C();
			}
		}

		private void c(global::b.G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.9);
			(Point Edge, Vector Out, double Length) tuple = a(P_0);
			Point item = tuple.Edge;
			Vector item2 = tuple.Out;
			double item3 = tuple.Length;
			double num2 = 19.0 * h;
			double num3 = ((num < 0.6) ? (1.4 * A(num / 0.6)) : (1.4 - 0.4 * a((num - 0.6) / 0.4)));
			double num4 = item3 * num3;
			double num5 = A(num / 0.35);
			this.m_A = item + item2 * num4;
			double num8;
			if (!this.m_B)
			{
				double num6 = num4 - num2 * num5;
				double num7 = Math.Clamp(num6 / (17.0 * h), 0.0, 1.0);
				num8 = 1.0 + 0.3 * num7;
				L = 1.0 - A(num7);
				if (num > 0.2 && num6 > 17.0 * h)
				{
					this.m_B = true;
					i = P_1;
					this.m_a?.Invoke();
				}
			}
			else
			{
				num8 = 1.0 + 0.3 * Math.Exp((0.0 - (P_1 - i)) * 9.0);
				L = 0.0;
			}
			J = num5 * num8;
			j = num5 / Math.Sqrt(num8);
			K = Math.Atan2(item2.Y, item2.X) * 180.0 / Math.PI;
			k = A((num - 0.3) / 0.5);
			if (!this.m_B && num5 > 0.04)
			{
				this.m_C = this.m_A.A(this.m_A, 140.0, h, this.m_A, num2 * j, num2 * J, item, item2, a(P_0, num2 * j), L, num2, 6.0 * h);
			}
			if (num >= 1.0)
			{
				A(Phase.Hold);
			}
		}

		private void D(global::b.G P_0, double P_1)
		{
			double num = Math.Min(1.0, P_1 / 0.4);
			double num2 = 1.0 - A(num);
			this.m_A = A(P_0);
			K = 0.0;
			J = (j = num2);
			k = num2;
			if (num >= 1.0)
			{
				C();
			}
		}

		private void C()
		{
			this.m_A = Phase.Hidden;
			b();
			Hide();
			this.m_B?.Invoke();
		}

		private void c()
		{
			if (!this.m_C)
			{
				this.m_A.A();
			}
			this.m_A.Opacity = 0.35 * (1.0 - (this.m_C ? Math.Min(1.0, L * 3.0) : 0.0));
			this.m_A.ScaleX = Math.Max(0.0, J);
			this.m_A.ScaleY = Math.Max(0.0, j);
			this.m_A.Angle = K;
			double num = Math.Max(0.0, k);
			ScaleTransform scaleTransform = this.m_a;
			double scaleX = (this.m_a.ScaleY = num);
			scaleTransform.ScaleX = scaleX;
			global::b.f.A(this.m_A, this.m_A, false);
		}

		private static Brush A(byte P_0, byte P_1, byte P_2)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(P_0, P_1, P_2));
			solidColorBrush.Freeze();
			return solidColorBrush;
		}

		private static double A(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return P_0 * P_0 * (3.0 - 2.0 * P_0);
		}

		private static double a(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			return 1.0 - (1.0 - P_0) * (1.0 - P_0);
		}

		private static double B(double P_0)
		{
			P_0 = Math.Clamp(P_0, 0.0, 1.0);
			double num = P_0 - 1.0;
			return 1.0 + 3.2 * num * num * num + 2.2 * num * num;
		}

		[CompilerGenerated]
		private void A(object? _, EventArgs P_1)
		{
			global::b.f.A(new WindowInteropHelper(this).Handle, true, false);
		}
	}
}
namespace b
{
	internal sealed class M(string Uid, string Name, string? Avatar, string? Status) : IEquatable<M>
	{
		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly string? B;

		[CompilerGenerated]
		private readonly string? b;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(M);
			}
		}

		public string Uid
		{
			[CompilerGenerated]
			get
			{
				return this.Uid;
			}
			[CompilerGenerated]
			init
			{
				this.Uid = text;
			}
		}

		public string Name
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

		public string? Avatar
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

		public string? Status
		{
			[CompilerGenerated]
			get
			{
				return b;
			}
			[CompilerGenerated]
			init
			{
				b = text;
			}
		}

		public M(string Uid, string Name, string? Avatar, string? Status)
		{
			this.m_A = Uid;
			a = Name;
			B = Avatar;
			b = Status;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJn());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahV());
			P_0.Append((object?)Uid);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cK());
			P_0.Append((object?)Name);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cj());
			P_0.Append((object?)Avatar);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ahR());
			P_0.Append((object?)Status);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(M? P_0, M? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(M? P_0, M? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Uid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(b);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as M);
		}

		[CompilerGenerated]
		public bool Equals(M? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(this.Uid, other.Uid) && EqualityComparer<string>.Default.Equals(a, other.a) && EqualityComparer<string>.Default.Equals(B, other.B))
				{
					return EqualityComparer<string>.Default.Equals(b, other.b);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public M A()
		{
			return new M(this);
		}

		[CompilerGenerated]
		private M(M original)
		{
			this.m_A = original.m_A;
			a = original.a;
			B = original.B;
			b = original.b;
		}

		[CompilerGenerated]
		public void A(out string P_0, out string P_1, out string? Avatar, out string? Status)
		{
			P_0 = Uid;
			P_1 = Name;
			Avatar = this.Avatar;
			Status = this.Status;
		}
	}
	internal sealed class m(M From, string Pet, string Face, int Count) : IEquatable<m>
	{
		[CompilerGenerated]
		private readonly M m_A;

		[CompilerGenerated]
		private readonly string m_A;

		[CompilerGenerated]
		private readonly string a;

		[CompilerGenerated]
		private readonly int m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(m);
			}
		}

		public M From
		{
			[CompilerGenerated]
			get
			{
				return this.From;
			}
			[CompilerGenerated]
			init
			{
				this.From = m2;
			}
		}

		public string Pet
		{
			[CompilerGenerated]
			get
			{
				return this.m_A;
			}
			[CompilerGenerated]
			init
			{
				this.m_A = text;
			}
		}

		public string Face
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

		public int Count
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

		public m(M From, string Pet, string Face, int Count)
		{
			this.m_A = From;
			this.m_A = Pet;
			a = Face;
			this.m_A = Count;
			base._002Ector();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJO());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJo());
			P_0.Append(From);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.cp());
			P_0.Append((object?)Pet);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aJP());
			P_0.Append((object?)Face);
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ev());
			P_0.Append(Count.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(m? P_0, m? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(m? P_0, m? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<M>.Default.GetHashCode(this.From)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.m_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(a)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as m);
		}

		[CompilerGenerated]
		public bool Equals(m? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<M>.Default.Equals(this.From, other.From) && EqualityComparer<string>.Default.Equals(this.m_A, other.m_A) && EqualityComparer<string>.Default.Equals(a, other.a))
				{
					return EqualityComparer<int>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public m A()
		{
			return new m(this);
		}

		[CompilerGenerated]
		private m(m original)
		{
			this.m_A = original.m_A;
			this.m_A = original.m_A;
			a = original.a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out M P_0, out string P_1, out string P_2, out int P_3)
		{
			P_0 = From;
			P_1 = Pet;
			P_2 = Face;
			P_3 = Count;
		}
	}
}
