using System;
using System.Buffers.Binary;

namespace Codec8;

/// <summary>
/// Generic decode result
/// </summary>
/// <remarks>
/// Do NOT trust on order or values of these because they might change during updates
/// </remarks>
public enum GenericDecodeResult
{
	/// <summary>
	/// Decode was success as Codec8 TCP
	/// </summary>
	SuccessCodec8,

	/// <summary>
	/// Decode was success as Codec8 UDP
	/// </summary>
	SuccessCodec8Udp,

	/// <summary>
	/// Decode was success as Codec8 Extended TCP
	/// </summary>
	SuccessCodec8Extended,

	/// <summary>
	/// Decode was success as Codec8 Extended UDP
	/// </summary>
	SuccessCodec8ExtendedUdp,

	/// <summary>
	/// Decode failed, input is null or empty
	/// </summary>
	InputNullOrEmpty,

	/// <summary>
	/// Decode failed, input has non hex value(s)
	/// </summary>
	ContainsNonHexValues,

	/// <summary>
	/// Decode failed, input has odd number of hex values
	/// </summary>
	OddNumberOfHexValues,

	/// <summary>
	/// UDP packet length does not match to given data
	/// </summary>
	PacketLengthMismatch,

	/// <summary>
	/// Decode failed, wrong preamble (only for TCP decoding)
	/// </summary>
	WrongPreamble,

	/// <summary>
	/// Incorrect IMEI length
	/// </summary>
	WrongImeiLength,

	/// <summary>
	/// IMEI contains non-number characters
	/// </summary>
	ImeiContainsNonNumbers,

	/// <summary>
	/// Data Field Length is too big
	/// </summary>
	DataFieldLengthTooBig,

	/// <summary>
	/// Decode failed, incorrect codec id
	/// </summary>
	IncorrectCodecId,

	/// <summary>
	/// Decode failed, incorrect priority value
	/// </summary>
	IncorrectPriority,

	/// <summary>
	/// Decode failed, number of data values don't match
	/// </summary>
	NumberOfDataMismatch,

	/// <summary>
	/// Data field amount of bytes do not contain needed amount of data elements 
	/// </summary>
	DataFieldLengthAndNumberOfDataMismatch,

	/// <summary>
	/// Crc values don't match
	/// </summary>
	CrcMismatch,

	/// <summary>
	/// Input does not contain minimun amount of required bytes
	/// </summary>
	InputNotEnoughBytes
}

/// <summary>
/// Possible parse error
/// </summary>
/// <remarks>
/// Do NOT trust on order or values of these because they might change during updates
/// </remarks>
public enum ParseError
{
	/// <summary>
	/// Decode failed, input is null or empty
	/// </summary>
	InputNullOrEmpty,

	/// <summary>
	/// Decode failed, input has non hex value(s)
	/// </summary>
	ContainsNonHexValues,

	/// <summary>
	/// Decode failed, input has odd number of hex values
	/// </summary>
	OddNumberOfHexValues,

	/// <summary>
	/// UDP packet length does not match to given data
	/// </summary>
	PacketLengthMismatch,

	/// <summary>
	/// Decode failed, wrong preamble (only for TCP decoding)
	/// </summary>
	WrongPreamble,

	/// <summary>
	/// Incorrect IMEI length
	/// </summary>
	WrongImeiLength,

	/// <summary>
	/// IMEI contains non-number characters
	/// </summary>
	ImeiContainsNonNumbers,

	/// <summary>
	/// Data Field Length is too big
	/// </summary>
	DataFieldLengthTooBig,

	/// <summary>
	/// Decode failed, incorrect codec id
	/// </summary>
	IncorrectCodecId,

	/// <summary>
	/// Decode failed, incorrect priority value
	/// </summary>
	IncorrectPriority,

	/// <summary>
	/// Decode failed, number of data values don't match
	/// </summary>
	NumberOfDataMismatch,

	/// <summary>
	/// Data field amount of bytes do not contain needed amount of data elements 
	/// </summary>
	DataFieldLengthAndNumberOfDataMismatch,

	/// <summary>
	/// Crc values don't match
	/// </summary>
	CrcMismatch,

	/// <summary>
	/// Input does not contain minimun amount of required bytes
	/// </summary>
	InputNotEnoughBytes
}

/// <summary>
/// GPS Element
/// </summary>
public sealed class GPSElement
{
	/// <summary>
	/// Longitude as four bytes
	/// </summary>
	public readonly byte[] longitudeBytes;

	/// <summary>
	/// Latitude as four bytes
	/// </summary>
	public readonly byte[] latitudeBytes;

