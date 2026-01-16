using System;
using System.Collections.Generic;
using UnityEngine;

public class ChessManager
{
	public string curPositionList = string.Empty;

	public string curMovesList = string.Empty;

	public TURN humanPlayerSide;

	public TURN curMovingSide;

	public bool isMoving;

	public string inCheckFromPlace = string.Empty;

	private bool c0_wKingmoved;

	private bool c0_bKingmoved;

	private bool c0_wLRockmoved;

	private bool c0_wRRockmoved;

	private bool c0_bLRockmoved;

	private bool c0_bRRockmoved;

	private bool c0_w00;

	private bool c0_b00;

	private int c0_lastmovepawn;

	private string c0_become = string.Empty;

	public string c0_from_engine_become = string.Empty;

	public string movesToDo = string.Empty;

	public string startFEN = string.Empty;

	private bool c0_fischer;

	private string c0_fischer_cst = string.Empty;

	private bool c0_PG_viewer = true;

	private string c0_PG_1 = string.Empty;

	private List<string> c0_PGN_header = new List<string>();

	private bool c0_errflag;

	private string PGN_text = string.Empty;

	private string c0_NAGs = string.Empty;

	private string c0_peka = fromCharCode(34);

	private int charCodeAt(string str, int at)
	{
		return Convert.ToInt32(str[at]);
	}

	private static string fromCharCode(int cd)
	{
		return string.Empty + Convert.ToChar(cd);
	}

	private int parseInt(string nstr)
	{
		int result = 0;
		if (nstr.Length > 0 && "0123456789".IndexOf(nstr.Substring(0, 1)) >= 0)
		{
			result = int.Parse(nstr);
		}
		return result;
	}

