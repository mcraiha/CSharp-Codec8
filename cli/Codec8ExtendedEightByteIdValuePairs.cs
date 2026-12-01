using System.Text;
using System.Buffers.Binary;
using Codec8;

namespace Codec8Cli;

public sealed class Codec8ExtendedEightByteIdValuePairs
{
	private readonly List<(byte[] Id, byte[] Value)> _eightByteIdValuePairs;

	public Codec8ExtendedEightByteIdValuePairs(List<(byte[] Id, byte[] Value)> EightByteIdValuePairs)
	{
		_eightByteIdValuePairs = EightByteIdValuePairs;
	}
	
	/// <summary>
	/// For basic printing
	/// </summary>
	/// <returns>String</returns>
	public override string ToString()
	{
		StringBuilder sb = new StringBuilder();
		
		int ioCount = 1;
		foreach ((byte[] Id, byte[] Value) in _eightByteIdValuePairs)
		{
			string ordinalNumber = Common.TurnToOrdinal(ioCount);
			sb.AppendLine($"↳ {ordinalNumber} IO ID\t{Common.GetByteArrayAsSplittedHex(Id, false)}\t{BinaryPrimitives.ReadUInt16LittleEndian(Id)}");
			sb.AppendLine($"↳ {ordinalNumber} IO Value\t{Common.GetByteArrayAsSplittedHex(Value, false)}\t{BinaryPrimitives.ReadUInt64LittleEndian(Value)} / {BinaryPrimitives.ReadInt64LittleEndian(Value)}");
			ioCount++;
		}

		return sb.ToString();
	}
}