using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using C;
using CBoard.Windows.App.Island;
using CBoard.Windows.Core.Crypto;
using CBoard.Windows.Core.Diagnostics;
using CBoard.Windows.Core.Island;
using CBoard.Windows.Core.Protocol;
using CBoard.Windows.Core.Share;
using J;
using a;
using b;

namespace B
{
	internal sealed class K : IDisposable
	{
		[CompilerGenerated]
		private static class a
		{
			public static Func<AgentSession, string> A;

			public static Func<IReadOnlyList<string>> A;
		}

		[CompilerGenerated]
		private sealed class B
		{
			public Dispatcher A;

			public K A;

			public global::J.p A;

			public ICompanionLog A;

			public U A;

			public Action A;

			internal void A(object P_0)
			{
				b b2 = new b
				{
					A = this,
					A = P_0
				};
				if (this.A.CheckAccess())
				{
					this.A.m_A = this.A.A(b2.A);
				}
				else
				{
					this.A.BeginInvoke(new Action(b2.A));
				}
			}

			internal string? A(string P_0)
			{
				return this.A.m_A.PhoneKey(P_0, whileDisabled: true);
			}

			internal bool A()
			{
				return this.A.m_A;
			}

			internal IPhoneAgentRunner a()
			{
				return new PhoneAgentRunner(this.A.Info);
			}

			internal void a(object P_0)
			{
				c c2 = new c
				{
					A = this,
					A = P_0
				};
				this.A.BeginInvoke(new Action(c2.A));
			}

			internal void B(object P_0)
			{
				D d2 = new D
				{
					A = this,
					A = P_0
				};
				if (this.A.CheckAccess())
				{
					this.A.m_A = this.A.A(d2.A);
				}
				else
				{
					this.A.BeginInvoke(new Action(d2.A));
				}
			}

			internal bool B()
			{
				return this.A.m_A.HasApprovedPhone;
			}

			internal void A(object? _, EventArgs P_1)
			{
				this.A.m_A.Tick();
			}

			internal void b()
			{
				this.A.BeginInvoke((Action)delegate
				{
					if (!this.A.m_A && !this.A.m_b)
					{
						this.A.m_A.IsEnabled = this.A.m_a && this.A.m_A.AgentsEnabled && this.A.m_A.HasWatchers;
					}
				});
			}

			internal void C()
			{
				if (!this.A.m_A && !this.A.m_b)
				{
					this.A.m_A.IsEnabled = this.A.m_a && this.A.m_A.AgentsEnabled && this.A.m_A.HasWatchers;
				}
			}

			internal void A(PendingPermission P_0, string P_1, string P_2, PermissionReply P_3)
			{
				d d2 = new d
				{
					A = this,
					A = P_0,
					A = P_1,
					a = P_2,
					A = P_3
				};
				if (this.A.CheckAccess())
				{
					this.A.A(d2.A, d2.A, d2.a, d2.A);
				}
				else
				{
					this.A.BeginInvoke(new Action(d2.A));
				}
			}

			internal void a(object? _, EventArgs P_1)
			{
				this.A.m_a.Stop();
				if (this.A.m_a)
				{
					this.A.m_A.PublishSessions();
				}
			}

			internal void B(object? _, EventArgs P_1)
			{
				this.A.A();
				this.A.m_A?.TickAsync();
			}
		}

		[CompilerGenerated]
		private sealed class b
		{
			public object A;

			public B A;

			internal void A()
			{
				if (!this.A.A.m_A)
				{
					this.A.A.m_A = this.A.A.A(this.A);
				}
			}
		}

		[CompilerGenerated]
		private sealed class C
		{
			public string A;

			public B A;

			internal string? A()
			{
				return this.A;
			}
		}

		[CompilerGenerated]
		private sealed class c
		{
			public object A;

			public B A;

			internal void A()
			{
				if (!this.A.A.m_A)
				{
					this.A.A.m_A = this.A.A.A(this.A);
				}
			}
		}

		[CompilerGenerated]
		private sealed class D
		{
			public object A;

			public B A;

