using System;
using System.Globalization;
using UnityEngine;

namespace Valil.Chess.Engine
{
	public sealed class ChessEngine
	{
		private const int DOUBLED_PAWN_PENALTY = 10;

		private const int ISOLATED_PAWN_PENALTY = 20;

		private const int BACKWARDS_PAWN_PENALTY = 8;

		private const int PASSED_PAWN_BONUS = 20;

		private const int ROOK_SEMI_OPEN_FILE_BONUS = 10;

		private const int ROOK_OPEN_FILE_BONUS = 15;

		private const int ROOK_ON_SEVENTH_BONUS = 20;

		private static readonly int[] pieceValue = new int[7] { 100, 300, 300, 500, 900, 0, 0 };

		private static readonly int[] pawnPcSq = new int[64]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 5, 10,
			15, 20, 20, 15, 10, 5, 4, 8, 12, 16,
			16, 12, 8, 4, 3, 6, 9, 12, 12, 9,
			6, 3, 2, 4, 6, 8, 8, 6, 4, 2,
			1, 2, 3, -10, -10, 3, 2, 1, 0, 0,
			0, -40, -40, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};

		private static readonly int[] knightPcSq = new int[64]
		{
			-10, -10, -10, -10, -10, -10, -10, -10, -10, 0,
			0, 0, 0, 0, 0, -10, -10, 0, 5, 5,
			5, 5, 0, -10, -10, 0, 5, 10, 10, 5,
			0, -10, -10, 0, 5, 10, 10, 5, 0, -10,
			-10, 0, 5, 5, 5, 5, 0, -10, -10, 0,
			0, 0, 0, 0, 0, -10, -10, -30, -10, -10,
			-10, -10, -30, -10
		};

		private static readonly int[] bishopPcSq = new int[64]
		{
			-10, -10, -10, -10, -10, -10, -10, -10, -10, 0,
			0, 0, 0, 0, 0, -10, -10, 0, 5, 5,
			5, 5, 0, -10, -10, 0, 5, 10, 10, 5,
			0, -10, -10, 0, 5, 10, 10, 5, 0, -10,
			-10, 0, 5, 5, 5, 5, 0, -10, -10, 0,
			0, 0, 0, 0, 0, -10, -10, -10, -20, -10,
			-10, -20, -10, -10
		};

		private static readonly int[] kingPcSq = new int[64]
		{
			-40, -40, -40, -40, -40, -40, -40, -40, -40, -40,
			-40, -40, -40, -40, -40, -40, -40, -40, -40, -40,
			-40, -40, -40, -40, -40, -40, -40, -40, -40, -40,
			-40, -40, -40, -40, -40, -40, -40, -40, -40, -40,
			-40, -40, -40, -40, -40, -40, -40, -40, -20, -20,
			-20, -20, -20, -20, -20, -20, 0, 20, 40, -20,
			0, -20, 40, 20
		};

		private static readonly int[] kingEndgamePcSq = new int[64]
		{
			0, 10, 20, 30, 30, 20, 10, 0, 10, 20,
			30, 40, 40, 30, 20, 10, 20, 30, 40, 50,
			50, 40, 30, 20, 30, 40, 50, 60, 60, 50,
			40, 30, 30, 40, 50, 60, 60, 50, 40, 30,
			20, 30, 40, 50, 50, 40, 30, 20, 10, 20,
			30, 40, 40, 30, 20, 10, 0, 10, 20, 30,
			30, 20, 10, 0
		};

		private static readonly int[] flip = new int[64]
		{
			56, 57, 58, 59, 60, 61, 62, 63, 48, 49,
			50, 51, 52, 53, 54, 55, 40, 41, 42, 43,
			44, 45, 46, 47, 32, 33, 34, 35, 36, 37,
			38, 39, 24, 25, 26, 27, 28, 29, 30, 31,
			16, 17, 18, 19, 20, 21, 22, 23, 8, 9,
			10, 11, 12, 13, 14, 15, 0, 1, 2, 3,
			4, 5, 6, 7
		};

		private int[,] pawnRank = new int[2, 10];

		private int[] pieceMat = new int[2];

		private int[] pawnMat = new int[2];

		private const int Settings_Default_ChessEngineMaxDepth = 10;

		private const int Settings_Default_OpeningBookMaxMoveNo = 5;

		internal const int LIGHT = 0;

		internal const int DARK = 1;

		internal const int PAWN = 0;

		internal const int KNIGHT = 1;

		internal const int BISHOP = 2;

		internal const int ROOK = 3;

		internal const int QUEEN = 4;

		internal const int KING = 5;

		internal const int EMPTY = 6;

		private const int SQUARE_NO = 64;

		private const int PIECE_TYPE_NO = 12;

		private const int MAX_PLY = 32;

		private const int MAX_MOV = 1280;

		private const int A1 = 56;

		private const int B1 = 57;

		private const int C1 = 58;

		private const int D1 = 59;

		private const int E1 = 60;

		private const int F1 = 61;

		private const int G1 = 62;

		private const int H1 = 63;

		private const int A8 = 0;

		private const int B8 = 1;

		private const int C8 = 2;

		private const int D8 = 3;

		private const int E8 = 4;

		private const int F8 = 5;

		private const int G8 = 6;

		private const int H8 = 7;

		private static readonly int[] mailbox = new int[120]
		{
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, 0, 1, 2, 3, 4, 5, 6, 7, -1,
			-1, 8, 9, 10, 11, 12, 13, 14, 15, -1,
			-1, 16, 17, 18, 19, 20, 21, 22, 23, -1,
			-1, 24, 25, 26, 27, 28, 29, 30, 31, -1,
			-1, 32, 33, 34, 35, 36, 37, 38, 39, -1,
			-1, 40, 41, 42, 43, 44, 45, 46, 47, -1,
			-1, 48, 49, 50, 51, 52, 53, 54, 55, -1,
			-1, 56, 57, 58, 59, 60, 61, 62, 63, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1,
			-1, -1, -1, -1, -1, -1, -1, -1, -1, -1
		};