	/// <summary>
	/// Altitude as two bytes
	/// </summary>
	public readonly byte[] altitudeBytes;

	/// <summary>
	/// Angle as two bytes
	/// </summary>
	public readonly byte[] angleBytes;

	/// <summary>
	/// Visible satellites amount
	/// </summary>
	public readonly byte visibleSatellites;

	/// <summary>
	/// Speed as two bytes
	/// </summary>
	public readonly byte[] speedBytes;

	/// <summary>
	/// Constructor (only one)
	/// </summary>
	/// <param name="bytes">Bytes to turn into GPSElement, all bytes might not be read</param>
	public GPSElement(ReadOnlySpan<byte> bytes)
	{
		int currentIndex = 0;

		this.longitudeBytes = bytes.Slice(currentIndex, 4).ToArray();
		currentIndex += 4;

		this.latitudeBytes = bytes.Slice(currentIndex, 4).ToArray();
		currentIndex += 4;

		this.altitudeBytes = bytes.Slice(currentIndex, 2).ToArray();
		currentIndex += 2;

		this.angleBytes = bytes.Slice(currentIndex, 2).ToArray();
		currentIndex += 2;

		this.visibleSatellites = bytes[currentIndex];
		currentIndex++;

		this.speedBytes = bytes.Slice(currentIndex, 2).ToArray();
	}

	/// <summary>
	/// Is GPS data valid, only invalid value is speed == 0x0000
	/// </summary>
	/// <returns>True if it is; False otherwise</returns>
	public bool IsGPSValid()
	{
		return speedBytes[0] != 0 || speedBytes[1] != 0;
	}

	/// <summary>
	/// Get unmodified longitude
	/// </summary>
	/// <returns>Longitude as int</returns>
	public int GetLongitude()
	{
		return BinaryPrimitives.ReadInt32BigEndian(this.longitudeBytes);
	}

	private const float precisionDivider = 10_000_000;

	/// <summary>
	/// Get longitude angle
	/// </summary>
	/// <returns>Float between -180.0 ... 180.0</returns>
	public float GetLongitudeAngle()
	{
		return GetLongitude() / precisionDivider;
	}

	/// <summary>
	/// Get unmodified latitude
	/// </summary>
	/// <returns>Latitude as int</returns>
	public int GetLatitude()
	{
		return BinaryPrimitives.ReadInt32BigEndian(this.latitudeBytes);
	}

	/// <summary>
	/// Get latitude angle
	/// </summary>
	/// <returns>Float between -90.0 ... 90.0</returns>
	public float GetLatitudeAngle()
	{
		return GetLatitude() / precisionDivider;
	}

	/// <summary>
	/// Get as GeoJSON point
	/// </summary>
	/// <param name="prettyPrint">Should the position be pretty printed</param>
	/// <returns>String containing the GeoJSON point </returns>
	public string GetAsGeoJSONPoint(bool prettyPrint)
	{
		if (prettyPrint)
		{
			return $$"""
			{
				"type": "Point",
				"coordinates": [{{GetLongitudeAngle().ToString(System.Globalization.CultureInfo.InvariantCulture)}}, {{GetLatitudeAngle().ToString(System.Globalization.CultureInfo.InvariantCulture)}}]
			}
			""";
		}

		return $$"""{"type":"Point","coordinates":[{{GetLongitudeAngle().ToString(System.Globalization.CultureInfo.InvariantCulture)}},{{GetLatitudeAngle().ToString(System.Globalization.CultureInfo.InvariantCulture)}}]}""";
	}

	/// <summary>
	/// Get altitude (meters above sea level)
	/// </summary>
	/// <returns>Altitude as short</returns>
	public short GetAltitude()
	{
		return BinaryPrimitives.ReadInt16BigEndian(this.altitudeBytes);
	}

	/// <summary>
	/// Get angle
	/// </summary>
	/// <returns>Angle as ushort</returns>
	public ushort GetAngle()
	{
		return BinaryPrimitives.ReadUInt16BigEndian(this.angleBytes);
	}

	/// <summary>
	/// Get speed
	/// </summary>
	/// <returns>Speed as ushort</returns>
	public ushort GetSpeed()
	{
		return BinaryPrimitives.ReadUInt16BigEndian(this.speedBytes);
	}

	/// <summary>
	/// Get values in one string
	/// </summary>
	/// <returns>String that contains all values</returns>
	public override string ToString()
	{
		return $"Longitude: {GetLongitude()} Latitude: {GetLatitude()} Altitude: {GetAltitude()} Angle: {GetAngle()} Visible satellites: {this.visibleSatellites} Speed: {GetSpeed()}";
	}
}