			internal void A()
			{
				if (!this.A.A.m_A)
				{
					this.A.A.m_A = this.A.A.A(this.A);
				}
			}
		}

		[CompilerGenerated]
		private sealed class d
		{
			public PendingPermission A;

			public string A;

			public string a;

			public PermissionReply A;

			public B A;

			internal void A()
			{
				if (!this.A.A.m_A)
				{
					this.A.A.A(this.A, this.A, a, this.A);
				}
			}
		}

		private readonly U m_A;

		private readonly global::J.p m_A;

		private readonly AgentRelay m_A;

		private readonly AgentChatService m_A;

		private readonly PhoneAgents? m_A;

		private readonly ECDiffieHellman? m_A;

		private readonly Dispatcher m_A;

		private volatile bool m_A;

		private readonly DispatcherTimer m_A;

		private readonly DispatcherTimer m_a;

		private readonly DispatcherTimer m_B;

		private Task m_A = Task.CompletedTask;

		private bool m_A;

		private bool m_a;

		private bool m_B;

		private bool m_b;

		public K(U island, global::J.p friends, global::b.w settings, Action save, ICompanionLog log, Dispatcher dispatcher, global::a.d remote)
		{
			K A = this;
			this.m_A = dispatcher;
			this.m_A = island;
			this.m_A = friends;
			B CS_0024_003C_003E8__locals3;
			this.m_A = new AgentRelay(island.AgentTracker, settings.AgentPhonePins, save, delegate(object P_0)
			{
				b b2 = new b();
				b2.A = CS_0024_003C_003E8__locals3;
				b2.A = P_0;
				if (dispatcher.CheckAccess())
				{
					A.m_A = friends.A(b2.A);
				}
				else
				{
					dispatcher.BeginInvoke(new Action(b2.A));
				}
			}, log.Info, IslandWindow.B);
			this.m_A.StartAgents = PhoneAgentRunner.Installed;
			PhoneAgentRunner.Installed();
			try
			{
				this.m_A = settings.A(save);
				string A2 = Base64Url.Encode(P256Keys.ExportPublicKeyX963(this.m_A));
				this.m_A.PcPublicKey = () => A2;
				this.m_A = new PhoneAgents(this.m_A, global::C.F.DeviceId, island.AgentTracker, (string P_0) => A.m_A.PhoneKey(P_0, whileDisabled: true), this.m_A.PhoneKind, () => A.m_A, remote.A, PhoneAgentRunner.Installed, () => new PhoneAgentRunner(log.Info), delegate(object P_0)
				{
					c c2 = new c();
					c2.A = CS_0024_003C_003E8__locals3;
					c2.A = P_0;
					dispatcher.BeginInvoke(new Action(c2.A));
				}, log.Info);
				island.PhoneAgentStopRequested += this.A;
			}
			catch (Exception ex) when (((ex is CryptographicException || ex is FormatException) ? 1 : 0) != 0)
			{
				log.Info(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeF());
			}
			this.m_A = new AgentChatService(island.AgentTracker, new AgentTranscript(), delegate(object P_0)
			{
				D d2 = new D();
				d2.A = CS_0024_003C_003E8__locals3;
				d2.A = P_0;
				if (dispatcher.CheckAccess())
				{
					A.m_A = friends.A(d2.A);
				}
				else
				{
					dispatcher.BeginInvoke(new Action(d2.A));
				}
			}, this.m_A.PhoneKey, null, log.Info, this.m_A.PhoneKind, () => A.m_A.HasApprovedPhone);
			this.m_A = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
			{
				Interval = TimeSpan.FromSeconds(1L)
			};
			this.m_A.Tick += delegate
			{
				A.m_A.Tick();
			};
			this.m_A.WatchersChanged += delegate
			{
				dispatcher.BeginInvoke((Action)delegate
				{
					if (!A.m_A && !A.m_b)
					{
						A.m_A.IsEnabled = A.m_a && A.m_A.AgentsEnabled && A.m_A.HasWatchers;
					}
				});
			};
			this.m_A.PhoneAnswered += delegate(PendingPermission P_0, string P_1, string P_2, PermissionReply P_3)
			{
				d d2 = new d();
				d2.A = CS_0024_003C_003E8__locals3;
				d2.A = P_0;
				d2.A = P_1;
				d2.a = P_2;
				d2.A = P_3;
				if (dispatcher.CheckAccess())
				{
					island.A(d2.A, d2.A, d2.a, d2.A);
				}
				else
				{
					dispatcher.BeginInvoke(new Action(d2.A));
				}
			};
			this.m_a = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(300L)
			};
			this.m_a.Tick += delegate
			{
				A.m_a.Stop();
				if (A.m_a)
				{
					A.m_A.PublishSessions();
				}
			};
			this.m_B = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
			{
				Interval = TimeSpan.FromSeconds(5L)
			};
			this.m_B.Tick += delegate
			{
				A.A();
				A.m_A?.TickAsync();
			};
			friends.Received += OnMessage;
			friends.Changed += OnFriendsChanged;
			island.AgentsChanged += a;
		}