		private static readonly int[] mailbox64 = new int[64]
		{
			21, 22, 23, 24, 25, 26, 27, 28, 31, 32,
			33, 34, 35, 36, 37, 38, 41, 42, 43, 44,
			45, 46, 47, 48, 51, 52, 53, 54, 55, 56,
			57, 58, 61, 62, 63, 64, 65, 66, 67, 68,
			71, 72, 73, 74, 75, 76, 77, 78, 81, 82,
			83, 84, 85, 86, 87, 88, 91, 92, 93, 94,
			95, 96, 97, 98
		};

		private static readonly bool[] slide = new bool[6] { false, false, true, true, true, false };

		private static readonly int[] offsets = new int[6] { 0, 8, 4, 4, 8, 8 };

		private static readonly int[,] offset = new int[6, 8]
		{
			{ 0, 0, 0, 0, 0, 0, 0, 0 },
			{ -21, -19, -12, -8, 8, 12, 19, 21 },
			{ -11, -9, 9, 11, 0, 0, 0, 0 },
			{ -10, -1, 1, 10, 0, 0, 0, 0 },
			{ -11, -10, -9, -1, 1, 9, 10, 11 },
			{ -11, -10, -9, -1, 1, 9, 10, 11 }
		};

		private static readonly int[] castleMask = new int[64]
		{
			7, 15, 15, 15, 3, 15, 15, 11, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 13, 15, 15, 15,
			12, 15, 15, 14
		};

