using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BC315CEA9_002DB859_002D467E_002DA046_002D0234C6BFB487_007D;
using CBoard.Windows.App.Remote;

namespace A
{
	[CompilerGenerated]
	internal sealed class A<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A m_A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a m_A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B m_A;

		public A type => this.A;

		public a req => this.A;

		public B error => this.A;

		[DebuggerHidden]
		public A(A type, a req, B error)
		{
			this.A = type;
			this.A = req;
			this.A = error;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			A<A, a, B> a2 = value as A<A, a, B>;
			if (this != a2)
			{
				if (a2 != null && EqualityComparer<A>.Default.Equals(this.A, a2.A) && EqualityComparer<a>.Default.Equals(this.A, a2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, a2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((259679630 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.A();
			object[] array = new object[3];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			return string.Format(null, format, array);
		}
	}
	[CompilerGenerated]
	internal sealed class a<A, a, B>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly A A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly a A;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly B A;

		public A type => this.A;

		public a req => this.A;

		public B token => this.A;

		[DebuggerHidden]
		public a(A type, a req, B token)
		{
			this.A = type;
			this.A = req;
			this.A = token;
		}

		[DebuggerHidden]
		public override bool Equals(object value)
		{
			a<A, a, B> a2 = value as a<A, a, B>;
			if (this != a2)
			{
				if (a2 != null && EqualityComparer<A>.Default.Equals(this.A, a2.A) && EqualityComparer<a>.Default.Equals(this.A, a2.A))
				{
					return EqualityComparer<B>.Default.Equals(this.A, a2.A);
				}
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public override int GetHashCode()
		{
			return ((-801342765 * -1521134295 + EqualityComparer<A>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<a>.Default.GetHashCode(this.A)) * -1521134295 + EqualityComparer<B>.Default.GetHashCode(this.A);
		}

		[DebuggerHidden]
		public override string ToString()
		{
			string format = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.a();
			object[] array = new object[3];
			A val = this.A;
			array[0] = ((val != null) ? val.ToString() : null);
			a val2 = this.A;
			array[1] = ((val2 != null) ? val2.ToString() : null);
			B val3 = this.A;
			array[2] = ((val3 != null) ? val3.ToString() : null);
			return string.Format(null, format, array);
		}
	}
}
namespace a
{
	internal static class A
	{
		private static readonly ResourceManager m_A = new ResourceManager(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAJ(), typeof(A).Assembly);

		[CompilerGenerated]
		private static CultureInfo? m_A;

		public static string Phone_NotifyDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.el());

		public static string Phone_NotifyTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eM());

		public static string Phone_ShareDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.em());

		public static string Phone_ShareTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eN());

		public static string Phone_AgentsDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.en());

		public static string Phone_AgentsTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eO());

		public static string Phone_FoldersDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eo());

