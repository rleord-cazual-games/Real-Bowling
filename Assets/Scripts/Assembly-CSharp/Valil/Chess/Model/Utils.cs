using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Valil.Chess.Model
{
	public static class Utils
	{
		private static long[] zobristKeys;

		private static readonly Dictionary<char, Type> pieceCharToTypeConversion;

		private static readonly Dictionary<Type, char> pieceTypeToCharConversion;

		private static readonly Dictionary<Type, char> pieceTypeToLowerCharConversion;

		private static readonly Dictionary<Type, char> pieceTypeToUpperCharConversion;

		private static readonly Dictionary<Type, int> pieceZobristIndexTable;

		static Utils()
		{
			zobristKeys = new long[789]
			{
				-1846786095L, -330837598L, 1204920864L, -777903953L, -1574916205L, 548377369L, -1349314304L, -1827077998L, 419467990L, 9623074L,
				-1831460280L, -702396241L, 575188764L, 1219435542L, -1357113601L, 471269267L, 385848300L, -7082977L, -1813241946L, -333470202L,
				530974350L, -1509519771L, 109995384L, -1905952583L, 1702410705L, 2025443718L, -1177450951L, -779732566L, -2043041139L, 967478767L,
				-1433538768L, -1913704248L, -282015657L, 818436091L, -933758069L, 1476103159L, -74713247L, -1946721950L, -144612737L, 1633844997L,
				1652491520L, 2131034191L, 83906399L, 5201887L, 1331683266L, 1608499887L, -540889247L, -1028693739L, -1352592059L, 1628784085L,
				356898154L, 1171614351L, -714436751L, 1787785717L, -1888357098L, 1911887469L, -183079563L, 376272241L, 1836413340L, 1970379906L,
				1906082507L, -1669149905L, -2100613208L, -886069177L, 799557496L, -1471711161L, 1199064891L, 2017934329L, 1195112933L, 1006233042L,
				-102378796L, -439167878L, -757826842L, -730142986L, 2061956843L, -420025512L, -152348499L, -346509956L, 1487764510L, -1384374778L,
				2082342463L, 503725830L, 104793652L, 1057371315L, 104117052L, 884161772L, -1287852976L, 1022120044L, -330273623L, 1349298678L,
				1823078003L, -1443466431L, -160218829L, 1933652887L, 1093900141L, 865561892L, -1754454793L, 1831139166L, 620191463L, -144775346L,
				1592217088L, -414318556L, 1308632215L, 2398164L, 613930118L, -1747679504L, -729354158L, -2031070659L, -263045692L, 1379779634L,
				1036268201L, -1003312839L, 849951215L, -1455820865L, 972013510L, -272644521L, -1077520596L, -967365412L, 1462557846L, 752654012L,
				-594100993L, -1765998659L, -1124090583L, -4380317L, -1121360911L, 694415746L, 1676771870L, -243130637L, -2111900683L, 519304448L,
				-202047450L, -184539456L, 2539693L, 650161574L, -1062361500L, -1381604251L, -1503369984L, 1684340966L, 1694557753L, 15088056L,
				-432424708L, 968424536L, -1191421914L, -61331893L, 1478904707L, 642483003L, 1266891628L, -2093257655L, 996952354L, 1816732395L,
				1227025202L, 585839264L, -349003737L, 849356640L, -1608032001L, 660668318L, 1627364994L, -6389024L, -1635590096L, -2099236781L,
				-533703894L, 810756690L, 1395282464L, 710025443L, 1377887183L, 551800651L, -472953922L, -817119559L, 1270790562L, -1095130423L,
				-1180513946L, -1563859260L, -916011883L, 1724159246L, -996864388L, -1794212705L, 243048371L, 2090840890L, -1615644048L, -1288015702L,
				980462098L, 1890193946L, -1441654040L, 303753277L, 451427759L, -398610629L, 1034894093L, -1355084325L, 990763962L, 232503960L,
				-608528271L, -1164414641L, -1737404494L, 1901048422L, 1337091659L, -1301918815L, 1716232459L, 1268845351L, -1593104505L, 187139969L,
				663191874L, -2021571925L, -2126337109L, 1118546746L, -1414841844L, -1422259141L, 973880064L, 205193401L, 989903106L, 12124740L,
				-1191033824L, 38019266L, 1142997513L, 549587367L, -1039554681L, 161974261L, -1484262098L, -2013974941L, -181509336L, 778250365L,
				1663597853L, 679288249L, 2099100049L, 498700672L, -1181646831L, -1853877859L, -2146329161L, 295548701L, -1648943669L, -1222784220L,
				499852490L, -886781373L, 617235225L, -901572295L, 1125726650L, 423213644L, 968510670L, -1169371444L, 1288621118L, -825475351L,
				-868292343L, 1055459790L, -385233193L, 164550614L, -824715528L, -673777525L, -688354309L, -125043824L, -1946447852L, -74443604L,
				-1877693430L, 346819247L, -1408585790L, 179290662L, -1346230703L, -1037676226L, 642858642L, 1363055108L, 1049756713L, -1845221036L,
				69817368L, 693377054L, 1410866818L, 404652567L, 511842119L, -2112403615L, 390554048L, 1197588573L, 1639996816L, -1067610057L,
				1569732516L, -1875401676L, 933508151L, -1540081673L, 876083026L, 938955467L, -145568842L, 1389082256L, -877227937L, -1232052246L,
				-1872762221L, 1609208630L, -359451058L, -1825157491L, 911117767L, 1317914421L, -1916324498L, -952799594L, 896439991L, 1855371176L,
				-1766348557L, -1213664320L, -1460420380L, -205462284L, -1058736989L, -453729501L, -190635078L, -1557939474L, 599453341L, -1158767295L,
				-291683862L, -1656624586L, 1105868414L, -365527485L, 914244465L, 2118349142L, 1131501227L, 1901505452L, 1454091390L, -1414758806L,
				-1401001433L, 2120886234L, 1780996689L, 668619175L, -632182908L, 1369932861L, -1484505753L, -2076350555L, 1030202671L, 1738878747L,
				-1523639428L, 790330424L, 461125740L, 2084072648L, 946653422L, 1825107554L, -923901263L, -295521946L, 1655793234L, -1318694327L,
				1716668833L, 1380557308L, 1235352831L, -1577255140L, -50389833L, -14895270L, 481778227L, -1218825452L, 1513297099L, 857000795L,
				348871471L, -883216528L, 1529835751L, 795928566L, 1894249991L, -403306716L, -167304122L, 119817782L, 608581349L, 1178002806L,
				921007643L, -445244649L, 1981486857L, 454494515L, 386478980L, 154371278L, 864341722L, -2066818343L, -824518239L, -623271611L,
				-643742289L, -1589268624L, 1169125458L, -1351593265L, 1884475214L, 1389317828L, -816921476L, 1321499814L, -998463833L, 2091296569L,
				-1498990225L, -1489408235L, 963581263L, 1863667667L, 357553116L, 1339284571L, -740533352L, -597977036L, 1536701658L, -1741366722L,
				886718064L, -633442295L, 1047529887L, 1879678924L, 161467475L, -1613999294L, -866958621L, 1396892537L, 1122204076L, -478565298L,
				2041335414L, -1404143977L, 1316394911L, 1989648198L, -1751169516L, -1622797229L, 1175737287L, 341034838L, 1405572853L, -950602254L,
				1458958906L, -168674566L, -231015921L, 989466435L, -99663071L, 256057674L, 1126255353L, 558561564L, 1257839815L, -115554350L,
				482857609L, -942503595L, -762751518L, -1990860264L, 1440880764L, -501711765L, 410807095L, 2087401361L, 1798803851L, 932285293L,
				-1853133369L, -1955739715L, 1841806833L, -943853270L, -1108268374L, -248862118L, 715807322L, -1436919201L, 1515872143L, 1516212218L,
				1603271192L, -1879435169L, -99065890L, 408935987L, 1608397701L, -567048720L, 864415930L, -2047821293L, -256240646L, -1173095847L,
				335173951L, -94814363L, 1497326870L, 1063589397L, 1695946190L, 370527859L, 365851641L, -831260367L, 1945710928L, -114208738L,
				827334195L, 1344156451L, 506667947L, 857975707L, 598449120L, -1415847800L, -1679783934L, -527957333L, -2013091043L, 44768616L,
				-1424136109L, 493376391L, 1750304703L, 1401405227L, -2017514653L, -1087675451L, 727958794L, 1673857540L, -989199277L, 168055758L,
				72601091L, 1406010116L, -838662948L, 50650331L, 81582934L, -589605173L, -615068886L, 1456155333L, -886389280L, 717611142L,
				-975141157L, -528032999L, -2032461384L, -619071340L, 431527150L, -1198199068L, -1796283167L, -286989887L, -454966951L, -507422243L,
				-1051075179L, 1507693949L, -577405608L, -1786947407L, 2102964679L, 1488045853L, -1312350780L, -954350392L, 499435770L, -993461733L,
				-923133142L, -98883018L, 455751287L, 708212577L, 913793383L, 2002872172L, 1634168061L, 1735196137L, 1828579660L, -35042061L,
				-380833016L, 1290995791L, -217559146L, 139433638L, 1335273213L, -1767441062L, -1493345644L, -44395509L, 1519651641L, -1811203589L,
				188349367L, 972797911L, -71837788L, -1210604430L, -677088650L, -1536002441L, 1920366509L, 1987554595L, 2007835562L, -1390171576L,
				598362121L, -1438119596L, 1208571047L, 156542910L, 1420279544L, -1480656893L, -1091042408L, -133982117L, 60316499L, -1738845420L,
				1532171366L, 1393845970L, 342282776L, 1725044962L, -770121007L, 417518013L, -489570932L, -776106772L, -1114837992L, -1930684363L,
				-333957791L, 406151664L, 895611031L, 1643157486L, -258478395L, -1745959609L, -289061079L, -985191985L, 1193922474L, 701475387L,
				-810927324L, -1438964590L, 992252653L, 613608888L, -1829914408L, -306653062L, -1193772303L, -663031390L, 2062656252L, -240976689L,
				-1560490093L, -53505275L, -812448444L, -1828371408L, 88355048L, 1144055856L, 820523255L, -399443969L, 821559281L, -134221462L,
				-955654L, -244647338L, 1794791046L, -94992804L, 1451646026L, -2040772056L, 1548363799L, 1244141481L, 672639445L, 397006132L,
				-1445645302L, -718009791L, 873087397L, 172074494L, 1101397565L, -1510064656L, -29495119L, 1039184132L, -256834452L, -1325110230L,
				74197724L, 1814748374L, 719115840L, -589938504L, -700401636L, 1085807678L, -1206108469L, 473877321L, 1053509920L, -884400069L,
				1226849239L, 540792755L, 1003992021L, -676080237L, -1277848722L, -711758272L, -1821491072L, 1849721023L, 1082179365L, -2134956590L,
				-1088040448L, 634519610L, -771736964L, 3833070L, 981265959L, 2095982485L, -299395696L, 664113241L, -1785702040L, -1873188661L,
				1500039975L, 1758144409L, -886597274L, 664364793L, -1721304599L, 1727654258L, -102141217L, -378347738L, 1927226916L, -551148520L,
				639899663L, 605556640L, 403677186L, 262144767L, -1610416265L, 50296705L, -8945340L, 2004960479L, -2126192876L, 1155470465L,
				-552304159L, 344056275L, -2115906563L, -506200696L, -738359287L, -41416243L, -2012623396L, 164486148L, -841218828L, -603655008L,
				83140609L, -190840531L, -1610535658L, 19732167L, 756467597L, 382176557L, -947049014L, -1926378878L, 768246471L, -897399028L,
				-2100884344L, -955479948L, 210269431L, -2005600456L, 1962358994L, -147270991L, 953332206L, -760091074L, -1309786548L, -297906957L,
				1045230444L, 1291021417L, -210998797L, 1818882826L, 1777535585L, -217423387L, 174187787L, 1642400618L, -452236702L, 191521509L,
				1784866168L, 1659205682L, -445107511L, 2016594212L, 852042909L, -920347373L, 614273842L, -1659686348L, 322057242L, 842275329L,
				874119607L, 436320239L, 28831729L, -1209011829L, -269382897L, -242544770L, -1961918864L, 259944622L, 2121313813L, 1890456891L,
				-1374340329L, 356194113L, 991379934L, 390192755L, 1105097702L, -562829729L, 1944477555L, -429952213L, 1601383394L, 1932255984L,
				736292965L, -487561929L, -261802201L, 1698113299L, 925307659L, 655559609L, 319535497L, 196708668L, -1182188458L, -1992534392L,
				1012303938L, 1451770446L, -2008920467L, 1112436101L, 1315800508L, 1837481064L, -2051249955L, -1133978232L, 1759348843L, -578262055L,
				-2006197848L, 1809426605L, -643256911L, -1465011806L, -1380867426L, -1314742628L, -1566663593L, -1633921271L, -1672017445L, 1460263893L,
				165401952L, -606773238L, -715126079L, 1611317759L, 180486011L, -1040221270L, -8672574L, 2074788601L, -1430062730L, -1023838510L,
				-109653468L, 1993483427L, -769350694L, 614718191L, -1545933012L, -621859662L, -282283323L, 749913452L, -1295684460L, -982739954L,
				1821642494L, -1810956674L, 251559471L, -25284796L, 2117026932L, 793015511L, 1148508094L, 1960296086L, -675375397L, -1097409633L,
				-1763991610L, -610286023L, -1614399106L, -969310630L, 964581922L, 2119836358L, 1512228354L, 583402009L, -972940984L
			};
			char[] array = new char[12]
			{
				'R', 'Q', 'P', 'N', 'K', 'B', 'r', 'q', 'p', 'n',
				'k', 'b'
			};
			Type[] array2 = new Type[12]
			{
				typeof(WhiteRook),
				typeof(WhiteQueen),
				typeof(WhitePawn),
				typeof(WhiteKnight),
				typeof(WhiteKing),
				typeof(WhiteBishop),
				typeof(BlackRook),
				typeof(BlackQueen),
				typeof(BlackPawn),
				typeof(BlackKnight),
				typeof(BlackKing),
				typeof(BlackBishop)
			};
			pieceCharToTypeConversion = new Dictionary<char, Type>(12);
			pieceTypeToCharConversion = new Dictionary<Type, char>(12);
			pieceTypeToLowerCharConversion = new Dictionary<Type, char>(12);
			pieceTypeToUpperCharConversion = new Dictionary<Type, char>(12);
			pieceZobristIndexTable = new Dictionary<Type, int>(12);
			for (int i = 0; i < 12; i++)
			{
				pieceCharToTypeConversion.Add(array[i], array2[i]);
				pieceTypeToCharConversion.Add(array2[i], array[i]);
				pieceTypeToLowerCharConversion.Add(array2[i], char.ToLower(array[i]));
				pieceTypeToUpperCharConversion.Add(array2[i], char.ToUpper(array[i]));
				pieceZobristIndexTable.Add(array2[i], 64 * i);
			}
		}

		private static Piece GetPieceFromChar(char pieceChar)
		{
			return (!pieceCharToTypeConversion.ContainsKey(pieceChar)) ? null : (pieceCharToTypeConversion[pieceChar].GetConstructor(Type.EmptyTypes).Invoke(null) as Piece);
		}

		private static Type GetPromotionType(bool whiteTurn, char type)
		{
			return pieceCharToTypeConversion[(!whiteTurn) ? char.ToLower(type) : char.ToUpper(type)];
		}

		public static string GetFEN(Board board)
		{
			if (board == null)
			{
				throw new ArgumentNullException("board", "Resources.NullBoardMsg");
			}
			StringBuilder stringBuilder = new StringBuilder(80);
			int num = 0;
			for (int i = 0; i < 64; i++)
			{
				if (i % 8 == 0 && i > 0)
				{
					if (num != 0)
					{
						stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
						num = 0;
					}
					stringBuilder.Append('/');
				}
				if (board[i] != null)
				{
					if (num != 0)
					{
						stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
						num = 0;
					}
					stringBuilder.Append(pieceTypeToCharConversion[board[i].GetType()]);
				}
				else
				{
					num++;
				}
			}
			if (num != 0)
			{
				stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
			}
			stringBuilder.Append(' ').Append((!board.Status.WhiteTurn) ? 'b' : 'w');
			if (board.Status.WhiteCouldCastleLong || board.Status.WhiteCouldCastleShort || board.Status.BlackCouldCastleLong || board.Status.BlackCouldCastleShort)
			{
				stringBuilder.Append(' ');
				if (board.Status.WhiteCouldCastleShort)
				{
					stringBuilder.Append('K');
				}
				if (board.Status.WhiteCouldCastleLong)
				{
					stringBuilder.Append('Q');
				}
				if (board.Status.BlackCouldCastleShort)
				{
					stringBuilder.Append('k');
				}
				if (board.Status.BlackCouldCastleLong)
				{
					stringBuilder.Append('q');
				}
			}
			else
			{
				stringBuilder.Append(' ').Append('-');
			}
			stringBuilder.Append(' ').Append((!board.Status.EnPassantTarget.HasValue) ? "-" : GetNotation(board.Status.EnPassantTarget.Value));
			stringBuilder.Append(' ').Append(board.Status.Ply.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(' ').Append(board.Status.Moves.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		public static Board GetFENBoard(string fen)
		{
			try
			{
				if (fen == null)
				{
					throw new ArgumentNullException("fen", "Resources.NullFENMsg");
				}
				Piece[] array = new Piece[64];
				BoardStatus status = default(BoardStatus);
				int i = 0;
				int num = 0;
				for (; fen[i] != ' '; i++)
				{
					Piece pieceFromChar = GetPieceFromChar(fen[i]);
					if (pieceFromChar != null)
					{
						array[num++] = pieceFromChar;
					}
					else if (fen[i] >= '1' && fen[i] <= '8')
					{
						num += fen[i] - 48;
					}
					else if (fen[i] != '/')
					{
						throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
					}
				}
				i++;
				if (fen[i] == 'w')
				{
					status.WhiteTurn = true;
				}
				else
				{
					if (fen[i] != 'b')
					{
						throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
					}
					status.BlackTurn = true;
				}
				i += 2;
				if (fen[i] == '-')
				{
					i++;
				}
				else
				{
					do
					{
						switch (fen[i])
						{
						case 'K':
							status.WhiteCouldCastleShort = true;
							break;
						case 'Q':
							status.WhiteCouldCastleLong = true;
							break;
						case 'k':
							status.BlackCouldCastleShort = true;
							break;
						case 'q':
							status.BlackCouldCastleLong = true;
							break;
						default:
							throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
						}
					}
					while (fen[++i] != ' ');
				}
				i++;
				if (fen[i] == '-')
				{
					status.EnPassantTarget = null;
					i++;
				}
				else
				{
					if (fen[i] < 'a' || fen[i] > 'h' || fen[i + 1] < '1' || fen[i + 1] > '8')
					{
						throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
					}
					status.EnPassantTarget = GetPosition(fen[i], fen[i + 1]);
					i += 2;
				}
				i++;
				try
				{
					status.Ply = int.Parse(fen.Substring(i, fen.IndexOf(' ', i) - i), CultureInfo.InvariantCulture);
				}
				catch
				{
					throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
				}
				i = fen.IndexOf(' ', i) + 1;
				try
				{
					status.Moves = int.Parse(fen.Substring(i), CultureInfo.InvariantCulture);
				}
				catch
				{
					throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
				}
				Board board = new Board(array, status);
				VerifyState(board);
				return board;
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException("Resources.IllegalFENFormatMsg", "fen");
			}
		}

		public static void VerifyState(Board board)
		{
			if (board == null)
			{
				throw new ArgumentNullException("board", "Resources.NullBoardMsg");
			}
			Dictionary<Type, int> dictionary = new Dictionary<Type, int>(12);
			foreach (Type key in pieceZobristIndexTable.Keys)
			{
				dictionary[key] = 0;
			}
			for (int i = 0; i < 64; i++)
			{
				if (board[i] != null)
				{
					Type type = board[i].GetType();
					dictionary[type]++;
					if (type == typeof(WhitePawn) && GetRankNotation(i) == '1')
					{
						throw new ArgumentException("Resources.WhitePawnRank1Msg", "board");
					}
					if (type == typeof(BlackPawn) && GetRankNotation(i) == '8')
					{
						throw new ArgumentException("Resources.BlackPawnRank8Msg", "board");
					}
				}
			}
			if (dictionary[typeof(WhitePawn)] + Math.Max(dictionary[typeof(WhiteQueen)] - 1, 0) + Math.Max(dictionary[typeof(WhiteRook)] - 2, 0) + Math.Max(dictionary[typeof(WhiteBishop)] - 2, 0) + Math.Max(dictionary[typeof(WhiteKnight)] - 2, 0) > 8)
			{
				throw new ArgumentException("Resources.TooManyWhitePiecesMsg", "board");
			}
			if (dictionary[typeof(BlackPawn)] + Math.Max(dictionary[typeof(BlackQueen)] - 1, 0) + Math.Max(dictionary[typeof(BlackRook)] - 2, 0) + Math.Max(dictionary[typeof(BlackBishop)] - 2, 0) + Math.Max(dictionary[typeof(BlackKnight)] - 2, 0) > 8)
			{
				throw new ArgumentException("Resources.TooManyBlackPiecesMsg", "board");
			}
			if (dictionary[typeof(WhiteKing)] > 1)
			{
				throw new ArgumentException("Resources.MoreThanOneWhiteKingMsg", "board");
			}
			if (dictionary[typeof(WhiteKing)] < 1)
			{
				throw new ArgumentException("Resources.NoWhiteKingMsg", "board");
			}
			if (dictionary[typeof(BlackKing)] > 1)
			{
				throw new ArgumentException("Resources.MoreThanOneBlackKingMsg", "board");
			}
			if (dictionary[typeof(BlackKing)] < 1)
			{
				throw new ArgumentException("Resources.NoBlackKingMsg", "board");
			}
			if (board.Status.WhiteCouldCastleShort && (!(board[60] is WhiteKing) || !(board[63] is WhiteRook)))
			{
				throw new ArgumentException("Resources.IllegalWhiteKingShortCastlingMsg", "board");
			}
			if (board.Status.WhiteCouldCastleLong && (!(board[60] is WhiteKing) || !(board[56] is WhiteRook)))
			{
				throw new ArgumentException("Resources.IllegalWhiteKingLongCastlingMsg", "board");
			}
			if (board.Status.BlackCouldCastleShort && (!(board[4] is BlackKing) || !(board[7] is BlackRook)))
			{
				throw new ArgumentException("Resources.IllegalBlackKingShortCastlingMsg", "board");
			}
			if (board.Status.BlackCouldCastleLong && (!(board[4] is BlackKing) || !(board[0] is BlackRook)))
			{
				throw new ArgumentException("Resources.IllegalBlackKingLongCastlingMsg", "board");
			}
			if (board.Status.EnPassantTarget.HasValue && (Board.Rank(board.Status.EnPassantTarget.Value) != 5 || !board.Status.BlackTurn || !(board[board.Status.EnPassantTarget.Value - 8] is WhitePawn) || board[board.Status.EnPassantTarget.Value] != null || board[board.Status.EnPassantTarget.Value + 8] != null) && (Board.Rank(board.Status.EnPassantTarget.Value) != 2 || !board.Status.WhiteTurn || !(board[board.Status.EnPassantTarget.Value + 8] is BlackPawn) || board[board.Status.EnPassantTarget.Value] != null || board[board.Status.EnPassantTarget.Value - 8] != null))
			{
				throw new ArgumentException("Resources.IllegalEPTargetMsg", "board");
			}
			if (board.Status.Ply < 0)
			{
				throw new ArgumentException("Resources.NonNegativePlyMsg", "board");
			}
			if (board.Status.Moves < 1)
			{
				throw new ArgumentException("Resources.PositiveMoveNoMsg", "board");
			}
			if ((board.Status.WhiteTurn && board.BlackKingInCheck()) || (board.Status.BlackTurn && board.WhiteKingInCheck()))
			{
				throw new ArgumentException("Resources.NoSideNotToMoveCheckMsg", "board");
			}
		}

		public static int GetHash(Board board)
		{
			if (board == null)
			{
				throw new ArgumentNullException("board", "Resources.NullBoardMsg");
			}
			long num = 0L;
			for (int i = 0; i < 64; i++)
			{
				if (board[i] != null)
				{
					num ^= zobristKeys[pieceZobristIndexTable[board[i].GetType()] + i];
				}
			}
			if (board.Status.WhiteTurn)
			{
				num ^= zobristKeys[768];
			}
			if (board.Status.WhiteCouldCastleLong)
			{
				num ^= zobristKeys[769];
			}
			if (board.Status.WhiteCouldCastleShort)
			{
				num ^= zobristKeys[770];
			}
			if (board.Status.BlackCouldCastleLong)
			{
				num ^= zobristKeys[771];
			}
			if (board.Status.BlackCouldCastleShort)
			{
				num ^= zobristKeys[772];
			}
			if (board.Status.EnPassantTarget.HasValue)
			{
				if (Board.Rank(board.Status.EnPassantTarget.Value) == 2)
				{
					num ^= zobristKeys[773 + Board.File(board.Status.EnPassantTarget.Value)];
				}
				else if (Board.Rank(board.Status.EnPassantTarget.Value) == 5)
				{
					num ^= zobristKeys[781 + Board.File(board.Status.EnPassantTarget.Value)];
				}
			}
			return (int)((num & 0xFFFFFFFFu) ^ (num >> 32));
		}

		public static string GetCAN(Move move)
		{
			if (move == null)
			{
				throw new ArgumentNullException("move", "Resources.NullMoveMsg");
			}
			StringBuilder stringBuilder = new StringBuilder(5);
			stringBuilder.Append(GetNotation(move.From));
			stringBuilder.Append(GetNotation(move.To));
			if (move is PromotionMove)
			{
				stringBuilder.Append(pieceTypeToLowerCharConversion[(move as PromotionMove).PromotionType]);
			}
			return stringBuilder.ToString();
		}

		public static Move GetCANMove(Game game, string can)
		{
			if (game == null)
			{
				throw new ArgumentNullException("game", "Resources.NullGameMsg");
			}
			if (can == null)
			{
				throw new ArgumentNullException("can", "Resources.NullCANMsg");
			}
			if (can.Length < 4 || can[0] < 'a' || can[0] > 'h' || can[1] < '1' || can[1] > '8' || can[2] < 'a' || can[2] > 'h' || can[3] < '1' || can[3] > '8')
			{
				throw new ArgumentException("Resources.IllegalCANFormatMsg", "can");
			}
			int position = GetPosition(can[0], can[1]);
			int position2 = GetPosition(can[2], can[3]);
			Type promotionType = ((can.Length <= 4) ? null : GetPromotionType(game.CurrentBoard.Status.WhiteTurn, can[4]));
			Move move = game.GetMove(position, position2, promotionType);
			if (move == null || (move is PromotionMove && (move as PromotionMove).PromotionType == null))
			{
				throw new ArgumentException("Resources.IllegalCANMoveMsg", "can");
			}
			return move;
		}

		public static string GetSANIndex(Game game)
		{
			if (game == null)
			{
				throw new ArgumentNullException("game", "Resources.NullGameMsg");
			}
			StringBuilder stringBuilder = new StringBuilder(5);
			stringBuilder.Append(game.CurrentBoard.Status.Moves.ToString(CultureInfo.InvariantCulture));
			if (game.CurrentBoard.Status.WhiteTurn)
			{
				stringBuilder.Append('.');
			}
			else
			{
				stringBuilder.Append("...");
			}
			return stringBuilder.ToString();
		}

		public static string GetSANEnd(Game game, Move move)
		{
			if (game == null)
			{
				throw new ArgumentNullException("game", "Resources.NullGameMsg");
			}
			if (move == null)
			{
				throw new ArgumentNullException("move", "Resources.NullMoveMsg");
			}
			StringBuilder stringBuilder = new StringBuilder(3);
			if (move is PromotionMove)
			{
				stringBuilder.Append('=').Append(pieceTypeToUpperCharConversion[(move as PromotionMove).PromotionType]);
			}
			if (game.Status == GameStatus.Check)
			{
				stringBuilder.Append('+');
			}
			else if (game.Status == GameStatus.Checkmate)
			{
				stringBuilder.Append('#');
			}
			return stringBuilder.ToString();
		}

		public static string GetSANBegin(Game game, Move move)
		{
			if (game == null)
			{
				throw new ArgumentNullException("game", "Resources.NullGameMsg");
			}
			if (move == null)
			{
				throw new ArgumentNullException("move", "Resources.NullMoveMsg");
			}
			StringBuilder stringBuilder = new StringBuilder(6);
			if (move is CastlingMove)
			{
				if (move.To == 62 || move.To == 6)
				{
					stringBuilder.Append("O-O");
				}
				else if (move.To == 58 || move.To == 2)
				{
					stringBuilder.Append("O-O-O");
				}
			}
			else
			{
				char c = pieceTypeToUpperCharConversion[game.CurrentBoard[move.From].GetType()];
				if (c == 'P')
				{
					if (move.HasCapture)
					{
						stringBuilder.Append(GetFileNotation(move.From));
					}
				}
				else
				{
					stringBuilder.Append(c);
					List<int> list = new List<int>(5);
					foreach (Move possibleMove in game.PossibleMoves)
					{
						if (possibleMove.To == move.To && possibleMove.From != move.From && game.CurrentBoard[possibleMove.From].ToString() == game.CurrentBoard[move.From].ToString())
						{
							list.Add(possibleMove.From);
						}
					}
					if (list.Count > 0)
					{
						bool flag = true;
						foreach (int item in list)
						{
							if (Board.File(move.From) == Board.File(item))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							stringBuilder.Append(GetFileNotation(move.From));
						}
						else
						{
							bool flag2 = true;
							foreach (int item2 in list)
							{
								if (Board.Rank(move.From) == Board.Rank(item2))
								{
									flag2 = false;
									break;
								}
							}
							if (flag2)
							{
								stringBuilder.Append(GetRankNotation(move.From));
							}
							else
							{
								stringBuilder.Append(GetNotation(move.From));
							}
						}
					}
				}
				if (move.HasCapture)
				{
					stringBuilder.Append('x');
				}
				stringBuilder.Append(GetNotation(move.To));
			}
			return stringBuilder.ToString();
		}

		public static Move GetSANMove(Game game, string san)
		{
			if (game == null)
			{
				throw new ArgumentNullException("game", "Resources.NullGameMsg");
			}
			if (san == null)
			{
				throw new ArgumentNullException("san", "Resources.NullSANMsg");
			}
			Move move = null;
			if (san == "O-O")
			{
				foreach (Move possibleMove in game.PossibleMoves)
				{
					if (possibleMove is CastlingMove && (possibleMove.To == 62 || possibleMove.To == 6))
					{
						move = possibleMove;
						break;
					}
				}
			}
			else if (san == "O-O-O")
			{
				foreach (Move possibleMove2 in game.PossibleMoves)
				{
					if (possibleMove2 is CastlingMove && (possibleMove2.To == 58 || possibleMove2.To == 2))
					{
						move = possibleMove2;
						break;
					}
				}
			}
			else
			{
				int num = san.Length - 1;
				if (num > -1 && (san[num] == '+' || san[num] == '#'))
				{
					num--;
				}
				if (num < 1)
				{
					throw new ArgumentException("Resources.IllegalSANFormatMsg", "san");
				}
				char type = '\0';
				if (san[num - 1] == '=')
				{
					type = san[num];
					num -= 2;
				}
				if (num < 1 || san[num - 1] < 'a' || san[num - 1] > 'h' || san[num] < '1' || san[num] > '8')
				{
					throw new ArgumentException("Resources.IllegalSANFormatMsg", "san");
				}
				int position = GetPosition(san[num - 1], san[num]);
				num -= 2;
				if (num > -1 && san[num] == 'x')
				{
					num--;
				}
				int? num2 = null;
				if (num > -1 && san[num] >= '1' && san[num] <= '8')
				{
					num2 = GetRank(san[num]);
					num--;
				}
				int? num3 = null;
				if (num > -1 && san[num] >= 'a' && san[num] <= 'h')
				{
					num3 = GetFile(san[num]);
					num--;
				}
				char c = 'P';
				if (num > -1)
				{
					c = san[num];
					num--;
				}
				foreach (Move possibleMove3 in game.PossibleMoves)
				{
					if (possibleMove3.To == position && (!num3.HasValue || (num3.HasValue && Board.File(possibleMove3.From) == num3.Value)) && (!num2.HasValue || (num2.HasValue && Board.Rank(possibleMove3.From) == num2.Value)) && pieceTypeToUpperCharConversion[game.CurrentBoard[possibleMove3.From].GetType()] == c)
					{
						move = possibleMove3;
						break;
					}
				}
				if (move is PromotionMove)
				{
					(move as PromotionMove).PromotionType = GetPromotionType(game.CurrentBoard.Status.WhiteTurn, type);
				}
			}
			if (move != null)
			{
				return move;
			}
			throw new ArgumentException("Resources.IllegalSANMoveMsg", "san");
		}

		public static int GetPosition(char f, char r)
		{
			if (f < 'a' || f > 'h' || r < '1' || r > '8')
			{
				return -1;
			}
			return Board.Position(56 - r, f - 97);
		}

		public static string GetNotation(int position)
		{
			if (position < 0 || position > 63)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(2);
			stringBuilder.Append((char)(Board.File(position) + 97));
			stringBuilder.Append((char)(56 - Board.Rank(position)));
			return stringBuilder.ToString();
		}

		private static int GetFile(char c)
		{
			return c - 97;
		}

		private static char GetFileNotation(int position)
		{
			return (char)(Board.File(position) + 97);
		}

		private static int GetRank(char c)
		{
			return 56 - c;
		}

		private static char GetRankNotation(int position)
		{
			return (char)(56 - Board.Rank(position));
		}
	}
}