		private static long[] zobristKeys = new long[789]
		{
			-2111900683L, 519304448L, -202047450L, -184539456L, 2539693L, 650161574L, -1062361500L, -1381604251L, -1503369984L, 1684340966L,
			1694557753L, 15088056L, -432424708L, 968424536L, -1191421914L, -61331893L, 1478904707L, 642483003L, 1266891628L, -2093257655L,
			996952354L, 1816732395L, 1227025202L, 585839264L, -349003737L, 849356640L, -1608032001L, 660668318L, 1627364994L, -6389024L,
			-1635590096L, -2099236781L, -533703894L, 810756690L, 1395282464L, 710025443L, 1377887183L, 551800651L, -472953922L, -817119559L,
			1270790562L, -1095130423L, -1180513946L, -1563859260L, -916011883L, 1724159246L, -996864388L, -1794212705L, 243048371L, 2090840890L,
			-1615644048L, -1288015702L, 980462098L, 1890193946L, -1441654040L, 303753277L, 451427759L, -398610629L, 1034894093L, -1355084325L,
			990763962L, 232503960L, -608528271L, -1164414641L, -1737404494L, 1901048422L, 1337091659L, -1301918815L, 1716232459L, 1268845351L,
			-1593104505L, 187139969L, 663191874L, -2021571925L, -2126337109L, 1118546746L, -1414841844L, -1422259141L, 973880064L, 205193401L,
			989903106L, 12124740L, -1191033824L, 38019266L, 1142997513L, 549587367L, -1039554681L, 161974261L, -1484262098L, -2013974941L,
			-181509336L, 778250365L, 1663597853L, 679288249L, 2099100049L, 498700672L, -1181646831L, -1853877859L, -2146329161L, 295548701L,
			-1648943669L, -1222784220L, 499852490L, -886781373L, 617235225L, -901572295L, 1125726650L, 423213644L, 968510670L, -1169371444L,
			1288621118L, -825475351L, -868292343L, 1055459790L, -385233193L, 164550614L, -824715528L, -673777525L, -688354309L, -125043824L,
			-1946447852L, -74443604L, -1877693430L, 346819247L, -1408585790L, 179290662L, -1346230703L, -1037676226L, -1523639428L, 790330424L,
			461125740L, 2084072648L, 946653422L, 1825107554L, -923901263L, -295521946L, 1655793234L, -1318694327L, 1716668833L, 1380557308L,
			1235352831L, -1577255140L, -50389833L, -14895270L, 481778227L, -1218825452L, 1513297099L, 857000795L, 348871471L, -883216528L,
			1529835751L, 795928566L, 1894249991L, -403306716L, -167304122L, 119817782L, 608581349L, 1178002806L, 921007643L, -445244649L,
			1981486857L, 454494515L, 386478980L, 154371278L, 864341722L, -2066818343L, -824518239L, -623271611L, -643742289L, -1589268624L,
			1169125458L, -1351593265L, 1884475214L, 1389317828L, -816921476L, 1321499814L, -998463833L, 2091296569L, -1498990225L, -1489408235L,
			963581263L, 1863667667L, 357553116L, 1339284571L, -740533352L, -597977036L, 1536701658L, -1741366722L, 886718064L, -633442295L,
			1047529887L, 1879678924L, -1846786095L, -330837598L, 1204920864L, -777903953L, -1574916205L, 548377369L, -1349314304L, -1827077998L,
			419467990L, 9623074L, -1831460280L, -702396241L, 575188764L, 1219435542L, -1357113601L, 471269267L, 385848300L, -7082977L,
			-1813241946L, -333470202L, 530974350L, -1509519771L, 109995384L, -1905952583L, 1702410705L, 2025443718L, -1177450951L, -779732566L,
			-2043041139L, 967478767L, -1433538768L, -1913704248L, -282015657L, 818436091L, -933758069L, 1476103159L, -74713247L, -1946721950L,
			-144612737L, 1633844997L, 1652491520L, 2131034191L, 83906399L, 5201887L, 1331683266L, 1608499887L, -540889247L, -1028693739L,
			-1352592059L, 1628784085L, 356898154L, 1171614351L, -714436751L, 1787785717L, -1888357098L, 1911887469L, -183079563L, 376272241L,
			1836413340L, 1970379906L, 1906082507L, -1669149905L, -2100613208L, -886069177L, 799557496L, -1471711161L, 1199064891L, 2017934329L,
			1195112933L, 1006233042L, -102378796L, -439167878L, -757826842L, -730142986L, 2061956843L, -420025512L, -152348499L, -346509956L,
			1487764510L, -1384374778L, 2082342463L, 503725830L, 104793652L, 1057371315L, 104117052L, 884161772L, -1287852976L, 1022120044L,
			-330273623L, 1349298678L, 1823078003L, -1443466431L, -160218829L, 1933652887L, 1093900141L, 865561892L, -1754454793L, 1831139166L,
			620191463L, -144775346L, 1592217088L, -414318556L, 1308632215L, 2398164L, 613930118L, -1747679504L, -729354158L, -2031070659L,
			-263045692L, 1379779634L, 1036268201L, -1003312839L, 849951215L, -1455820865L, 972013510L, -272644521L, -1077520596L, -967365412L,
			1462557846L, 752654012L, -594100993L, -1765998659L, -1124090583L, -4380317L, -1121360911L, 694415746L, 1676771870L, -243130637L,
			642858642L, 1363055108L, 1049756713L, -1845221036L, 69817368L, 693377054L, 1410866818L, 404652567L, 511842119L, -2112403615L,
			390554048L, 1197588573L, 1639996816L, -1067610057L, 1569732516L, -1875401676L, 933508151L, -1540081673L, 876083026L, 938955467L,
			-145568842L, 1389082256L, -877227937L, -1232052246L, -1872762221L, 1609208630L, -359451058L, -1825157491L, 911117767L, 1317914421L,
			-1916324498L, -952799594L, 896439991L, 1855371176L, -1766348557L, -1213664320L, -1460420380L, -205462284L, -1058736989L, -453729501L,
			-190635078L, -1557939474L, 599453341L, -1158767295L, -291683862L, -1656624586L, 1105868414L, -365527485L, 914244465L, 2118349142L,
			1131501227L, 1901505452L, 1454091390L, -1414758806L, -1401001433L, 2120886234L, 1780996689L, 668619175L, -632182908L, 1369932861L,
			-1484505753L, -2076350555L, 1030202671L, 1738878747L, -217559146L, 139433638L, 1335273213L, -1767441062L, -1493345644L, -44395509L,
			1519651641L, -1811203589L, 188349367L, 972797911L, -71837788L, -1210604430L, -677088650L, -1536002441L, 1920366509L, 1987554595L,
			2007835562L, -1390171576L, 598362121L, -1438119596L, 1208571047L, 156542910L, 1420279544L, -1480656893L, -1091042408L, -133982117L,
			60316499L, -1738845420L, 1532171366L, 1393845970L, 342282776L, 1725044962L, -770121007L, 417518013L, -489570932L, -776106772L,
			-1114837992L, -1930684363L, -333957791L, 406151664L, 895611031L, 1643157486L, -258478395L, -1745959609L, -289061079L, -985191985L,
			1193922474L, 701475387L, -810927324L, -1438964590L, 992252653L, 613608888L, -1829914408L, -306653062L, -1193772303L, -663031390L,
			2062656252L, -240976689L, -1560490093L, -53505275L, -812448444L, -1828371408L, 88355048L, 1144055856L, 820523255L, -399443969L,
			821559281L, -134221462L, -955654L, -244647338L, 1794791046L, -94992804L, 1451646026L, -2040772056L, 1548363799L, 1244141481L,
			672639445L, 397006132L, -1445645302L, -718009791L, 873087397L, 172074494L, 1101397565L, -1510064656L, -29495119L, 1039184132L,
			-256834452L, -1325110230L, 74197724L, 1814748374L, 719115840L, -589938504L, -700401636L, 1085807678L, -1206108469L, 473877321L,
			1053509920L, -884400069L, 1226849239L, 540792755L, 1003992021L, -676080237L, -1277848722L, -711758272L, -1821491072L, 1849721023L,
			1082179365L, -2134956590L, -1088040448L, 634519610L, -771736964L, 3833070L, 981265959L, 2095982485L, -299395696L, 664113241L,
			-1785702040L, -1873188661L, 1500039975L, 1758144409L, -886597274L, 664364793L, -1721304599L, 1727654258L, -102141217L, -378347738L,
			1927226916L, -551148520L, -269382897L, -242544770L, -1961918864L, 259944622L, 2121313813L, 1890456891L, -1374340329L, 356194113L,
			991379934L, 390192755L, 1105097702L, -562829729L, 1944477555L, -429952213L, 1601383394L, 1932255984L, 736292965L, -487561929L,
			-261802201L, 1698113299L, 925307659L, 655559609L, 319535497L, 196708668L, -1182188458L, -1992534392L, 1012303938L, 1451770446L,
			-2008920467L, 1112436101L, 1315800508L, 1837481064L, -2051249955L, -1133978232L, 1759348843L, -578262055L, -2006197848L, 1809426605L,
			-643256911L, -1465011806L, -1380867426L, -1314742628L, -1566663593L, -1633921271L, -1672017445L, 1460263893L, 165401952L, -606773238L,
			-715126079L, 1611317759L, 180486011L, -1040221270L, -8672574L, 2074788601L, -1430062730L, -1023838510L, -109653468L, 1993483427L,
			-769350694L, 614718191L, -1545933012L, -621859662L, -282283323L, 749913452L, 161467475L, -1613999294L, -866958621L, 1396892537L,
			1122204076L, -478565298L, 2041335414L, -1404143977L, 1316394911L, 1989648198L, -1751169516L, -1622797229L, 1175737287L, 341034838L,
			1405572853L, -950602254L, 1458958906L, -168674566L, -231015921L, 989466435L, -99663071L, 256057674L, 1126255353L, 558561564L,
			1257839815L, -115554350L, 482857609L, -942503595L, -762751518L, -1990860264L, 1440880764L, -501711765L, 410807095L, 2087401361L,
			1798803851L, 932285293L, -1853133369L, -1955739715L, 1841806833L, -943853270L, -1108268374L, -248862118L, 715807322L, -1436919201L,
			1515872143L, 1516212218L, 1603271192L, -1879435169L, -99065890L, 408935987L, 1608397701L, -567048720L, 864415930L, -2047821293L,
			-256240646L, -1173095847L, 335173951L, -94814363L, 1497326870L, 1063589397L, 1695946190L, 370527859L, 365851641L, -831260367L,
			1945710928L, -114208738L, 827334195L, 1344156451L, 506667947L, 857975707L, 598449120L, -1415847800L, -1679783934L, -527957333L,
			-2013091043L, 44768616L, -1424136109L, 493376391L, 1750304703L, 1401405227L, -2017514653L, -1087675451L, 727958794L, 1673857540L,
			-989199277L, 168055758L, 72601091L, 1406010116L, -838662948L, 50650331L, 81582934L, -589605173L, -615068886L, 1456155333L,
			-886389280L, 717611142L, -975141157L, -528032999L, -2032461384L, -619071340L, 431527150L, -1198199068L, -1796283167L, -286989887L,
			-454966951L, -507422243L, -1051075179L, 1507693949L, -577405608L, -1786947407L, 2102964679L, 1488045853L, -1312350780L, -954350392L,
			499435770L, -993461733L, -923133142L, -98883018L, 455751287L, 708212577L, 913793383L, 2002872172L, 1634168061L, 1735196137L,
			1828579660L, -35042061L, -380833016L, 1290995791L, 639899663L, 605556640L, 403677186L, 262144767L, -1610416265L, 50296705L,
			-8945340L, 2004960479L, -2126192876L, 1155470465L, -552304159L, 344056275L, -2115906563L, -506200696L, -738359287L, -41416243L,
			-2012623396L, 164486148L, -841218828L, -603655008L, 83140609L, -190840531L, -1610535658L, 19732167L, 756467597L, 382176557L,
			-947049014L, -1926378878L, 768246471L, -897399028L, -2100884344L, -955479948L, 210269431L, -2005600456L, 1962358994L, -147270991L,
			953332206L, -760091074L, -1309786548L, -297906957L, 1045230444L, 1291021417L, -210998797L, 1818882826L, 1777535585L, -217423387L,
			174187787L, 1642400618L, -452236702L, 191521509L, 1784866168L, 1659205682L, -445107511L, 2016594212L, 852042909L, -920347373L,
			614273842L, -1659686348L, 322057242L, 842275329L, 874119607L, 436320239L, 28831729L, -1209011829L, -1295684460L, -982739954L,
			1821642494L, -1810956674L, 251559471L, -25284796L, 2117026932L, 793015511L, 1148508094L, 1960296086L, -675375397L, -1097409633L,
			-1763991610L, -610286023L, -1614399106L, -969310630L, 964581922L, 2119836358L, 1512228354L, 583402009L, -972940984L
		};

