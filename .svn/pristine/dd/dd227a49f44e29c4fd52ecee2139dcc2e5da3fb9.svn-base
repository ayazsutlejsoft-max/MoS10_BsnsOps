
namespace NTPS5.BsnsOps.Model.HHUEvents
{
	public class ByteHelpers
	{
		private const int ETX = 3;
		private const int ESC = 27;

		public static int byteArrayToInt(sbyte[] b)
		{
			if (b.Length == 4)
			{
				return (b[3] & 0xFF) + ((b[2] & 0xFF) << 8) + ((b[1] & 0xFF) << 16) + ((b[0] & 0xFF) << 24);
			}
			else if (b.Length == 3)
			{
				return (b[2] & 0xFF) + ((b[1] & 0xFF) << 8) + ((b[0] & 0xFF) << 16);
			}
			else if (b.Length == 2)
			{
				return ((b[1] & 0xFF)) + ((b[0] & 0xFF) << 8);
			}
			else
			{
				return b[0] & 0xFF;
			}
		}

		//public static int byteArrayToShort(sbyte[] b)
		//{
		//	return ((b[1] & 0xFF)) + ((b[0] & 0xFF) << 8);
		//}

		//public static int byteToUnsignedInt(sbyte b)
		//{
		//	return b & 0xFF;
		//}

		public static void WriteBytes(int value, sbyte[] buffer, int offset, int length, bool littleEndian)
		{
			int temp = value;
			for (int i = 0; i < length; i++)
			{
				buffer[offset + (littleEndian ? i : (length - i - 1))] = unchecked((sbyte)(temp & 0xFF));
				temp >>= 8;
			}
		}

		//public static bool IsControlChar(sbyte c)
		//{
		//	//return (c == (byte)ControlChars.STX) || (c == (byte)ControlChars.ETX) || (c == (byte)ControlChars.ESC);
		//	return (c == (sbyte)ETX) || (c == (sbyte)ESC);
		//}

		//public static int EscapeData(sbyte[] buffer, int offset, int length, sbyte[] dest, int destOffset)
		//{
		//	int p = destOffset;
		//	for (int i = offset; i < offset + length; i++)
		//	{
		//		if (IsControlChar(buffer[i]))
		//		{
		//			dest[p++] = (sbyte)ESC;
		//		}
		//		dest[p++] = buffer[i];
		//	}
		//	return p - destOffset;
		//}

		//public static int GetEscapedSize(sbyte[] buffer)
		//{
		//	return GetEscapedSize(buffer, 0, buffer.Length);
		//}

		//public static int GetEscapedSize(sbyte[] buffer, int offset, int length)
		//{
		//	int needed = 0;
		//	for (int i = offset; i < offset + length; i++)
		//	{
		//		if (IsControlChar(buffer[i]))
		//		{
		//			needed++;
		//		}
		//		needed++;
		//	}
		//	return needed;
		//}

		public static sbyte[] copyBuffer(sbyte[] src, int offset, int length)
		{
			sbyte[] dest = new sbyte[length];
			for (int i = 0; i < length; i++)
			{
				dest[i] = src[offset + i];
			}

			return dest;
		}

		//public static void copyBuffer(sbyte[] src, sbyte[] dest, int offset, int length)
		//{
		//	for (int i = 0;i < length;i++)
		//	{
		//		dest[offset + i] = src[i];
		//	}
		//}

		//public static int GetUnEscapedSize(sbyte[] buffer)
		//{
		//	int size = 0;
		//	sbyte lastByte = 0;
		//	for (int i = 0;i < buffer.Length;i++)
		//	{
		//		sbyte b = buffer[i];
		//		if (b != ESC || (b == ESC && lastByte == ESC))
		//		{
		//			size++;
		//		}
		//		lastByte = b;
		//	}

		//	return size;
		//}

		//public static int UnEscapeData(sbyte[] src, sbyte[] dest)
		//{
		//	int offset = 0;
		//	sbyte lastByte = 0;
		//	for (int i = 0;i < src.Length;i++)
		//	{
		//		sbyte b = src[i];
		//		if (b != ESC || (b == ESC && lastByte == ESC))
		//		{
		//			dest[offset++] = b;
		//		}
		//		lastByte = b;
		//	}

		//	return offset;

		//}

		//public static sbyte[] ReverseBytes(sbyte[] buffer)
		//{
		//	sbyte[] reversed = new sbyte[buffer.Length];
		//	for (int i = 0;i < buffer.Length;i++)
		//	{
		//		reversed[i] = buffer[buffer.Length - i - 1];
		//	}
		//	return reversed;
		//}

		//public static string ToBinHex(sbyte[] data, int offset, int length, string separator)
		//{
		//	StringBuilder sb = new StringBuilder();
		//	for (int i = 0; i < length; i++)
		//	{
		//		if (i > 0)
		//		{
		//			sb.Append(separator);
		//		}
		//		sbyte b = data[i + offset];
		//		string s = string.Format("{0:X2}",b);
		//		sb.Append(s);
		//	}
		//	return sb.ToString();
		//}

		//public static string ToBinHex(sbyte[] data, int offset, int length)
		//{
		//	return ToBinHex(data, offset, length, "");
		//}

		//public static string ToBinHex(sbyte[] data, string separator)
		//{
		//	return ToBinHex(data, 0, data.Length, separator);
		//}

		//public static string ToBinHex(sbyte[] data)
		//{
		//	return ToBinHex(data, 0, data.Length, "");
		//}

		//public static string FormatBytes(sbyte[] data)
		//{
		//	StringBuilder sb = new StringBuilder();
		//	for (int i = 0;i < data.Length;i++)
		//	{
		//		sbyte b = data[i];
		//		if (i > 0)
		//		{
		//			sb.Append(",");
		//		}
		//		sb.Append(b);
		//	}

		//	return sb.ToString();
		//}
	}

}