#if NET11_0_OR_GREATER

/// <summary>
/// Info about parse error
/// </summary>
/// <param name="error">ParseError enum</param>
/// <param name="errorText">Possible error text</param>
public record ParseErrorInfo(ParseError error, string errorText);

/// <summary>
/// Valid parse result from Codec8 UDP message
/// </summary>
/// <param name="udpChannelHeader">UdpChannelHeader</param>
/// <param name="avlDataEncapsulated">AvlDataEncapsulated</param>
/// <param name="frame">Codec8FrameNoCRC</param>
public record Codec8Udp(UdpChannelHeader udpChannelHeader, AvlDataEncapsulated avlDataEncapsulated, Codec8FrameNoCRC frame);

/// <summary>
/// Valid parse result from Codec8 Extended UDP message
/// </summary>
/// <param name="udpChannelHeader">UdpChannelHeader</param>
/// <param name="avlDataEncapsulated">AvlDataEncapsulated</param>
/// <param name="frame">Codec8ExtendedFrameNoCRC</param>
public record Codec8ExtendedUdp(UdpChannelHeader udpChannelHeader, AvlDataEncapsulated avlDataEncapsulated, Codec8ExtendedFrameNoCRC frame);

/// <summary>
/// Generic parse result
/// </summary>
public union GenericParseResult(Codec8Frame, Codec8ExtendedFrame, Codec8Udp, Codec8ExtendedUdp, ParseErrorInfo);

#endif // NET11_0_OR_GREATER

/// <summary>
/// Generic decoder, for cases when you do not know the encoding
/// </summary>
public static class GenericDecoder
{
	#if NET11_0_OR_GREATER

	/// <summary>
	/// Try to parse Codec8Frame, Codec8ExtendedFrame, Codec8FrameNoCRC or Codec8ExtendedFrameNoCRC from given hexadecimal string
	/// </summary>
	/// <param name="hexadecimal">Hexadecimal input string, remove dashes before calling!</param>
	/// <returns>Union of GenericParseResult</returns>
	public static GenericParseResult GenericParseHexadecimalString(string hexadecimal)
	{
		// TCP ones always start with Zero bytes
		if (hexadecimal.StartsWith("00000000", StringComparison.Ordinal))
		{
			(GenericDecodeResult resultTCP, object valueOrErrorTCP) = Codec8Decoder.ParseHexadecimalString(hexadecimal);
			if (resultTCP == GenericDecodeResult.SuccessCodec8)
			{
				return (Codec8Frame)valueOrErrorTCP;
			}
			else if (resultTCP == GenericDecodeResult.IncorrectCodecId)
			{
				(resultTCP, valueOrErrorTCP) = Codec8ExtendedDecoder.ParseHexadecimalString(hexadecimal);
				if (resultTCP == GenericDecodeResult.SuccessCodec8Extended)
				{
					return (Codec8ExtendedFrame)valueOrErrorTCP;
				}
			}

			return new ParseErrorInfo(GenericDecodeResultToParseError(resultTCP), (string)valueOrErrorTCP);
		}

		// Maybe UDP?
		(GenericDecodeResult resultUDP, object valueOrErrorUDP) = Codec8UdpDecoder.ParseHexadecimalString(hexadecimal);
		if (resultUDP == GenericDecodeResult.SuccessCodec8Udp)
		{
			(UdpChannelHeader udpChannelHeader, AvlDataEncapsulated avlDataEncapsulated, Codec8FrameNoCRC frame) = ((UdpChannelHeader a, AvlDataEncapsulated b, Codec8FrameNoCRC c))valueOrErrorUDP;
			return new Codec8Udp(udpChannelHeader, avlDataEncapsulated, frame);
		}
		else if (resultUDP == GenericDecodeResult.IncorrectCodecId)
		{
			(resultUDP, valueOrErrorUDP) = Codec8ExtendedUdpDecoder.ParseHexadecimalString(hexadecimal);
			if (resultUDP == GenericDecodeResult.SuccessCodec8ExtendedUdp)
			{
				(UdpChannelHeader header, AvlDataEncapsulated avlDataEncapsulated, Codec8ExtendedFrameNoCRC frame) = ((UdpChannelHeader a, AvlDataEncapsulated b, Codec8ExtendedFrameNoCRC c))valueOrErrorUDP;
				return new Codec8ExtendedUdp(header, avlDataEncapsulated, frame);
			}
		}

		return new ParseErrorInfo(GenericDecodeResultToParseError(resultUDP), (string)valueOrErrorUDP);
	}