		private int[] color = new int[64];

		private int[] piece = new int[64];

		private int side;

		private int xside;

		private int castle;

		private int ep;

		private int fifty;

		private int ply;

		private int moves;

		private int[,] heuristicHistory = new int[64, 64];

		private HistoryMove[] history = new HistoryMove[32];

		private Move repMove;

		private OBookMem obookmem = new OBookMem();

		private ValuedMove[] moveList = new ValuedMove[1280];

		private int[] moveIndexList = new int[32];

		private Move[,] pv = new Move[32, 32];

		private int[] pvLength = new int[32];

		private bool followPV;

		private volatile bool thinking;

		public ChessEngine(bool withOpeningBook)
		{
		}

		private int Evaluate()
		{
			int[] array = new int[2];
			for (int i = 0; i < 10; i++)
			{
				pawnRank[0, i] = 0;
				pawnRank[1, i] = 7;
			}
			pieceMat[0] = 0;
			pieceMat[1] = 0;
			pawnMat[0] = 0;
			pawnMat[1] = 0;
			for (int j = 0; j < 64; j++)
			{
				if (color[j] == 6)
				{
					continue;
				}
				if (piece[j] == 0)
				{
					pawnMat[color[j]] += pieceValue[0];
					int num = (j & 7) + 1;
					if (color[j] == 0)
					{
						if (pawnRank[0, num] < j >> 3)
						{
							pawnRank[0, num] = j >> 3;
						}
					}
					else if (pawnRank[1, num] > j >> 3)
					{
						pawnRank[1, num] = j >> 3;
					}
				}
				else
				{
					pieceMat[color[j]] += pieceValue[piece[j]];
				}
			}
			array[0] = pieceMat[0] + pawnMat[0];
			array[1] = pieceMat[1] + pawnMat[1];
			for (int k = 0; k < 64; k++)
			{
				if (color[k] == 6)
				{
					continue;
				}
				if (color[k] == 0)
				{
					switch (piece[k])
					{
					case 0:
						array[0] += EvalLightPawn(k);
						break;
					case 1:
						array[0] += knightPcSq[k];
						break;
					case 2:
						array[0] += bishopPcSq[k];
						break;
					case 3:
						if (pawnRank[0, (k & 7) + 1] == 0)
						{
							array[0] += ((pawnRank[1, (k & 7) + 1] != 7) ? 10 : 15);
						}
						if (k >> 3 == 1)
						{
							array[0] += 20;
						}
						break;
					case 5:
						array[0] += ((pieceMat[1] > 1200) ? EvalLightKing(k) : kingEndgamePcSq[k]);
						break;
					}
					continue;
				}
				switch (piece[k])
				{
				case 0:
					array[1] += EvalDarkPawn(k);
					break;
				case 1:
					array[1] += knightPcSq[flip[k]];
					break;
				case 2:
					array[1] += bishopPcSq[flip[k]];
					break;
				case 3:
					if (pawnRank[1, (k & 7) + 1] == 7)
					{
						array[1] += ((pawnRank[0, (k & 7) + 1] != 0) ? 10 : 15);
					}
					if (k >> 3 == 6)
					{
						array[1] += 20;
					}
					break;
				case 5:
					array[1] += ((pieceMat[0] > 1200) ? EvalDarkKing(k) : kingEndgamePcSq[flip[k]]);
					break;
				}
			}
			return (side != 0) ? (array[1] - array[0]) : (array[0] - array[1]);
		}

		private int EvalLightPawn(int square)
		{
			int num = pawnPcSq[square];
			int num2 = (square & 7) + 1;
			if (pawnRank[0, num2] > square >> 3)
			{
				num -= 10;
			}
			if (pawnRank[0, num2 - 1] == 0 && pawnRank[0, num2 + 1] == 0)
			{
				num -= 20;
			}
			else if (pawnRank[0, num2 - 1] < square >> 3 && pawnRank[0, num2 + 1] < square >> 3)
			{
				num -= 8;
			}
			if (pawnRank[1, num2 - 1] >= square >> 3 && pawnRank[1, num2] >= square >> 3 && pawnRank[1, num2 + 1] >= square >> 3)
			{
				num += (7 - (square >> 3)) * 20;
			}
			return num;
		}