		public static string Phone_FoldersTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eP());

		public static string Phone_SendDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ep());

		public static string Phone_SendTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eQ());

		public static string Me_CodeLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eq());

		public static string Phone_AppStore => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eR());

		public static string Phone_QrName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.er());

		public static string Phone_Foot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eS());

		public static string Phone_Hidden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.es());

		public static string Phone_StoreWaiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eT());

		public static string Phone_WaitingBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.et());

		public static string Phone_ScanHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eU());

		public static string Phone_Features => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eu());

		public static string Phone_Connect => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eV());

		public static string Phone_GetApp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ev());

		public static string Phone_Subtitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eW());

		public static string Nav_Phone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ew());

		public static string PhoneAgent_Opened => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eX());

		public static string PhoneAgent_Stop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ex());

		public static string PhoneAgent_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eY());

		public static string PhoneAgent_StopTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ey());

		public static string PhoneAgent_StopBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.eZ());

		public static string PhoneAgent_StopLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ez());

		public static string PhoneAgent_Also => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FA());

		public static string PhoneAgent_Count => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fa());

		public static string PhoneAgent_Badge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FB());

		public static string Tools_CompressDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fb());

		public static string Tools_SubPicturesSize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FC());

		public static string Tools_NeedsHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fc());

		public static string Tools_OpenHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FD());

		public static string Tools_CompressPictureDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fd());

		public static string Tools_DropPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FE());

		public static string Tools_ConvertToLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fe());

		public static string Tools_JpgPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FF());

		public static string Tools_PngPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ff());

		public static string Tools_AlreadySkipped => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FG());

		public static string Tools_TurnsWhite => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fg());

		public static string Tools_SavedAs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FH());

		public static string Tools_HeifTitleOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fh());

		public static string Tools_HeifTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FI());

		public static string Tools_HeifDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fi());

		public static string Tools_HeifDetailDone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FJ());

		public static string Tools_GetHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fj());

		public static string Tools_HeifRow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FK());

		public static string Tools_PictureDamaged => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fk());

		public static string Tools_AllSameOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FL());

		public static string Tools_AllSameTwo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fl());

		public static string Tools_AllSame => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FM());

		public static string Tools_AllSameDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fm());

		public static string Tools_PictureCountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FN());

		public static string Tools_PictureCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fn());

		public static string Tools_ConvertSkipped => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FO());

		public static string Tools_NothingToConvert => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fo());

		public static string Tools_PdfThere => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FP());

		public static string Tools_ContinuePicturesPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fp());

		public static string Tools_DoneOf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FQ());

		public static string Tools_ConvertingPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fq());

		public static string Tools_ConvertedOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FR());

		public static string Tools_ConvertedSkipped => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fr());

		public static string Tools_ConvertFailedSummary => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FS());

		public static string Tools_ConvertNextTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fs());

		public static string Tools_WillSaveJpg => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FT());

		public static string Tools_SavedJpg => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ft());

		public static string Tools_PngSizeOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FU());

		public static string Tools_PngSizeOnlyDone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fu());

		public static string Tools_PngLightHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FV());

		public static string Tools_PngMediumHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fv());

		public static string Tools_PngStrongHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FW());

		public static string Tools_PngLightPx => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fw());

		public static string Tools_OthersToJpg => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FX());

		public static string Tools_PictureEstimate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fx());

		public static string Tools_CompressN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FY());

		public static string Tools_FromIsland => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fy());

		public static string Tools_Compressing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.FZ());

		public static string Tools_NewFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Fz());

		public static string Tools_PicturesSmaller => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fA());

		public static string Tools_PicturesSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fa());

		public static string Tools_PicturesKept => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fB());

		public static string Tools_KeptRow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fb());

		public static string Tools_PictureNoGain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fC());

		public static string Tools_PictureNoGainDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fc());

		public static string Tools_PictureSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fD());

		public static string Tools_PictureSmaller => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fd());

		public static string Tools_QualityLevel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fE());

		public static string Tools_PictureNextTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fe());

		public static string Tools_PictureNextToOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fF());

		public static string Tools_PictureMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ff());

		public static string Tools_SizeSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fG());

		public static string Tools_ConvertPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fg());

		public static string Tools_ConvertPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fH());

		public static string Tools_ConvertShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fh());

		public static string Tools_SubConvertPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fI());

		public static string Tools_CompressPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fi());

		public static string Tools_CompressPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fJ());

		public static string Tools_HintPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fj());

		public static string Tools_HintPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fK());

		public static string Tools_ConvertPictureDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fk());

		public static string Tools_ConvertTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fL());

		public static string Tools_PdfPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fl());

		public static string Tools_PictureLightHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fM());

		public static string Tools_PictureMediumHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fm());

		public static string Tools_PictureStrongHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fN());

		public static string Tools_PngResizeOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fn());

		public static string Tools_CompressedSuffix => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fO());

		public static string Tools_CompressLevel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fo());

		public static string Tools_CompressLight => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fP());

		public static string Tools_CompressMedium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fp());

		public static string Tools_CompressStrong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fQ());

		public static string Tools_CompressLightHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fq());

		public static string Tools_CompressMediumHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fR());

		public static string Tools_CompressStrongHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fr());

		public static string Tools_CompressEstimate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fS());

		public static string Tools_CompressUsed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fs());

		public static string Tools_CompressSmaller => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fT());

		public static string Tools_CompressSize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ft());

		public static string Tools_CompressSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fU());

		public static string Tools_CompressSavedFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fu());

		public static string Tools_CompressNoGain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fV());

		public static string Tools_CompressNoGainDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fv());

		public static string Tools_CompressNoGainAllDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fW());

		public static string Tools_CompressNoGainManyDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fw());

		public static string Tools_CompressTwoLevels => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fX());

		public static string Tools_CompressThreeLevels => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fx());

		public static string Tools_Pen => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fY());

		public static string Tools_Highlighter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fy());

		public static string Tools_Eraser => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fZ());

		public static string Tools_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.fz());

		public static string Tools_Rectangle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GA());

		public static string Tools_Ellipse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ga());

		public static string Tools_Line => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GB());

		public static string Tools_Arrow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gb());

		public static string Tools_DrawingTools => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GC());

		public static string Tools_DeleteShape => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gc());

		public static string Tools_Black => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GD());

		public static string Tools_Red => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gd());

		public static string Tools_Blue => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GE());

		public static string Tools_Green => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ge());

		public static string Tools_Yellow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GF());

		public static string Tools_Purple => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gf());

		public static string Tools_Thickness => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GG());

		public static string Tools_Undo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gg());

		public static string Tools_Redo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GH());

		public static string Tools_Edited => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gh());

		public static string Tools_DeletePages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GI());

		public static string Tools_ExtractPages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gi());

		public static string Tools_InsertBlank => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GJ());

		public static string Tools_PagesDeleted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gj());

		public static string Tools_PagesSelected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GK());

		public static string Tools_OrganizeHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gk());

		public static string Tools_UnsavedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GL());

		public static string Tools_UnsavedMessage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gl());

		public static string Tools_DontSave => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GM());

		public static string Tools_ReplaceTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gm());

		public static string Tools_ReplaceMessage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GN());

		public static string Tools_SignaturesLost => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gn());

		public static string Tools_Replace => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GO());

		public static string Tools_KeepPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Go());

		public static string Tools_DragPages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GP());

		public static string Tools_SigValid => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gp());

		public static string Tools_SigChanged => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GQ());

		public static string Tools_SigInvalid => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gq());

		public static string Tools_SigNotTrusted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GR());

		public static string Tools_SigNone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gr());

		public static string Tools_SigChecking => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GS());

		public static string Tools_SigValidSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gs());

		public static string Tools_SigChangedSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GT());

		public static string Tools_SigChangedOneSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gt());

		public static string Tools_SigChangedUnknownSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GU());

		public static string Tools_SigInvalidSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gu());

		public static string Tools_SigNotTrustedSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GV());

		public static string Tools_SigNoneSentence => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gv());

		public static string Tools_SigLaterUnknown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GW());

		public static string Tools_SigTimestampProblem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gw());

		public static string Tools_SlideCountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GX());

		public static string Tools_SlideCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gx());

		public static string Tools_SheetCountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GY());

		public static string Tools_SheetCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gy());

		public static string Tools_SigCountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.GZ());

		public static string Tools_SigCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Gz());

		public static string Tools_SubSizeNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gA());

		public static string Tools_SubFilesSize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ga());

		public static string Tools_SubPicturesPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gB());

		public static string Tools_SubWorkbooks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gb());

		public static string Tools_SigPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gC());

		public static string Tools_SigPages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gc());

		public static string Tools_SigAnd => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gD());

		public static string Tools_SigSigned => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gd());

		public static string Tools_SigTimestamp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gE());

		public static string Tools_SigTimeUnknown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ge());

		public static string Tools_SigShow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gF());

		public static string Tools_SigTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gf());

		public static string Tools_SigClose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gG());

		public static string Tools_SigDetails => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gg());

		public static string Tools_SigTrust => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gH());

		public static string Tools_SigIssuedTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gh());

		public static string Tools_SigIssuedBy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gI());

		public static string Tools_SigValidity => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gi());

		public static string Tools_SigSerial => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gJ());

		public static string Tools_SigSignedOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gj());

		public static string Tools_SigChain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gK());

		public static string Tools_SigReason => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gk());

		public static string Tools_SigLocation => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gL());

		public static string Tools_SigNoArea => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gl());

		public static string Tools_ViewMode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gM());

		public static string Tools_OrganizeMode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gm());

		public static string Tools_DrawMode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gN());

		public static string Tools_Save => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gn());

		public static string Tools_SaveAs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gO());

		public static string Tools_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.go());

		public static string Tools_ShareLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gP());

		public static string Tools_ShareBusy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gp());

		public static string Tools_OpenPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gQ());

		public static string Tools_OpenPdfHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gq());

		public static string Tools_FitWidth => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gR());

		public static string Tools_FitPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gr());

		public static string Tools_Zoom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gS());

		public static string Tools_ZoomIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gs());

		public static string Tools_ZoomOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gT());

		public static string Tools_PageNumber => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gt());

		public static string Tools_Find => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gU());

		public static string Tools_FindDocument => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gu());

		public static string Tools_PreviousMatch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gV());

		public static string Tools_NextMatch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gv());

		public static string Tools_CloseFind => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gW());

		public static string Tools_MatchCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gw());

		public static string Tools_Searching => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gX());

		public static string Tools_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gx());

		public static string Tools_PicturesOutputName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gY());

		public static string Tools_MergedOutputName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gy());

		public static string Tools_FileNameError => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gZ());

		public static string Tools_NumberError => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.gz());

		public static string Tools_RejectedOffice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HA());

		public static string Tools_PicturesDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ha());

		public static string Tools_PdfPicturesDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HB());

		public static string Tools_MergeDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hb());

		public static string Tools_SplitDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HC());

		public static string Tools_AddPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hc());

		public static string Tools_PictureName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HD());

		public static string Tools_PageName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hd());

		public static string Tools_Selected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HE());

		public static string Tools_RotateLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.He());

		public static string Tools_RotateRight => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HF());

		public static string Tools_Reorder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hf());

		public static string Tools_PageSize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HG());

		public static string Tools_FitPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hg());

		public static string Tools_FitPictureHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HH());

		public static string Tools_Orientation => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hh());

		public static string Tools_Portrait => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HI());

		public static string Tools_Landscape => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hi());

		public static string Tools_Auto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HJ());

		public static string Tools_AutoHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hj());

		public static string Tools_Margin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HK());

		public static string Tools_None => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hk());

		public static string Tools_Small => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HL());

		public static string Tools_Large => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hl());

		public static string Tools_MakePdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HM());

		public static string Tools_PicturesPages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hm());

		public static string Tools_NextPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HN());

		public static string Tools_Pages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hn());

		public static string Tools_PagesCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HO());

		public static string Tools_PagesCountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ho());

		public static string Tools_PicturesPagesOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HP());

		public static string Tools_All => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hp());

		public static string Tools_ChoosePages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HQ());

		public static string Tools_Range => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hq());

		public static string Tools_RangeError => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HR());

		public static string Tools_SelectionCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hr());

		public static string Tools_Format => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HS());

		public static string Tools_PngHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hs());

		public static string Tools_JpgHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HT());

		public static string Tools_Sharpness => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ht());

		public static string Tools_Dpi72 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HU());

		public static string Tools_Dpi150 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hu());

		public static string Tools_Dpi300 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HV());

		public static string Tools_SavePictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hv());

		public static string Tools_PicturesSummary => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HW());

		public static string Tools_PicturesFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hw());

		public static string Tools_MergeFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HX());

		public static string Tools_FilesPages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hx());

		public static string Tools_SplitMode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HY());

		public static string Tools_EveryN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hy());

		public static string Tools_ByRanges => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.HZ());

		public static string Tools_EachPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Hz());

		public static string Tools_PagesPerFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hA());

		public static string Tools_Ranges => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ha());

		public static string Tools_MakesFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hB());

		public static string Tools_SplitAction => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hb());

		public static string Tools_FilesCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hC());

		public static string Tools_CodecNeeded => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hc());

		public static string Tools_PasswordTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hD());

		public static string Tools_PasswordMessage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hd());

		public static string Tools_Password => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hE());

		public static string Tools_PasswordWrong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.he());

		public static string Tools_PasswordHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hF());

		public static string Tools_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hf());

		public static string Tools_FileName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hG());

		public static string Tools_NextFirst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hg());

		public static string Tools_HintMerge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hH());

		public static string Tools_HintPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hh());

		public static string Tools_HintPdfs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hI());

		public static string Tools_AllTools => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hi());

		public static string Tools_DropOnOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hJ());

		public static string Tools_OpensInWindow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hj());

		public static string Tools_Compress => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hK());

		public static string Tools_OpenInTools => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hk());

		public static string Tools_NextToOriginal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hL());

		public static string Tools_NextToOriginals => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hl());

		public static string Tools_PickOrder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hM());

		public static string Tools_PickHow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hm());

		public static string Tools_AllForFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hN());

		public static string Tools_MorePdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hn());

		public static string Tools_NeedsEngine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hO());

		public static string Tools_OpenedIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ho());

		public static string Tools_BarTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hP());

		public static string Tools_PopupNeedsEngine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hp());

		public static string Tools_OpenTools => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hQ());

		public static string Tools_ZoneName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hq());

		public static string Tools_Options => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hR());

		public static string Tools_StartsNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hr());

		public static string Tools_Unavailable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hS());

		public static string Tools_SetupHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hs());

		public static string AppTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hT());

		public static string Tray_Open => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ht());

		public static string Tray_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hU());

		public static string Tray_Pair => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hu());

		public static string Tray_Repair => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hV());

		public static string Tray_StartWithWindows => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hv());

		public static string Tray_Exit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hW());

		public static string Status_Connected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hw());

		public static string Status_Connecting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hX());

		public static string Status_Reconnecting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hx());

		public static string Status_Disconnected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hY());

		public static string Status_Revoked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hy());

		public static string Status_NotPaired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hZ());

		public static string Status_Pairing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.hz());

		public static string Unpaired_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IA());

		public static string Unpaired_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ia());

		public static string Unpaired_ShowQr => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IB());

		public static string Pairing_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ib());

		public static string Pairing_Instructions => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IC());

		public static string Pairing_ExpiresIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ic());

		public static string Pairing_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ID());

		public static string Pairing_Expired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Id());

		public static string Pairing_VerificationFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IE());

		public static string Pairing_LanUnavailable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ie());

		public static string Paired_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IF());

		public static string Paired_DefaultDevice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.If());

		public static string Paired_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IG());

		public static string Paired_LastFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ig());

		public static string Paired_Revoked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IH());

		public static string Paired_Unpair => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ih());

		public static string Paired_Repair => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.II());

		public static string Paired_UnpairConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ii());

		public static string Autostart_EnabledByDefault => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IJ());

		public static string Row_CrashReporting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ij());

		public static string CrashReporting_SaveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IK());

		public static string Row_UsageTracking => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ik());

		public static string UsageTracking_SaveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IL());

		public static string Footer_CloseHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Il());

		public static string Footer_Exit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IM());

		public static string Toast_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Im());

		public static string Toast_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IN());

		public static string Toast_FailedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.In());

		public static string Toast_FailedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IO());

		public static string Toast_RevokedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Io());

		public static string Toast_RevokedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IP());

		public static string Island_Error_SettingsUnreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ip());

		public static string Island_Error_PipeInUse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IQ());

		public static string Island_Error_Generic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iq());

		public static string Island_Sessions => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IR());

		public static string Island_State_Idle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ir());

		public static string Island_State_Working => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IS());

		public static string Island_State_NeedsApproval => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Is());

		public static string Island_State_NeedsInput => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IT());

		public static string Island_State_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.It());

		public static string Island_Permission_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IU());

		public static string Island_Allow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iu());

		public static string Island_Deny => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IV());

		public static string Island_AskInAgent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iv());

		public static string Island_Question_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IW());

		public static string Island_Question_Other => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iw());

		public static string Island_Question_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IX());

		public static string Island_Truncated => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ix());

		public static string Island_Queue => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IY());

		public static string Island_Host_Desktop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iy());

		public static string Island_Host_VSCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.IZ());

		public static string Island_Host_Terminal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Iz());

		public static string Island_FocusHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iA());

		public static string Island_Media_Previous => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ia());

		public static string Island_Media_PlayPause => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iB());

		public static string Island_Media_Next => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ib());

		public static string Island_Codex_TrustHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iC());

		public static string Island_Host_ChatGPT => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ic());

		public static string Island_Host_CodexCli => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iD());

		public static string Settings_Theme => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.id());

		public static string Settings_Theme_System => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iE());

		public static string Settings_Theme_Light => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ie());

		public static string Settings_Theme_Dark => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iF());

		public static string Island_Tab_Now => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@if());

		public static string Island_Update_Ready => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iG());

		public static string Island_Update_Now => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ig());

		public static string Island_Update_Later => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iH());

		public static string Island_Tab_Clipboard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ih());

		public static string Clip_Hint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iI());

		public static string Clip_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ii());

		public static string Clip_Pause => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iJ());

		public static string Clip_Resume => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ij());

		public static string Clip_PausedNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iK());

		public static string Clip_Clear => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ik());

		public static string Clip_Pin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iL());

		public static string Clip_Unpin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.il());

		public static string Clip_Delete => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iM());

		public static string Clip_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.im());

		public static string Clip_CopyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iN());

		public static string Clip_DragFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@in());

		public static string Clip_Ago_Now => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iO());

		public static string Clip_Ago_Minutes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.io());

		public static string Clip_Ago_Hours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iP());

		public static string Clip_Ago_Days => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ip());

		public static string Clip_Chars => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iQ());

		public static string Clip_Files => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iq());

		public static string Clip_Image => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iR());

		public static string Clip_AllItems => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ir());

		public static string Clip_FolderEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iS());

		public static string Clip_SavedToFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.@is());

		public static string Clip_RemovedFromFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iT());

		public static string Clip_FoldersFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.it());

		public static string Clip_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iU());

		public static string Clip_CopyLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iu());

		public static string Clip_LinkCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iV());

		public static string Clip_Saved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iv());

		public static string Clip_Images => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iW());

		public static string Detail_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iw());

		public static string Detail_Paste => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iX());

		public static string Detail_DropHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ix());

		public static string Detail_SaveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iY());

		public static string Detail_CopyImage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iy());

		public static string Detail_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iZ());

		public static string Detail_Unsaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.iz());

		public static string Detail_Discard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JA());

		public static string Detail_TooMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ja());

		public static string Detail_NotAdded => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JB());

		public static string Detail_AddPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jb());

		public static string Detail_PickTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JC());

		public static string Detail_PickPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jc());

		public static string Nav_Folders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JD());

		public static string Folders_Add => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jd());

		public static string Folders_NewName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JE());

		public static string Folders_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Je());

		public static string Folders_Delete => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JF());

		public static string Folders_DeleteConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jf());

		public static string Folders_ErrorEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JG());

		public static string Folders_ErrorDuplicate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jg());

		public static string Folders_ErrorLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JH());

		public static string Pet_Sleeping => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jh());

		public static string Pet_Working => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JI());

		public static string Pet_NeedsApproval => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ji());

		public static string Pet_NeedsInput => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JJ());

		public static string Pet_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jj());

		public static string Settings_Language => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JK());

		public static string Settings_Language_System => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jk());

		public static string Session_Dismiss => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JL());

		public static string Nav_Pairing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jl());

		public static string Nav_General => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JM());

		public static string Nav_Island => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jm());

		public static string Nav_Pets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JN());

		public static string Nav_Agents => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jn());

		public static string Row_Autostart => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JO());

		public static string Row_Notifications => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jo());

		public static string Row_Music => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JP());

		public static string Row_Pet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jp());

		public static string Row_PetSkin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JQ());

		public static string Row_PetRoam => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jq());

		public static string Row_IslandYield => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JR());

		public static string Row_PetMusic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jr());

		public static string Row_Clipboard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JS());

		public static string Row_QuickPaste => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Js());

		public static string Row_LanReceive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JT());

		public static string QuickPaste_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jt());

		public static string Row_Claude => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JU());

		public static string Row_Antigravity => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ju());

		public static string Island_Host_Ide => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JV());

		public static string Island_Host_AntigravityCli => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jv());

		public static string Desc_Antigravity => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JW());

		public static string Row_Codex => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jw());

		public static string Nav_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JX());

		public static string Row_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jx());

		public static string Row_ScreenshotHotkey => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JY());

		public static string Screenshot_TakeNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jy());

		public static string Screenshot_HotkeyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.JZ());

		public static string Shot_Hint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Jz());

		public static string Shot_Tool_Pen => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jA());

		public static string Shot_Tool_Line => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ja());

		public static string Shot_Tool_Arrow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jB());

		public static string Shot_Tool_Rectangle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jb());

		public static string Shot_Tool_Marker => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jC());

		public static string Shot_Tool_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jc());

		public static string Shot_Tool_MosaicBox => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jD());

		public static string Shot_Tool_MosaicBrush => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jd());

		public static string Shot_Size_Thin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jE());

		public static string Shot_Size_Medium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.je());

		public static string Shot_Size_Thick => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jF());

		public static string Shot_Color_Red => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jf());

		public static string Shot_Color_Orange => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jG());

		public static string Shot_Color_Yellow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jg());

		public static string Shot_Color_Green => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jH());

		public static string Shot_Color_Blue => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jh());

		public static string Shot_Color_Black => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jI());

		public static string Shot_Color_White => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ji());

		public static string Shot_Undo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jJ());

		public static string Shot_Pin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jj());

		public static string Shot_Save => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jK());

		public static string Shot_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jk());

		public static string Shot_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jL());

		public static string Shot_PinClose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jl());

		public static string Shot_SaveTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jM());

		public static string Shot_SavedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jm());

		public static string Shot_SaveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jN());

		public static string Shot_CopyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jn());

		public static string Shot_Link => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jO());

		public static string Shot_LinkCopiedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jo());

		public static string Shot_LinkFailedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jP());

		public static string Shot_LinkFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jp());

		public static string Shot_LinkRateLimited => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jQ());

		public static string Shot_FailedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jq());

		public static string Shot_CaptureFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jR());

		public static string Island_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jr());

		public static string Screenshot_Record => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jS());

		public static string Screenshot_Recording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.js());

		public static string Screenshot_Reset => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jT());

		public static string Screenshot_NeedsModifier => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jt());

		public static string Tray_Record => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jU());

		public static string Tray_StopRecording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ju());

		public static string Nav_Recording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jV());

		public static string Row_Recording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jv());

		public static string Rec_Area => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jW());

		public static string Rec_Area_Screen => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jw());

		public static string Rec_Area_Region => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jX());

		public static string Rec_Fps => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jx());

		public static string Rec_Cursor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jY());

		public static string Rec_HighlightCursor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jy());

		public static string Rec_HighlightCursorHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jZ());

		public static string Rec_Folder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.jz());

		public static string Rec_ChooseFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KA());

		public static string Rec_OpenFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ka());

		public static string Rec_StartNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KB());

		public static string Rec_FolderPickTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kb());

		public static string Rec_HotkeyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KC());

		public static string Rec_Label => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kc());

		public static string Rec_Paused => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KD());

		public static string Rec_Pause => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kd());

		public static string Rec_Resume => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KE());

		public static string Rec_Stop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ke());

		public static string Rec_CancelCountdown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KF());

		public static string Island_Record => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kf());

		public static string Rec_PickHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KG());

		public static string Rec_FailedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kg());

		public static string Rec_MoveArea => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KH());

		public static string Rec_TooSmall => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kh());

		public static string Rec_StartFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KI());

		public static string Rec_StopFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ki());

		public static string Rec_SavedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KJ());

		public static string RecSetup_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kj());

		public static string RecSetup_Mic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KK());

		public static string RecSetup_System => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kk());

		public static string RecSetup_MicSwitch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KL());

		public static string RecSetup_SystemSwitch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kl());

		public static string RecSetup_MicSource => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KM());

		public static string RecSetup_SystemSource => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Km());

		public static string RecSetup_NoMic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KN());

		public static string RecSetup_NoMicShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kn());

		public static string RecSetup_MicBlocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KO());

		public static string RecSetup_OpenPrivacy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ko());

		public static string RecSetup_Off => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KP());

		public static string RecSetup_RecordFrom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kp());

		public static string RecSetup_RecordPlayingOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KQ());

		public static string RecSetup_Default => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kq());

		public static string RecSetup_AllSound => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KR());

		public static string RecSetup_RecordsMic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kr());

		public static string RecSetup_RecordsSystem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KS());

		public static string RecSetup_RecordsBoth => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ks());

		public static string RecSetup_VideoOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KT());

		public static string RecSetup_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kt());

		public static string RecSetup_Start => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KU());

		public static string Rec_MuteMic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ku());

		public static string Rec_UnmuteMic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KV());

		public static string Rec_MuteSystem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kv());

		public static string Rec_UnmuteSystem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KW());

		public static string Rec_Audio => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kw());

		public static string Rec_AudioHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KX());

		public static string Rec_SystemDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kx());

		public static string Rec_MicDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KY());

		public static string Nav_About => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ky());

		public static string Nav_Privacy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.KZ());

		public static string About_Tagline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Kz());

		public static string About_Version => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kA());

		public static string About_Copyright => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ka());

		public static string About_CheckUpdate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kB());

		public static string About_Checking => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kb());

		public static string About_UpdateAvailable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kC());

		public static string About_Install => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kc());

		public static string About_NotInstalled => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kD());

		public static string About_CheckFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kd());

		public static string About_Downloading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kE());

		public static string About_UpdateFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ke());

		public static string Tray_Update => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kF());

		public static string Toast_UpdateTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kf());

		public static string Toast_UpdateBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kG());

		public static string About_UpdateNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kg());

		public static string About_Website => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kH());

		public static string About_Releases => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kh());

		public static string About_OpenFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kI());

		public static string Feedback_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ki());

		public static string Feedback_Hint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kJ());

		public static string Feedback_Message => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kj());

		public static string Feedback_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kK());

		public static string Feedback_Sending => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kk());

		public static string Feedback_Sent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kL());

		public static string Feedback_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kl());

		public static string Feedback_Prompt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kM());

		public static string Feedback_Placeholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.km());

		public static string Feedback_AddPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kN());

		public static string Feedback_RemovePicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kn());

		public static string Feedback_PastedName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kO());

		public static string Feedback_PictureCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ko());

		public static string Feedback_PicturesFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kP());

		public static string Feedback_UploadFirst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kp());

		public static string Feedback_Uploading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kQ());

		public static string Feedback_UploadFailedOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kq());

		public static string Feedback_UploadFailedMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kR());

		public static string Feedback_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kr());

		public static string Feedback_DailyLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kS());

		public static string Feedback_SendWithoutPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ks());

		public static string Feedback_NotPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kT());

		public static string Feedback_Unreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kt());

		public static string Privacy_Intro => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kU());

		public static string Privacy_Clipboard_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ku());

		public static string Privacy_Clipboard_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kV());

		public static string Privacy_Local_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kv());

		public static string Privacy_Local_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kW());

		public static string Privacy_Agents_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kw());

		public static string Privacy_Agents_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kX());

		public static string Privacy_Network_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kx());

		public static string Privacy_Network_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kY());

		public static string Privacy_Feedback_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ky());

		public static string Privacy_Feedback_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kZ());

		public static string Privacy_OpenData => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.kz());

		public static string Privacy_OpenFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LA());

		public static string Upload_DropTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.La());

		public static string Upload_DropHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LB());

		public static string Upload_Progress => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lb());

		public static string Upload_ResultTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LC());

		public static string Upload_ResultCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lc());

		public static string Upload_ResultNotCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LD());

		public static string Upload_ResultNone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ld());

		public static string Upload_CopyLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LE());

		public static string Upload_CopyAll => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Le());

		public static string Upload_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LF());

		public static string Upload_TooLarge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lf());

		public static string Upload_TooMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LG());

		public static string Upload_Unreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lg());

		public static string Upload_RateLimited => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LH());

		public static string Upload_DailyLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lh());

		public static string Shot_LinkDailyLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LI());

		public static string Upload_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Li());

		public static string File_Sending => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LJ());

		public static string File_ExpiresIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lj());

		public static string File_SendFailedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LK());

		public static string File_TooLarge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lk());

		public static string File_PremiumOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LL());

		public static string File_Unreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ll());

		public static string File_CopyCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LM());

		public static string File_ReceiveHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lm());

		public static string File_Finding => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LN());

		public static string File_NotFound => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ln());

		public static string File_TooManyTries => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LO());

		public static string File_SaveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lo());

		public static string File_ReceiveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LP());

		public static string File_HubTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lp());

		public static string Island_Tab_Notes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LQ());

		public static string Note_General => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lq());

		public static string Note_New => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LR());

		public static string Note_Progress => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lr());

		public static string Note_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LS());

		public static string Note_TitleRequired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ls());

		public static string Note_Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LT());

		public static string Note_Bold => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lt());

		public static string Note_Italic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LU());

		public static string Note_Underline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lu());

		public static string Note_Strike => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LV());

		public static string Note_Bullets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lv());

		public static string Note_Numbering => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LW());

		public static string Note_Checklist => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lw());

		public static string Note_AddItem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LX());

		public static string Note_AddItemTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lx());

		public static string Note_Reminder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LY());

		public static string Note_TimePast => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ly());

		public static string Note_Save => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.LZ());

		public static string Note_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Lz());

		public static string Note_Delete => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lA());

		public static string Note_DeleteConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.la());

		public static string Note_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lB());

		public static string Reminder_SnoozeTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lb());

		public static string Reminder_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lC());

		public static string Lan_DropTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lc());

		public static string Pet_PremiumLock => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lD());

		public static string MusicTheme_None => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ld());

		public static string MusicTheme_Eq => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lE());

		public static string MusicTheme_Breathe => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.le());

		public static string MusicTheme_Retro => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lF());

		public static string MusicTheme_Drop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lf());

		public static string MusicTheme_Neon => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lG());

		public static string MusicTheme_Aurora => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lg());

		public static string MusicTheme_Bolt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lH());

		public static string MusicTheme_Wave => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lh());

		public static string MusicTheme_Marquee => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lI());

		public static string MusicTheme_Spark => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.li());

		public static string MusicTheme_Pulse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lJ());

		public static string MusicTheme_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lj());

		public static string MusicTheme_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lK());

		public static string MusicTheme_Default => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lk());

		public static string MusicTheme_Free => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lL());

		public static string MusicTheme_EdgeNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ll());

		public static string ThemeColors_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lM());

		public static string ThemeColors_Skin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lm());

		public static string ThemeColors_Cover => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lN());

		public static string ThemeColors_HelpSkin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ln());

		public static string ThemeColors_HelpCover => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lO());

		public static string ThemeColors_NoArt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lo());

		public static string ThemeColors_SkinColors => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lP());

		public static string IslandSkin_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lp());

		public static string IslandSkin_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lQ());

		public static string IslandSkin_None => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lq());

		public static string IslandSkin_NoneSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lR());

		public static string IslandSkin_Forest => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lr());

		public static string IslandSkin_Terraces => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lS());

		public static string IslandSkin_Desert => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ls());

		public static string IslandSkin_Crystal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lT());

		public static string IslandSkin_Moon => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lt());

		public static string IslandSkin_Sky => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lU());

		public static string IslandSkin_Dawn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lu());

		public static string IslandSkin_Elf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lV());

		public static string IslandSkin_Livery => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lv());

		public static string IslandSkin_NeonKin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lW());

		public static string IslandSkin_Visor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lw());

		public static string IslandSkin_Knight => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lX());

		public static string IslandSkin_Candy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lx());

		public static string IslandSkin_Wedge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lY());

		public static string IslandSkin_Sentinel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ly());

		public static string IslandSkin_Grasp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lZ());

		public static string IslandSkin_Storm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.lz());

		public static string IslandSkin_Awakening => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MA());

		public static string IslandSkin_Warden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ma());

		public static string IslandSkin_Ronin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MB());

		public static string IslandSkin_GroupScenery => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mb());

		public static string IslandSkin_GroupCharacters => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MC());

		public static string IslandSkin_GroupAfterDark => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mc());

		public static string IslandSkin_FreeNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MD());

		public static string IslandSkin_Premium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Md());

		public static string IslandSkin_PremiumLock => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ME());

		public static string MusicTheme_NeedsNowPlaying => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Me());

		public static string Premium_VideoOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MF());

		public static string Video_DropTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mf());

		public static string Video_DropHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MG());

		public static string Video_TooLarge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mg());

		public static string Video_Unsupported => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MH());

		public static string Video_DailyLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mh());

		public static string Video_ResultTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MI());

		public static string Lan_OneFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mi());

		public static string Lan_ManyFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MJ());

		public static string Lan_Skipped => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mj());

		public static string Folder_Zipping => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MK());

		public static string Folder_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mk());

		public static string Folder_Unreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ML());

		public static string Lan_FolderFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ml());

		public static string Lan_NoPeers => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MM());

		public static string Lan_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mm());

		public static string Lan_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MN());

		public static string Lan_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mn());

		public static string Lan_Waiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MO());

		public static string Lan_Delivered => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mo());

		public static string Lan_Declined => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MP());

		public static string Lan_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mp());

		public static string Lan_OfferOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MQ());

		public static string Lan_OfferMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mq());

		public static string Rpv_CopyPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MR());

		public static string Rpv_CopyLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mr());

		public static string Rpv_CopyLinkPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MS());

		public static string Rpv_CopyingWhenReady => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ms());

		public static string Rpv_Edit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MT());

		public static string Rpv_EditingWhenReady => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mt());

		public static string Rpv_EditNotKept => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MU());

		public static string Drop_Edit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mu());

		public static string Drop_EditHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MV());

		public static string Drop_EditName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mv());

		public static string ToPhone_Sending => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MW());

		public static string Personal_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mw());

		public static string Personal_Hint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MX());

		public static string Personal_SignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mx());

		public static string Personal_SignInShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MY());

		public static string Personal_Name => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.My());

		public static string Personal_NameOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.MZ());

		public static string Personal_DropOnOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Mz());

		public static string Personal_DropOnCard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mA());

		public static string Personal_Phone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ma());

		public static string Personal_PhoneReady => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mB());

		public static string Personal_PhoneReadyAny => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mb());

		public static string Personal_NoPhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mC());

		public static string Personal_Story => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mc());

		public static string Personal_StorySub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mD());

		public static string Personal_StoryPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.md());

		public static string Personal_Upgrade => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mE());

		public static string Personal_TooLong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.me());

		public static string Personal_Unreadable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mF());

		public static string Personal_NeedsHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mf());

		public static string Personal_Resize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mG());

		public static string Story_Posting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mg());

		public static string Story_Posted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mH());

		public static string Story_Undo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mh());

		public static string Story_UndoName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mI());

		public static string Story_Removed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mi());

		public static string Story_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mJ());

		public static string Story_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mj());

		public static string ToPhone_TextSent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mK());

		public static string Me_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mk());

		public static string Me_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mL());

		public static string Me_SignInFirst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ml());

		public static string Me_SignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mM());

		public static string Me_HideCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mm());

		public static string Me_SignInAnother => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mN());

		public static string Me_InUse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mn());

		public static string Me_CodeName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mO());

		public static string Me_CodeExpiredName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mo());

		public static string Me_CodeUsedName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mP());

		public static string Me_LoginStep1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mp());

		public static string Me_LoginStep2 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mQ());

		public static string Me_ScanQr => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mq());

		public static string Me_LoginStep3 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mR());

		public static string Me_NewCodeIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mr());

		public static string Me_NewCodeInName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mS());

		public static string Me_Refresh => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ms());

		public static string Me_CodeFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mT());

		public static string Me_Expired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mt());

		public static string Me_ExpiredTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mU());

		public static string Me_ExpiredBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mu());

		public static string Me_CodeFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mV());

		public static string Me_CodeFailedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mv());

		public static string Me_ShowNewCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mW());

		public static string Me_DoneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mw());

		public static string Me_DoneBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mX());

		public static string Me_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mx());

		public static string Capture_GroupYou => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mY());

		public static string Capture_NotSetUp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.my());

		public static string Capture_PhoneFirst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mZ());

		public static string Capture_PhoneOffName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.mz());

		public static string Capture_PhoneOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NA());

		public static string Capture_YourPhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Na());

		public static string Hub_ToPhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NB());

		public static string Hub_PasteText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nb());

		public static string Hub_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NC());

		public static string Hub_ChooseFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nc());

		public static string Hub_SendMore => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ND());

		public static string Hub_NoPhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nd());

		public static string Hub_NoPhoneHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NE());

		public static string Hub_SignInFirst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ne());

		public static string Hub_TextName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NF());

		public static string ToPhone_Sent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nf());

		public static string ToPhone_SentMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NG());

		public static string Drop_UpgradeShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ng());

		public static string Edit_CantOpen => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NH());

		public static string Edit_CantOpenSpoken => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nh());

		public static string Edit_NeedsHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NI());

		public static string Edit_HeifDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ni());

		public static string Edit_GetHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NJ());

		public static string Edit_OpeningStore => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nj());

		public static string Edit_Dismiss => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NK());

		public static string Edit_HeifSpoken => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nk());

		public static string Rpv_Getting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NL());

		public static string Rpv_MakingLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nl());

		public static string Rpv_MakingLinkSpoken => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NM());

		public static string Rpv_StageReceive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nm());

		public static string Rpv_StageUpload => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NN());

		public static string Rpv_LinkFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nn());

		public static string Rpv_LinkFailedSpoken => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NO());

		public static string Rpv_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.No());

		public static string Rpv_TooLarge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NP());

		public static string Rpv_LoadFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Np());

		public static string Rpv_WhyOffline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NQ());

		public static string Rpv_WhyGone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nq());

		public static string Rpv_VideoPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NR());

		public static string Rpv_TookBack => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nr());

		public static string Rpv_PreviewName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NS());

		public static string Rpv_PreviewLoading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ns());

		public static string Rpv_PreviewBig => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NT());

		public static string Rpv_PictureCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nt());

		public static string Shot_SendTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NU());

		public static string Shot_GroupLan => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nu());

		public static string Shot_GroupFriends => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NV());

		public static string Shot_Search => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nv());

		public static string Shot_NoMatch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NW());

		public static string Shot_NoMatchHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nw());

		public static string Shot_LookingForPcs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NX());

		public static string Shot_SignInText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nx());

		public static string Shot_SignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NY());

		public static string Shot_PickHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ny());

		public static string Shot_Selected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.NZ());

		public static string Shot_SelectedHidden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Nz());

		public static string Shot_SendButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nA());

		public static string Shot_SendCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.na());

		public static string Shot_SendToRecipients => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nB());

		public static string Shot_SendToRecipientsOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nb());

		public static string Shot_RowLan => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nC());

		public static string Shot_RowOnline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nc());

		public static string Shot_RowSelected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nD());

		public static string Shot_RowNotSelected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nd());

		public static string Shot_SendingTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nE());

		public static string Shot_SentToTwo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ne());

		public static string Shot_SentToMore => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nF());

		public static string Shot_SentPartly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nf());

		public static string Shot_SendFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nG());

		public static string Shot_SentPartlyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ng());

		public static string Lan_Download => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nH());

		public static string Lan_Receiving => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nh());

		public static string Lan_ReceiveFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nI());

		public static string Note_TimeHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ni());

		public static string Note_PresetQuarter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nJ());

		public static string Note_PresetHour => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nj());

		public static string Note_PresetEvening => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nK());

		public static string Note_PresetMorning => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nk());

		public static string Note_Today => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nL());

		public static string Note_Tomorrow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nl());

		public static string Note_Limit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nM());

		public static string Nav_Account => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nm());

		public static string Account_SignedOutTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nN());

		public static string Account_SignedOutBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nn());

		public static string Account_SignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nO());

		public static string Account_Waiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.no());

		public static string Account_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nP());

		public static string Account_Premium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.np());

		public static string Account_Free => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nQ());

		public static string Account_GetPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nq());

		public static string Account_Manage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nR());

		public static string Account_Refresh => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nr());

		public static string Account_Refreshing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nS());

		public static string Account_SignOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ns());

		public static string Account_SignOutConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nT());

		public static string Account_SignInFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nt());

		public static string Account_RefreshFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nU());

		public static string Account_BrowserDone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nu());

		public static string Account_IphoneNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nV());

		public static string Settings_Group_Startup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nv());

		public static string Settings_Group_Reports => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nW());

		public static string Account_NotSignedIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nw());

		public static string Account_PremiumTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nX());

		public static string Account_PremiumBlurb => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nx());

		public static string Account_RenewsOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nY());

		public static string Pets_PremiumHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ny());

		public static string Pets_And => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nZ());

		public static string Pets_AllUnlocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.nz());

		public static string Agents_TrustOnce => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OA());

		public static string Agents_OpenHooks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oa());

		public static string Screenshot_Change => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OB());

		public static string Folders_Items => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ob());

		public static string Folders_OneItem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OC());

		public static string About_UpdatesTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oc());

		public static string About_Looking => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OD());

		public static string About_YouHave => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Od());

		public static string About_KeepUsing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OE());

		public static string About_DownloadingButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oe());

		public static string About_UpToDateTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OF());

		public static string About_CheckedNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Of());

		public static string Feedback_Counter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OG());

		public static string Feedback_SentButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Og());

		public static string Window_Minimize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OH());

		public static string Window_Maximize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oh());

		public static string Window_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OI());

		public static string Settings_IslandTheme => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oi());

		public static string Settings_IslandShape => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OJ());

		public static string Settings_IslandShape_Pill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oj());

		public static string Settings_IslandShape_Notch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OK());

		public static string Settings_IslandSize_Notch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ok());

		public static string Desc_IslandYield_TopBar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OL());

		public static string TopBar_OpenLyrics => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ol());

		public static string TopBar_LyricsName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OM());

		public static string TopBar_Paused => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Om());

		public static string Settings_MusicTheme_Notch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ON());

		public static string Settings_TopBarLyrics => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.On());

		public static string Settings_TopBarLyrics_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OO());

		public static string TopBar_Settings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oo());

		public static string Battery_One => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OP());

		public static string Battery_About => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Op());

		public static string Battery_Many => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OQ());

		public static string Battery_Aria => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oq());

		public static string Battery_AriaDevice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OR());

		public static string Battery_MenuTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Or());

		public static string Battery_MenuBluetooth => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OS());

		public static string Battery_MenuChoose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Os());

		public static string Battery_LowAria => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OT());

		public static string Battery_SettingsTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ot());

		public static string Battery_SettingsDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OU());

		public static string Battery_SettingsDevices => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ou());

		public static string Battery_NotConnected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OV());

		public static string Battery_ShowOnBar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ov());

		public static string Battery_Footer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OW());

		public static string Battery_PillNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ow());

		public static string Battery_TopBarOffNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OX());

		public static string Row_IslandTopBar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ox());

		public static string Desc_IslandTopBar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OY());

		public static string Desc_IslandTopBar_Pill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oy());

		public static string Battery_UseNotch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.OZ());

		public static string Battery_EmptyTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Oz());

		public static string Battery_EmptyBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oA());

		public static string TopBar_GardenNew => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oa());

		public static string TopBar_GardenOff => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oB());

		public static string TopBar_UpdateChip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ob());

		public static string TopBar_UpdateDownloading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oC());

		public static string TopBar_UpdateInstalling => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oc());

		public static string TopBar_UpdateRetry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oD());

		public static string TopBar_UpdateReadyTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.od());

		public static string TopBar_UpdateDownloadingTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oE());

		public static string TopBar_UpdateInstallingTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oe());

		public static string TopBar_UpdateFailedTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oF());

		public static string TopBar_UpdateNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.of());

		public static string TopBar_UpdateTryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oG());

		public static string TopBar_UpdateLater => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.og());

		public static string TopBar_UpdateLaterNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oH());

		public static string Garden_TurnedOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oh());

		public static string Garden_TurnedOnToday => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oI());

		public static string TopBar_Clipboard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oi());

		public static string TopBar_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oJ());

		public static string TopBar_Record => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oj());

		public static string TopBar_StopRecording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oK());

		public static string TopBar_NewNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ok());

		public static string TopBar_SendReceive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oL());

		public static string TopBar_FileWaiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ol());

		public static string TopBar_FilesWaiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oM());

		public static string TopBar_Water => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.om());

		public static string TopBar_WaterDone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oN());

		public static string TopBar_WaterLog => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.on());

		public static string Settings_IslandSize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oO());

		public static string Settings_IslandSize_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oo());

		public static string Settings_IslandSize_Reset => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oP());

		public static string Settings_IslandSize_Default => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.op());

		public static string Screen_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oQ());

		public static string Screen_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oq());

		public static string Screen_Follow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oR());

		public static string Screen_FollowSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.or());

		public static string Screen_Name => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oS());

		public static string Screen_Main => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.os());

		public static string Screen_NotConnected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oT());

		public static string Screen_GoneNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ot());

		public static string Screen_Single => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oU());

		public static string Screen_Identify => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ou());

		public static string Screen_Identifying => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oV());

		public static string Screen_MapNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ov());

		public static string Screen_IdentifyNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oW());

		public static string Screen_Moved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ow());

		public static string Screen_Follows => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oX());

		public static string Screen_Dragged => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ox());

		public static string Screen_New => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oY());

		public static string Screen_MapLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oy());

		public static string Usage_FiveHour => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oZ());

		public static string Usage_Week => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.oz());

		public static string Usage_FiveHourLong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PA());

		public static string Usage_WeekLong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pa());

		public static string Usage_ResetsIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PB());

		public static string Usage_Tip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pb());

		public static string Usage_Active => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PC());

		public static string Island_Screenshot_Short => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pc());

		public static string Island_Settings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PD());

		public static string Island_SendReceive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pd());

		public static string Island_Record_Short => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PE());

		public static string Lan_PeerDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pe());

		public static string Lan_DropOnPc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PF());

		public static string Lan_SendTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pf());

		public static string Lan_SelectAll => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PG());

		public static string Lan_ClearPick => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pg());

		public static string Island_SentTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PH());

		public static string Island_SentToMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ph());

		public static string Drop_Lan => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PI());

		public static string Drop_OnePeer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pi());

		public static string Drop_Peers => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PJ());

		public static string Note_Untitled => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pj());

		public static string Island_Uploaded => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PK());

		public static string Drop_Header => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pk());

		public static string Drop_ShareCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PL());

		public static string Drop_ShareLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pl());

		public static string Upload_DropZone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PM());

		public static string Island_AiSessions => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pm());

		public static string Island_Lyrics => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PN());

		public static string Island_LyricsSearching => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pn());

		public static string Island_LyricsNotFound => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PO());

		public static string Island_Automation => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Po());

		public static string Island_View_Rest => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PP());

		public static string Island_View_Music => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pp());

		public static string Island_View_Expanded => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PQ());

		public static string Island_View_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pq());

		public static string Island_NeedsAnswer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PR());

		public static string Toast_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pr());

		public static string Toast_CopiedText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PS());

		public static string Toast_CopiedPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ps());

		public static string Toast_CopiedFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PT());

		public static string Toast_FromIphoneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pt());

		public static string Toast_FromIphone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PU());

		public static string Toast_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pu());

		public static string Toast_RecordingSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PV());

		public static string Note_ClearPicks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pv());

		public static string Note_Picked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PW());

		public static string Note_CopyImage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pw());

		public static string Note_CopyImages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PX());

		public static string Note_ImageCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Px());

		public static string Note_ImagesCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PY());

		public static string File_JustSent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Py());

		public static string File_ExpiredShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.PZ());

		public static string File_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Pz());

		public static string File_CopyShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pA());

		public static string File_ReceiveLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pa());

		public static string File_Open => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pB());

		public static string File_ReceiveAnother => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pb());

		public static string File_SavedToDownloads => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pC());

		public static string File_SentLive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pc());

		public static string File_NoneSent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pD());

		public static string File_Downloading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pd());

		public static string File_ShareCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pE());

		public static string File_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pe());

		public static string Reminder_SnoozeButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pF());

		public static string Reminder_Meta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pf());

		public static string Note_Repeat => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pG());

		public static string Note_Once => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pg());

		public static string Note_EveryDay => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pH());

		public static string Note_Daily => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ph());

		public static string Reminder_MetaDaily => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pI());

		public static string Reminder_DoneToday => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pi());

		public static string Lan_Decline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pJ());

		public static string Lan_OfferMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pj());

		public static string Hub_QrTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pK());

		public static string Hub_QrTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pk());

		public static string Hub_QrHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pL());

		public static string Phone_Button => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pl());

		public static string Phone_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pM());

		public static string Phone_QrLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pm());

		public static string Phone_Step1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pN());

		public static string Phone_Step2 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pn());

		public static string Phone_Step3 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pO());

		public static string Phone_Waiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.po());

		public static string Phone_Uploading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pP());

		public static string Phone_Connected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pp());

		public static string Phone_FileWaiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pQ());

		public static string Phone_Receiving => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pq());

		public static string Phone_Saved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pR());

		public static string Phone_ShowFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pr());

		public static string Phone_More => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pS());

		public static string Share_ScanTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ps());

		public static string Share_ScanFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pT());

		public static string Share_ScanMedia => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pt());

		public static string Share_Lasts30 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pU());

		public static string Upload_OneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pu());

		public static string Inbox_QrNew => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pV());

		public static string Inbox_QrFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pv());

		public static string Inbox_SomeDevice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pW());

		public static string Inbox_OfferMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pw());

		public static string Page_General => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pX());

		public static string Page_Island => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.px());

		public static string Page_Pets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pY());

		public static string Page_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.py());

		public static string Page_Recording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pZ());

		public static string Page_Folders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.pz());

		public static string Page_Agents => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QA());

		public static string Page_Account => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qa());

		public static string Desc_Autostart => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QB());

		public static string Desc_Notifications => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qb());

		public static string Desc_Crash => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QC());

		public static string Desc_Usage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qc());

		public static string Desc_Music => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QD());

		public static string Desc_Clipboard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qd());

		public static string Desc_QuickPaste => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QE());

		public static string Desc_Lan => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qe());

		public static string Desc_Pet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QF());

		public static string Desc_PetRoam => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qf());

		public static string Desc_IslandYield => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QG());

		public static string Desc_PetMusic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qg());

		public static string Desc_Screenshot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QH());

		public static string Desc_Hotkey => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qh());

		public static string Desc_Recording => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QI());

		public static string Desc_Cursor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qi());

		public static string Row_IslandInCapture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QJ());

		public static string Desc_IslandInCapture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qj());

		public static string Desc_Claude => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QK());

		public static string Desc_Codex => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qk());

		public static string Desc_Feedback => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QL());

		public static string Account_SignInFailedShort => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ql());

		public static string Island_Tab_Bookmarks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QM());

		public static string Bm_AllBookmarks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qm());

		public static string Bm_Folders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QN());

		public static string Bm_NewFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qn());

		public static string Bm_FoldersFullTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QO());

		public static string Bm_FolderName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qo());

		public static string Bm_Rename => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QP());

		public static string Bm_Delete => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qp());

		public static string Bm_DeleteAsk => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QQ());

		public static string Bm_Unsorted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qq());

		public static string Bm_AddFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QR());

		public static string Bm_AddHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qr());

		public static string Bm_AddFilesMenu => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QS());

		public static string Bm_AddFolderMenu => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qs());

		public static string Bm_Search => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QT());

		public static string Bm_Results => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qt());

		public static string Bm_ResultsFor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QU());

		public static string Bm_Items => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qu());

		public static string Bm_OneItem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QV());

		public static string Bm_Folder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qv());

		public static string Bm_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QW());

		public static string Bm_NoMatch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qw());

		public static string Bm_Missing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QX());

		public static string Bm_Open => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qx());

		public static string Bm_ShowInFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QY());

		public static string Bm_CopyPath => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qy());

		public static string Bm_MoveTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.QZ());

		public static string Bm_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Qz());

		public static string Bm_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qA());

		public static string Bm_Create => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qa());

		public static string Bm_SaveName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qB());

		public static string Bm_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qb());

		public static string Bm_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qC());

		public static string Bm_OpenFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qc());

		public static string Bm_Zone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qD());

		public static string Bm_ZoneHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qd());

		public static string Bm_DropOnFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qE());

		public static string Bm_ScrollMore => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qe());

		public static string Bm_Saved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qF());

		public static string Bm_SavedMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qf());

		public static string Bm_SavedIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qG());

		public static string Bm_SavedPartial => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qg());

		public static string Bm_FreeFolders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qH());

		public static string Bm_FilesOnFree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qh());

		public static string Bm_Full => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qI());

		public static string Bm_FullHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qi());

		public static string Bm_ZoneFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qJ());

		public static string Bm_ZoneFullHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qj());

		public static string Bm_Upgrade => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qK());

		public static string Bm_GetPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qk());

		public static string Note_AllNotes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qL());

		public static string Note_Full => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ql());

		public static string Note_FullHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qM());

		public static string Note_OnFree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qm());

		public static string Premium_TooBig => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qN());

		public static string Premium_CloudLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qn());

		public static string Premium_LanLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qO());

		public static string Premium_VideoLinks => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qo());

		public static string Nav_Friends => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qP());

		public static string Page_Friends => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qp());

		public static string Friends_SignInTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qQ());

		public static string Friends_SignInBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qq());

		public static string Friends_GoToAccount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qR());

		public static string Friends_Offline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qr());

		public static string Friends_Retry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qS());

		public static string Friends_CodeTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qs());

		public static string Friends_CodeHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qT());

		public static string Friends_CopyCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qt());

		public static string Friends_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qU());

		public static string Friends_ChangeCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qu());

		public static string Friends_ChangeConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qV());

		public static string Friends_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qv());

		public static string Friends_Changed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qW());

		public static string Friends_EnterTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qw());

		public static string Friends_Add => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qX());

		public static string Friends_EnterHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qx());

		public static string Friends_Added => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qY());

		public static string Friends_Wrong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qy());

		public static string Friends_Already => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qZ());

		public static string Friends_LimitYou => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.qz());

		public static string Friends_GetPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RA());

		public static string Friends_LimitThem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ra());

		public static string Friends_RateLimited => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RB());

		public static string Friends_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rb());

		public static string Friends_InviteTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RC());

		public static string Friends_InviteBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rc());

		public static string Friends_CopyInvite => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RD());

		public static string Friends_InviteCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rd());

		public static string Friends_NoSticker => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RE());

		public static string Friends_ListTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Re());

		public static string Friends_Count => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RF());

		public static string Friends_CountOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rf());

		public static string Photo_Post => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RG());

		public static string Photo_PaneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rg());

		public static string Photo_PaneBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RH());

		public static string Photo_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rh());

		public static string Photo_Limit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RI());

		public static string Photo_Bad => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ri());

		public static string Photo_Offline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RJ());

		public static string Photo_ChoosePc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rj());

		public static string Photo_DropHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RK());

		public static string Photo_Formats => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rk());

		public static string Photo_QrWaitTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RL());

		public static string Photo_QrWaitBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rl());

		public static string Photo_QrScannedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RM());

		public static string Photo_QrScannedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rm());

		public static string Photo_QrUploadTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RN());

		public static string Photo_QrUploadBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rn());

		public static string Photo_QrExpiredTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RO());

		public static string Photo_QrExpiredBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ro());

		public static string Photo_QrLimitTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RP());

		public static string Photo_QrLimitBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rp());

		public static string Photo_NoCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RQ());

		public static string Photo_QrLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rq());

		public static string Photo_Left => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RR());

		public static string Photo_NewCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rr());

		public static string Photo_Expired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RS());

		public static string Photo_Scanned => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rs());

		public static string Photo_Uploading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RT());

		public static string Photo_SizeBig => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rt());

		public static string Photo_SizeSmall => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RU());

		public static string Photo_Compressing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ru());

		public static string Photo_Posting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RV());

		public static string Photo_Another => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rv());

		public static string Photo_PostPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RW());

		public static string Photo_Picked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rw());

		public static string Photo_Posted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RX());

		public static string Photo_View => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rx());

		public static string Photo_Yours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RY());

		public static string Photo_Theirs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ry());

		public static string Photo_MetaMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.RZ());

		public static string Photo_MetaFriend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Rz());

		public static string Photo_MetaGone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rA());

		public static string Photo_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ra());

		public static string Photo_GoneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rB());

		public static string Photo_GoneBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rb());

		public static string Opened_ByOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rC());

		public static string Opened_ByMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rc());

		public static string Opened_None => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rD());

		public static string Opened_EmptyBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rd());

		public static string Opened_Offline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rE());

		public static string Opened_OfflineTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.re());

		public static string Opened_OfflineBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rF());

		public static string Opened_Retry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rf());

		public static string Opened_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rG());

		public static string Opened_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rg());

		public static string Opened_Tip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rH());

		public static string Opened_ShowList => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rh());

		public static string Opened_HideList => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rI());

		public static string Opened_ListTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ri());

		public static string Opened_ListLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rJ());

		public static string Opened_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rj());

		public static string Opened_CloseTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rK());

		public static string Opened_New => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rk());

		public static string Opened_JustNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rL());

		public static string Opened_Ago => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rl());

		public static string Opened_Row => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rM());

		public static string Opened_ThumbPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rm());

		public static string Opened_ThumbVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rN());

		public static string Opened_ThumbLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rn());

		public static string Opened_ClearPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rO());

		public static string Opened_ClearVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ro());

		public static string Comments_One => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rP());

		public static string Comments_Many => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rp());

		public static string Comments_Zero => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rQ());

		public static string Comments_Label => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rq());

		public static string Comments_None => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rR());

		public static string Comments_EmptyPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rr());

		public static string Comments_EmptyVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rS());

		public static string Comments_EmptyMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rs());

		public static string Comments_LoadFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rT());

		public static string Comments_LoadFailedPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rt());

		public static string Comments_LoadFailedVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rU());

		public static string Comments_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ru());

		public static string Comments_Placeholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rV());

		public static string Comments_Notice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rv());

		public static string Comments_NoticeMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rW());

		public static string Comments_InputLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rw());

		public static string Comments_InputLabelMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rX());

		public static string Comments_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rx());

		public static string Comments_SendTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rY());

		public static string Comments_Count => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ry());

		public static string Comments_Sending => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rZ());

		public static string Comments_You => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.rz());

		public static string Comments_SendFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SA());

		public static string Comments_Discard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sa());

		public static string Comments_Delete => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SB());

		public static string Comments_DeleteMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sb());

		public static string Comments_DeleteTheirs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SC());

		public static string Comments_Deleted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sc());

		public static string Comments_Undo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SD());

		public static string Comments_Limit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sd());

		public static string Comments_LimitBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SE());

		public static string Comments_Column => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Se());

		public static string Comments_ColumnMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SF());

		public static string Comments_ListLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sf());

		public static string Comments_Row => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SG());

		public static string Comments_Show => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sg());

		public static string Comments_Hide => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SH());

		public static string Comments_Lost => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sh());

		public static string Comments_CopyIt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SI());

		public static string Comments_ClearPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Si());

		public static string Comments_ClearVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SJ());

		public static string Comments_ClearPhotoOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sj());

		public static string Comments_ClearVideoOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SK());

		public static string Photo_CapMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sk());

		public static string Photo_CapFriend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SL());

		public static string Photo_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sl());

		public static string Photo_Placeholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SM());

		public static string Photo_Choose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sm());

		public static string Photo_Filter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SN());

		public static string Video_PaneTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sn());

		public static string Video_FormatsTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SO());

		public static string Video_Pill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.So());

		public static string Video_Premium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SP());

		public static string Video_TooLong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sp());

		public static string Video_Bad => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SQ());

		public static string Video_Limit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sq());

		public static string Video_QrWaitBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SR());

		public static string Video_QrWaitBodyOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sr());

		public static string Video_QrScannedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SS());

		public static string Video_QrUploadTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ss());

		public static string Video_QrLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ST());

		public static string Video_SizeSmall => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.St());

		public static string Video_SizeBig => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SU());

		public static string Video_Compressing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Su());

		public static string Video_PostVideo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SV());

		public static string Video_Picked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sv());

		public static string Video_Posted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SW());

		public static string Video_Play => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sw());

		public static string Video_Yours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SX());

		public static string Video_Theirs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sx());

		public static string Video_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SY());

		public static string Video_GoneTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sy());

		public static string Video_MetaGone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.SZ());

		public static string Video_PlayLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Sz());

		public static string Video_Pause => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sA());

		public static string Video_Replay => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sa());

		public static string Video_Mute => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sB());

		public static string Video_Unmute => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sb());

		public static string Video_CantPlayTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sC());

		public static string Video_CantPlayBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sc());

		public static string Video_Filter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sD());

		public static string Dialog_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sd());

		public static string Friends_Post => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sE());

		public static string Friends_PostHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.se());

		public static string Friends_Posting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sF());

		public static string Friends_Posted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sf());

		public static string Friends_StatusCleared => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sG());

		public static string Friends_PostFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sg());

		public static string Dialog_Ok => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sH());

		public static string Friends_CountFree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sh());

		public static string Friends_EmptyTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sI());

		public static string Friends_EmptyBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.si());

		public static string Friends_NoStatus => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sJ());

		public static string Friends_Muted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sj());

		public static string Friends_Mute => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sK());

		public static string Friends_Unmute => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sk());

		public static string Friends_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sL());

		public static string Friends_RemoveConfirm => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sl());

		public static string Friends_RemoveButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sM());

		public static string Friends_More => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sm());

		public static string Friends_ActiveNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sN());

		public static string Friends_ShowInvite => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sn());

		public static string Friends_ShowInviteHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sO());

		public static string Friends_ShowActive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.so());

		public static string Friends_ShowActiveHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sP());

		public static string Friends_Unnamed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sp());

		public static string Friends_JustNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sQ());

		public static string Friends_Minutes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sq());

		public static string Friends_Hours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sR());

		public static string Sticker_love => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sr());

		public static string Sticker_laugh => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sS());

		public static string Sticker_cry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ss());

		public static string Sticker_pout => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sT());

		public static string Sticker_surprised => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.st());

		public static string Sticker_starry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sU());

		public static string Sticker_cheer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.su());

		public static string Sticker_sleepy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sV());

		public static string Sticker_SentOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sv());

		public static string Sticker_SentMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sW());

		public static string Sticker_Burst => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sw());

		public static string Friends_StatusPlaceholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sX());

		public static string Friends_ClearStatus => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sx());

		public static string Friends_YourStatus => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sY());

		public static string Friends_TrayLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sy());

		public static string Friends_SentTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sZ());

		public static string Friends_SawIt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.sz());

		public static string Friends_Away => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TA());

		public static string Friends_SlowDown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ta());

		public static string Friends_IslandOffline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TB());

		public static string Friends_IslandSignInTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tb());

		public static string Friends_IslandSignInBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TC());

		public static string Friends_OpenSettings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tc());

		public static string Friends_IslandEmptyBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TD());

		public static string Friends_SendSticker => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Td());

		public static string Drop_Friend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TE());

		public static string Drop_FriendHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Te());

		public static string FriendPick_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TF());

		public static string FriendPick_Send => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tf());

		public static string FriendPick_SendTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TG());

		public static string Friends_SentToMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tg());

		public static string Friends_FileOffer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TH());

		public static string Friends_FileMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Th());

		public static string Friends_SendFile => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TI());

		public static string Account_ChangeAvatar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ti());

		public static string Account_ChooseAvatar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TJ());

		public static string Account_GoldLocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tj());

		public static string Account_GoldUnlocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TK());

		public static string Account_AvatarInitial => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tk());

		public static string Account_AvatarFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TL());

		public static string Account_FreeWithEmail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tl());

		public static string Account_EmailPrivate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TM());

		public static string Account_AvatarBadPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tm());

		public static string Account_AvatarPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TN());

		public static string Account_UploadAvatar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tn());

		public static string Account_UploadAvatarReplace => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TO());

		public static string Account_UploadAvatarLocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.To());

		public static string Account_AvatarFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TP());

		public static string Account_AvatarHidden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tp());

		public static string Account_DropPhoto => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TQ());

		public static string Account_DropPhotoKinds => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tq());

		public static string Account_DropPremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TR());

		public static string Crop_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tr());

		public static string Crop_Hint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TS());

		public static string Crop_Area => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ts());

		public static string Crop_AreaRole => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TT());

		public static string Crop_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tt());

		public static string Crop_Opening => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TU());

		public static string Crop_Zoom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tu());

		public static string Crop_ZoomValue => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TV());

		public static string Crop_ZoomOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tv());

		public static string Crop_ZoomIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TW());

		public static string Crop_Rotate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tw());

		public static string Crop_Preview => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TX());

		public static string Crop_PreviewCard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tx());

		public static string Crop_PreviewStories => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TY());

		public static string Crop_PreviewFriends => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ty());

		public static string Crop_Small => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.TZ());

		public static string Crop_Clear => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Tz());

		public static string Crop_Privacy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tA());

		public static string Crop_Save => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ta());

		public static string Crop_Saving => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tB());

		public static string Crop_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tb());

		public static string Crop_ChooseAnother => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tC());

		public static string Crop_Moving => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tc());

		public static string Crop_NeedsHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tD());

		public static string Crop_GetHeif => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.td());

		public static string Crop_Limit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tE());

		public static string Crop_PremiumOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.te());

		public static string Account_AvatarRoyal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tF());

		public static string Garden_Tab => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tf());

		public static string Garden_SetupTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tG());

		public static string Garden_SetupBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tg());

		public static string Garden_Goal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tH());

		public static string Garden_Weight => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.th());

		public static string Garden_WeightHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tI());

		public static string Garden_Using => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ti());

		public static string Garden_Use => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tJ());

		public static string Garden_NoWeight => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tj());

		public static string Garden_Cup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tK());

		public static string Garden_Custom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tk());

		public static string Garden_Start => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tL());

		public static string Garden_Drank => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tl());

		public static string Garden_GoalReached => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tM());

		public static string Garden_PlusMl => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tm());

		public static string Garden_Ml => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tN());

		public static string Garden_OfGoal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tn());

		public static string Garden_AfterCup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tO());

		public static string Garden_OnTrack => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.to());

		public static string Garden_Behind => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tP());

		public static string Incense_SnapCopied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tp());

		public static string Incense_SnapDate => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tQ());

		public static string Incense_Snap => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tq());

		public static string Incense_SnapFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tR());

		public static string Incense_SnapSaveTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tr());

		public static string Incense_Tab => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tS());

		public static string Incense_Rooms => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ts());

		public static string Incense_Create => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tT());

		public static string Incense_Join => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tt());

		public static string Incense_Admin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tU());

		public static string Incense_PeopleN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tu());

		public static string Incense_People1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tV());

		public static string Incense_BurningN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tv());

		public static string Incense_NothingBurning => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tW());

		public static string Incense_Yours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tw());

		public static string Incense_EmptyTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tX());

		public static string Incense_EmptyBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tx());

		public static string Incense_EmptyFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tY());

		public static string Incense_Kicked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ty());

		public static string Incense_Gone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tZ());

		public static string Incense_Back => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.tz());

		public static string Incense_CreateTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UA());

		public static string Incense_NamePlaceholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ua());

		public static string Incense_Ideas => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UB());

		public static string Incense_Idea1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ub());

		public static string Incense_Idea2 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UC());

		public static string Incense_Idea3 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uc());

		public static string Incense_CreateNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UD());

		public static string Incense_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ud());

		public static string Incense_CreateButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UE());

		public static string Incense_Creating => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ue());

		public static string Incense_Ready => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UF());

		public static string Incense_ReadySub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uf());

		public static string Incense_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UG());

		public static string Incense_CopyLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ug());

		public static string Incense_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UH());

		public static string Incense_OpenRoom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uh());

		public static string Incense_JoinPlaceholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UI());

		public static string Incense_JoinButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ui());

		public static string Incense_Joining => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UJ());

		public static string Incense_LinkOk => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uj());

		public static string Incense_JoinNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UK());

		public static string Incense_ErrBad => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uk());

		public static string Incense_ErrBadSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UL());

		public static string Incense_ErrGoneSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ul());

		public static string Incense_ErrKickSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UM());

		public static string Incense_ErrOff => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Um());

		public static string Incense_ErrOffSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UN());

		public static string Incense_ErrServer => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Un());

		public static string Incense_ErrServerSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UO());

		public static string Incense_ErrFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uo());

		public static string Incense_ErrLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UP());

		public static string Incense_ErrSlow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Up());

		public static string Incense_LitN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UQ());

		public static string Incense_Lit1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uq());

		public static string Incense_LitZero => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UR());

		public static string Incense_CodeButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ur());

		public static string Incense_More => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.US());

		public static string Incense_CenserEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Us());

		public static string Incense_CenserEmptySub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UT());

		public static string Incense_MoreBurning => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ut());

		public static string Incense_You => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UU());

		public static string Incense_MinLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uu());

		public static string Incense_StickAria => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UV());

		public static string Incense_WishPlaceholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uv());

		public static string Incense_Light => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UW());

		public static string Incense_LightAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uw());

		public static string Incense_BurnsOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UX());

		public static string Incense_AlmostOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ux());

		public static string Incense_LitNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UY());

		public static string Incense_BurnTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uy());

		public static string Incense_OffPlaceholder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.UZ());

		public static string Incense_LitText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Uz());

		public static string Incense_WishEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uA());

		public static string Incense_NewN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ua());

		public static string Incense_PeopleTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uB());

		public static string Incense_SticksN => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ub());

		public static string Incense_Sticks1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uC());

		public static string Incense_LastAgo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uc());

		public static string Incense_BurningLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uD());

		public static string Incense_Kick => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ud());

		public static string Incense_KickQuestion => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uE());

		public static string Incense_KickBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ue());

		public static string Incense_CodeTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uF());

		public static string Incense_CodeNoteAdmin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uf());

		public static string Incense_CodeNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uG());

		public static string Incense_DeleteRoom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ug());

		public static string Incense_LeaveRoom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uH());

		public static string Incense_DeleteQuestion => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uh());

		public static string Incense_DeleteBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uI());

		public static string Incense_LeaveQuestion => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ui());

		public static string Incense_LeaveBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uJ());

		public static string Incense_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uj());

		public static string Incense_Offline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uK());

		public static string Incense_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uk());

		public static string Incense_JustNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uL());

		public static string Incense_AgoMinutes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ul());

		public static string Incense_AgoHours => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uM());

		public static string Incense_AgoDays => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.um());

		public static string Incense_Setting_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uN());

		public static string Incense_Setting_NeedsGoogle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.un());

		public static string Incense_Setting_SignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uO());

		public static string Incense_Setting_On => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uo());

		public static string Garden_NewDay => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uP());

		public static string Garden_CupsOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.up());

		public static string Garden_CupsMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uQ());

		public static string Garden_LastCup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uq());

		public static string Garden_NoCupsYet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uR());

		public static string Garden_CupsHeader => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ur());

		public static string Garden_DayEnds => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uS());

		public static string Garden_NoCups => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.us());

		public static string Garden_RemoveCup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uT());

		public static string Garden_ToBloomOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ut());

		public static string Garden_ToBloomMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uU());

		public static string Garden_ThirstyLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uu());

		public static string Garden_Yellowing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uV());

		public static string Garden_Drooping => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uv());

		public static string Garden_HealsLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uW());

		public static string Garden_PagePrefix => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uw());

		public static string Garden_Stage0 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uX());

		public static string Garden_Stage1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ux());

		public static string Garden_Stage2 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uY());

		public static string Garden_Stage3 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uy());

		public static string Garden_Stage4 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uZ());

		public static string Garden_Stage5 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.uz());

		public static string Garden_Stump => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VA());

		public static string Garden_EmptyPlot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Va());

		public static string Garden_Plot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VB());

		public static string Garden_PlotCurrent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vb());

		public static string Garden_Page => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VC());

		public static string Garden_PrevPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vc());

		public static string Garden_NextPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VD());

		public static string Garden_Back => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vd());

		public static string Garden_PotTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VE());

		public static string Garden_RemindAgent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ve());

		public static string Garden_RemindFallback => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VF());

		public static string Garden_Nudge => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vf());

		public static string Visit_Button => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VG());

		public static string Visit_Tip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vg());

		public static string Visit_TipThirsty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VH());

		public static string Snap_Tip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vh());

		public static string Snap_Tooltip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VI());

		public static string Snap_Mine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vi());

		public static string Snap_Theirs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VJ());

		public static string Snap_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vj());

		public static string Snap_CopyFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VK());

		public static string Snap_Save => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vk());

		public static string Snap_SaveTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VL());

		public static string Snap_Filter => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vl());

		public static string Snap_MyGarden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VM());

		public static string Snap_OneGoodDay => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vm());

		public static string Snap_GoodDays => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VN());

		public static string Snap_Visited => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vn());

		public static string Snap_Brand => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VO());

		public static string Photo_ZoomOpen => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vo());

		public static string Photo_ZoomTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VP());

		public static string Photo_ZoomClose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vp());

		public static string Photo_ZoomCloseTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VQ());

		public static string Photo_ZoomMetaMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vq());

		public static string Photo_ZoomMetaFriend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VR());

		public static string Photo_ZoomLabelMine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vr());

		public static string Photo_ZoomLabelFriend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VS());

		public static string Visit_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vs());

		public static string Visit_Updated => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VT());

		public static string Visit_LineOpening => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vt());

		public static string Visit_LineNotShared => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VU());

		public static string Visit_LineNoGarden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vu());

		public static string Visit_LineOffline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VV());

		public static string Visit_LineFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vv());

		public static string Visit_Back => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VW());

		public static string Visit_ChipOnTrack => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vw());

		public static string Visit_ChipThirsty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VX());

		public static string Visit_ChipGoal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vx());

		public static string Visit_Fine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VY());

		public static string Visit_FineSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vy());

		public static string Visit_Thirsty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.VZ());

		public static string Visit_Drooping => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Vz());

		public static string Visit_Goal => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vA());

		public static string Visit_GoalSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.va());

		public static string Visit_New => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vB());

		public static string Visit_NewSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vb());

		public static string Visit_GrowingNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vC());

		public static string Visit_Yellowing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vc());

		public static string Visit_DroopingStage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vD());

		public static string Visit_Remind => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vd());

		public static string Visit_RemindAway => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vE());

		public static string Visit_RemindedAt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ve());

		public static string Visit_AgainAt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vF());

		public static string Visit_Loading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vf());

		public static string Visit_NotShared => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vG());

		public static string Visit_NotSharedSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vg());

		public static string Visit_NoGarden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vH());

		public static string Visit_Offline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vh());

		public static string Visit_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vI());

		public static string Visit_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vi());

		public static string Garden_NudgeDone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vJ());

		public static string Water_Share => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vj());

		public static string Water_ShareOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vK());

		public static string Water_ShareOff => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vk());

		public static string Water_ShareSignedOut => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vL());

		public static string Water_ShareSignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vl());

		public static string Garden_DrankIt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vM());

		public static string Garden_Later => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vm());

		public static string Garden_Undo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vN());

		public static string Garden_ChooseSeed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vn());

		public static string Garden_PickTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vO());

		public static string Garden_PickSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vo());

		public static string Garden_PickSubSetup => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vP());

		public static string Garden_Step1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vp());

		public static string Garden_Step2 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vQ());

		public static string Garden_NoTree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vq());

		public static string Garden_PlotEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vR());

		public static string Garden_Plant => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vr());

		public static string Garden_SpeciesLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vS());

		public static string Garden_PickKeys => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vs());

		public static string Garden_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vT());

		public static string Garden_BackStep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vt());

		public static string Garden_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vU());

		public static string Garden_Species_basic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vu());

		public static string Garden_Species_xmas => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vV());

		public static string Garden_Species_rose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vv());

		public static string Garden_Species_peach => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vW());

		public static string Garden_PlantName_basic => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vw());

		public static string Garden_PlantName_xmas => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vX());

		public static string Garden_PlantName_rose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vx());

		public static string Garden_PlantName_peach => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vY());

		public static string Garden_Free => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vy());

		public static string Garden_PremiumTag => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vZ());

		public static string Garden_LockedSeed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.vz());

		public static string Garden_Selected => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WA());

		public static string Garden_Ground => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wa());

		public static string Garden_GroundSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WB());

		public static string Garden_Ground_meadow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wb());

		public static string Garden_Ground_sunset => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WC());

		public static string Garden_GroundButton => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wc());

		public static string Garden_GroundLocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WD());

		public static string Garden_GroundInUse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wd());

		public static string Garden_PlotWaiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WE());

		public static string Garden_RemindNoTree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.We());

		public static string Water_GroundLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WF());

		public static string Garden_ReportGrew => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wf());

		public static string Garden_ReportBloom => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WG());

		public static string Garden_ReportThirsty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wg());

		public static string Garden_ReportDied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WH());

		public static string Nav_Water => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wh());

		public static string Water_Subtitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WI());

		public static string Water_Garden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wi());

		public static string Water_GardenOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WJ());

		public static string Water_GardenOff => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wj());

		public static string Water_Reminders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WK());

		public static string Water_RemindersText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wk());

		public static string Water_RemindersNeed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WL());

		public static string Water_YourDay => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wl());

		public static string Water_Suggested => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WM());

		public static string Water_CupHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wm());

		public static string Water_DayStart => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WN());

		public static string Water_DayStartHelp => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wn());

		public static string Water_YourGarden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WO());

		public static string Water_Pages => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wo());

		public static string Water_NewGarden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WP());

		public static string Water_NewGardenTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wp());

		public static string Water_NewGardenBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WQ());

		public static string Water_SetupTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wq());

		public static string Water_SetupBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WR());

		public static string Water_SetupInIsland => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wr());

		public static string Water_SetupFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WS());

		public static CultureInfo? Culture
		{
			[CompilerGenerated]
			get
			{
				return global::a.A.m_A;
			}
			[CompilerGenerated]
			set
			{
				global::a.A.m_A = cultureInfo;
			}
		}

		public static string Features_Group => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wt());

		public static string Features_Version => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WU());

		public static string Features_NewCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wu());

		public static string Features_UpdatedCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WV());

		public static string Features_New => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wv());

		public static string Features_Updated => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WW());

		public static string Features_ListName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ww());

		public static string Feature_Island => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WX());

		public static string Feature_Island_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wx());

		public static string Feature_Clipboard => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WY());

		public static string Feature_Clipboard_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wy());

		public static string Feature_Files => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WZ());

		public static string Feature_Files_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Wz());

		public static string Feature_Text => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wA());

		public static string Feature_Text_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wa());

		public static string Feature_Capture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wB());

		public static string Feature_Capture_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wb());

		public static string Feature_Friends => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wC());

		public static string Feature_Friends_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wc());

		public static string Feature_Notes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wD());

		public static string Feature_Notes_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wd());

		public static string Feature_Pets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wE());

		public static string Feature_Pets_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.we());

		public static string Feature_Garden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wF());

		public static string Feature_Garden_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wf());

		public static string Feature_Incense => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wG());

		public static string Feature_Incense_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wg());

		public static string Features_ChangesIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wH());

		public static string Features_ChangesSpoken => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wh());

		public static string Feature_Island_Changes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wI());

		public static string Feature_Files_Changes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wi());

		public static string Feature_Capture_Changes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wJ());

		public static string Feature_Friends_Changes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wj());

		public static string Tools_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wK());

		public static string Tools_Settings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wk());

		public static string Tools_CurrentPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wL());

		public static string Tools_HomeDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wl());

		public static string Tools_Drop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wM());

		public static string Tools_Choose => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wm());

		public static string Tools_Formats => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wN());

		public static string Tools_Local => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wn());

		public static string Tools_PickTool => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wO());

		public static string Tools_PickToolMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wo());

		public static string Tools_Recent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wP());

		public static string Tools_Empty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wp());

		public static string Tools_Convert => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wQ());

		public static string Tools_ToPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wq());

		public static string Tools_ToPdfHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wR());

		public static string Tools_ToPdfDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wr());

		public static string Tools_PicturesToPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wS());

		public static string Tools_PicturesHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ws());

		public static string Tools_PdfToPictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wT());

		public static string Tools_PdfPicturesHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wt());

		public static string Tools_View => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wU());

		public static string Tools_ViewHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wu());

		public static string Tools_Organize => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wV());

		public static string Tools_OrganizeHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wv());

		public static string Tools_Draw => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wW());

		public static string Tools_DrawHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ww());

		public static string Tools_MergePdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wX());

		public static string Tools_MergePdfHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wx());

		public static string Tools_SplitPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wY());

		public static string Tools_SplitHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wy());

		public static string Tools_CompressPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wZ());

		public static string Tools_CompressHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.wz());

		public static string Tools_MergeReady => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XA());

		public static string Tools_MergeSaved => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xa());

		public static string Tools_ExcelMoreMissing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XB());

		public static string Tools_ExcelMoreMissingOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xb());

		public static string Tools_ExcelDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XC());

		public static string Tools_ExcelHow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xc());

		public static string Tools_ExcelKeep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XD());

		public static string Tools_ExcelKeepHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xd());

		public static string Tools_ExcelStack => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XE());

		public static string Tools_ExcelStackHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xe());

		public static string Tools_ExcelHeader => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XF());

		public static string Tools_ExcelHeaderHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xf());

		public static string Tools_ExcelAddSource => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XG());

		public static string Tools_ExcelSourceHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xg());

		public static string Tools_ExcelSource => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XH());

		public static string Tools_ExcelGetSheets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xh());

		public static string Tools_ExcelNameLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XI());

		public static string Tools_ExcelPreviewRows => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xi());

		public static string Tools_ExcelMissing => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XJ());

		public static string Tools_ExcelSavedAs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xj());

		public static string Tools_ExcelOneSheet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XK());

		public static string Tools_ExcelSheets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xk());

		public static string Tools_MergeExcel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XL());

		public static string Tools_MergeExcelHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xl());

		public static string Tools_MergeWord => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XM());

		public static string Tools_MergeWordHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xm());

		public static string Tools_WordDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XN());

		public static string Tools_PdfToWord => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xn());

		public static string Tools_PdfToWordHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XO());

		public static string Tools_PdfToWordDescription => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xo());

		public static string Tools_ToWord => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XP());

		public static string Tools_NeedsWord => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xp());

		public static string Tools_ErrorNoText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XQ());

		public static string Tools_WordBetween => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xq());

		public static string Tools_WordPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XR());

		public static string Tools_WordSection => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xr());

		public static string Tools_WordPageHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XS());

		public static string Tools_WordSectionHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xs());

		public static string Tools_WordOldFormat => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XT());

		public static string Tools_CantUse => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xt());

		public static string Tools_Coming => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XU());

		public static string Tools_Jobs => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xu());

		public static string Tools_JobsRunning => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XV());

		public static string Tools_Open => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xv());

		public static string Tools_ShowFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XW());

		public static string Tools_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xw());

		public static string Tools_Retry => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XX());

		public static string Tools_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xx());

		public static string Tools_Clear => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XY());

		public static string Tools_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xy());

		public static string Tools_Waiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.XZ());

		public static string Tools_Converting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Xz());

		public static string Tools_Done => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xA());

		public static string Tools_Failed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xa());

		public static string Tools_Percent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xB());

		public static string Tools_Ready => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xb());

		public static string Tools_Add => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xC());

		public static string Tools_OrDrop => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xc());

		public static string Tools_SaveTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xD());

		public static string Tools_NextTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xd());

		public static string Tools_ChooseFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xE());

		public static string Tools_SaveExplanation => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xe());

		public static string Tools_Sheets => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xF());

		public static string Tools_WholeWorkbook => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xf());

		public static string Tools_ActiveSheet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xG());

		public static string Tools_EverySheet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xg());

		public static string Tools_OnlyActive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xH());

		public static string Tools_FitColumns => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xh());

		public static string Tools_FitExplanation => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xI());

		public static string Tools_Slides => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xi());

		public static string Tools_AllSlides => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xJ());

		public static string Tools_OneSlidePerPage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xj());

		public static string Tools_WithNotes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xK());

		public static string Tools_HiddenSlides => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xk());

		public static string Tools_ConvertFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xL());

		public static string Tools_FileCount => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xl());

		public static string Tools_NoEngine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xM());

		public static string Tools_NoEngineDetail => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xm());

		public static string Tools_GetLibreOffice => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xN());

		public static string Tools_CheckAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xn());

		public static string Tools_RejectedPicture => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xO());

		public static string Tools_RejectedPdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xo());

		public static string Tools_RejectedOther => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xP());

		public static string Tools_OpenTool => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xp());

		public static string Tools_ErrorFileLocked => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xQ());

		public static string Tools_ErrorPasswordRequired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xq());

		public static string Tools_ErrorWrongPassword => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xR());

		public static string Tools_ErrorDamaged => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xr());

		public static string Tools_ErrorUnsupported => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xS());

		public static string Tools_PdfSizeLimit => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xs());

		public static string Tools_ErrorTimeout => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xT());

		public static string Tools_Cancelled => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xt());

		public static string Tools_FreeLegend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xU());

		public static string Tools_FreeLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xu());

		public static string Tools_FreeAt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xV());

		public static string Tools_FreeAtTomorrow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xv());

		public static string Tools_FreeInMinutes => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xW());

		public static string Tools_FreeAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xw());

		public static string Tools_FreeOffline => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xX());

		public static string Tools_TryAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xx());

		public static string Tools_NeedsConnection => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xY());

		public static string Tools_Checking => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xy());

		public static string Tools_CheckingFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xZ());

		public static string Tools_InviteTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.xz());

		public static string Tools_InviteBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YA());

		public static string Tools_Verb_pdf_to_pictures => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ya());

		public static string Tools_Verb_pdf_to_word => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YB());

		public static string Tools_Verb_organize_pdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yb());

		public static string Tools_Verb_merge_pdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YC());

		public static string Tools_Verb_split_pdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yc());

		public static string Tools_Verb_compress_pdf => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YD());

		public static string Tools_InviteNext => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yd());

		public static string Tools_InviteKept => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YE());

		public static string Tools_InviteKeptMany => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ye());

		public static string Tools_InviteKeptView => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YF());

		public static string Tools_InviteOthers => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yf());

		public static string Tools_Upgrade => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YG());

		public static string Tools_NotNow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yg());

		public static string Tools_OfflineTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YH());

		public static string Tools_OfflineBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yh());

		public static string Tools_OfflinePremium => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YI());

		public static string Tools_RunUsesFree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yi());

		public static string Tools_FreeUsed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YJ());

		public static string Tools_OrganizeFree => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yj());

		public static string Tools_FreeSpent => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YK());

		public static string Tools_PremiumLeftName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yk());

		public static string Tools_PremiumLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YL());

		public static string Tools_PremiumUsedName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yl());

		public static string Tools_PremiumOfflineName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YM());

		public static string Tools_PremiumDropName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ym());

		public static string Tools_PopupLegend => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YN());

		public static string Tools_PopupLeft => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yn());

		public static string Tools_ErrorDiskFull => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YO());

		public static string Tools_ErrorUnknown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yo());

		public static string Tools_DiskTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YP());

		public static string Tools_DiskMessage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yp());

		public static string Tools_AnotherFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YQ());

		public static string Tools_CancelRest => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yq());

		public static string Tools_ActionFailed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YR());

		public static string Tools_Working => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yr());

		public static string Tools_CancelAll => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YS());

		public static string Tools_BatchProgress => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ys());

		public static string Text_DropHeader => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YT());

		public static string Text_DropHeaderLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yt());

		public static string Text_DropHeaderUnknown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YU());

		public static string Text_Characters => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yu());

		public static string Text_Link => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YV());

		public static string Text_ShareHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yv());

		public static string Text_FriendHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YW());

		public static string Text_TooLong => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yw());

		public static string Text_TooLongDropped => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YX());

		public static string Text_PickLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yx());

		public static string Text_FriendPickLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YY());

		public static string Text_ShareCardHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yy());

		public static string Text_Ready => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.YZ());

		public static string Text_CopiedBy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Yz());

		public static string Text_DeclinedBy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yA());

		public static string Text_OfferText => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ya());

		public static string Text_OfferLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yB());

		public static string Text_OfferCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yb());

		public static string Text_FromCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yC());

		public static string Text_MetaLines => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yc());

		public static string Text_MetaOneLine => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yD());

		public static string Text_MetaLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yd());

		public static string Text_MetaCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yE());

		public static string Text_MetaFromCode => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ye());

		public static string Text_MetaExpired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yF());

		public static string Text_MoreLines => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yf());

		public static string Text_Copy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yG());

		public static string Text_Copied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yg());

		public static string Text_CopyTip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yH());

		public static string Text_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yh());

		public static string Text_Expired => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yI());

		public static string Text_ExpiredAsk => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yi());

		public static string Text_ExpiredAskSender => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yJ());

		public static string Text_OpenLink => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yj());

		public static string Text_OfferLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yK());

		public static string Text_FromLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yk());

		public static string Text_LinkLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yL());

		public static string Text_CodeLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yl());

		public static string Text_PhoneMeta => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yM());

		public static string Text_PhoneMetaOne => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ym());

		public static string Text_PhoneReceived => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yN());

		public static string Text_PhoneOfferMixed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yn());

		public static string Intro_WindowName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yO());

		public static string Intro_Slide1Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yo());

		public static string Intro_Slide1Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yP());

		public static string Intro_Slide2Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yp());

		public static string Intro_Slide2Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yQ());

		public static string Intro_Slide3Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yq());

		public static string Intro_Slide3Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yR());

		public static string Intro_Slide4Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yr());

		public static string Intro_Slide4Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yS());

		public static string Intro_Slide5Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ys());

		public static string Intro_Slide5Body => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yT());

		public static string Intro_Next => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yt());

		public static string Intro_Back => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yU());

		public static string Intro_Skip => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yu());

		public static string Intro_GetStarted => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yV());

		public static string Intro_Play => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yv());

		public static string Intro_SlideLabel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yW());

		public static string Intro_GoToSlide => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yw());

		public static string Intro_Slides => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yX());

		public static string WhatsNew_PhoneSignIn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yx());

		public static string WhatsNew_PhoneSettings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yY());

		public static string Intro_Close => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yy());

		public static string WhatsNew_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yZ());

		public static string WhatsNew_TitleSince => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.yz());

		public static string WhatsNew_Range => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZA());

		public static string WhatsNew_GotIt => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Za());

		public static string WhatsNew_SeeAll => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZB());

		public static string About_ReplayIntro => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zb());

		public static string Remote_Title => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZC());

		public static string Remote_Desc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zc());

		public static string Remote_Toggle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZD());

		public static string Remote_On => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zd());

		public static string Remote_Folders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZE());

		public static string Remote_Folders1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ze());

		public static string Remote_NoFolders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZF());

		public static string Remote_Phones => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zf());

		public static string Remote_Phones1 => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZG());

		public static string Remote_NoPhones => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zg());

		public static string Remote_MaySleep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZH());

		public static string Remote_BatterySleep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zh());

		public static string Remote_Manage => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZI());

		public static string Remote_TurnedOff => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zi());

		public static string Remote_TurnedOffDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZJ());

		public static string Remote_APhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zj());

		public static string Remote_TurnOnAgain => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZK());

		public static string Remote_SeeLog => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zk());

		public static string Remote_Reachable => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZL());

		public static string Remote_SharedFolders => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zl());

		public static string Remote_AddFolder => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZM());

		public static string Remote_Remove => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zm());

		public static string Remote_RemoveName => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZN());

		public static string Remote_NoFoldersTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zn());

		public static string Remote_NoFoldersDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZO());

		public static string Remote_ReadOnly => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zo());

		public static string Remote_WholeDrive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZP());

		public static string Remote_DriveWarn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zp());

		public static string Remote_Reaching => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZQ());

		public static string Remote_KeepAwake => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zq());

		public static string Remote_KeepAwakeDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZR());

		public static string Remote_Paused => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zr());

		public static string Remote_HintSleep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZS());

		public static string Remote_HintStandby => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zs());

		public static string Remote_HintBattery => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZT());

		public static string Remote_Pin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zt());

		public static string Remote_PinSet => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZU());

		public static string Remote_PinDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zu());

		public static string Remote_ChangePin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZV());

		public static string Remote_PhonesTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zv());

		public static string Remote_SignOutAll => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZW());

		public static string Remote_SignOutAllAsk => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zw());

		public static string Remote_SignOutAllBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZX());

		public static string Remote_Allowed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zx());

		public static string Remote_Waiting => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZY());

		public static string Remote_LastUsed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zy());

		public static string Remote_Today => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ZZ());

		public static string Remote_NoPhonesTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Zz());

		public static string Remote_NoPhonesDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zA());

		public static string Remote_Log => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.za());

		public static string Remote_LogLatest => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zB());

		public static string Remote_LogEmpty => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zb());

		public static string Remote_LogTime => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zC());

		public static string Remote_LogPhone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zc());

		public static string Remote_LogWhat => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zD());

		public static string Remote_LogOpened => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zd());

		public static string Remote_LogDownloaded => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zE());

		public static string Remote_LogWrongPin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.ze());

		public static string Remote_Yesterday => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zF());

		public static string Remote_PinStep => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zf());

		public static string Remote_PinSetTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zG());

		public static string Remote_PinNewTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zg());

		public static string Remote_PinSetDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zH());

		public static string Remote_PinChangeNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zh());

		public static string Remote_PinAgainNote => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zI());

		public static string Remote_PinAgainTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zi());

		public static string Remote_PinAgainDesc => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zJ());

		public static string Remote_PinHint => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zj());

		public static string Remote_PinSame => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zK());

		public static string Remote_PinEasy => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zk());

		public static string Remote_PinMismatch => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zL());

		public static string Remote_PinField => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zl());

		public static string Remote_Cancel => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zM());

		public static string Remote_Next => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zm());

		public static string Remote_TurnOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zN());

		public static string Remote_SavePin => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zn());

		public static string Remote_DriveTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zO());

		public static string Remote_NeverShown => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zo());

		public static string Remote_NeverSystem => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zP());

		public static string Remote_NeverAppData => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zp());

		public static string Remote_NeverHidden => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zQ());

		public static string Remote_DriveSmaller => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zq());

		public static string Remote_PickOther => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zR());

		public static string Remote_ShareDrive => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zr());

		public static string Remote_IsOn => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zS());

		public static string Remote_Ask => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zs());

		public static string Remote_AskSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zT());

		public static string Remote_Allow => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zt());

		public static string Remote_Deny => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zU());

		public static string Remote_AskFoot => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zu());

		public static string Remote_AskBar => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zV());

		public static string Remote_Away => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zv());

		public static string Remote_AllowedPill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zW());

		public static string Remote_AllowedSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zw());

		public static string Remote_DeniedPill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zX());

		public static string Remote_DeniedSub => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zx());

		public static string Remote_Missed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zY());

		public static string Remote_MissedClear => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zy());

		public static string Remote_MissedTitle => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zZ());

		public static string Remote_MissedBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.zz());

		public static string Remote_Downloading => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAA());

		public static string Remote_ZippingFor => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAa());

		public static string Remote_MoreFiles => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAB());

		public static string Remote_SentTo => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAb());

		public static string Remote_WrongPinPill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAC());

		public static string Remote_LockedPill => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAc());

		public static string Remote_LockedUntil => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAD());

		public static string Remote_OffCardBody => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAd());

		public static string Remote_Dismiss => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAE());

		public static string Remote_OpenSettings => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAe());

		public static string Island_Phone => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAF());

		public static string Island_PhoneAllowed => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAf());

		public static string Island_PhoneAnswered => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAG());

		public static string Island_PhoneDenied => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAg());

		public static string Island_Antigravity_OutsideWorkspace => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAH());

		public static string Island_Antigravity_Gitignored => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAh());

		public static string Island_Antigravity_Directory => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAI());

		public static string Island_Antigravity_File => B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAi());

		public static string A(int P_0)
		{
			if (P_0 != 1)
			{
				return A(Tools_PagesCount, P_0);
			}
			return Tools_PagesCountOne;
		}

		public static string a(int P_0)
		{
			if (P_0 != 1)
			{
				return A(Tools_PicturesPages, P_0);
			}
			return Tools_PicturesPagesOne;
		}

		public static string A(string P_0)
		{
			if (!P_0.EndsWith(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BQ(), StringComparison.Ordinal))
			{
				return B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ws() + P_0);
			}
			string account_AvatarRoyal = Account_AvatarRoyal;
			object[] array = new object[1];
			string text = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.Ws();
			int length = _5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.BQ().Length;
			array[0] = B(text + P_0.Substring(0, P_0.Length - length));
			return A(account_AvatarRoyal, array);
		}

		public static string a(string P_0)
		{
			return B(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.WT() + P_0);
		}

		public static string A(bool P_0, int P_1)
		{
			return A((!P_0) ? Friends_CountFree : ((P_1 == 1) ? Friends_CountOne : Friends_Count), P_1);
		}

		public static string A(string P_0, params object[] args)
		{
			return string.Format(CultureInfo.CurrentCulture, P_0, args);
		}

		private static string B(string P_0)
		{
			return global::a.A.m_A.GetString(P_0, Culture ?? CultureInfo.CurrentUICulture) ?? P_0;
		}
	}
	internal sealed class a(bool OnAc, bool ModernStandby, uint SleepSeconds) : IEquatable<a>
	{
		[CompilerGenerated]
		private readonly bool m_A;

		[CompilerGenerated]
		private readonly bool m_a;

		[CompilerGenerated]
		private readonly uint m_A;

		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(a);
			}
		}

		public bool OnAc
		{
			[CompilerGenerated]
			get
			{
				return this.OnAc;
			}
			[CompilerGenerated]
			init
			{
				this.OnAc = flag;
			}
		}

		public bool ModernStandby
		{
			[CompilerGenerated]
			get
			{
				return m_a;
			}
			[CompilerGenerated]
			init
			{
				m_a = flag;
			}
		}

		public uint SleepSeconds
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

		public a(bool OnAc, bool ModernStandby, uint SleepSeconds)
		{
			this.m_A = OnAc;
			m_a = ModernStandby;
			this.m_A = SleepSeconds;
			base._002Ector();
		}

		public (SleepHint Hint, int Minutes) A(bool P_0)
		{
			if (P_0)
			{
				if (!OnAc)
				{
					return (Hint: SleepHint.Battery, Minutes: 0);
				}
				return (Hint: SleepHint.None, Minutes: 0);
			}
			if (SleepSeconds == 0)
			{
				return (Hint: SleepHint.None, Minutes: 0);
			}
			int item = (int)Math.Max(1.0, Math.Round((double)SleepSeconds / 60.0));
			return (Hint: (!ModernStandby) ? SleepHint.Sleep : SleepHint.Standby, Minutes: item);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAj());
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
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAK());
			P_0.Append(OnAc.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAk());
			P_0.Append(ModernStandby.ToString());
			P_0.Append(_5BAC70DE_002DE252_002D424B_002DB2EA_002DB2381AAC5BAF.aAL());
			P_0.Append(SleepSeconds.ToString());
			return true;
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
			return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.OnAc)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(m_a)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.m_A);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as a);
		}

		[CompilerGenerated]
		public bool Equals(a? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(this.OnAc, other.OnAc) && EqualityComparer<bool>.Default.Equals(m_a, other.m_a))
				{
					return EqualityComparer<uint>.Default.Equals(this.m_A, other.m_A);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public a A()
		{
			return new a(this);
		}

		[CompilerGenerated]
		private a(a original)
		{
			this.m_A = original.m_A;
			m_a = original.m_a;
			this.m_A = original.m_A;
		}

		[CompilerGenerated]
		public void A(out bool P_0, out bool P_1, out uint P_2)
		{
			P_0 = OnAc;
			P_1 = ModernStandby;
			P_2 = SleepSeconds;
		}
	}
}