	public void setStartPosition(string c0_mlist)
	{
		if (startFEN.Length > 0)
		{
			setFEN(startFEN);
			if (c0_fischer)
			{
				c0_fischer_adjustmoved();
			}
		}
		else
		{
			curPositionList = string.Empty;
			if (c0_mlist.Length == 0)
			{
				addPiece("wpa2");
				addPiece("wpb2");
				addPiece("wpc2");
				addPiece("wpd2");
				addPiece("wpe2");
				addPiece("wpf2");
				addPiece("wpg2");
				addPiece("wph2");
				addPiece("wRa1");
				addPiece("wNb1");
				addPiece("wBc1");
				addPiece("wQd1");
				addPiece("wKe1");
				addPiece("wBf1");
				addPiece("wNg1");
				addPiece("wRh1");
				addPiece("bpa7");
				addPiece("bpb7");
				addPiece("bpc7");
				addPiece("bpd7");
				addPiece("bpe7");
				addPiece("bpf7");
				addPiece("bpg7");
				addPiece("bph7");
				addPiece("bRa8");
				addPiece("bNb8");
				addPiece("bBc8");
				addPiece("bQd8");
				addPiece("bKe8");
				addPiece("bBf8");
				addPiece("bNg8");
				addPiece("bRh8");
			}
			else
			{
				curPositionList = "wpa2;wpb2;wpc2;wpd2;wpe2;wpf2;wpg2;wph2;wRa1;wNb1;wBc1;wQd1;wKe1;wBf1;wNg1;wRh1;bpa7;bpb7;bpc7;bpd7;bpe7;bpf7;bpg7;bph7;bRa8;bNb8;bBc8;bQd8;bKe8;bBf8;bNg8;bRh8;";
			}
			c0_wKingmoved = false;
			c0_bKingmoved = false;
			c0_wLRockmoved = false;
			c0_wRRockmoved = false;
			c0_bLRockmoved = false;
			c0_bRRockmoved = false;
			c0_w00 = false;
			c0_b00 = false;
			c0_lastmovepawn = 0;
			curMovingSide = TURN.PLAYER_1;
		}
		c0_become = string.Empty;
		c0_from_engine_become = string.Empty;
		curMovesList = string.Empty;
		isMoving = false;
		if (c0_mlist.Length > 0)
		{
			for (int i = 0; i < c0_mlist.Length; i += 4)
			{
				string text = c0_mlist.Substring(i, 2);
				string text2 = c0_mlist.Substring(i + 2, 2);
				if (i + 4 < c0_mlist.Length && c0_mlist.Substring(i + 4, 1) == "[")
				{
					c0_from_engine_become = c0_mlist.Substring(i + 5, 1);
					i += 3;
				}
				else
				{
					c0_from_engine_become = string.Empty;
				}
				if (c0_fischer)
				{
					c0_fischer_cstl_move(text + text2, false);
				}
				else
				{
					c0_moveto(c0_convH888(text), c0_convH888(text2), false);
				}
				curMovingSide = ((curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
			}
			if (startFEN.Length > 0)
			{
				setBoardSituation(curPositionList, c0_wKingmoved, c0_wLRockmoved, c0_wRRockmoved, c0_w00, c0_bKingmoved, c0_bLRockmoved, c0_bRRockmoved, c0_b00, c0_lastmovepawn, curMovesList, curMovingSide);
			}
			else
			{
				string text3 = curPositionList;
				curPositionList = string.Empty;
				for (int j = 0; j < text3.Length; j += 5)
				{
					addPiece(text3.Substring(j, 4));
				}
			}
		}
		curMovesList = c0_mlist;
	}

	private void setBoardSituation(string c0_figlist, bool c0_wK, bool c0_wLR, bool c0_wRR, bool c0_w_00, bool c0_bK, bool c0_bLR, bool c0_bRR, bool c0_b_00, int c0_elpas, string c0_ml, TURN c0_s)
	{
		isMoving = false;
		curPositionList = string.Empty;
		int num = 0;
		while (num < c0_figlist.Length)
		{
			addPiece(c0_figlist.Substring(num, 4));
			num += 4;
			if (num < c0_figlist.Length && c0_figlist.Substring(num, 1) == ";")
			{
				num++;
			}
		}
		c0_wKingmoved = c0_wK;
		c0_bKingmoved = c0_bK;
		c0_wLRockmoved = c0_wLR;
		c0_wRRockmoved = c0_wRR;
		c0_bLRockmoved = c0_bLR;
		c0_bRRockmoved = c0_bRR;
		c0_w00 = c0_w_00;
		c0_b00 = c0_b_00;
		c0_lastmovepawn = c0_elpas;
		c0_become = string.Empty;
		c0_from_engine_become = string.Empty;
		curMovesList = c0_ml;
		curMovingSide = c0_s;
	}

	private void addPiece(string c0_pstring)
	{
		string value = c0_pstring.Substring(2, 2);
		if (curPositionList.IndexOf(value) < 0)
		{
			curPositionList = curPositionList + c0_pstring + ";";
		}
	}

	private void c0_clear_at(string c0_1_at)
	{
		int num = curPositionList.IndexOf(c0_1_at);
		if (num >= 0)
		{
			curPositionList = curPositionList.Substring(0, num - 2) + curPositionList.Substring(num + 3);
		}
	}

	private void c0_just_move_piece(string c0_2_from, string c0_2_to)
	{
		c0_clear_at(c0_2_to);
		int num = curPositionList.IndexOf(c0_2_from);
		if (num >= 0)
		{
			curPositionList = curPositionList.Replace(c0_2_from, c0_2_to);
			movesToDo = movesToDo + c0_2_from + c0_2_to;
			isMoving = true;
		}
	}

	private void c0_and_promote_or_castle()
	{
		if (c0_become.Length > 0)
		{
			movesToDo = movesToDo + "[" + c0_become + "]";
		}
	}

	private string c0_convE2(int c0_vertikali, int c0_horizontali)
	{
		return fromCharCode(96 + c0_horizontali) + c0_vertikali;
	}

	private string c0_convE777(string c0_verthoriz)
	{
		return fromCharCode(96 + parseInt(c0_verthoriz.Substring(1, 1))) + c0_verthoriz.Substring(0, 1);
	}

	private string c0_conv52(int c0_vertikali, int c0_horizontali)
	{
		return c0_vertikali.ToString() + c0_horizontali;
	}

	private string c0_convH888(string c0_at8)
	{
		int num = charCodeAt(c0_at8, 0) - 96;
		return parseInt(c0_at8.Substring(1, 1)).ToString() + num;
	}

	public void doMoveTo(string c0_Zstr1, string c0_Zstr2)
	{
		c0_moveto(c0_convH888(c0_Zstr1), c0_convH888(c0_Zstr2), true);
	}

	private void c0_moveto(string c0_from_at, string c0_to_at, bool c0_draw)
	{
		int num = parseInt(c0_from_at.Substring(0, 1));
		int num2 = parseInt(c0_from_at.Substring(1, 1));
		int num3 = parseInt(c0_to_at.Substring(0, 1));
		int num4 = parseInt(c0_to_at.Substring(1, 1));
		int num5 = curPositionList.IndexOf(c0_convE2(num, num2));
		string text = curPositionList.Substring(num5 - 2, 1);
		string text2 = curPositionList.Substring(num5 - 1, 1);
		string text3 = curPositionList;
		c0_lastmovepawn = 0;
		if (c0_draw)
		{
			c0_become = string.Empty;
		}
		if (c0_draw)
		{
			text3 = curPositionList;
			c0_just_move_piece(c0_convE2(num, num2), c0_convE2(num3, num4));
			curPositionList = text3;
		}
		int num6 = curPositionList.IndexOf(c0_convE2(num3, num4));
		if (num6 >= 0)
		{
			curPositionList = curPositionList.Substring(0, num6 - 2) + curPositionList.Substring(num6 + 3);
			if (!c0_wLRockmoved && c0_convE2(num3, num4) == "a1")
			{
				c0_wLRockmoved = true;
			}
			if (!c0_wRRockmoved && c0_convE2(num3, num4) == "h1")
			{
				c0_wRRockmoved = true;
			}
			if (!c0_bLRockmoved && c0_convE2(num3, num4) == "a8")
			{
				c0_bLRockmoved = true;
			}
			if (!c0_bRRockmoved && c0_convE2(num3, num4) == "h8")
			{
				c0_bRRockmoved = true;
			}
		}
		else
		{
			if (text2 == "R")
			{
				if (text == "w")
				{
					if (c0_convE2(num, num2) == "a1")
					{
						c0_wLRockmoved = true;
					}
					if (c0_convE2(num, num2) == "h1")
					{
						c0_wRRockmoved = true;
					}
				}
				else
				{
					if (c0_convE2(num, num2) == "a8")
					{
						c0_bLRockmoved = true;
					}
					if (c0_convE2(num, num2) == "h8")
					{
						c0_bRRockmoved = true;
					}
				}
			}
			if (text2 == "K")
			{
				if (!c0_wKingmoved && text == "w")
				{
					if (c0_convE2(num, num2) == "e1" && c0_convE2(num3, num4) == "g1")
					{
						if (c0_draw)
						{
							text3 = curPositionList;
							c0_just_move_piece("h1", "f1");
							curPositionList = text3;
						}
						curPositionList = curPositionList.Replace("h1", "f1");
						c0_w00 = true;
						c0_become = "0";
					}
					if (c0_convE2(num, num2) == "e1" && c0_convE2(num3, num4) == "c1")
					{
						if (c0_draw)
						{
							text3 = curPositionList;
							c0_just_move_piece("a1", "d1");
							curPositionList = text3;
						}
						curPositionList = curPositionList.Replace("a1", "d1");
						c0_w00 = true;
						c0_become = "0";
					}
					c0_wKingmoved = true;
				}
				if (!c0_bKingmoved && text == "b")
				{
					if (c0_convE2(num, num2) == "e8" && c0_convE2(num3, num4) == "g8")
					{
						if (c0_draw)
						{
							text3 = curPositionList;
							c0_just_move_piece("h8", "f8");
							curPositionList = text3;
						}
						curPositionList = curPositionList.Replace("h8", "f8");
						c0_b00 = true;
						c0_become = "0";
					}
					if (c0_convE2(num, num2) == "e8" && c0_convE2(num3, num4) == "c8")
					{
						if (c0_draw)
						{
							text3 = curPositionList;
							c0_just_move_piece("a8", "d8");
							curPositionList = text3;
						}
						curPositionList = curPositionList.Replace("a8", "d8");
						c0_b00 = true;
						c0_become = "0";
					}
					c0_bKingmoved = true;
				}
			}
		}
		if (text2 == "p")
		{
			if (num3 == 8 || num3 == 1)
			{
				if (c0_from_engine_become.Length > 0)
				{
					text2 = c0_from_engine_become;
				}
				else
				{
					Debug.Log("promote engine test");
					text2 = ((!c0_draw) ? "Q" : "Q");
				}
				if (c0_draw)
				{
					c0_become = text2;
				}
				curPositionList = curPositionList.Replace("p" + c0_convE2(num, num2), text2 + c0_convE2(num, num2));
			}
			if (num6 < 0 && num2 != num4)
			{
				if (c0_draw)
				{
					text3 = curPositionList;
					c0_clear_at(c0_convE2(num, num4));
					curPositionList = text3;
				}
				int num7 = curPositionList.IndexOf(c0_convE2(num, num4));
				curPositionList = curPositionList.Substring(0, num7 - 2) + curPositionList.Substring(num7 + 3);
			}
			if ((num == 2 && num3 == 4) || (num == 7 && num3 == 5))
			{
				c0_lastmovepawn = num2;
			}
		}
		curPositionList = curPositionList.Replace(c0_convE2(num, num2), c0_convE2(num3, num4));
		if (c0_draw)
		{
			curMovesList = curMovesList + c0_convE2(num, num2) + c0_convE2(num3, num4) + ((c0_become.Length <= 0) ? string.Empty : ("[" + c0_become + "]"));
			c0_and_promote_or_castle();
		}
	}

	public string getLastMove()
	{
		string result = string.Empty;
		if (curMovesList.Length > 0)
		{
			result = ((!(curMovesList.Substring(curMovesList.Length - 1, 1) == "]")) ? curMovesList.Substring(curMovesList.Length - 4, 4) : curMovesList.Substring(curMovesList.Length - 7, 7));
		}
		return result;
	}

	public void takeBack()
	{
		string startPosition = string.Empty;
		if (curMovesList.Length > 0)
		{
			startPosition = ((!(curMovesList.Substring(curMovesList.Length - 1, 1) == "]")) ? curMovesList.Substring(0, curMovesList.Length - 4) : curMovesList.Substring(0, curMovesList.Length - 7));
		}
		setStartPosition(startPosition);
	}

	private bool c0_D_is_empty(string c0_Zstr)
	{
		string text = c0_convH888(c0_Zstr);
		return c0_is_empty(parseInt(text.Substring(0, 1)), parseInt(text.Substring(1, 1)));
	}

	private bool c0_is_empty(int c0_Zvert, int c0_Zhoriz)
	{
		bool result = true;
		if (c0_Zvert < 1 || c0_Zvert > 8 || c0_Zhoriz < 1 || c0_Zhoriz > 8)
		{
			result = false;
		}
		else
		{
			int num = curPositionList.IndexOf(c0_convE2(c0_Zvert, c0_Zhoriz));
			if (num >= 0)
			{
				result = false;
			}
		}
		return result;
	}

	public string whatAt(string c0_Zstr1)
	{
		string result = string.Empty;
		int num = curPositionList.IndexOf(c0_Zstr1);
		if (num >= 0)
		{
			result = curPositionList.Substring(num - 2, 2);
		}
		return result;
	}

	private bool c0_D_is_enemy(string c0_Zstr, string c0_mycolor)
	{
		string text = c0_convH888(c0_Zstr);
		return c0_is_enemy(parseInt(text.Substring(0, 1)), parseInt(text.Substring(1, 1)), c0_mycolor);
	}

	private bool c0_is_enemy(int c0_Zvert, int c0_Zhoriz, string c0_mycolor)
	{
		bool result = false;
		if (c0_Zvert >= 1 && c0_Zvert <= 8 && c0_Zhoriz >= 1 && c0_Zhoriz <= 8)
		{
			int num = curPositionList.IndexOf(c0_convE2(c0_Zvert, c0_Zhoriz));
			if (num >= 0 && curPositionList.Substring(num - 2, 1) != c0_mycolor)
			{
				result = true;
			}
		}
		return result;
	}

	private bool c0_D_is_emptyline(string c0_Zstr1, string c0_Zstr2)
	{
		string text = c0_convH888(c0_Zstr1);
		string text2 = c0_convH888(c0_Zstr2);
		return c0_is_emptyline(parseInt(text.Substring(0, 1)), parseInt(text.Substring(1, 1)), parseInt(text2.Substring(0, 1)), parseInt(text2.Substring(1, 1)));
	}

	private bool c0_is_emptyline(int c0_Zvert, int c0_Zhoriz, int c0_Zvert2, int c0_Zhoriz2)
	{
		bool result = true;
		int num = c0_Zvert2 - c0_Zvert;
		if (num < 0)
		{
			num = -1;
		}
		else if (num > 0)
		{
			num = 1;
		}
		int num2 = c0_Zhoriz2 - c0_Zhoriz;
		if (num2 < 0)
		{
			num2 = -1;
		}
		else if (num2 > 0)
		{
			num2 = 1;
		}
		int num3 = c0_Zvert + num;
		for (int i = c0_Zhoriz + num2; num3 != c0_Zvert2 || i != c0_Zhoriz2; i += num2)
		{
			if (!c0_is_empty(num3, i))
			{
				result = false;
				break;
			}
			num3 += num;
		}
		return result;
	}

	public string getKingPos(string c0_ZKcolor)
	{
		int num = curPositionList.IndexOf(c0_ZKcolor + "K");
		int c0_horizontali = charCodeAt(curPositionList.Substring(num + 2, 1), 0) - 96;
		int c0_vertikali = parseInt(curPositionList.Substring(num + 3, 1));
		return c0_convE2(c0_vertikali, c0_horizontali);
	}

	public bool isCheckToKing(string c0_ZKcolor)
	{
		return c0_is_check_to_king(c0_ZKcolor);
	}

	private bool c0_is_check_to_king(string c0_ZKcolor)
	{
		bool result = false;
		int num = curPositionList.IndexOf(c0_ZKcolor + "K");
		int num2 = charCodeAt(curPositionList.Substring(num + 2, 1), 0) - 96;
		string c0_to_at = parseInt(curPositionList.Substring(num + 3, 1)).ToString() + num2;
		for (int i = 0; curPositionList.Length > i; i += 5)
		{
			string text = curPositionList.Substring(i, 1);
			if (text != c0_ZKcolor)
			{
				int num3 = charCodeAt(curPositionList.Substring(i + 2, 1), 0) - 96;
				string text2 = parseInt(curPositionList.Substring(i + 3, 1)).ToString() + num3;
				if (c0_can_be_moved(text2, c0_to_at, true))
				{
					inCheckFromPlace = c0_convE777(text2);
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool c0_is_attacked_king_before_move(string c0_Qfrom_at, string c0_Qto_at, string c0_Qcolor)
	{
		bool result = false;
		string text = curPositionList;
		TURN tURN = curMovingSide;
		bool flag = c0_wKingmoved;
		bool flag2 = c0_bKingmoved;
		bool flag3 = c0_wLRockmoved;
		bool flag4 = c0_wRRockmoved;
		bool flag5 = c0_bLRockmoved;
		bool flag6 = c0_bRRockmoved;
		bool flag7 = c0_w00;
		bool flag8 = c0_b00;
		string text2 = c0_become;
		int num = c0_lastmovepawn;
		c0_moveto(c0_Qfrom_at, c0_Qto_at, false);
		curMovingSide = ((curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
		if (c0_is_check_to_king(c0_Qcolor))
		{
			result = true;
		}
		curPositionList = text;
		curMovingSide = tURN;
		c0_wKingmoved = flag;
		c0_bKingmoved = flag2;
		c0_wLRockmoved = flag3;
		c0_wRRockmoved = flag4;
		c0_bLRockmoved = flag5;
		c0_bRRockmoved = flag6;
		c0_lastmovepawn = num;
		c0_w00 = flag7;
		c0_b00 = flag8;
		c0_become = text2;
		return result;
	}

	public bool isMateToKing(string c0_ZKcolor)
	{
		return c0_is_mate_to_king(c0_ZKcolor, false);
	}

	private bool c0_is_mate_to_king(string c0_ZKcolor, bool c0_just_mate)
	{
		bool flag = false;
		if (c0_just_mate || c0_is_check_to_king(c0_ZKcolor))
		{
			int num = 0;
			flag = true;
			while (flag && curPositionList.Length > num)
			{
				string text = curPositionList.Substring(num, 1);
				if (text == c0_ZKcolor)
				{
					int num2 = charCodeAt(curPositionList.Substring(num + 2, 1), 0) - 96;
					string c0_from_at = parseInt(curPositionList.Substring(num + 3, 1)).ToString() + num2;
					int num3 = 1;
					while (flag && num3 <= 8)
					{
						int num4 = 1;
						while (flag && num4 <= 8)
						{
							string c0_to_at = num3.ToString() + num4;
							if (c0_can_be_moved(c0_from_at, c0_to_at, false))
							{
								flag = false;
								break;
							}
							num4++;
						}
						num3++;
					}
				}
				num += 5;
			}
		}
		return flag;
	}

	public bool isPateToKing(string c0_ZWcolor)
	{
		return c0_is_pate_to_king(c0_ZWcolor) && !c0_is_mate_to_king(c0_ZWcolor, false);
	}

	private bool c0_is_pate_to_king(string c0_ZWcolor)
	{
		bool flag = true;
		int num = 0;
		while (flag && curPositionList.Length > num)
		{
			string text = curPositionList.Substring(num, 1);
			if (text == c0_ZWcolor)
			{
				int num2 = charCodeAt(curPositionList.Substring(num + 2, 1), 0) - 96;
				string c0_from_at = parseInt(curPositionList.Substring(num + 3, 1)).ToString() + num2;
				int num3 = 1;
				while (flag && num3 <= 8)
				{
					int num4 = 1;
					while (flag && num4 <= 8)
					{
						string c0_to_at = num3.ToString() + num4;
						if (c0_can_be_moved(c0_from_at, c0_to_at, false))
						{
							flag = false;
							break;
						}
						num4++;
					}
					num3++;
				}
			}
			num += 5;
		}
		return flag;
	}

	public bool dCanBeMoved(string c0_Zstr1, string c0_Zstr2)
	{
		return c0_can_be_moved(c0_convH888(c0_Zstr1), c0_convH888(c0_Zstr2), false);
	}

	private bool c0_can_be_moved(string c0_from_at, string c0_to_at, bool c0_just_move_or_eat)
	{
		bool flag = false;
		int num = parseInt(c0_from_at.Substring(0, 1));
		int num2 = parseInt(c0_from_at.Substring(1, 1));
		int num3 = parseInt(c0_to_at.Substring(0, 1));
		int num4 = parseInt(c0_to_at.Substring(1, 1));
		int num5 = curPositionList.IndexOf(c0_convE2(num, num2));
		if (num5 >= 0)
		{
			string text = curPositionList.Substring(num5 - 2, 1);
			string text2 = curPositionList.Substring(num5 - 1, 1);
			if (c0_is_empty(num3, num4) || c0_is_enemy(num3, num4, text))
			{
				int num6 = num3 - num;
				if (num6 < 0)
				{
					num6 = -num6;
				}
				int num7 = num4 - num2;
				if (num7 < 0)
				{
					num7 = -num7;
				}
				if (text2 == "p")
				{
					int num8 = ((text == "w") ? 1 : (-1));
					if (num4 == num2)
					{
						if ((num3 == num + num8 && c0_is_empty(num3, num4)) || (text == "w" && num3 == 4 && num == 2 && c0_is_empty(3, num4) && c0_is_empty(4, num4)) || (text == "b" && num3 == 5 && num == 7 && c0_is_empty(5, num4) && c0_is_empty(6, num4)))
						{
							flag = true;
						}
					}
					else if ((num4 == num2 + 1 || num4 == num2 - 1) && num3 == num + num8 && (c0_is_enemy(num3, num4, text) || (c0_lastmovepawn == num4 && ((text == "w" && num3 == 6) || (text == "b" && num3 == 3)))))
					{
						flag = true;
					}
				}
				if (text2 == "N" && num6 + num7 == 3 && num6 != 0 && num7 != 0)
				{
					flag = true;
				}
				if (text2 == "B" && num6 > 0 && num6 == num7 && c0_is_emptyline(num, num2, num3, num4))
				{
					flag = true;
				}
				if (text2 == "R" && (num6 == 0 || num7 == 0) && num6 != num7 && c0_is_emptyline(num, num2, num3, num4))
				{
					flag = true;
				}
				if (text2 == "Q" && (num6 == 0 || num7 == 0 || num6 == num7) && c0_is_emptyline(num, num2, num3, num4))
				{
					flag = true;
				}
				if (text2 == "K")
				{
					if ((num6 == 0 && num7 == 1) || (num7 == 0 && num6 == 1) || (num7 == 1 && num6 == 1))
					{
						flag = true;
					}
					else if (!c0_just_move_or_eat && !c0_is_check_to_king(text) && !c0_fischer)
					{
						if (text == "w")
						{
							if (!c0_wKingmoved && num == 1 && num2 == 5 && num3 == 1 && ((num4 == 7 && !c0_wRRockmoved && c0_is_empty(1, 6) && c0_is_empty(1, 7) && !c0_is_attacked_king_before_move("15", "16", text) && !c0_is_attacked_king_before_move("15", "17", text)) || (num4 == 3 && !c0_wLRockmoved && c0_is_empty(1, 2) && c0_is_empty(1, 3) && c0_is_empty(1, 4) && !c0_is_attacked_king_before_move("15", "14", text) && !c0_is_attacked_king_before_move("15", "13", text))))
							{
								flag = true;
							}
						}
						else if (!c0_bKingmoved && num == 8 && num2 == 5 && num3 == 8 && ((num4 == 7 && !c0_bRRockmoved && c0_is_empty(8, 6) && c0_is_empty(8, 7) && !c0_is_attacked_king_before_move("85", "86", text) && !c0_is_attacked_king_before_move("85", "87", text)) || (num4 == 3 && !c0_bLRockmoved && c0_is_empty(8, 2) && c0_is_empty(8, 3) && c0_is_empty(8, 4) && !c0_is_attacked_king_before_move("85", "84", text) && !c0_is_attacked_king_before_move("85", "83", text))))
						{
							flag = true;
						}
					}
				}
				if (!c0_just_move_or_eat && flag)
				{
					flag = !c0_is_attacked_king_before_move(c0_from_at, c0_to_at, text);
				}
			}
		}
		return flag;
	}

	private string c0_ReplaceAll(string Source, string stringToFind, string stringToReplace)
	{
		string text = Source;
		for (int num = text.IndexOf(stringToFind); num != -1; num = text.IndexOf(stringToFind))
		{
			text = text.Replace(stringToFind, stringToReplace);
		}
		return text;
	}

	private void c0_PG_gettable()
	{
		c0_PGN_header = new List<string>();
		PGN_text = c0_ReplaceAll(PGN_text, "  ", " ");
		string text = PGN_text;
		while (true)
		{
			int num = text.IndexOf("[");
			if (num < 0)
			{
				break;
			}
			int num2 = text.IndexOf("(");
			int num3 = text.IndexOf("{");
			if ((num2 >= 0 && num2 < num) || (num3 >= 0 && num3 < num))
			{
				break;
			}
			string text2 = text.Substring(num + 1);
			text2 = text2.Substring(0, text2.IndexOf("]"));
			text = text.Substring(num + text2.Length + 2);
			c0_PGN_header.Add(text2);
			text2 = c0_ReplUrl(text2);
			text2 = c0_ReplaceAll(text2, "'", string.Empty);
			text2 = c0_ReplaceAll(text2, c0_peka, string.Empty);
			text2 = c0_ReplaceAll(text2, "–", "-");
			string text3 = text2.ToUpper();
			int num4 = text3.IndexOf("SETUP ");
			if (num4 >= 0 && num4 < 3)
			{
				c0_fischer = text2.Substring(num4 + 6, 1) == "1";
			}
			int num5 = text3.IndexOf("FEN ");
			if (num5 >= 0 && num5 < 3 && startFEN.Length == 0)
			{
				startFEN = text2.Substring(num5 + 4);
				setStartPosition(string.Empty);
			}
		}
		text = c0_ReplUrl(text);
		c0_errflag = c0_PG_parseString(text);
		if (c0_fischer && c0_fischer_cst.Length > 0)
		{
			c0_fischer_adjustmoved();
		}
	}

	private string c0_ReplUrl(string str)
	{
		string text = str;
		while (true)
		{
			string text2 = string.Empty;
			int num = text.IndexOf("http://");
			if (num >= 0)
			{
				text2 = "HTTP://" + text.Substring(num + 7);
			}
			else
			{
				num = text.IndexOf("https://");
				if (num >= 0)
				{
					text2 = "HTTPS://" + text.Substring(num + 8);
				}
			}
			if (text2.Length > 0)
			{
				int num2 = text2.IndexOf(" ");
				if (num2 >= 0)
				{
					text2 = text2.Substring(0, num2);
				}
				text = text.Substring(0, num) + "<a href='" + text2 + "' target='blank' >link»</a>" + text.Substring(num + text2.Length);
				continue;
			}
			break;
		}
		text = c0_ReplaceAll(text, "HTTP://", "http://");
		return c0_ReplaceAll(text, "HTTPS://", "https://");
	}

	public string getMovesFromPGN(string c0_PGN_str)
	{
		PGN_text = c0_PGN_str;
		c0_PG_gettable();
		return c0_PG_1;
	}

	private bool c0_PG_parseString(string str)
	{
		bool result = false;
		int num = 1;
		string empty = string.Empty;
		string text = "w";
		string text2 = "[1:0][1-0][1 : 0][1 - 0][0:1][0-1][0 : 1][0 - 1][1/2][1 / 2] [0.5:0.5][1/2:1/2][1/2-1/2][1/2 - 1/2][1/2 : 1/2][*]";
		string empty2 = string.Empty;
		c0_PG_1 = string.Empty;
		if (c0_NAGs.Length == 0)
		{
			c0_NAGs_define();
		}
		string text3 = curPositionList;
		TURN tURN = curMovingSide;
		bool flag = c0_wKingmoved;
		bool flag2 = c0_bKingmoved;
		bool flag3 = c0_wLRockmoved;
		bool flag4 = c0_wRRockmoved;
		bool flag5 = c0_bLRockmoved;
		bool flag6 = c0_bRRockmoved;
		bool flag7 = c0_w00;
		bool flag8 = c0_b00;
		string text4 = c0_become;
		string text5 = c0_from_engine_become;
		int num2 = c0_lastmovepawn;
		string text6 = curMovesList;
		if (startFEN.Length > 0)
		{
			str = "{[FEN " + startFEN + "]} " + str;
			if (curMovingSide == TURN.PLAYER_2)
			{
				text = "b";
			}
		}
		else
		{
			curPositionList = "wpa2,wpb2,wpc2,wpd2,wpe2,wpf2,wpg2,wph2,wRa1,wNb1,wBc1,wQd1,wKe1,wBf1,wNg1,wRh1,bpa7,bpb7,bpc7,bpd7,bpe7,bpf7,bpg7,bph7,bRa8,bNb8,bBc8,bQd8,bKe8,bBf8,bNg8,bRh8,";
			curMovesList = string.Empty;
			c0_wKingmoved = false;
			c0_bKingmoved = false;
			c0_wLRockmoved = false;
			c0_wRRockmoved = false;
			c0_bLRockmoved = false;
			c0_bRRockmoved = false;
			c0_w00 = false;
			c0_b00 = false;
			c0_lastmovepawn = 0;
			curMovingSide = TURN.PLAYER_1;
		}
		c0_become = string.Empty;
		c0_from_engine_become = string.Empty;
		string text7 = "0123456789";
		int num3 = 0;
		string empty3 = string.Empty;
		int num4 = str.IndexOf(".") - 1;
		if (num4 >= 0)
		{
			string empty4 = string.Empty;
			empty4 = string.Empty;
			while (num4 >= 0)
			{
				string text8 = str.Substring(num4, 1);
				if (text7.IndexOf(text8) < 0)
				{
					break;
				}
				empty4 = text8 + empty4;
				num4--;
			}
		}
		int num5 = str.Length;
		while (num5 > 0 && !(str.Substring(num5 - 1) != " "))
		{
			num5--;
		}
		str = str.Substring(0, num5);
		int num6 = -1;
		int num7 = 0;
		string empty5 = string.Empty;
		string empty6 = string.Empty;
		int num8 = 0;
		for (num5 = 0; num5 < str.Length; num5++)
		{
			if (num6 < num5)
			{
				num6 = num5;
				num7 = 0;
			}
			else if (num6 <= num5)
			{
				num7++;
			}
			if (num7 > 50)
			{
				if (c0_PG_viewer)
				{
					Debug.Log("Sorry, can't parse this PGN! Errors inside.");
				}
				result = true;
				break;
			}
			string text9 = str.Substring(num5, 1);
			while (text9 == " " && num5 + 1 < str.Length && str.Substring(num5 + 1, 1) == " ")
			{
				num5++;
				text9 = str.Substring(num5, 1);
			}
			if (text9 == " " && num5 + 1 < str.Length && "{([$".IndexOf(str.Substring(num5 + 1, 1)) >= 0)
			{
				num5++;
				text9 = str.Substring(num5, 1);
			}
			empty2 = string.Empty;
			if (text9 == "$")
			{
				empty5 = str.Substring(num5, 3);
				for (num3 = 0; num3 < empty5.Length; num3++)
				{
					text9 = empty5.Substring(num3, 1);
					if (text7.IndexOf(text9) < 0)
					{
						empty5 = empty5.Substring(0, num3);
						break;
					}
				}
				if (empty5.Length > 0)
				{
					empty6 = string.Empty;
					num8 = c0_NAGs.IndexOf("[" + empty5 + "]");
					if (num8 >= 0)
					{
						empty6 = c0_NAGs.Substring(num8 + empty5.Length + 3);
						empty6 = empty6.Substring(0, empty6.IndexOf("[") - 1);
					}
					else
					{
						empty6 = "Nag:" + empty5;
					}
					str = str.Substring(0, num5) + "{[" + empty6 + "]}" + str.Substring(num5 + empty5.Length + 1);
				}
				text9 = str.Substring(num5, 1);
			}
			switch (text9)
			{
			case "{":
			case "(":
			{
				int num13 = 1;
				string text11 = ((!(text9 == "{")) ? ")" : "}");
				empty2 = text9;
				for (num5++; num5 < str.Length; num5++)
				{
					if (num13 <= 0)
					{
						break;
					}
					string text12 = str.Substring(num5, 1);
					empty2 += text12;
					if (text12 == text9)
					{
						num13++;
					}
					if (text12 == text11)
					{
						num13--;
					}
					if (num5 + 1 == str.Length && num13 > 0)
					{
						empty2 += text11;
					}
				}
				if (empty2.Length > 0)
				{
					while (true)
					{
						int num14 = empty2.IndexOf("$");
						if (num14 < 0)
						{
							break;
						}
						empty5 = empty2.Substring(num14 + 1, 3);
						for (num3 = 0; num3 < empty5.Length; num3++)
						{
							text9 = empty5.Substring(num3, 1);
							if (text7.IndexOf(text9) < 0)
							{
								empty5 = empty5.Substring(0, num3);
								break;
							}
						}
						if (empty5.Length > 0)
						{
							empty6 = string.Empty;
							num8 = c0_NAGs.IndexOf("[" + empty5 + "]");
							if (num8 >= 0)
							{
								empty6 = c0_NAGs.Substring(num8 + empty5.Length + 3);
								empty6 = empty6.Substring(0, empty6.IndexOf("[") - 1);
							}
							else
							{
								empty6 = "Nag:" + empty5;
							}
							empty2 = empty2.Substring(0, num14) + "[" + empty6 + "]" + empty2.Substring(num14 + empty5.Length + 1);
							continue;
						}
						break;
					}
				}
				if (text == "b")
				{
					for (int i = num5; i < num5 + 15; i++)
					{
						string value = str.Substring(i, 1);
						if ("{([$".IndexOf(value) >= 0)
						{
							break;
						}
						if (str.Substring(i, 3) == "...")
						{
							num5 = i + 3;
							break;
						}
					}
				}
				num5--;
				continue;
			}
			case " ":
				if (text == "b")
				{
					goto case ".";
				}
				goto default;
			case ".":
			{
				empty = string.Empty;
				for (; num5 < str.Length && (str.Substring(num5, 1) == " " || str.Substring(num5, 1) == "."); num5++)
				{
				}
				text9 = str.Substring(num5, 1);
				for (; num5 < str.Length; num5++)
				{
					text9 = str.Substring(num5, 1);
					if (text9 == " ")
					{
						break;
					}
					empty += text9;
				}
				if (empty.Length <= 0 || empty.IndexOf("Z0") >= 0)
				{
					continue;
				}
				if (text2.IndexOf(empty) >= 0)
				{
					break;
				}
				string text10 = c0_from_Crafty_standard(empty, text);
				if (text10.Length == 0)
				{
					if (c0_PG_viewer)
					{
						Debug.Log("Can't parse this PGN! move:" + num + "." + text + " " + empty);
					}
					result = true;
					break;
				}
				int num9 = charCodeAt(text10.Substring(0, 1), 0) - 96;
				int num10 = parseInt(text10.Substring(1, 1));
				int num11 = charCodeAt(text10.Substring(2, 1), 0) - 96;
				int num12 = parseInt(text10.Substring(3, 1));
				string c0_from_at = num10.ToString() + num9;
				string c0_to_at = num12.ToString() + num11;
				if (text10.Length > 4 && text10.Substring(4, 1) == "[")
				{
					c0_from_engine_become = text10.Substring(5, 1);
				}
				else
				{
					c0_from_engine_become = "Q";
				}
				if (c0_fischer)
				{
					c0_fischer_cstl_move(text10, false);
				}
				else
				{
					c0_moveto(c0_from_at, c0_to_at, false);
				}
				curMovingSide = ((curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
				c0_PG_1 += text10;
				c0_from_engine_become = string.Empty;
				c0_become = string.Empty;
				if (text == "w")
				{
					text = "b";
					num5--;
				}
				else
				{
					text = "w";
					num++;
				}
				if (text == "w" && str.Length - num5 < 10)
				{
					empty3 = str.Substring(num5 + 1);
					while (empty3.Length > 0 && empty3.Substring(0, 1) == " ")
					{
						empty3 = empty3.Substring(1);
					}
					if (empty3.Length > 0 && text2.IndexOf(empty3) >= 0)
					{
						break;
					}
					continue;
				}
				continue;
			}
			default:
				if (str.Length - num5 >= 10)
				{
					continue;
				}
				empty3 = str.Substring(num5);
				while (empty3.Length > 0 && empty3.Substring(0, 1) == " ")
				{
					empty3 = empty3.Substring(1);
				}
				if (empty3.Length <= 0 || text2.IndexOf(empty3) < 0)
				{
					continue;
				}
				break;
			}
			break;
		}
		curPositionList = text3;
		curMovingSide = tURN;
		c0_wKingmoved = flag;
		c0_bKingmoved = flag2;
		c0_wLRockmoved = flag3;
		c0_wRRockmoved = flag4;
		c0_bLRockmoved = flag5;
		c0_bRRockmoved = flag6;
		c0_w00 = flag7;
		c0_b00 = flag8;
		c0_become = text4;
		c0_from_engine_become = text5;
		c0_lastmovepawn = num2;
		curMovesList = text6;
		return result;
	}

	private string c0_from_Crafty_standard(string c0_move, string c0_color47)
	{
		c0_move = c0_ReplaceAll(c0_move, "ep", string.Empty);
		c0_move = c0_ReplaceAll(c0_move, "8Q", "8=Q");
		c0_move = c0_ReplaceAll(c0_move, "8R", "8=R");
		c0_move = c0_ReplaceAll(c0_move, "8B", "8=B");
		c0_move = c0_ReplaceAll(c0_move, "8N", "8=N");
		c0_move = c0_ReplaceAll(c0_move, "1Q", "1=Q");
		c0_move = c0_ReplaceAll(c0_move, "1R", "1=R");
		c0_move = c0_ReplaceAll(c0_move, "1B", "1=B");
		c0_move = c0_ReplaceAll(c0_move, "1N", "1=N");
		string text = string.Empty;
		int num = c0_move.IndexOf("=");
		string text2 = c0_fischer_cst_fCr(c0_move);
		if (text2.Length > 0)
		{
			return text2;
		}
		if (c0_move.Length > 4 && (c0_move.Substring(0, 5) == "O-O-O" || c0_move.Substring(0, 5) == "0-0-0"))
		{
			if (c0_color47 == "w")
			{
				if (curPositionList.IndexOf("wKc1") < 0 && c0_can_be_moved("15", "13", false))
				{
					text2 = "e1c1[0]";
				}
			}
			else if (curPositionList.IndexOf("bKc8") < 0 && c0_can_be_moved("85", "83", false))
			{
				text2 = "e8c8[0]";
			}
		}
		else if (c0_move.Length > 2 && (c0_move.Substring(0, 3) == "O-O" || c0_move.Substring(0, 3) == "0-0"))
		{
			if (c0_color47 == "w")
			{
				if (curPositionList.IndexOf("wKg1") < 0 && c0_can_be_moved("15", "17", false))
				{
					text2 = "e1g1[0]";
				}
			}
			else if (curPositionList.IndexOf("bKg8") < 0 && c0_can_be_moved("85", "87", false))
			{
				text2 = "e8g8[0]";
			}
		}
		else if ("{ab}{ba}{bc}{cb}{cd}{dc}{de}{ed}{ef}{fe}{fg}{gf}{gh}{hg}".IndexOf(c0_move.Substring(0, 2)) >= 0)
		{
			int num2 = charCodeAt(c0_move, 0) - 96;
			int num3 = charCodeAt(c0_move, 1) - 96;
			for (int i = 0; curPositionList.Length > i; i += 5)
			{
				string text3 = curPositionList.Substring(i, 1);
				string text4 = curPositionList.Substring(i + 1, 1);
				int num4 = charCodeAt(curPositionList.Substring(i + 2, 1), 0) - 96;
				int num5 = parseInt(curPositionList.Substring(i + 3, 1));
				int num6 = num5 + ((c0_color47 == "w") ? 1 : (-1));
				string text5 = num5.ToString() + num4;
				string text6 = num6.ToString() + num3;
				if (text3 == c0_color47 && text4 == "p" && num2 == num4 && c0_can_be_moved(text5, text6, false))
				{
					text2 = c0_convE777(text5) + c0_convE777(text6);
					break;
				}
			}
			if (num >= 0)
			{
				text = "[" + c0_move.Substring(num + 1, 1) + "]";
			}
			text2 += text;
		}
		else
		{
			int length = c0_move.Length;
			string text7 = c0_move.Substring(0, 1);
			switch (text7)
			{
			case "N":
			case "B":
			case "R":
			case "Q":
			case "K":
				c0_move = c0_move.Substring(1);
				break;
			default:
				text7 = "p";
				break;
			}
			if (num >= 0)
			{
				text = "[" + c0_move.Substring(num + 1, 1) + "]";
				c0_move = c0_move.Substring(0, num);
			}
			c0_move = c0_ReplaceAll(c0_move, "+", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "-", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "x", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "X", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "#", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "!", string.Empty);
			c0_move = c0_ReplaceAll(c0_move, "?", string.Empty);
			length = c0_move.Length;
			length--;
			string text8 = c0_move.Substring(length - 1, 2);
			int num7 = parseInt(c0_move.Substring(length--, 1));
			int num8 = charCodeAt(c0_move.Substring(length--, 1), 0) - 96;
			string c0_to_at = num7.ToString() + num8;
			int num9;
			if (length >= 0)
			{
				num9 = parseInt(c0_move.Substring(length, 1));
				if (num9 < 1 || num9 > 8)
				{
					num9 = 0;
				}
				else
				{
					length--;
				}
			}
			else
			{
				num9 = 0;
			}
			int num10;
			if (length >= 0)
			{
				num10 = charCodeAt(c0_move.Substring(length--, 1), 0) - 96;
				if (num10 < 1 || num10 > 8)
				{
					num10 = 0;
				}
			}
			else
			{
				num10 = 0;
			}
			for (int j = 0; curPositionList.Length > j; j += 5)
			{
				string text9 = curPositionList.Substring(j, 1);
				string text10 = curPositionList.Substring(j + 1, 1);
				int num11 = charCodeAt(curPositionList.Substring(j + 2, 1), 0) - 96;
				int num12 = parseInt(curPositionList.Substring(j + 3, 1));
				string c0_from_at = num12.ToString() + num11;
				string text11 = curPositionList.Substring(j + 2, 2);
				if (text9 == c0_color47 && text7 == text10 && (num9 == 0 || num9 == num12) && (num10 == 0 || num10 == num11) && c0_can_be_moved(c0_from_at, c0_to_at, false))
				{
					text2 = text11 + text8 + text;
					break;
				}
			}
		}
		return text2;
	}

	public string getFEN()
	{
		int num = 8;
		int num2 = 1;
		string text = string.Empty;
		int num3 = 0;
		int num4 = 0;
		num = 8;
		while (num >= 1)
		{
			for (num2 = 1; num2 <= 8; num2++)
			{
				string value = fromCharCode(96 + num2) + num;
				num4 = curPositionList.IndexOf(value);
				if (num4 >= 0)
				{
					if (num3 > 0)
					{
						text += num3;
						num3 = 0;
					}
					string text2 = curPositionList.Substring(num4 - 1, 1);
					string text3 = curPositionList.Substring(num4 - 2, 1);
					text = ((!(text3 == "w")) ? (text + text2.ToLower()) : (text + text2.ToUpper()));
				}
				else
				{
					num3++;
				}
			}
			if (num3 > 0)
			{
				text += num3;
				num3 = 0;
			}
			num--;
			if (num < 1)
			{
				break;
			}
			text += "/";
		}
		text = text + " " + ((curMovingSide != TURN.PLAYER_1) ? "b" : "w") + " ";
		if ((c0_w00 || c0_wKingmoved || (c0_wLRockmoved && c0_wRRockmoved)) && (c0_b00 || c0_bKingmoved || (c0_bLRockmoved && c0_bRRockmoved)))
		{
			text += "- ";
		}
		else
		{
			if (!c0_w00 && !c0_wKingmoved && !c0_wLRockmoved)
			{
				text += "Q";
			}
			if (!c0_w00 && !c0_wKingmoved && !c0_wRRockmoved)
			{
				text += "K";
			}
			if (!c0_b00 && !c0_bKingmoved && !c0_bLRockmoved)
			{
				text += "q";
			}
			if (!c0_b00 && !c0_bKingmoved && !c0_bRRockmoved)
			{
				text += "k";
			}
			text += " ";
		}
		string text4 = "-";
		if (c0_lastmovepawn > 0)
		{
			string text5 = curMovesList.Substring(curMovesList.Length - 4, 4);
			num = charCodeAt(text5, 1);
			if (text5.Substring(0, 1) == text5.Substring(2, 1) && charCodeAt(text5, 0) - 96 == c0_lastmovepawn && ((text5.Substring(1, 1) == "7" && text5.Substring(3, 1) == "5") || (text5.Substring(1, 1) == "2" && text5.Substring(3, 1) == "4")))
			{
				num4 = curPositionList.IndexOf(text5.Substring(2, 2));
				if (num4 >= 0 && curPositionList.Substring(num4 - 1, 1) == "p")
				{
					text4 = text5.Substring(0, 1);
					text4 = ((!(text5.Substring(1, 1) == "7")) ? (text4 + "3") : (text4 + "6"));
				}
			}
		}
		text = text + text4 + " ";
		text += "0 ";
		float num5 = 1f;
		int num6 = 0;
		while (num6 < curMovesList.Length)
		{
			num6 += 4;
			if (curMovesList.Length > num6 && curMovesList.Substring(num6, 1) == "[")
			{
				num6 += 3;
			}
			num5 += 0.5f;
		}
		return text + parseInt(Math.Floor(num5).ToString()) + " ";
	}

	private void setFEN(string c0_fen_str)
	{
		int num = 8;
		int num2 = 1;
		string text = string.Empty;
		string text2 = string.Empty;
		int i;
		for (i = 0; i < c0_fen_str.Length; i++)
		{
			string text3 = c0_fen_str.Substring(i, 1);
			if (text3 == " ")
			{
				break;
			}
			int num3 = parseInt(text3);
			if (num3 >= 1 && num3 <= 8)
			{
				for (int j = 1; j <= num3; j++)
				{
					text += ".";
				}
			}
			else
			{
				text += text3;
			}
		}
		text = text + " " + c0_fen_str.Substring(i);
		for (i = 0; i < text.Length; i++)
		{
			string text3 = text.Substring(i, 1);
			if (text3 == " ")
			{
				break;
			}
			string text4 = fromCharCode(96 + num2) + num;
			string text5 = " ";
			switch (text3)
			{
			case "p":
			case "n":
			case "b":
			case "r":
			case "q":
			case "k":
				text5 = "b";
				break;
			}
			switch (text3)
			{
			case "P":
			case "N":
			case "B":
			case "R":
			case "Q":
			case "K":
				text5 = "w";
				break;
			}
			if (text5 != " ")
			{
				text3 = ((!(text3 == "P") && !(text3 == "p")) ? text3.ToUpper() : "p");
				string text6 = text2;
				text2 = text6 + text5 + text3 + text4 + ";";
			}
			if (text3 == "/")
			{
				if (num2 > 1)
				{
					num--;
					num2 = 1;
				}
			}
			else
			{
				num2++;
				if (num2 > 8)
				{
					num2 = 1;
					num--;
				}
			}
			if (num < 1)
			{
				break;
			}
		}
		for (; i < text.Length && !(text.Substring(i, 1) == " "); i++)
		{
		}
		for (; i < text.Length && !(text.Substring(i, 1) != " "); i++)
		{
		}
		TURN c0_s = TURN.PLAYER_1;
		if (i < text.Length && text.Substring(i, 1) == "b")
		{
			c0_s = TURN.PLAYER_2;
		}
		for (; i < text.Length && !(text.Substring(i, 1) == " "); i++)
		{
		}
		for (; i < text.Length && !(text.Substring(i, 1) != " "); i++)
		{
		}
		bool c0_wK = false;
		bool c0_wLR = false;
		bool c0_wRR = false;
		bool c0_w_ = false;
		bool c0_bK = false;
		bool c0_bLR = false;
		bool c0_bRR = false;
		bool c0_b_ = false;
		string text7 = "-";
		if (i < text.Length)
		{
			text7 = text.Substring(i);
			int num4 = text7.IndexOf(" ");
			if (num4 >= 0)
			{
				text7 = text7.Substring(0, num4);
			}
		}
		if (text7.IndexOf("K") < 0)
		{
			c0_wRR = true;
		}
		if (text7.IndexOf("Q") < 0)
		{
			c0_wLR = true;
		}
		if (text7.IndexOf("k") < 0)
		{
			c0_bRR = true;
		}
		if (text7.IndexOf("q") < 0)
		{
			c0_bLR = true;
		}
		if (text7.IndexOf("-") >= 0)
		{
			c0_wK = true;
			c0_bK = true;
		}
		c0_fisch_castl_save(text7, text2);
		for (; i < text.Length && !(text.Substring(i, 1) == " "); i++)
		{
		}
		for (; i < text.Length && !(text.Substring(i, 1) != " "); i++)
		{
		}
		text7 = "-";
		if (i < text.Length)
		{
			text7 = text.Substring(i, 1);
		}
		int c0_elpas = 0;
		if (text7.IndexOf("-") < 0)
		{
			c0_elpas = charCodeAt(text7, 0) - 96;
		}
		for (; i < text.Length && !(text.Substring(i, 1) == " "); i++)
		{
		}
		for (; i < text.Length && !(text.Substring(i, 1) != " "); i++)
		{
		}
		setBoardSituation(text2, c0_wK, c0_wLR, c0_wRR, c0_w_, c0_bK, c0_bLR, c0_bRR, c0_b_, c0_elpas, curMovesList, c0_s);
	}

	public string putToPGN(string c0_moves_str)
	{
		if (c0_moves_str.Length == 0)
		{
			c0_moves_str = curMovesList;
		}
		c0_errflag = false;
		string text = curPositionList;
		TURN tURN = curMovingSide;
		bool flag = c0_wKingmoved;
		bool flag2 = c0_bKingmoved;
		bool flag3 = c0_wLRockmoved;
		bool flag4 = c0_wRRockmoved;
		bool flag5 = c0_bLRockmoved;
		bool flag6 = c0_bRRockmoved;
		bool flag7 = c0_w00;
		bool flag8 = c0_b00;
		string text2 = c0_become;
		string text3 = c0_from_engine_become;
		int num = c0_lastmovepawn;
		string text4 = curMovesList;
		if (startFEN.Length > 0)
		{
			setFEN(startFEN);
			c0_fischer_adjustmoved();
		}
		else
		{
			curPositionList = "wpa2,wpb2,wpc2,wpd2,wpe2,wpf2,wpg2,wph2,wRa1,wNb1,wBc1,wQd1,wKe1,wBf1,wNg1,wRh1,bpa7,bpb7,bpc7,bpd7,bpe7,bpf7,bpg7,bph7,bRa8,bNb8,bBc8,bQd8,bKe8,bBf8,bNg8,bRh8,";
			curMovesList = string.Empty;
			c0_wKingmoved = false;
			c0_bKingmoved = false;
			c0_wLRockmoved = false;
			c0_wRRockmoved = false;
			c0_bLRockmoved = false;
			c0_bRRockmoved = false;
			c0_w00 = false;
			c0_b00 = false;
			c0_lastmovepawn = 0;
			curMovingSide = TURN.PLAYER_1;
		}
		c0_become = string.Empty;
		c0_from_engine_become = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = fromCharCode(13) + fromCharCode(10);
		int i;
		for (i = 0; i < c0_PGN_header.Count; i++)
		{
			string text8 = c0_PGN_header[i].ToString().ToUpper();
			int num2 = text8.IndexOf("FEN ");
			if (num2 < 0 && c0_fischer)
			{
				num2 = text8.IndexOf("SETUP ");
			}
			if (num2 < 0 || num2 > 3)
			{
				string text9 = text5;
				text5 = text9 + "[" + c0_PGN_header[i] + "]" + text7;
				int num3 = text8.IndexOf("RESULT ");
				if (num3 >= 0)
				{
					text6 = c0_PGN_header[i].ToString().Substring(num3 + 7);
					text6 = c0_ReplaceAll(text6, "'", string.Empty);
				}
			}
		}
		if (startFEN.Length > 0)
		{
			if (c0_fischer)
			{
				text5 = text5 + "[SetUp 1]" + text7;
			}
			string text9 = text5;
			text5 = text9 + "[FEN " + startFEN + "]" + text7;
		}
		if (text5.Length > 0)
		{
			text5 += text7;
		}
		int num4 = 0;
		string text10 = "b";
		string empty = string.Empty;
		i = 0;
		while (i < c0_moves_str.Length)
		{
			if (text10 == "w")
			{
				text10 = "b";
			}
			else
			{
				text10 = "w";
				num4++;
			}
			empty = c0_moves_str.Substring(i, 4);
			i += 4;
			if (i < c0_moves_str.Length && c0_moves_str.Substring(i, 1) == "[")
			{
				empty += c0_moves_str.Substring(i, 3);
				i += 3;
			}
			string text11 = c0_to_Crafty_standard(empty, text10);
			if (text11.Length > 0)
			{
				if (text10 == "w")
				{
					text5 = text5 + num4 + ". ";
				}
				text5 = text5 + text11 + " ";
				continue;
			}
			c0_errflag = true;
			break;
		}
		if (!c0_errflag)
		{
			text5 = text5 + " " + text6;
		}
		curPositionList = text;
		curMovingSide = tURN;
		c0_wKingmoved = flag;
		c0_bKingmoved = flag2;
		c0_wLRockmoved = flag3;
		c0_wRRockmoved = flag4;
		c0_bLRockmoved = flag5;
		c0_bRRockmoved = flag6;
		c0_w00 = flag7;
		c0_b00 = flag8;
		c0_become = text2;
		c0_from_engine_become = text3;
		c0_lastmovepawn = num;
		curMovesList = text4;
		if (startFEN.Length > 0)
		{
			setBoardSituation(curPositionList, c0_wKingmoved, c0_wLRockmoved, c0_wRRockmoved, c0_w00, c0_bKingmoved, c0_bLRockmoved, c0_bRRockmoved, c0_b00, c0_lastmovepawn, curMovesList, curMovingSide);
		}
		return text5;
	}

	private string c0_to_Crafty_standard(string c0_move, string c0_color47)
	{
		string text = c0_fischer_cst_tCr(c0_move);
		if (text.Length > 0)
		{
			c0_fischer_cstl_move(c0_move, false);
			curMovingSide = ((curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
			return text;
		}
		string text2 = curPositionList;
		int num = curPositionList.IndexOf(c0_move.Substring(0, 2));
		c0_from_engine_become = string.Empty;
		if (c0_move.Length > 4)
		{
			c0_from_engine_become = c0_move.Substring(5, 1);
		}
		if (num >= 0)
		{
			string text3 = curPositionList.Substring(num - 1, 1);
			string text4 = curPositionList.Substring(num - 2, 1);
			if (text4 == c0_color47)
			{
				int num2 = charCodeAt(c0_move.Substring(0, 1), 0) - 96;
				string c0_from_at = parseInt(c0_move.Substring(1, 1)).ToString() + num2;
				int num3 = charCodeAt(c0_move.Substring(2, 1), 0) - 96;
				int num4 = parseInt(c0_move.Substring(3, 1));
				string c0_to_at = num4.ToString() + num3;
				if (c0_from_engine_become.Length == 0 && text3 == "p" && (num4 == 8 || num4 == 1))
				{
					c0_from_engine_become = "Q";
				}
				if (c0_can_be_moved(c0_from_at, c0_to_at, false))
				{
					if (text3 != "p")
					{
						int num5 = 0;
						for (int i = 0; curPositionList.Length > i; i += 5)
						{
							string text5 = curPositionList.Substring(i, 1);
							string text6 = curPositionList.Substring(i + 1, 1);
							if (text5 == c0_color47 && text3 == text6)
							{
								num5++;
							}
						}
						for (int i = 0; curPositionList.Length > i; i += 5)
						{
							string text5 = curPositionList.Substring(i, 1);
							string text6 = curPositionList.Substring(i + 1, 1);
							int num6 = charCodeAt(curPositionList.Substring(i + 2, 1), 0) - 96;
							string c0_from_at2 = parseInt(curPositionList.Substring(i + 3, 1)).ToString() + num6;
							string text7 = curPositionList.Substring(i + 2, 2);
							if (text5 == c0_color47 && text3 == text6 && text7 != c0_move.Substring(0, 2) && c0_can_be_moved(c0_from_at2, c0_to_at, false))
							{
								text = ((num5 >= 3 || num2 == num6) ? (text + c0_move.Substring(0, 2) + "-") : (text + c0_move.Substring(0, 1)));
								break;
							}
						}
					}
					c0_moveto(c0_from_at, c0_to_at, false);
					curMovingSide = ((curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
					if (text3 == "K" && text4 == "w" && c0_move.Substring(0, 4) == "e1g1")
					{
						text = "O-O";
					}
					else if (text3 == "K" && text4 == "b" && c0_move.Substring(0, 4) == "e8g8")
					{
						text = "O-O";
					}
					else if (text3 == "K" && text4 == "w" && c0_move.Substring(0, 4) == "e1c1")
					{
						text = "O-O-O";
					}
					else if (text3 == "K" && text4 == "b" && c0_move.Substring(0, 4) == "e8c8")
					{
						text = "O-O-O";
					}
					else
					{
						text = ((!(text3 == "p")) ? text3 : string.Empty) + text;
						if (text.Length > 0 && text2.Length > curPositionList.Length)
						{
							if (text.Substring(text.Length - 1, 1) == "-")
							{
								text = text.Substring(0, text.Length - 1);
							}
							text += "x";
						}
						if (text.Length > 0 && text.Substring(0, 1) == "x")
						{
							text = c0_move.Substring(0, 1) + text;
						}
						text += c0_move.Substring(2, 2);
						if (c0_from_engine_become.Length > 0)
						{
							text = text + "=" + c0_from_engine_become;
						}
						if (c0_is_mate_to_king((!(c0_color47 == "w")) ? "w" : "b", true))
						{
							text += "#";
						}
						else if (c0_is_check_to_king((!(c0_color47 == "w")) ? "w" : "b"))
						{
							text += "+";
						}
					}
				}
			}
		}
		return text;
	}

	private void c0_fisch_castl_save(string c0_fen_c, string c0_fen_pos)
	{
		c0_fischer_cst = string.Empty;
		int num = c0_fen_pos.IndexOf("wK");
		int num2 = c0_fen_pos.IndexOf("bK");
		if (num < 0 || num2 < 0)
		{
			return;
		}
		string text = c0_fischer_cst;
		c0_fischer_cst = text + "{wK}" + c0_fen_pos.Substring(num, 5) + "{bK}" + c0_fen_pos.Substring(num2, 5);
		for (int i = 1; i <= 16; i++)
		{
			string value = fromCharCode((i >= 9) ? (64 + i - 8) : (96 + i));
			string text2 = ((i >= 9) ? "w" : "b");
			string text3 = ((i >= 9) ? "1" : "8");
			string text4 = fromCharCode(96 + i - ((i >= 9) ? 8 : 0));
			string text5 = text2 + "R" + text4 + text3 + ";";
			if (c0_fen_c.IndexOf(value) < 0 || c0_fen_pos.IndexOf(text5) < 0)
			{
				continue;
			}
			if (i < 9)
			{
				if (charCodeAt(c0_fen_pos.Substring(num2 + 2, 1), 0) > charCodeAt(text4, 0))
				{
					c0_fischer_cst += "{bLR}";
				}
				else
				{
					c0_fischer_cst += "{bRR}";
				}
			}
			else if (charCodeAt(c0_fen_pos.Substring(num + 2, 1), 0) > charCodeAt(text4, 0))
			{
				c0_fischer_cst += "{wLR}";
			}
			else
			{
				c0_fischer_cst += "{wRR}";
			}
			c0_fischer_cst += text5;
		}
		for (int i = 0; i < c0_fen_pos.Length; i += 5)
		{
			string text6 = c0_fen_pos.Substring(i + 1, 1);
			if (!(text6 == "R"))
			{
				continue;
			}
			string text2 = c0_fen_pos.Substring(i, 1);
			string text4 = c0_fen_pos.Substring(i + 2, 1);
			string text5 = c0_fen_pos.Substring(i, 5);
			if (text2 == "w")
			{
				if (c0_fischer_cst.IndexOf("{wLR}") < 0 && c0_fen_c.IndexOf("Q") >= 0 && charCodeAt(c0_fen_pos.Substring(num + 2, 1), 0) > charCodeAt(text4, 0))
				{
					c0_fischer_cst = c0_fischer_cst + "{wLR}" + text5;
				}
				else if (c0_fischer_cst.IndexOf("{wRR}") < 0 && c0_fen_c.IndexOf("K") >= 0 && charCodeAt(c0_fen_pos.Substring(num + 2, 1), 0) < charCodeAt(text4, 0))
				{
					c0_fischer_cst = c0_fischer_cst + "{wRR}" + text5;
				}
			}
			else if (c0_fischer_cst.IndexOf("{bLR}") < 0 && c0_fen_c.IndexOf("q") >= 0 && charCodeAt(c0_fen_pos.Substring(num2 + 2, 1), 0) > charCodeAt(text4, 0))
			{
				c0_fischer_cst = c0_fischer_cst + "{bLR}" + text5;
			}
			else if (c0_fischer_cst.IndexOf("{bRR}") < 0 && c0_fen_c.IndexOf("k") >= 0 && charCodeAt(c0_fen_pos.Substring(num2 + 2, 1), 0) < charCodeAt(text4, 0))
			{
				c0_fischer_cst = c0_fischer_cst + "{bRR}" + text5;
			}
		}
	}

	private void c0_fischer_adjustmoved()
	{
		if (c0_fischer_cst.IndexOf("{bLR}") >= 0 && c0_fischer_cst.IndexOf("{bK}") >= 0)
		{
			c0_bKingmoved = false;
			c0_bLRockmoved = false;
			c0_b00 = false;
		}
		if (c0_fischer_cst.IndexOf("{bRR}") >= 0 && c0_fischer_cst.IndexOf("{bK}") >= 0)
		{
			c0_bKingmoved = false;
			c0_bRRockmoved = false;
			c0_b00 = false;
		}
		if (c0_fischer_cst.IndexOf("{wLR}") >= 0 && c0_fischer_cst.IndexOf("{wK}") >= 0)
		{
			c0_wKingmoved = false;
			c0_wLRockmoved = false;
			c0_w00 = false;
		}
		if (c0_fischer_cst.IndexOf("{wRR}") >= 0 && c0_fischer_cst.IndexOf("{wK}") >= 0)
		{
			c0_wKingmoved = false;
			c0_wRRockmoved = false;
			c0_w00 = false;
		}
	}

	private void c0_fischer_cstl_move(string c0_moving, bool c0_draw)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		if (c0_moving.Substring(0, 4) == "00**")
		{
			if (curMovingSide == TURN.PLAYER_1)
			{
				text = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{wK}") + 4, 4);
				text2 = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{wRR}") + 5, 4);
				text3 = "wKg1";
				text4 = "wRf1";
				c0_wKingmoved = true;
				c0_wLRockmoved = true;
				c0_wRRockmoved = true;
				c0_w00 = true;
			}
			else
			{
				text = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{bK}") + 4, 4);
				text2 = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{bRR}") + 5, 4);
				text3 = "bKg8";
				text4 = "bRf8";
				c0_bKingmoved = true;
				c0_bLRockmoved = true;
				c0_bRRockmoved = true;
				c0_b00 = true;
			}
		}
		else if (c0_moving.Substring(0, 4) == "000*")
		{
			if (curMovingSide == TURN.PLAYER_1)
			{
				text = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{wK}") + 4, 4);
				text2 = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{wLR}") + 5, 4);
				text3 = "wKc1";
				text4 = "wRd1";
				c0_wKingmoved = true;
				c0_wLRockmoved = true;
				c0_wRRockmoved = true;
				c0_w00 = true;
			}
			else
			{
				text = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{bK}") + 4, 4);
				text2 = c0_fischer_cst.Substring(c0_fischer_cst.IndexOf("{bLR}") + 5, 4);
				text3 = "bKc8";
				text4 = "bRd8";
				c0_bKingmoved = true;
				c0_bLRockmoved = true;
				c0_bRRockmoved = true;
				c0_b00 = true;
			}
		}
		else
		{
			string c0_at = c0_moving.Substring(0, 2);
			string c0_at2 = c0_moving.Substring(2, 2);
			c0_moveto(c0_convH888(c0_at), c0_convH888(c0_at2), c0_draw);
		}
		if (text.Length <= 0 || text2.Length <= 0)
		{
			return;
		}
		if (c0_draw)
		{
			c0_clear_at(text.Substring(2, 2));
			c0_clear_at(text2.Substring(2, 2));
			addPiece(text3.Substring(0, 2) + text4.Substring(2, 2));
			c0_moveto(c0_convH888(text4.Substring(2, 2)), c0_convH888(text3.Substring(2, 2)), c0_draw);
			addPiece(text4);
			return;
		}
		if (!(text == text3))
		{
			curPositionList = c0_ReplaceAll(curPositionList, text, text3);
		}
		if (!(text2 == text4))
		{
			curPositionList = c0_ReplaceAll(curPositionList, text2, text4);
		}
	}

	private string c0_fischer_cst_fCr(string c0_move)
	{
		string result = string.Empty;
		if (c0_fischer)
		{
			if (c0_move.Length > 4 && (c0_move.Substring(0, 5) == "O-O-O" || c0_move.Substring(0, 5) == "0-0-0"))
			{
				result = "000*";
			}
			else if (c0_move.Length > 2 && (c0_move.Substring(0, 3) == "O-O" || c0_move.Substring(0, 3) == "0-0"))
			{
				result = "00**";
			}
		}
		return result;
	}

	private string c0_fischer_cst_tCr(string c0_move)
	{
		string result = string.Empty;
		if (c0_fischer)
		{
			if (c0_move.Substring(0, 4) == "000*")
			{
				result = "0-0-0";
			}
			else if (c0_move.Substring(0, 4) == "00**")
			{
				result = "0-0";
			}
		}
		return result;
	}

	private void c0_NAGs_define()
	{
		c0_NAGs += "[0] null annotation [1] good move ('!') [2] poor move ('?') [3] very good move ('!!') [4] very poor move ('??') [5] speculative move ('!?') [6] questionable move ('?!') [7] forced move (all others lose quickly) [8] singular move (no reasonable alternatives) [9] worst move [10]  drawish position [11] equal chances, quiet position (=) [12] equal chances, active position (ECO ->/<-) [13] unclear position (emerging &) [14] White has a slight advantage (+=) [15] Black has a slight advantage (=+) [16] White has a moderate advantage (+/-) [17] Black has a moderate advantage (-/+) [18]  White has a decisive advantage (+-) [19] Black has a decisive advantage (-+) [20] White has a crushing advantage (Black should resign) (+--) [21] Black has a crushing advantage (White should resign) (--+) [22] White is in zugzwang (zz) [23] Black is in zugzwang (zz) [24] White has a slight space advantage [25]  Black has a slight space advantage [26]  White has a moderate space advantage (O) [27] Black has a moderate space advantage (O) [28] White has a decisive space advantage [29] Black has a decisive space advantage [30] White has a slight time (development) advantage [31] Black has a slight time (development) advantage [32] White has a moderate time (development) advantage (@) [33] Black has a moderate time (development) advantage (@) [34] White has a decisive time (development) advantage [35] Black has a decisive time (development) advantage [36] White has the initiative (^) [37]  Black has the initiative (^) [38] White has a lasting initiative [39] Black has a lasting initiative [40] White has the attack (->) ";
		c0_NAGs += "[41] Black has the attack (->) [42] White has insufficient compensation for material deficit [43] Black has insufficient compensation for material deficit [44] White has sufficient compensation for material deficit (=/&) [45] Black has sufficient compensation for material deficit (=/&) [46] White has more than adequate compensation for material deficit [47] Black has more than adequate compensation for material deficit [48] White has a slight center control advantage [49] Black has a slight center control advantage [50] White has a moderate center control advantage (#) [51] Black has a moderate center control advantage (#) [52] White has a decisive center control advantage [53] Black has a decisive center control advantage [54] White has a slight kingside control advantage [55] Black has a slight kingside control advantage [56] White has a moderate kingside control advantage (>>) [57] Black has a moderate kingside control advantage (>>) [58] White has a decisive kingside control advantage [59] Black has a decisive kingside control advantage [60] White has a slight queenside control advantage [61] Black has a slight queenside control advantage [62] White has a moderate queenside control advantage (<<) [63] Black has a moderate queenside control advantage (<<)  [64] White has a decisive queenside control advantage [65] Black has a decisive queenside control advantage [66] White has a vulnerable first rank [67] Black has a vulnerable first rank [68] White has a well protected first rank [69] Black has a well protected first rank [70] White has a poorly protected king [71] Black has a poorly protected king [72] White has a well protected king [73] Black has a well protected king [74] White has a poorly placed king [75] Black has a poorly placed king [76] White has a well placed king [77] Black has a well placed king [78] White has a very weak pawn structure [79] Black has a very weak pawn structure [80] White has a moderately weak pawn structure (DR:x a5) [81] Black has a moderately weak pawn structure (DR:x a5) [82] White has a moderately strong pawn structure [83] Black has a moderately strong pawn structure [84] White has a very strong pawn structure [85] Black has a very strong pawn structure ";
		c0_NAGs += "[86] White has poor knight placement [87] Black has poor knight placement [88] White has good knight placement [89] Black has good knight placement [90] White has poor bishop placement [91] Black has poor bishop placement [92] White has good bishop placement (diagonal) [93] Black has good bishop placement [94] White has poor rook placement [95] Black has poor rook placement [96] White has good rook placement (rank <=> file ||) [97] Black has good rook placement [98] White has poor queen placement [99] Black has poor queen placement [100] White has good queen placement [101] Black has good queen placement [102] White has poor piece coordination [103] Black has poor piece coordination [104] White has good piece coordination [105] Black has good piece coordination [106] White has played the opening very poorly [107] Black has played the opening very poorly [108] White has played the opening poorly [109] Black has played the opening poorly [110] White has played the opening well [111] Black has played the opening well [112] White has played the opening very well [113] Black has played the opening very well [114] White has played the middlegame very poorly [115] Black has played the middlegame very poorly [116] White has played the middlegame poorly [117] Black has played the middlegame poorly [118] White has played the middlegame well [119] Black has played the middlegame well [120] White has played the middlegame very well [121] Black has played the middlegame very well [122] White has played the ending very poorly [123] Black has played the ending very poorly [124] White has played the ending poorly [125] Black has played the ending poorly [126] White has played the ending well [127] Black has played the ending well [128] White has played the ending very well [129] Black has played the ending very well [130] White has slight counterplay [131] Black has slight counterplay [132] White has moderate counterplay (->/<-) [133] Black has moderate counterplay [134] White has decisive counterplay [135] Black has decisive counterplay [136] White has moderate time control pressure [137] Black has moderate time control pressure [138] White has severe time control pressure [139] Black has severe time control pressure ";
		c0_NAGs += "[140] With the idea [141] Aimed against [142] Better move [143] Worse move [144] Equivalent move [145] Editors Remark ('RR') [146] Novelty ('N') [147] Weak point [148] Endgame [149] Line [150] Diagonal [151] White has a pair of Bishops [152] Black has a pair of Bishops [153] Bishops of opposite color [154] Bishops of same color [190] Etc. [191] Doubled pawns [192] Isolated pawn [193] Connected pawns [194] Hanging pawns [195] Backwards pawn [201] Diagram ('D', '#') [xyz]";
	}
}