		private int EvalDarkPawn(int square)
		{
			int num = pawnPcSq[flip[square]];
			int num2 = (square & 7) + 1;
			if (pawnRank[1, num2] < square >> 3)
			{
				num -= 10;
			}
			if (pawnRank[1, num2 - 1] == 7 && pawnRank[1, num2 + 1] == 7)
			{
				num -= 20;
			}
			else if (pawnRank[1, num2 - 1] > square >> 3 && pawnRank[1, num2 + 1] > square >> 3)
			{
				num -= 8;
			}
			if (pawnRank[0, num2 - 1] <= square >> 3 && pawnRank[0, num2] <= square >> 3 && pawnRank[0, num2 + 1] <= square >> 3)
			{
				num += (square >> 3) * 20;
			}
			return num;
		}

		private int EvalLightKing(int square)
		{
			int num = kingPcSq[square];
			if ((square & 7) < 3)
			{
				num += EvalLightKingPawn(1);
				num += EvalLightKingPawn(2);
				num += EvalLightKingPawn(3) / 2;
			}
			else if ((square & 7) > 4)
			{
				num += EvalLightKingPawn(8);
				num += EvalLightKingPawn(7);
				num += EvalLightKingPawn(6) / 2;
			}
			else
			{
				for (int i = square & 7; i <= (square & 7) + 2; i++)
				{
					if (pawnRank[0, i] == 0 && pawnRank[1, i] == 7)
					{
						num -= 10;
					}
				}
			}
			num *= pieceMat[1];
			return num / 3100;
		}

		private int EvalLightKingPawn(int file)
		{
			int num = 0;
			num = ((pawnRank[0, file] != 6) ? ((pawnRank[0, file] == 5) ? (num - 10) : ((pawnRank[0, file] == 0) ? (num - 25) : (num - 20))) : 0);
			if (pawnRank[1, file] == 7)
			{
				num -= 15;
			}
			else if (pawnRank[1, file] == 5)
			{
				num -= 10;
			}
			else if (pawnRank[1, file] == 4)
			{
				num -= 5;
			}
			return num;
		}

		private int EvalDarkKing(int square)
		{
			int num = kingPcSq[flip[square]];
			if ((square & 7) < 3)
			{
				num += EvalDarkKingPawn(1);
				num += EvalDarkKingPawn(2);
				num += EvalDarkKingPawn(3) / 2;
			}
			else if ((square & 7) > 4)
			{
				num += EvalDarkKingPawn(8);
				num += EvalDarkKingPawn(7);
				num += EvalDarkKingPawn(6) / 2;
			}
			else
			{
				for (int i = square & 7; i <= (square & 7) + 2; i++)
				{
					if (pawnRank[0, i] == 0 && pawnRank[1, i] == 7)
					{
						num -= 10;
					}
				}
			}
			num *= pieceMat[0];
			return num / 3100;
		}

		private int EvalDarkKingPawn(int file)
		{
			int num = 0;
			num = ((pawnRank[1, file] != 1) ? ((pawnRank[1, file] == 2) ? (num - 10) : ((pawnRank[1, file] == 7) ? (num - 25) : (num - 20))) : 0);
			if (pawnRank[0, file] == 0)
			{
				num -= 15;
			}
			else if (pawnRank[0, file] == 2)
			{
				num -= 10;
			}
			else if (pawnRank[0, file] == 3)
			{
				num -= 5;
			}
			return num;
		}

		private bool InCheck(int side)
		{
			for (int i = 0; i < 64; i++)
			{
				if (piece[i] == 5 && color[i] == side)
				{
					return Attacks(i, side ^ 1);
				}
			}
			return true;
		}

		private bool Attacks(int square, int side)
		{
			for (int i = 0; i < 64; i++)
			{
				if (color[i] != side)
				{
					continue;
				}
				if (piece[i] == 0)
				{
					if (side == 0)
					{
						if ((i & 7) != 0 && i - 9 == square)
						{
							return true;
						}
						if ((i & 7) != 7 && i - 7 == square)
						{
							return true;
						}
					}
					else
					{
						if ((i & 7) != 0 && i + 7 == square)
						{
							return true;
						}
						if ((i & 7) != 7 && i + 9 == square)
						{
							return true;
						}
					}
				}
				else
				{
					if (piece[i] >= 6)
					{
						continue;
					}
					for (int j = 0; j < offsets[piece[i]]; j++)
					{
						int num = i;
						do
						{
							num = mailbox[mailbox64[num] + offset[piece[i], j]];
							if (num == -1)
							{
								break;
							}
							if (num == square)
							{
								return true;
							}
						}
						while (color[num] == 6 && slide[piece[i]]);
					}
				}
			}
			return false;
		}

