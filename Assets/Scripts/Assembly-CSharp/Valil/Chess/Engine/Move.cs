using System.Text;

namespace Valil.Chess.Engine
{
	internal struct Move
	{
		public byte from;

		public byte to;

		public byte promote;

		public byte bits;

		public static Move Empty
		{
			get
			{
				return default(Move);
			}
		}

		public static bool operator ==(Move m1, Move m2)
		{
			return m1.from == m2.from && m1.to == m2.to && m1.promote == m2.promote;
		}

		public static bool operator !=(Move m1, Move m2)
		{
			return m1.from != m2.from || m1.to != m2.to || m1.promote != m2.promote;
		}

		public override int GetHashCode()
		{
			return GetHashCode();
		}

		public override bool Equals(object o)
		{
			return Equals(o);
		}

		public static Move ParseRegularCAN(string can)
		{
			Move result = default(Move);
			try
			{
				if (can != null && can.Length >= 4)
				{
					result.from = (byte)((56 - can[1] << 3) + can[0] - 97);
					result.to = (byte)((56 - can[3] << 3) + can[2] - 97);
				}
			}
			catch
			{
			}
			return result;
		}

		public override string ToString()
		{
			if (this == Empty)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(5);
			stringBuilder.Append((char)((from & 7) + 97));
			stringBuilder.Append((char)(56 - (from >> 3)));
			stringBuilder.Append((char)((to & 7) + 97));
			stringBuilder.Append((char)(56 - (to >> 3)));
			switch (promote)
			{
			case 4:
				stringBuilder.Append('q');
				break;
			case 3:
				stringBuilder.Append('r');
				break;
			case 2:
				stringBuilder.Append('b');
				break;
			case 1:
				stringBuilder.Append('n');
				break;
			}
			return stringBuilder.ToString();
		}
	}
}