	private static ParseError GenericDecodeResultToParseError(GenericDecodeResult input)
	{
		int intValue = (int)input - (int)GenericDecodeResult.InputNullOrEmpty;
		return (ParseError)intValue;
	}

	#endif // NET11_0_OR_GREATER

	/// <summary>
	/// Try to parse compatible structure from given hexadecimal string
	/// </summary>
	/// <remarks>This method will be dropped when .NET 10 support ends! Use <c>GenericParseHexadecimalString</c> if you want to be future-proof</remarks>
	/// <param name="hexadecimal">Hexadecimal input string, remove dashes before calling!</param>
	/// <returns>GenericDecodeResult to indicate if parse was success, and valueOrError that contains either <c>Codec8Frame</c>, <c>Codec8ExtendedFrame</c>, <c>UdpChannelHeader</c> + <c>AvlDataEncapsulated</c> + <c>Codec8FrameNoCRC</c> tuple, <c>UdpChannelHeader</c> + <c>AvlDataEncapsulated</c> + <c>Codec8ExtendedFrameNoCRC</c> tuple or error string</returns>
	public static (GenericDecodeResult result, object valueOrError) ParseHexadecimalString(string hexadecimal)
	{
		// TCP ones always start with Zero bytes
		if (hexadecimal.StartsWith("00000000", StringComparison.Ordinal))
		{
			(GenericDecodeResult resultTCP, object valueOrErrorTCP) = Codec8Decoder.ParseHexadecimalString(hexadecimal);
			if (resultTCP == GenericDecodeResult.IncorrectCodecId)
			{
				(resultTCP, valueOrErrorTCP) = Codec8ExtendedDecoder.ParseHexadecimalString(hexadecimal);
				if (resultTCP == GenericDecodeResult.SuccessCodec8Extended)
				{
					return (resultTCP, valueOrErrorTCP);
				}
			}

			return (resultTCP, valueOrErrorTCP);
		}

		// Maybe UDP?
		(GenericDecodeResult resultUDP, object valueOrErrorUDP) = Codec8UdpDecoder.ParseHexadecimalString(hexadecimal);
		if (resultUDP == GenericDecodeResult.IncorrectCodecId)
		{
			(resultUDP, valueOrErrorUDP) = Codec8ExtendedUdpDecoder.ParseHexadecimalString(hexadecimal);
			if (resultUDP == GenericDecodeResult.SuccessCodec8ExtendedUdp)
			{
				return (resultUDP, valueOrErrorUDP);
			}
		}

		return (resultUDP, valueOrErrorUDP);
	}
}

/// <summary>
/// Tools for hex encoding / decoding
/// </summary>
public static class HexTools
{
	/// <summary>
	/// Check if string contains only hex chars
	/// </summary>
	/// <param name="hexadecimal">Hexadecimal string</param>
	/// <returns>True if it contains; False otherwise</returns>
	public static bool CheckIfHexOnly(string hexadecimal)
	{
		ReadOnlySpan<char> chars = hexadecimal;
		foreach (char c in chars)
		{
			bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
			if (!isHex)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Find first index of non hex value
	/// </summary>
	/// <param name="hexadecimal">Hexadecimal string</param>
	/// <returns>Index position, -1 in case all chars are hex chars</returns>
	public static int FindFirstNonHexPos(string hexadecimal)
	{
		ReadOnlySpan<char> chars = hexadecimal;
		int index = -1;
		for (int i = 0; i < chars.Length; i++)
		{
			char c = chars[i];
			bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
			if (!isHex)
			{
				index = i;
				break;
			}
		}

		return index;
	}
}

/// <summary>
/// Static class for calculating CRC16 as defined in https://wiki.teltonika-gps.com/view/Codec#CRC-16
/// </summary>
public static class Crc16
{
	/// <summary>
	/// Calculate Crc16 from given bytes (result is big-endian)
	/// </summary>
	/// <param name="bytes">Byte array</param>
	/// <returns>4 byte value of Crc</returns>
	public static byte[] Calculate(ReadOnlySpan<byte> bytes)
	{
		uint crc = 0;

		for (int i = 0; i < bytes.Length; i++)
		{
			crc = crc ^ bytes[i];
			int bitNumber = 0;
			
			while (bitNumber != 8)
			{
				uint carry = crc & 1;
				crc >>= 1;
				if (carry == 1)
				{
					crc = crc ^ 0xA001;
				}
				bitNumber++;
			}	
		}

		byte[] returnValue = new byte[sizeof(uint)];
		BinaryPrimitives.WriteUInt32BigEndian(returnValue, crc);
		return returnValue;
	}
}