		public void A(bool P_0)
		{
			this.m_B = P_0;
			A();
		}

		private void A()
		{
			if (!this.m_A && !this.m_b)
			{
				this.m_A.AwayChanged(AgentRelay.IsAway(this.m_B, global::J.p.G()));
				this.m_B.IsEnabled = this.m_a;
			}
		}

		private void OnFriendsChanged(global::C.S state)
		{
			if (this.m_a != state.SignedIn)
			{
				this.m_a = state.SignedIn;
				if (!this.m_a)
				{
					this.m_a.Stop();
					this.m_B.Stop();
					this.m_A.SignOut();
					this.m_A.Synchronize(enabled: false);
					this.m_A.Stop();
				}
				a();
			}
		}

		private void a()
		{
			if (!this.m_A && !this.m_b)
			{
				this.m_A = this.m_a && this.m_A.AgentsEnabled;
				this.m_A.Update(this.m_A.AgentTracker.Snapshot, this.m_a && this.m_A.AgentsEnabled, AgentRelay.IsAway(this.m_B, global::J.p.G()));
				this.m_A.Synchronize(this.m_a && this.m_A.AgentsEnabled);
				this.m_B.IsEnabled = this.m_a;
				this.m_a.Stop();
				this.m_a.Start();
			}
		}

		private void OnMessage(FriendsMessage message)
		{
			if (!(message is FriendsHello))
			{
				if (!(message is RemoteSessions remoteSessions))
				{
					if (!(message is RemoteApproval approval))
					{
						if (!(message is RemoteApprovalClosed remoteApprovalClosed))
						{
							if (!(message is RemoteRevoked remoteRevoked))
							{
								if (!(message is AgentAnswer answer))
								{
									if (!(message is AgentChatAsk agentChatAsk))
									{
										if (!(message is AgentHistoryAsk agentHistoryAsk))
										{
											if (message is AgentSay agentSay)
											{
												PhoneAgents phoneAgents = this.m_A;
												if (phoneAgents != null)
												{
													phoneAgents.HandleAsync(agentSay);
												}
												else
												{
													this.m_A = this.m_A.A(AgentFrames.Said(agentSay.Sref, agentSay.Id, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aef(), null));
												}
											}
										}
										else
										{
											this.m_A.AskHistory(agentHistoryAsk.Sref, agentHistoryAsk.Before, agentHistoryAsk.Agent);
										}
									}
									else
									{
										this.m_A.Ask(agentChatAsk.Ref, agentChatAsk.Sref, agentChatAsk.Before, agentChatAsk.Watch, agentChatAsk.History);
									}
								}
								else
								{
									this.m_A.Answer(answer);
								}
							}
							else
							{
								this.m_A.Revoke(remoteRevoked.Sref);
								this.m_A.Revoke(remoteRevoked.Sref);
							}
						}
						else
						{
							this.m_A.ApprovalClosed(remoteApprovalClosed.Sref);
						}
					}
					else
					{
						this.m_A.Approval(approval);
					}
				}
				else
				{
					this.m_A.Sessions(remoteSessions.Sessions);
					this.m_A.Synchronize(this.m_a && this.m_A.AgentsEnabled);
				}
			}
			else
			{
				a();
				this.m_A.Reconnect();
				this.m_A.A();
			}
			this.m_B.IsEnabled = this.m_a;
		}