		private bool Make(Move move)
		{
			if ((move.bits & 2) != 0)
			{
				if (InCheck(side))
				{
					return false;
				}
				int num;
				int num2;
				switch (move.to)
				{
				case 62:
					if (color[61] != 6 || color[62] != 6 || Attacks(61, xside) || Attacks(62, xside))
					{
						return false;
					}
					num = 63;
					num2 = 61;
					break;
				case 58:
					if (color[57] != 6 || color[58] != 6 || color[59] != 6 || Attacks(58, xside) || Attacks(59, xside))
					{
						return false;
					}
					num = 56;
					num2 = 59;
					break;
				case 6:
					if (color[5] != 6 || color[6] != 6 || Attacks(5, xside) || Attacks(6, xside))
					{
						return false;
					}
					num = 7;
					num2 = 5;
					break;
				case 2:
					if (color[1] != 6 || color[2] != 6 || color[3] != 6 || Attacks(2, xside) || Attacks(3, xside))
					{
						return false;
					}
					num = 0;
					num2 = 3;
					break;
				default:
					num = -1;
					num2 = -1;
					break;
				}
				if (color[num] == 6)
				{
					return false;
				}
				color[num2] = color[num];
				piece[num2] = piece[num];
				color[num] = 6;
				piece[num] = 6;
			}
			history[ply].move = move;
			history[ply].capture = piece[move.to];
			history[ply].castle = castle;
			history[ply].ep = ep;
			history[ply].fifty = fifty;
			ply++;
			castle &= castleMask[move.from] & castleMask[move.to];
			ep = (((move.bits & 8) == 0) ? (-1) : ((side != 0) ? (move.to - 8) : (move.to + 8)));
			fifty = (((move.bits & 0x11) == 0) ? (fifty + 1) : 0);
			color[move.to] = side;
			piece[move.to] = (((move.bits & 0x20) == 0) ? piece[move.from] : move.promote);
			color[move.from] = 6;
			piece[move.from] = 6;
			if ((move.bits & 4) != 0)
			{
				color[(side != 0) ? (move.to - 8) : (move.to + 8)] = 6;
				piece[(side != 0) ? (move.to - 8) : (move.to + 8)] = 6;
			}
			side ^= 1;
			xside ^= 1;
			if (InCheck(xside))
			{
				TakeBack();
				return false;
			}
			return true;
		}

		private void TakeBack()
		{
			side ^= 1;
			xside ^= 1;
			ply--;
			Move move = history[ply].move;
			castle = history[ply].castle;
			ep = history[ply].ep;
			fifty = history[ply].fifty;
			color[move.from] = side;
			piece[move.from] = (((move.bits & 0x20) == 0) ? piece[move.to] : 0);
			color[move.to] = ((history[ply].capture != 6) ? xside : 6);
			piece[move.to] = ((history[ply].capture != 6) ? history[ply].capture : 6);
			if ((move.bits & 2) != 0)
			{
				int num;
				int num2;
				switch (move.to)
				{
				case 62:
					num = 61;
					num2 = 63;
					break;
				case 58:
					num = 59;
					num2 = 56;
					break;
				case 6:
					num = 5;
					num2 = 7;
					break;
				case 2:
					num = 3;
					num2 = 0;
					break;
				default:
					num = -1;
					num2 = -1;
					break;
				}
				color[num2] = side;
				piece[num2] = 3;
				color[num] = 6;
				piece[num] = 6;
			}
			if ((move.bits & 4) != 0)
			{
				color[(side != 0) ? (move.to - 8) : (move.to + 8)] = xside;
				piece[(side != 0) ? (move.to - 8) : (move.to + 8)] = 0;
			}
		}

		public string GetNextMove(string fen, string repetitionMoveCandidate, int depth)
		{
			if (thinking)
			{
				return null;
			}
			try
			{
				Initialize(fen);
			}
			catch
			{
				return null;
			}
			short num = 0;
			if (moves <= 5)
			{
				num = obookmem.OBookGet(GetHashCode());
			}
			if (num > 0)
			{
				Move move = new Move
				{
					from = (byte)(num >> 8),
					to = (byte)(num & 0xFF)
				};
				return move.ToString();
			}
			repMove = Move.ParseRegularCAN(repetitionMoveCandidate);
			if (depth < 1)
			{
				depth = 1;
			}
			else if (depth > 10)
			{
				depth = 10;
			}
			try
			{
				thinking = true;
				Think(depth);
			}
			catch (Exception message)
			{
				Debug.Log(message);
			}
			finally
			{
				thinking = false;
			}
			return pv[0, 0].ToString();
		}