		public void A(string P_0, bool P_1)
		{
			this.m_A.ApprovalAnswered(P_0, P_1);
			if (P_1)
			{
				this.m_A.A();
			}
		}

		public void Dispose()
		{
			this.m_A = true;
			this.m_a.Stop();
			this.m_B.Stop();
			this.m_A.Stop();
			this.m_A.Received -= OnMessage;
			this.m_A.Changed -= OnFriendsChanged;
			this.m_A.AgentsChanged -= a;
			this.m_A.PhoneAgentStopRequested -= A;
			this.m_A.Dispose();
			this.m_A.Dispose();
			this.m_A?.Dispose();
		}

		private void A(string P_0)
		{
			this.m_A?.StopOnPcAsync(P_0);
		}

		public async Task B()
		{
			this.m_b = true;
			this.m_a.Stop();
			this.m_B.Stop();
			this.m_A.Stop();
			if (this.m_A == null)
			{
				try
				{
					await this.m_A.WaitAsync(TimeSpan.FromSeconds(1L));
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			await this.m_A.QuitAsync(async delegate
			{
				await this.m_A.InvokeAsync(delegate
				{
					this.m_A.Update(this.m_A.AgentTracker.Snapshot, this.m_A, AgentRelay.IsAway(this.m_B, global::J.p.G()));
					this.m_A.PublishSessions();
				});
				await this.m_A.InvokeAsync(() => this.m_A).Task.Unwrap();
			});
		}

		[CompilerGenerated]
		private async Task b()
		{
			await this.m_A.InvokeAsync(delegate
			{
				this.m_A.Update(this.m_A.AgentTracker.Snapshot, this.m_A, AgentRelay.IsAway(this.m_B, global::J.p.G()));
				this.m_A.PublishSessions();
			});
			await this.m_A.InvokeAsync(() => this.m_A).Task.Unwrap();
		}

		[CompilerGenerated]
		private void C()
		{
			this.m_A.Update(this.m_A.AgentTracker.Snapshot, this.m_A, AgentRelay.IsAway(this.m_B, global::J.p.G()));
			this.m_A.PublishSessions();
		}

		[CompilerGenerated]
		private Task c()
		{
			return this.m_A;
		}
	}
	internal static class k
	{
		private const double m_A = 97.4;

		public static Color A(bool P_0)
		{
			if (!P_0)
			{
				return Color.FromRgb(52, 199, 89);
			}
			return Color.FromRgb(48, 209, 88);
		}

		public static Color a(bool P_0)
		{
			if (!P_0)
			{
				return Color.FromRgb(byte.MaxValue, 59, 48);
			}
			return Color.FromRgb(byte.MaxValue, 69, 58);
		}

		public static Color B(bool P_0)
		{
			if (!P_0)
			{
				return Color.FromRgb(215, 0, 21);
			}
			return Color.FromRgb(byte.MaxValue, 105, 97);
		}

		public static string A(L P_0)
		{
			if (!P_0.Approximate)
			{
				return P_0.Percent.ToString(CultureInfo.CurrentCulture);
			}
			return global::a.A.A(global::a.A.Battery_About, P_0.Percent);
		}

		public static string a(L P_0)
		{
			switch (P_0.Kind)
			{
			case BluetoothDeviceKind.Headphones:
				if (P_0.Name.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeG(), StringComparison.OrdinalIgnoreCase) || P_0.Name.Contains(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeg(), StringComparison.OrdinalIgnoreCase))
				{
					return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeH();
				}
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeh();
			case BluetoothDeviceKind.Mouse:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeI();
			case BluetoothDeviceKind.Keyboard:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aei();
			case BluetoothDeviceKind.Gamepad:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeJ();
			case BluetoothDeviceKind.Speaker:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aej();
			default:
				return _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aeK();
			}
		}

		public static Viewbox A(string P_0, double P_1, Brush P_2)
		{
			return new Viewbox
			{
				Width = P_1,
				Height = P_1,
				Child = new Canvas
				{
					Width = 24.0,
					Height = 24.0,
					Children = { (UIElement)new Path
					{
						Data = Geometry.Parse(P_0),
						Stroke = P_2,
						StrokeThickness = 2.0,
						StrokeStartLineCap = PenLineCap.Round,
						StrokeEndLineCap = PenLineCap.Round,
						StrokeLineJoin = PenLineJoin.Round
					} }
				}
			};
		}

		public static Grid A(L P_0, double P_1, Color P_2, bool P_3, bool P_4 = true)
		{
			double num = ((P_1 <= 22.0) ? 3.4 : 3.0);
			int num2 = ((P_1 <= 22.0) ? 12 : ((P_1 <= 30.0) ? 15 : 16));
			Canvas canvas = new Canvas
			{
				Width = 36.0,
				Height = 36.0
			};
			canvas.Children.Add(A(new SolidColorBrush(P_2)
			{
				Opacity = 0.14
			}, num));
			if (P_4)
			{
				Ellipse ellipse = A(new SolidColorBrush(P_0.Low ? a(P_3) : A(P_3)), num);
				double num3 = 97.4 * (double)Math.Max(P_0.Percent, 2) / 100.0;
				ellipse.StrokeDashArray = new DoubleCollection
				{
					num3 / num,
					97.4 / num
				};
				ellipse.StrokeDashCap = PenLineCap.Round;
				ellipse.RenderTransform = new RotateTransform(-90.0, 15.5, 15.5);
				canvas.Children.Add(ellipse);
			}
			Viewbox viewbox = A(a(P_0), num2, new SolidColorBrush(P_2));
			viewbox.Opacity = (P_4 ? 1.0 : 0.45);
			return new Grid
			{
				Width = P_1,
				Height = P_1,
				Children = 
				{
					(UIElement)new Viewbox
					{
						Child = canvas
					},
					(UIElement)viewbox
				}
			};
		}

		private static Ellipse A(Brush P_0, double P_1)
		{
			Ellipse obj = new Ellipse
			{
				Width = 31.0,
				Height = 31.0,
				Stroke = P_0,
				StrokeThickness = P_1
			};
			Canvas.SetLeft(obj, 2.5);
			Canvas.SetTop(obj, 2.5);
			return obj;
		}
	}
}
namespace b
{
	internal interface K
	{
		Task<(global::C.Y? Link, string? Failure)> A(string P_0, IProgress<double> P_1);

		void A();

		void a();

		void A(BitmapSource P_0, Action<BitmapSource> P_1);
	}
	internal static class k
	{
		[CompilerGenerated]
		private static class A
		{
			public static Func<char, bool> A;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class a
		{
			public static readonly a A = new a();

			public static Func<string, bool> A;

			internal bool A(string P_0)
			{
				return P_0.All(char.IsLetter);
			}
		}

		private static readonly Regex m_A = new Regex(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.f(), RegexOptions.Compiled);

		public static bool A(string P_0, string P_1)
		{
			string text = A(P_0);
			string text2 = A(P_1);
			if (text.Length == 0 || text2.Length == 0)
			{
				return false;
			}
			string[] array = text.Split(' ');
			for (int num = 0; num <= 2 && num < array.Length && (num <= 0 || array.Take(num).All((string source) => source.All(char.IsLetter))); num++)
			{
				if (a(string.Join(' ', array.Skip(num)), text2))
				{
					return true;
				}
			}
			return false;
		}

		private static bool a(string P_0, string P_1)
		{
			if (P_0 == P_1)
			{
				return true;
			}
			string text = P_0.TrimEnd('…', '.');
			if (text.Length < P_0.Length && text.Length >= 8)
			{
				return P_1.StartsWith(text, StringComparison.Ordinal);
			}
			return false;
		}

		private static string A(string P_0)
		{
			return k.m_A.Replace(P_0, _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.bA()).Trim();
		}
	}
}