		private void ParseFEN(string fen)
		{
			int i;
			for (i = 0; i < 64; i++)
			{
				color[i] = 6;
				piece[i] = 6;
			}
			i = 0;
			int num = 0;
			for (; fen[i] != ' '; i++)
			{
				if (fen[i] >= '1' && fen[i] <= '8')
				{
					num += fen[i] - 48;
					continue;
				}
				switch (fen[i])
				{
				case 'P':
				case 'p':
					piece[num] = 0;
					break;
				case 'R':
				case 'r':
					piece[num] = 3;
					break;
				case 'Q':
				case 'q':
					piece[num] = 4;
					break;
				case 'K':
				case 'k':
					piece[num] = 5;
					break;
				case 'N':
				case 'n':
					piece[num] = 1;
					break;
				case 'B':
				case 'b':
					piece[num] = 2;
					break;
				}
				if (piece[num] != 6)
				{
					color[num++] = ((!char.IsUpper(fen[i])) ? 1 : 0);
				}
			}
			if (fen[++i] == 'w')
			{
				side = 0;
				xside = 1;
			}
			else if (fen[i] == 'b')
			{
				xside = 0;
				side = 1;
			}
			i += 2;
			castle = 0;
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
						castle++;
						break;
					case 'Q':
						castle += 2;
						break;
					case 'k':
						castle += 4;
						break;
					case 'q':
						castle += 8;
						break;
					}
				}
				while (fen[++i] != ' ');
			}
			if (fen[++i] == '-')
			{
				ep = -1;
				i++;
			}
			else
			{
				ep = (56 - fen[i + 1] << 3) + fen[i] - 97;
				i += 2;
			}
			fifty = int.Parse(fen.Substring(++i, fen.IndexOf(' ', i) - i), CultureInfo.InvariantCulture);
			i = fen.IndexOf(' ', i) + 1;
			moves = int.Parse(fen.Substring(i), CultureInfo.InvariantCulture);
		}

		private void Initialize(string fen)
		{
			ParseFEN(fen);
			ply = 0;
			for (int i = 0; i < heuristicHistory.Length; i++)
			{
				heuristicHistory[i % 64, i / 64] = 0;
			}
			for (int j = 0; j < pv.Length; j++)
			{
				int num = j % 32;
				int num2 = j / 32;
				pv[num, num2] = Move.Empty;
			}
			for (int k = 0; k < pvLength.Length; k++)
			{
				pvLength[k] = 0;
			}
		}

		public override int GetHashCode()
		{
			long num = 0L;
			for (int i = 0; i < 64; i++)
			{
				if (piece[i] != 6)
				{
					num ^= zobristKeys[((color[i] != 0) ? ((piece[i] + 6) * 64) : (piece[i] * 64)) + i];
				}
			}
			if (side == 0)
			{
				num ^= zobristKeys[768];
			}
			if ((castle & 1) == 1)
			{
				num ^= zobristKeys[769];
			}
			if ((castle & 2) == 2)
			{
				num ^= zobristKeys[770];
			}
			if ((castle & 4) == 4)
			{
				num ^= zobristKeys[771];
			}
			if ((castle & 8) == 8)
			{
				num ^= zobristKeys[772];
			}
			if (ep > -1)
			{
				if (ep >> 3 == 2)
				{
					num ^= zobristKeys[773 + (ep & 7)];
				}
				else if (ep >> 3 == 5)
				{
					num ^= zobristKeys[781 + (ep & 7)];
				}
			}
			return (int)((num & 0xFFFFFFFFu) ^ (num >> 32));
		}

		private void GeneratePlyMoves()
		{
			moveIndexList[ply + 1] = moveIndexList[ply];
			for (int i = 0; i < 64; i++)
			{
				if (color[i] != side)
				{
					continue;
				}
				if (piece[i] == 0)
				{
					if (side == 0)
					{
						if ((i & 7) != 0 && color[i - 9] == 1)
						{
							AddPlyMove(i, i - 9, 17);
						}
						if ((i & 7) != 7 && color[i - 7] == 1)
						{
							AddPlyMove(i, i - 7, 17);
						}
						if (color[i - 8] == 6)
						{
							AddPlyMove(i, i - 8, 16);
							if (i >= 48 && color[i - 16] == 6)
							{
								AddPlyMove(i, i - 16, 24);
							}
						}
						continue;
					}
					if ((i & 7) != 0 && color[i + 7] == 0)
					{
						AddPlyMove(i, i + 7, 17);
					}
					if ((i & 7) != 7 && color[i + 9] == 0)
					{
						AddPlyMove(i, i + 9, 17);
					}
					if (color[i + 8] == 6)
					{
						AddPlyMove(i, i + 8, 16);
						if (i <= 15 && color[i + 16] == 6)
						{
							AddPlyMove(i, i + 16, 24);
						}
					}
				}
				else
				{
					if (piece[i] >= 6)
					{
						continue;
					}
					for (int j = 0; j < offsets[piece[i]]; j++)
					{
						int num = i;
						do
						{
							num = mailbox[mailbox64[num] + offset[piece[i], j]];
							if (num == -1)
							{
								break;
							}
							if (color[num] != 6)
							{
								if (color[num] == xside)
								{
									AddPlyMove(i, num, 1);
								}
								break;
							}
							AddPlyMove(i, num, 0);
						}
						while (slide[piece[i]]);
					}
				}
			}
			if (side == 0)
			{
				if ((castle & 1) != 0)
				{
					AddPlyMove(60, 62, 2);
				}
				if ((castle & 2) != 0)
				{
					AddPlyMove(60, 58, 2);
				}
			}
			else
			{
				if ((castle & 4) != 0)
				{
					AddPlyMove(4, 6, 2);
				}
				if ((castle & 8) != 0)
				{
					AddPlyMove(4, 2, 2);
				}
			}
			if (ep == -1)
			{
				return;
			}
			if (side == 0)
			{
				if ((ep & 7) != 0 && color[ep + 7] == 0 && piece[ep + 7] == 0)
				{
					AddPlyMove(ep + 7, ep, 21);
				}
				if ((ep & 7) != 7 && color[ep + 9] == 0 && piece[ep + 9] == 0)
				{
					AddPlyMove(ep + 9, ep, 21);
				}
			}
			else
			{
				if ((ep & 7) != 0 && color[ep - 9] == 1 && piece[ep - 9] == 0)
				{
					AddPlyMove(ep - 9, ep, 21);
				}
				if ((ep & 7) != 7 && color[ep - 7] == 1 && piece[ep - 7] == 0)
				{
					AddPlyMove(ep - 7, ep, 21);
				}
			}
		}

		private void GeneratePlyCaptureMoves()
		{
			moveIndexList[ply + 1] = moveIndexList[ply];
			for (int i = 0; i < 64; i++)
			{
				if (color[i] != side)
				{
					continue;
				}
				if (piece[i] == 0)
				{
					if (side == 0)
					{
						if ((i & 7) != 0 && color[i - 9] == 1)
						{
							AddPlyMove(i, i - 9, 17);
						}
						if ((i & 7) != 7 && color[i - 7] == 1)
						{
							AddPlyMove(i, i - 7, 17);
						}
						if (i <= 15 && color[i - 8] == 6)
						{
							AddPlyMove(i, i - 8, 16);
						}
					}
					if (side == 1)
					{
						if ((i & 7) != 0 && color[i + 7] == 0)
						{
							AddPlyMove(i, i + 7, 17);
						}
						if ((i & 7) != 7 && color[i + 9] == 0)
						{
							AddPlyMove(i, i + 9, 17);
						}
						if (i >= 48 && color[i + 8] == 6)
						{
							AddPlyMove(i, i + 8, 16);
						}
					}
				}
				else
				{
					if (piece[i] >= 6)
					{
						continue;
					}
					for (int j = 0; j < offsets[piece[i]]; j++)
					{
						int num = i;
						do
						{
							num = mailbox[mailbox64[num] + offset[piece[i], j]];
							if (num == -1)
							{
								break;
							}
							if (color[num] != 6)
							{
								if (color[num] == xside)
								{
									AddPlyMove(i, num, 1);
								}
								break;
							}
						}
						while (slide[piece[i]]);
					}
				}
			}
			if (ep == -1)
			{
				return;
			}
			if (side == 0)
			{
				if ((ep & 7) != 0 && color[ep + 7] == 0 && piece[ep + 7] == 0)
				{
					AddPlyMove(ep + 7, ep, 21);
				}
				if ((ep & 7) != 7 && color[ep + 9] == 0 && piece[ep + 9] == 0)
				{
					AddPlyMove(ep + 9, ep, 21);
				}
			}
			else
			{
				if ((ep & 7) != 0 && color[ep - 9] == 1 && piece[ep - 9] == 0)
				{
					AddPlyMove(ep - 9, ep, 21);
				}
				if ((ep & 7) != 7 && color[ep - 7] == 1 && piece[ep - 7] == 0)
				{
					AddPlyMove(ep - 7, ep, 21);
				}
			}
		}

		private void AddPlyMove(int from, int to, int bits)
		{
			if ((bits & 0x10) != 0)
			{
				if (side == 0)
				{
					if (to <= 7)
					{
						AddPlyPromotionMove(from, to, bits);
						return;
					}
				}
				else if (to >= 56)
				{
					AddPlyPromotionMove(from, to, bits);
					return;
				}
			}
			int num = moveIndexList[ply + 1]++;
			moveList[num].move.from = (byte)from;
			moveList[num].move.to = (byte)to;
			moveList[num].move.promote = 0;
			moveList[num].move.bits = (byte)bits;
			moveList[num].score = ((color[to] == 6) ? heuristicHistory[from, to] : (1000000 + piece[to] * 10 - piece[from]));
		}

		private void AddPlyPromotionMove(int from, int to, int bits)
		{
			for (int i = 1; i <= 4; i++)
			{
				int num = moveIndexList[ply + 1]++;
				moveList[num].move.from = (byte)from;
				moveList[num].move.to = (byte)to;
				moveList[num].move.promote = (byte)i;
				moveList[num].move.bits = (byte)(bits | 0x20);
				moveList[num].score = 1000000 + i * 10;
			}
		}

		private void Think(int depth)
		{
			bool easyMode = depth == 1;
			for (int i = 1; i <= depth; i++)
			{
				followPV = true;
				int num = Search(-10000, 10000, i, easyMode);
				if (num > 9000 || num < -9000)
				{
					break;
				}
			}
		}

		private int Search(int alpha, int beta, int depth, bool easyMode)
		{
			if (!thinking)
			{
				throw new InvalidOperationException();
			}
			if (depth == 0)
			{
				return QuiescentSearch(alpha, beta, easyMode);
			}
			pvLength[ply] = ply;
			if (ply == 1 && history[0].move == repMove)
			{
				return 0;
			}
			if (ply >= 31)
			{
				return Evaluate();
			}
			bool flag = InCheck(side);
			if (flag)
			{
				depth++;
			}
			GeneratePlyMoves();
			if (followPV)
			{
				SortPV();
			}
			QuickSortMoveList(moveIndexList[ply], moveIndexList[ply + 1] - 1);
			bool flag2 = false;
			for (int i = moveIndexList[ply]; i < moveIndexList[ply + 1]; i++)
			{
				if (!Make(moveList[i].move))
				{
					continue;
				}
				flag2 = true;
				int num = -Search(-beta, -alpha, depth - 1, easyMode);
				TakeBack();
				if (num > alpha)
				{
					heuristicHistory[moveList[i].move.from, moveList[i].move.to] += depth;
					if (num >= beta)
					{
						return beta;
					}
					alpha = num;
					pv[ply, ply] = moveList[i].move;
					for (int j = ply + 1; j < pvLength[ply + 1]; j++)
					{
						pv[ply, j] = pv[ply + 1, j];
					}
					pvLength[ply] = pvLength[ply + 1];
				}
			}
			if (!flag2)
			{
				return flag ? (-10000 + ply) : 0;
			}
			if (fifty >= 100)
			{
				return 0;
			}
			return alpha;
		}

		private int QuiescentSearch(int alpha, int beta, bool easyMode)
		{
			if (!thinking)
			{
				throw new InvalidOperationException();
			}
			pvLength[ply] = ply;
			if (easyMode)
			{
				return Evaluate();
			}
			if (ply >= 31)
			{
				return Evaluate();
			}
			int num = Evaluate();
			if (num >= beta)
			{
				return beta;
			}
			if (num > alpha)
			{
				alpha = num;
			}
			GeneratePlyCaptureMoves();
			if (followPV)
			{
				SortPV();
			}
			QuickSortMoveList(moveIndexList[ply], moveIndexList[ply + 1] - 1);
			for (int i = moveIndexList[ply]; i < moveIndexList[ply + 1]; i++)
			{
				if (!Make(moveList[i].move))
				{
					continue;
				}
				num = -QuiescentSearch(-beta, -alpha, easyMode);
				TakeBack();
				if (num > alpha)
				{
					if (num >= beta)
					{
						return beta;
					}
					alpha = num;
					pv[ply, ply] = moveList[i].move;
					for (int j = ply + 1; j < pvLength[ply + 1]; j++)
					{
						pv[ply, j] = pv[ply + 1, j];
					}
					pvLength[ply] = pvLength[ply + 1];
				}
			}
			return alpha;
		}

		public void AbortMove()
		{
			thinking = false;
		}

		private void SortPV()
		{
			followPV = false;
			for (int i = moveIndexList[ply]; i < moveIndexList[ply + 1]; i++)
			{
				if (moveList[i].move == pv[0, ply])
				{
					followPV = true;
					moveList[i].score += 10000000;
					break;
				}
			}
		}

		private void QuickSortMoveList(int from, int to)
		{
			if (from < to)
			{
				int num = PartitionMoveList(from, to);
				QuickSortMoveList(from, num - 1);
				QuickSortMoveList(num + 1, to);
			}
		}

		private int PartitionMoveList(int from, int to)
		{
			int i = from + 1;
			ValuedMove valuedMove = moveList[from];
			int num = to;
			ValuedMove valuedMove2;
			while (i <= num)
			{
				for (; i <= num && moveList[i].score > valuedMove.score; i++)
				{
				}
				while (i <= num && moveList[num].score <= valuedMove.score)
				{
					num--;
				}
				if (i < num)
				{
					valuedMove2 = moveList[i];
					moveList[i] = moveList[num];
					moveList[num] = valuedMove2;
					i++;
					num--;
				}
			}
			valuedMove2 = moveList[from];
			moveList[from] = moveList[num];
			moveList[num] = valuedMove2;
			return num;
		}
	}
}
