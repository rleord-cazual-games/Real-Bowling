using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Valil.Chess.Engine;

public class mainScript : MonoBehaviour
{
	public enum GAME_MODE
	{
		CLASSIC = 0,
		CHALLENGES = 1
	}

	private enum MODE_TYPE
	{
		SINGLE_PLAYER = 0,
		TWO_PLAYER = 1,
		SOLO = 2
	}

	private enum CAMERA_MODE
	{
		MAIN_MENU = 0,
		NORMAL = 1,
		TOP = 2,
		CUSTOMIZE = 3,
		BOARD_CUSTOMIZE = 4
	}

	private int i;

	private int j;

	public const string version = "v1.0";

	public static int THIS_GAME_ID = 26;

	public static string gameNameString = "REAL CHESS 3D";

	private float screenWidth = Screen.width;

	private float screenHeight = Screen.height;

	private float screenMul;

	private const float screenRefWidth = 480f;

	private Rect canvasSize;

	public static int startupCounter = 0;

	private const float touchDeviderPlatformWise = 15f;

	private GAME_MODE gameMode;

	private MODE_TYPE modeType;

	private int scoreValue;

	private bool tossDone;

	private bool bGamePaused;

	private bool bGameOver;

	private TURN gameWinner;

	private bool gameWasDraw;

	private const float CAMERA_Y_DEFAULT = 40f;

	private const float CAMERA_Y_MIN = 20f;

	private const float CAMERA_Y_MAX = 70f;

	private const float CAMERA_DISTANCE_DEFAULT = 19f;

	private const float CAMERA_DISTANCE_MIN = 15f;

	private const float CAMERA_DISTANCE_MAX = 45f;

	private CAMERA_MODE cameraMode = CAMERA_MODE.NORMAL;

	private CAMERA_MODE cameraPrevMode = CAMERA_MODE.NORMAL;

	private float camDistance = 19f;

	private Quaternion camParentRotation;

	private float camParentRotValueY = 45f;

	private float camParentRotVelY;

	private Vector3 camParentPosVel;

	private bool camCanRotate = true;

	private bool camEasingActive;

	private Vector3 camLocalPosVel = Vector3.zero;

	private Vector3 camLocalRotVel = Vector3.zero;

	private float cameraAnimSpeed;

	private Vector3 camParentMainMenuStartPos;

	private Vector3 camParentMainMenuStartRot;

	private float touchSpeed;

	private Touch touchDataMove;

	private Touch touchDataZoom0;

	private Touch touchDataZoom1;

	private Vector2 inputValues = Vector2.zero;

	private Vector2 inputToRotValue;

	private Vector2 inputToRotTarget;

	private Vector2 inputToRotVel = Vector2.zero;

	public static TURN currentTurn = TURN.PLAYER_1;

	public static Sprite[] avatarTexArray;

	private int avatarPlayerToChoose;

	public static int[] chosenAvatar = new int[2];

	private readonly string[] avatarNames = new string[11]
	{
		"Alice", "Jack", "Emily", "David", "Anna", "James", "Ashley", "Will", "Jennifer", "Adam",
		"Player"
	};

	private string[] playerNames = new string[2]
	{
		string.Empty,
		string.Empty
	};

	private string alertOptionalTextPrefix;

	private string scheduledFunctionAfterNotif = string.Empty;

	private AudioSource musicAudioSource;

	private AudioSource thisAudioComponent;

	public AudioClip buttonClickSound;

	public AudioClip promoteSound;

	public AudioClip kingCheckSound;

	public AudioClip gameWinSound;

	public static string pauseStatsText = string.Empty;

	private bool showHelpScreen = true;

	public Sprite[] playerColorImgs;

	private egHighScoresScript egHighScoresComp;

	public static string URL_FREE_GAME = "market://details?id=com.eivaagames.RealChess3DFree";

	public static string URL_PAID_GAME = "market://details?id=com.eivaagames.RealChess3D";

	private bool adsRemoved;

	private bool firstEntryAdLoaded;

	private bool firstEntryAdShown;

	private adMobScript adMobComponent;

	public static string p0 = "ca";

	public static string p3 = "app";

	public static string p6 = "pub";

	public static string i1 = "1251948581459020";

	public static string appIDAnd = "3276808729";

	public static string appIDiOS = "4857892828";

	public static string adIDBannerAnd = "not-used";

	public static string adIDBanneriOS = "not-used";

	public static string adIDInterstAnd = "9063843092";

	public static string adIDInterstiOS = "2391936618";

	private Transform thisTransform;

	private Transform cameraObjTransform;

	private Camera cameraObjCamera;

	private Transform camParentObjMainMenuTransform;

	private Transform camParentObjInGameTransform;

	private Transform camParentObjTopTransform;

	private Transform camParentObjCustomizeTransform;

	private Transform camParentObjBoardCustomizeTransform;

	private Transform moveIndicatorsParentTrans;

	private GameObject indicatorBlueObj;

	private GameObject indicatorGreenObj;

	private GameObject indicatorRedObj;

	private Transform piecesParentTrans;

	private Transform piecesOutParentTrans;

	private Transform boardPlacesParentTrans;

	private Transform checkersParentTrans;

	private Vector3[] moveOutPlacesWhiteArray = new Vector3[16];

	private Vector3[] moveOutPlacesBlackArray = new Vector3[16];

	private GameObject[][] piecePrefabsArray = new GameObject[3][];

	private string[] piecePrefabsNames = new string[12]
	{
		"PrefabRook", "PrefabKnight", "PrefabBishop", "PrefabQueen", "PrefabKing", "PrefabPawn", "PrefabRookBlack", "PrefabKnightBlack", "PrefabBishopBlack", "PrefabQueenBlack",
		"PrefabKingBlack", "PrefabPawnBlack"
	};

	private GameObject promotionParticleObj;

	private GameObject IndicatorCheckParentObj;

	private LineRenderer indicatorCheckLineRend;

	private Transform IndicatorCheckRound1;

	private Transform IndicatorCheckRound2;

	private GameObject boardNumberingCanvasObj;

	private RectTransform canvasAllParentRectTrans;

	private GameObject continueGameBtnObj;

	private GameObject highScoresBtnBadge;

	private GameObject notificationObj;

	private notificationScript notifScriptComp;

	private GameObject undoMoveBtnObj;

	private GameObject turnSwitchFadeObj;

	private CanvasGroup turnSwitchFadeCanvasGrp;

	private GameObject powerMeterSetPowerObj;

	private GameObject powerMeterPowerFlickObj;

	private Slider powerFlickSliderObj;

	private RectTransform helpHandPowerFlickRectTrans;

	private GameObject blinkingTextObj;

	private Text blinkingTextText;

	private Text guiScoreDisplayText;

	private Text enterNameTitle2;

	private InputField[] enterNamePlayerTexts = new InputField[2];

	private GameObject[] enterNamePlayerTextErrors = new GameObject[2];

	private Image[] enterNameAvatars = new Image[2];

	private Image[] enterNamePlayerColorImg = new Image[2];

	private RectTransform enterNameOptionsGroupRectTr;

	private Slider toPromoteSliderComp;

	private Slider aiLevelSliderComp;

	private GameObject enterNameSkillGroup;

	private Image enterSoloNameAvatarImg;

	private InputField enterSoloNamePlayerText;

	private Text selectAvatarTitleText;

	private Text gmOverTitleText;

	private GameObject[] gmOverAvatarObjs = new GameObject[2];

	private Text[] gmOverNameTexts = new Text[2];

	private Transform gmOverWinnerParentTrans;

	private GameObject gmOverDrawTextObj;

	private Text[] gmOverBtnsText = new Text[2];

	private Text gmOverSoloTitleText;

	private Text gmOverSoloScoreText;

	private Text gmOverSoloScoreBestText;

	private rateGameMsgScript rateGameMsgScriptComp;

	private int totalTimePlayed;

	private int timeAlreadySaved;

	public static string totalTimeFormated;

	public static int totalGamesPlayedVsCPU = 0;

	public static int totalGamesWonVsCPU = 0;

	public static int totalGamesPlayedVsHuman = 0;

	public static int totalGamesWonVsHuman = 0;

	public static int totalDraws = 0;

	public static int totalEnPassant = 0;

	public static int totalPromotion = 0;

	public static int totalCheckToOpponent = 0;

	public static int totalCheckByOpponent = 0;

	private bool sgSavedGameAlreadyLoaded;

	private bool sgSavedGameExists;

	private string sgSavedFEN = string.Empty;

	private MODE_TYPE sgModeSavedType;

	private bool sgPlayerSaved1isWhite;

	private Matrix4x4 ortho;

	private Matrix4x4 perspective;

	private const float near = 5f;

	private const float far = 1000f;

	private const float orthoSize = 5f;

	private float orthoAspect;

	private ChessManager cgManager;

	public LayerMask placesLayerMask;

	private int toPromoteVal;

	private readonly string[] toPromoteArray = new string[4] { "Q", "R", "B", "N" };

	private string currentClickedAt = string.Empty;

	private string selectedPieceAt = string.Empty;

	private int chessDifficulty = 1;

	private readonly string[] difficultyNames = new string[5]
	{
		string.Empty,
		"Easy",
		"Normal",
		"Medium",
		"Hard"
	};

	private bool player1isWhite = true;

	public static bool undoOptionEnabled = true;

	private bool bCurrentlyAnimMoving;

	private const float animMoveSpeed = 4f;

	private float moveAnimValue;

	private float animStartTime;

	private bool waitingForMove;

	private readonly float[] piecesYPosArray = new float[4] { 0.572f, 0.251f, 0.502f, 0.502f };

	private int[] capturedCountArray = new int[2];

	private string[] capturedPiecesWhiteArray;

	private string[] capturedPiecesBlackArray;

	private Transform pieceInnerMeshTrans;

	private Transform pieceGoingOutInnerMeshTrans;

	private string moveFromPlace;

	private string moveToPlace;

	private string enPassantCapturePlace;

	private bool bWasEnPassantCapture;

	private string bc;

	private GameObject pieceToMoveObj;

	private GameObject pieceToGoOut;

	private string curMovingPieceVal;

	private string curMovingPieceColor;

	private string curMovingPieceType;

	private Vector3 moveFromPos;

	private Vector3 moveToPos;

	private Vector3 moveFromEnPassantPos;

	private string capturedPieceColor;

	private string capturedPieceType;

	private int maxUndosAllowed2PlayerMode;

	private int[] lastTwoMovesCapturesOrNot = new int[2];

	private string[] allMovesPlacesIDs = new string[64]
	{
		"a1", "b1", "c1", "d1", "e1", "f1", "g1", "h1", "a2", "b2",
		"c2", "d2", "e2", "f2", "g2", "h2", "a3", "b3", "c3", "d3",
		"e3", "f3", "g3", "h3", "a4", "b4", "c4", "d4", "e4", "f4",
		"g4", "h4", "a5", "b5", "c5", "d5", "e5", "f5", "g5", "h5",
		"a6", "b6", "c6", "d6", "e6", "f6", "g6", "h6", "a7", "b7",
		"c7", "d7", "e7", "f7", "g7", "h7", "a8", "b8", "c8", "d8",
		"e8", "f8", "g8", "h8"
	};

	private ChessEngine chessAI = new ChessEngine(false);

	private string requestStr = string.Empty;

	private string answerStr = string.Empty;

	private string engAnswerForCallback = string.Empty;

	private string fenBeforeAIMove = string.Empty;

	private bool doNormalCameraBtnAction = true;

	private float turnSwitchFadeAlphaVal;

	private Hashtable screensNameArray;

	private GameObject[] screensObjArray;

	private string[] screensNameStringsArray = new string[20]
	{
		"MainMenu", "ModeTypeSelect", "EnterName", "EnterNameSolo", "SelectAvatar", "About", "Settings", "Customize", "Stats", "InGame",
		"PromoteAsk", "Pause", "GameOver", "GameOverSolo", "MessageBox", "Help", "Rules", "HighScores", "Console", "LoadingAd"
	};

	public static string curScreen;

	private string prevScreen;

	private string screenToGoAfterMenuAnim = "null";

	public static float dtTimeAtLastFrame = 0f;

	public static float dtTimeAtCurrentFrame = 0f;

	public static float deltaTimeCustom = 0f;

	public static bool bAnimateGui = true;

	public static float btnAnimValue = 1f;

	private float btnAnimVel;

	private float btnAnimTarget;

	private float btnAnimCompleteCheckVal;

	private string whatToDoAfterMenuAnim = string.Empty;

	public static float gameNamePos = 1f;

	private float gameNameTargetPos;

	private float gameNameVel;

	private const int TOTAL_TABLES = 2;

	private const int TOTAL_BOARDS_BORDERS = 4;

	private const int TOTAL_CHECKERS = 3;

	private const int TOTAL_PIECE_TYPES = 3;

	private int selectedTable = 1;

	private int selectedBoardBorder = 3;

	private int selectedCheckers = 1;

	private int selectedPieceType;

	public static bool tableExtrasEnabled = true;

	private GameObject tableExtrasParentObj;

	private GameObject[] tablesObjArray = new GameObject[2];

	private GameObject[] boardBorderObjArray = new GameObject[4];

	private Texture checkersTexture;

	private Renderer checkersRenderer;

	public Material textColorBoardMat;

	private readonly Color[] textColorBoardColor = new Color[4]
	{
		new Color(0.6509804f, 29f / 51f, 43f / 85f, 1f),
		new Color(0.6509804f, 29f / 51f, 43f / 85f, 1f),
		new Color(1f, 0.9372549f, 0.827451f, 1f),
		new Color(0.45490196f, 19f / 51f, 0.30980393f, 1f)
	};

	public static bool soundEnabled = true;

	public static float musicVol = 0.75f;

	private const float musicVolMultiplierMenu = 1f;

	private const float musicVolMultiplierInGame = 0.6f;

	public static bool roomEnabled = true;

	private const int totalCueCount = 6;

	private float sensitivityValue = 1f;

	public static bool boardNumberingEnabled = true;

	public static bool turnOrientationEnabled = false;

	public static bool showLegalMovesEnabled = true;

	public static bool showLastMoveEnabled = true;

	public static bool cameraLockEnabled = false;

	private GameObject[] settingsGroupsArray = new GameObject[4];

	private Transform[] settingsTabBtnsTransArray = new Transform[4];

	private Transform settingsSelectedTabArrowTrans;

	private GameObject[] rulesGroupaArray = new GameObject[5];

	private Transform[] rulesTabBtnsTransArray = new Transform[5];

	private Transform rulesSelectedTabArrowTrans;

	private bool CHEAT_ENABLED;

	private int consoleTapCount;

	private InputField consoleDebugDataField;

	private InputField consoleInputCmdField;

	private void Start()
	{
		Time.timeScale = 1f;
		base.useGUILayout = false;
		screenMul = screenWidth / 480f;
		canvasSize = GameObject.Find("Canvas").GetComponent<RectTransform>().rect;
		chosenAvatar = new int[2] { 0, 7 };
		playerNames = new string[2]
		{
			playerNames[0],
			avatarNames[chosenAvatar[1]]
		};
		loadSavedData();
		egHighScoresComp = GameObject.Find("HighScoresScriptObj").GetComponent<egHighScoresScript>();
		egHighScoresComp.init(totalGamesWonVsCPU + totalGamesWonVsHuman, playerNames[0]);
		if (startupCounter > 4)
		{
			showHelpScreen = false;
		}
		inputToRotValue = new Vector2(0f, 40f);
		inputToRotTarget = new Vector2(0f, 40f);
		cheatsInit();
		findGameObjectsAndComponents();
		findUIObjectsAndComponents();
		if (!sgSavedGameExists)
		{
			continueGameBtnObj.SetActive(false);
		}
		camParentMainMenuStartPos = camParentObjMainMenuTransform.position;
		camParentMainMenuStartRot = camParentObjMainMenuTransform.eulerAngles;
		cameraObjTransform.position = new Vector3(1.6f, 7.1f, -7.5f);
		cameraObjTransform.eulerAngles = new Vector3(0f, 180f, 0f);
		cameraMatrixInit();
		cameraSwitchMode(CAMERA_MODE.MAIN_MENU);
		customizeInit();
		settingsInit();
		avatarTexArray = new Sprite[11];
		for (i = 0; i < 11; i++)
		{
			avatarTexArray[i] = Resources.Load<Sprite>("Avatars/" + i);
			if (i < 10)
			{
				GameObject.Find("Canvas/AllParent/SelectAvatar/Avatars/" + i).GetComponent<Image>().sprite = avatarTexArray[i];
			}
		}
		enterNameAvatars[0].sprite = avatarTexArray[chosenAvatar[0]];
		enterNameAvatars[1].sprite = avatarTexArray[chosenAvatar[1]];
		enterSoloNameAvatarImg.sprite = avatarTexArray[chosenAvatar[0]];
		activateSelectedRoom();
		setMenuMusicVol(1f);
		setupMenuSystem();
		adMobComponent = GameObject.Find("AdMob").GetComponent<adMobScript>();
		if (!adsRemoved)
		{
			adMobComponent.RequestInterstitial();
			if (startupCounter > 1)
			{
				Invoke("firstEntryAdLoadTimeoutInvoke", 5f);
			}
		}
		chessInit();
	}

	private void findGameObjectsAndComponents()
	{
		thisTransform = base.transform;
		cameraObjTransform = GameObject.Find("Camera").transform;
		cameraObjCamera = GameObject.Find("Camera").GetComponent<Camera>();
		camParentObjMainMenuTransform = GameObject.Find("cameraParentMainMenu").transform;
		camParentObjInGameTransform = GameObject.Find("cameraParentInGame").transform;
		camParentObjTopTransform = GameObject.Find("cameraParentTop").transform;
		camParentObjCustomizeTransform = GameObject.Find("cameraParentCustomize").transform;
		camParentObjBoardCustomizeTransform = GameObject.Find("cameraParentBoardCustomize").transform;
		moveIndicatorsParentTrans = GameObject.Find("MoveIndicatorsParent").transform;
		indicatorBlueObj = GameObject.Find("IndicatorBlueObj");
		indicatorGreenObj = GameObject.Find("IndicatorGreenObj");
		indicatorRedObj = GameObject.Find("IndicatorRedObj");
		piecesParentTrans = GameObject.Find("PiecesParent").transform;
		piecesOutParentTrans = GameObject.Find("PiecesOutParent").transform;
		boardPlacesParentTrans = GameObject.Find("BoardPlaces").transform;
		checkersParentTrans = GameObject.Find("checkersParent").transform;
		for (i = 0; i < 16; i++)
		{
			moveOutPlacesWhiteArray[i] = GameObject.Find("moveOutPlacesWhite/" + i).transform.position;
			moveOutPlacesBlackArray[i] = GameObject.Find("moveOutPlacesBlack/" + i).transform.position;
		}
		for (i = 0; i < 3; i++)
		{
			piecePrefabsArray[i] = new GameObject[12];
			for (j = 0; j < 12; j++)
			{
				piecePrefabsArray[i][j] = GameObject.Find("PiecePrefabs" + (i + 1) + "/" + piecePrefabsNames[j]);
				piecePrefabsArray[i][j].SetActive(false);
			}
		}
		promotionParticleObj = GameObject.Find("ParticlePromotion");
		promotionParticleObj.SetActive(false);
		IndicatorCheckParentObj = GameObject.Find("IndicatorCheckParent");
		indicatorCheckLineRend = GameObject.Find("IndicatorCheckParent/IndicatorCheck").GetComponent<LineRenderer>();
		IndicatorCheckRound1 = GameObject.Find("IndicatorCheckParent/Round1").transform;
		IndicatorCheckRound2 = GameObject.Find("IndicatorCheckParent/Round2").transform;
		IndicatorCheckParentObj.SetActive(false);
		boardNumberingCanvasObj = GameObject.Find("checkersParent/CanvasBoardNumbers");
		boardNumberingCanvasObj.SetActive(boardNumberingEnabled);
		musicAudioSource = GameObject.Find("music").GetComponent<AudioSource>();
		thisAudioComponent = GetComponent<AudioSource>();
	}

	private void findUIObjectsAndComponents()
	{
		continueGameBtnObj = GameObject.Find("Canvas/AllParent/MainMenu/ButtonsParent/Contents/ContinueBtn");
		highScoresBtnBadge = GameObject.Find("Canvas/AllParent/MainMenu/HighScoresBtn/Badge");
		if (playerNames[0] == string.Empty)
		{
			highScoresBtnBadge.SetActive(false);
		}
		notificationObj = GameObject.Find("Canvas/AllParent/InGame/NotificationParent/Notification");
		notifScriptComp = notificationObj.GetComponent<notificationScript>();
		undoMoveBtnObj = GameObject.Find("Canvas/AllParent/InGame/LeftSideBtnsParent/UndoMoveBtn/Btn");
		turnSwitchFadeObj = GameObject.Find("Canvas/AllParent/InGame/TurnSwitchFade");
		turnSwitchFadeCanvasGrp = turnSwitchFadeObj.GetComponent<CanvasGroup>();
		blinkingTextObj = GameObject.Find("Canvas/AllParent/InGame/BlinkingText");
		blinkingTextText = blinkingTextObj.GetComponent<Text>();
		guiScoreDisplayText = GameObject.Find("Canvas/AllParent/InGame/GuiScoreDisplay").GetComponent<Text>();
		settingsSelectedTabArrowTrans = GameObject.Find("Canvas/AllParent/Settings/BG/TabGroup/TabBtn0/SelectedArrow").transform;
		for (i = 0; i < settingsGroupsArray.Length; i++)
		{
			settingsGroupsArray[i] = GameObject.Find("Canvas/AllParent/Settings/BG/Group" + i);
			settingsTabBtnsTransArray[i] = GameObject.Find("Canvas/AllParent/Settings/BG/TabGroup/TabBtn" + i).transform;
		}
		rulesSelectedTabArrowTrans = GameObject.Find("Canvas/AllParent/Rules/BG/TabGroup/TabBtn0/SelectedArrow").transform;
		for (i = 0; i < rulesGroupaArray.Length; i++)
		{
			rulesGroupaArray[i] = GameObject.Find("Canvas/AllParent/Rules/BG/Group" + i);
			rulesTabBtnsTransArray[i] = GameObject.Find("Canvas/AllParent/Rules/BG/TabGroup/TabBtn" + i).transform;
		}
		switchRulesGroup(0);
		enterNameTitle2 = GameObject.Find("Canvas/AllParent/EnterName/Title2").GetComponent<Text>();
		enterNamePlayerTexts[0] = GameObject.Find("Canvas/AllParent/EnterName/NamePlayer1").GetComponent<InputField>();
		enterNamePlayerTexts[1] = GameObject.Find("Canvas/AllParent/EnterName/NamePlayer2").GetComponent<InputField>();
		enterNamePlayerTextErrors[0] = GameObject.Find("Canvas/AllParent/EnterName/NamePlayer1/Error");
		enterNamePlayerTextErrors[1] = GameObject.Find("Canvas/AllParent/EnterName/NamePlayer2/Error");
		enterNameAvatars[0] = GameObject.Find("Canvas/AllParent/EnterName/AvatarPlayer1").GetComponent<Image>();
		enterNameAvatars[1] = GameObject.Find("Canvas/AllParent/EnterName/AvatarPlayer2").GetComponent<Image>();
		enterNamePlayerColorImg[0] = GameObject.Find("Canvas/AllParent/EnterName/ColorPlayer1/Image").GetComponent<Image>();
		enterNamePlayerColorImg[1] = GameObject.Find("Canvas/AllParent/EnterName/ColorPlayer2/Image").GetComponent<Image>();
		enterNameOptionsGroupRectTr = GameObject.Find("Canvas/AllParent/EnterName/OptionsGroup").GetComponent<RectTransform>();
		toPromoteSliderComp = GameObject.Find("Canvas/AllParent/EnterName/OptionsGroup/Group/CommonGroup/ToPromoteSlider").GetComponent<Slider>();
		aiLevelSliderComp = GameObject.Find("Canvas/AllParent/EnterName/OptionsGroup/Group/ForSinglePlayer/AILevelSlider").GetComponent<Slider>();
		enterNameSkillGroup = GameObject.Find("Canvas/AllParent/EnterName/OptionsGroup/Group/ForSinglePlayer");
		setPlayerColorInUI();
		enterSoloNameAvatarImg = GameObject.Find("Canvas/AllParent/EnterNameSolo/Bg/Group/AvatarPlayer1").GetComponent<Image>();
		enterSoloNamePlayerText = GameObject.Find("Canvas/AllParent/EnterNameSolo/Bg/Group/NamePlayer1").GetComponent<InputField>();
		selectAvatarTitleText = GameObject.Find("Canvas/AllParent/SelectAvatar/Title").GetComponent<Text>();
		gmOverTitleText = GameObject.Find("Canvas/AllParent/GameOver/Title").GetComponent<Text>();
		gmOverAvatarObjs[0] = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/0");
		gmOverAvatarObjs[1] = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/1");
		gmOverNameTexts[0] = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/0/Text").GetComponent<Text>();
		gmOverNameTexts[1] = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/1/Text").GetComponent<Text>();
		gmOverWinnerParentTrans = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/WinnerParent").transform;
		gmOverDrawTextObj = GameObject.Find("Canvas/AllParent/GameOver/BG/Group/DrawText");
		gmOverBtnsText[0] = GameObject.Find("Canvas/AllParent/GameOver/PlayAgainBtn/Text").GetComponent<Text>();
		gmOverBtnsText[1] = GameObject.Find("Canvas/AllParent/GameOver/MainMenuBtn/Text").GetComponent<Text>();
		gmOverSoloTitleText = GameObject.Find("Canvas/AllParent/GameOverSolo/Title").GetComponent<Text>();
		gmOverSoloScoreText = GameObject.Find("Canvas/AllParent/GameOverSolo/BG/Group/ScoreText").GetComponent<Text>();
		gmOverSoloScoreBestText = GameObject.Find("Canvas/AllParent/GameOverSolo/BG/Group/ScoreBestText").GetComponent<Text>();
		rateGameMsgScriptComp = GameObject.Find("Canvas/AllParent/RateGameMsg").GetComponent<rateGameMsgScript>();
		rateGameMsgScriptComp.disableMessage();
		notificationObj.SetActive(false);
		turnSwitchFadeObj.SetActive(false);
		blinkingTextObj.SetActive(false);
		guiScoreDisplayText.gameObject.SetActive(false);
		enterNamePlayerTexts[0].text = playerNames[0];
		enterNamePlayerTexts[1].text = playerNames[1];
		enterNamePlayerTextErrors[0].SetActive(false);
		enterNamePlayerTextErrors[1].SetActive(false);
		toPromoteSliderComp.value = toPromoteVal;
		aiLevelSliderComp.value = chessDifficulty;
		enterSoloNamePlayerText.text = playerNames[0];
	}

	private void savePlayersData()
	{
		applyPlayerNamesInputData();
		PlayerPrefs.SetString("playerNames0", playerNames[0]);
		PlayerPrefs.SetString("playerNames1", playerNames[1]);
		PlayerPrefs.SetInt("chosenAvatar0", chosenAvatar[0]);
		PlayerPrefs.SetInt("chosenAvatar1", chosenAvatar[1]);
		PlayerPrefs.SetInt("toPromoteVal", toPromoteVal);
		PlayerPrefs.SetInt("chessDifficulty", chessDifficulty);
		PlayerPrefs.SetInt("undoOptionEnabled", undoOptionEnabled ? 1 : 0);
	}

	private void applyPlayerNamesInputData()
	{
		if (modeType == MODE_TYPE.SOLO)
		{
			playerNames[0] = enterSoloNamePlayerText.text.Trim();
			enterNamePlayerTexts[0].text = playerNames[0];
		}
		else
		{
			playerNames[0] = enterNamePlayerTexts[0].text.Trim();
			playerNames[1] = enterNamePlayerTexts[1].text.Trim();
			enterSoloNamePlayerText.text = playerNames[0];
		}
	}

	private void loadSavedData()
	{
		startupCounter = PlayerPrefs.GetInt("startupCounter", 0);
		startupCounter++;
		PlayerPrefs.SetInt("startupCounter", startupCounter);
		playerNames[0] = PlayerPrefs.GetString("playerNames0", playerNames[0]);
		playerNames[1] = PlayerPrefs.GetString("playerNames1", playerNames[1]);
		chosenAvatar[0] = PlayerPrefs.GetInt("chosenAvatar0", chosenAvatar[0]);
		chosenAvatar[1] = PlayerPrefs.GetInt("chosenAvatar1", chosenAvatar[1]);
		toPromoteVal = PlayerPrefs.GetInt("toPromoteVal", toPromoteVal);
		chessDifficulty = PlayerPrefs.GetInt("chessDifficulty", chessDifficulty);
		undoOptionEnabled = PlayerPrefs.GetInt("undoOptionEnabled", undoOptionEnabled ? 1 : 0) == 1;
		soundEnabled = PlayerPrefs.GetInt("soundEnabled", soundEnabled ? 1 : 0) == 1;
		musicVol = PlayerPrefs.GetFloat("musicVol", musicVol);
		sensitivityValue = PlayerPrefs.GetFloat("sensitivityValue", sensitivityValue);
		boardNumberingEnabled = PlayerPrefs.GetInt("boardNumberingEnabled", boardNumberingEnabled ? 1 : 0) == 1;
		turnOrientationEnabled = PlayerPrefs.GetInt("turnOrientationEnabled", turnOrientationEnabled ? 1 : 0) == 1;
		showLegalMovesEnabled = PlayerPrefs.GetInt("showLegalMovesEnabled", showLegalMovesEnabled ? 1 : 0) == 1;
		showLastMoveEnabled = PlayerPrefs.GetInt("showLastMoveEnabled", showLastMoveEnabled ? 1 : 0) == 1;
		cameraLockEnabled = PlayerPrefs.GetInt("cameraLockEnabled", cameraLockEnabled ? 1 : 0) == 1;
		selectedTable = PlayerPrefs.GetInt("selectedTable", selectedTable);
		selectedBoardBorder = PlayerPrefs.GetInt("selectedBoardBorder", selectedBoardBorder);
		selectedCheckers = PlayerPrefs.GetInt("selectedCheckers", selectedCheckers);
		selectedPieceType = PlayerPrefs.GetInt("selectedPieceType", selectedPieceType);
		roomEnabled = false;
		tableExtrasEnabled = PlayerPrefs.GetInt("tableExtrasEnabled", tableExtrasEnabled ? 1 : 0) == 1;
		loadSavedStats();
		loadLastSavedGame();
		adsRemoved = PlayerPrefs.GetInt("adsRemoved", adsRemoved ? 1 : 0) == 1;
	}

	private void saveCommonStats()
	{
		totalTimePlayed += (int)Mathf.Floor(Time.time - (float)timeAlreadySaved);
		timeAlreadySaved = (int)Time.time;
		PlayerPrefs.SetInt("totalTimePlayed", totalTimePlayed);
		totalTimeFormated = formatTime(totalTimePlayed);
	}

	private void loadSavedStats()
	{
		totalTimePlayed = PlayerPrefs.GetInt("totalTimePlayed", 0);
		totalGamesPlayedVsCPU = PlayerPrefs.GetInt("totalGamesPlayedVsCPU", 0);
		totalGamesWonVsCPU = PlayerPrefs.GetInt("totalGamesWonVsCPU", 0);
		totalGamesPlayedVsHuman = PlayerPrefs.GetInt("totalGamesPlayedVsHuman", 0);
		totalGamesWonVsHuman = PlayerPrefs.GetInt("totalGamesWonVsHuman", 0);
		totalDraws = PlayerPrefs.GetInt("totalDraws", 0);
		totalEnPassant = PlayerPrefs.GetInt("totalEnPassant", 0);
		totalPromotion = PlayerPrefs.GetInt("totalPromotion", 0);
		totalCheckToOpponent = PlayerPrefs.GetInt("totalCheckToOpponent", 0);
		totalCheckByOpponent = PlayerPrefs.GetInt("totalCheckByOpponent", 0);
		totalTimeFormated = formatTime(totalTimePlayed);
	}

	private void callbackResetStats()
	{
		totalTimeFormated = "- -";
		totalTimePlayed = 0;
		totalGamesPlayedVsCPU = 0;
		totalGamesWonVsCPU = 0;
		totalGamesPlayedVsHuman = 0;
		totalGamesWonVsHuman = 0;
		totalDraws = 0;
		totalEnPassant = 0;
		totalPromotion = 0;
		totalCheckToOpponent = 0;
		totalCheckByOpponent = 0;
		PlayerPrefs.SetInt("totalTimePlayed", 0);
		PlayerPrefs.SetInt("totalGamesPlayedVsCPU", 0);
		PlayerPrefs.SetInt("totalGamesWonVsCPU", 0);
		PlayerPrefs.SetInt("totalGamesPlayedVsHuman", 0);
		PlayerPrefs.SetInt("totalGamesWonVsHuman", 0);
		PlayerPrefs.SetInt("totalDraws", 0);
		PlayerPrefs.SetInt("totalEnPassant", 0);
		PlayerPrefs.SetInt("totalPromotion", 0);
		PlayerPrefs.SetInt("totalCheckToOpponent", 0);
		PlayerPrefs.SetInt("totalCheckByOpponent", 0);
	}

	private void saveCurrentGame()
	{
		sgSavedGameExists = true;
		PlayerPrefs.SetInt("sgSavedGameExists", sgSavedGameExists ? 1 : 0);
		PlayerPrefs.SetString("sgSavedFEN", cgManager.getFEN());
		PlayerPrefs.SetInt("sgModeSavedType", (int)modeType);
		PlayerPrefs.SetInt("sgPlayerSaved1isWhite", player1isWhite ? 1 : 0);
		PlayerPrefsX.SetIntArray("capturedCountArray", capturedCountArray);
		PlayerPrefsX.SetStringArray("capturedPiecesWhiteArray", capturedPiecesWhiteArray);
		PlayerPrefsX.SetStringArray("capturedPiecesBlackArray", capturedPiecesBlackArray);
	}

	private void loadLastSavedGame()
	{
		sgSavedGameExists = PlayerPrefs.GetInt("sgSavedGameExists", 0) == 1;
		sgSavedFEN = PlayerPrefs.GetString("sgSavedFEN", string.Empty);
		sgModeSavedType = (MODE_TYPE)PlayerPrefs.GetInt("sgModeSavedType", 0);
		sgPlayerSaved1isWhite = PlayerPrefs.GetInt("sgPlayerSaved1isWhite", 1) == 1;
		capturedCountArray = PlayerPrefsX.GetIntArray("capturedCountArray", 0, 2);
		capturedPiecesWhiteArray = PlayerPrefsX.GetStringArray("capturedPiecesWhiteArray", string.Empty, 16);
		capturedPiecesBlackArray = PlayerPrefsX.GetStringArray("capturedPiecesBlackArray", string.Empty, 16);
		if (!sgSavedGameExists)
		{
			capturedCountArray = new int[2];
		}
		player1isWhite = sgPlayerSaved1isWhite;
	}

	private void deleteLastSavedGame()
	{
		sgSavedGameExists = false;
		PlayerPrefs.SetInt("sgSavedGameExists", sgSavedGameExists ? 1 : 0);
	}

	private void gameCenterInit()
	{
	}

	private void gcSubmitScore(long score, int boardId)
	{
	}

	private void gcSubmitAchievement(int achievementID, double progressVal)
	{
	}

	public void backButtonFunctions()
	{
		if (newGamePromo.promoActive)
		{
			GameObject.Find("Canvas/AllParent/MoreGames").GetComponent<newGamePromo>().onClickMoreGamesClose();
			return;
		}
		switch (curScreen)
		{
		case "MainMenu":
			askCloseGame();
			break;
		case "ModeTypeSelect":
			switchScreen("MainMenu");
			break;
		case "About":
			switchScreen("MainMenu");
			break;
		case "Console":
			switchScreen("About");
			gameNameIn();
			break;
		case "Stats":
		case "EnterNameSolo":
		case "HighScores":
			switchScreen("MainMenu");
			gameNameIn();
			break;
		case "Rules":
			if (bGamePaused)
			{
				switchScreen("Pause");
				break;
			}
			switchScreen("MainMenu");
			gameNameIn();
			break;
		case "EnterName":
			switchScreen("ModeTypeSelect");
			gameNameIn();
			break;
		case "SelectAvatar":
			if (modeType == MODE_TYPE.SOLO)
			{
				switchScreen("EnterNameSolo");
			}
			else
			{
				switchScreen("EnterName");
			}
			break;
		case "Settings":
			saveSettings();
			if (bGamePaused)
			{
				switchScreen("Pause");
				break;
			}
			switchScreen("MainMenu");
			gameNameIn();
			break;
		case "Customize":
			saveCustomize();
			switchScreen("MainMenu");
			gameNameIn();
			cameraSwitchMode(CAMERA_MODE.MAIN_MENU);
			break;
		case "InGame":
			pauseGameFunction();
			break;
		case "Pause":
			switchScreen("InGame");
			doThisAfterAnim("pauseUnpauseGame");
			break;
		case "GameOver":
		case "GameOverSolo":
			quitToMainMenu();
			break;
		case "MessageBox":
			messageBoxOnCancel();
			break;
		case "Help":
			showHelpScreen = false;
			if (!tossDone)
			{
				CancelInvoke("doToss");
				Invoke("doToss", 1f);
			}
			if (bGamePaused)
			{
				switchScreen("Pause");
			}
			else
			{
				switchScreen("InGame");
			}
			break;
		}
	}

	private void Update()
	{
		updateMenuSystem();
		if (curScreen == "Help" && Input.GetMouseButtonUp(0))
		{
			backButtonFunctions();
		}
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			backButtonFunctions();
		}
		if (bGamePaused)
		{
			return;
		}
		if (curScreen == "InGame")
		{
			if (Input.touchCount == 1)
			{
				touchDataMove = Input.GetTouch(0);
				switch (touchDataMove.phase)
				{
				case TouchPhase.Began:
					inputValues = Vector2.zero;
					camEasingActive = false;
					camCanRotate = true;
					break;
				case TouchPhase.Moved:
					if (camCanRotate)
					{
						touchSpeed = Mathf.Clamp(touchDataMove.deltaPosition.magnitude / touchDataMove.deltaTime, 1f, 1000f) / 120f;
						if (!float.IsNaN(touchSpeed))
						{
							inputValues.x = Mathf.Clamp(touchDataMove.deltaPosition.x / screenMul / 15f * touchSpeed, -11f, 11f) * sensitivityValue;
							inputValues.y = Mathf.Clamp(touchDataMove.deltaPosition.y / screenMul / 15f * touchSpeed, -11f, 11f) * sensitivityValue;
						}
					}
					break;
				case TouchPhase.Stationary:
				case TouchPhase.Canceled:
					inputValues = Vector2.zero;
					break;
				case TouchPhase.Ended:
					if (Mathf.Abs(inputValues.x) > 0.5f)
					{
						camEasingActive = true;
					}
					else
					{
						inputValues.x = 0f;
					}
					inputValues.y = 0f;
					break;
				}
			}
			else if (Input.touchCount == 2 && tossDone && cameraMode != CAMERA_MODE.TOP)
			{
				touchDataZoom0 = Input.GetTouch(0);
				touchDataZoom1 = Input.GetTouch(1);
				Vector2 vector = touchDataZoom0.position - touchDataZoom0.deltaPosition;
				Vector2 vector2 = touchDataZoom1.position - touchDataZoom1.deltaPosition;
				float magnitude = (vector - vector2).magnitude;
				float magnitude2 = (touchDataZoom0.position - touchDataZoom1.position).magnitude;
				camDistance += (magnitude - magnitude2) / screenMul / 15f * 5f;
				camDistance = Mathf.Clamp(camDistance, 15f, 45f);
			}
			if (camEasingActive)
			{
				inputValues.x *= 0.951f;
				if (Mathf.Abs(inputValues.x) < 0.0001f)
				{
					inputValues.x = 0f;
					camEasingActive = false;
				}
			}
			if (tossDone && cameraMode != CAMERA_MODE.TOP && !cameraLockEnabled)
			{
				inputToRotTarget.x += inputValues.x;
				inputToRotValue.x = Mathf.SmoothDampAngle(inputToRotValue.x, inputToRotTarget.x, ref inputToRotVel.x, 0.05f);
				if (Mathf.Abs(inputValues.y) > Mathf.Abs(inputValues.x) * 4f)
				{
					inputToRotValue.y -= inputValues.y;
				}
			}
			inputToRotValue.y = Mathf.Clamp(inputToRotValue.y, 20f, 70f);
			camParentRotValueY = Mathf.SmoothDampAngle(camParentRotValueY, inputToRotValue.y, ref camParentRotVelY, 0.2f);
			camParentRotation = Quaternion.Euler(camParentRotValueY, inputToRotValue.x, 0f);
			camParentObjInGameTransform.rotation = camParentRotation;
		}
		if (cameraObjTransform.parent == camParentObjMainMenuTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camLocalPosVel, 0.8f);
			setCameraLocalRotSmooth(0.4f);
			if (Time.timeSinceLevelLoad > 1.5f)
			{
				float num = Mathf.Sin(cameraAnimSpeed) * 1.3f;
				float num2 = Mathf.Cos(cameraAnimSpeed) * 1.3f * num;
				camParentObjMainMenuTransform.position = camParentMainMenuStartPos + new Vector3(num, 0f, num2 * 1.8f);
				camParentObjMainMenuTransform.eulerAngles = camParentMainMenuStartRot + new Vector3(num, num2, num2);
				cameraAnimSpeed += 0.18f * Time.deltaTime;
			}
		}
		else if (cameraObjTransform.parent == camParentObjCustomizeTransform || cameraObjTransform.parent == camParentObjBoardCustomizeTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camLocalPosVel, 0.3f);
			setCameraLocalRotSmooth(0.3f);
		}
		else if (cameraObjTransform.parent == camParentObjInGameTransform)
		{
			if (!float.IsNaN(camDistance) && !float.IsNaN(camParentRotValueY))
			{
				cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, new Vector3(0f, -0.11f, 0f - camDistance), ref camLocalPosVel, 0.3f);
			}
			setCameraLocalRotSmooth(0.3f);
			camParentObjInGameTransform.position = Vector3.SmoothDamp(camParentObjInGameTransform.position, thisTransform.position, ref camParentPosVel, 0.3f);
		}
		else if (cameraObjTransform.parent == camParentObjTopTransform)
		{
			cameraObjTransform.localPosition = Vector3.SmoothDamp(cameraObjTransform.localPosition, Vector3.zero, ref camLocalPosVel, 0.2f);
			if (modeType == MODE_TYPE.TWO_PLAYER && cameraMode == CAMERA_MODE.TOP && !turnOrientationEnabled)
			{
				if (!bCurrentlyAnimMoving)
				{
					if (cgManager.humanPlayerSide == TURN.PLAYER_1)
					{
						setCameraLocalRotSmooth(0.25f);
					}
					else
					{
						setCameraLocalRotTopSmooth180(0.25f);
					}
				}
			}
			else if (modeType == MODE_TYPE.SINGLE_PLAYER && cgManager.humanPlayerSide == TURN.PLAYER_2)
			{
				setCameraLocalRotTopSmooth180(0.2f);
			}
			else
			{
				setCameraLocalRotSmooth(0.2f);
			}
		}
		pieceMovementUpdate();
		if (!bGameOver && Input.GetMouseButtonDown(0))
		{
			onMouseClick();
		}
	}

	private void setCameraLocalRotSmooth(float timeVal)
	{
		Vector3 localEulerAngles = cameraObjTransform.localEulerAngles;
		if (cameraObjTransform.localEulerAngles.x > 0.0001f)
		{
			localEulerAngles.x = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.x, 1E-05f, ref camLocalRotVel.x, timeVal);
		}
		if (cameraObjTransform.localEulerAngles.y > 0.0001f)
		{
			localEulerAngles.y = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.y, 1E-05f, ref camLocalRotVel.y, timeVal);
		}
		if (cameraObjTransform.localEulerAngles.z > 0.0001f)
		{
			localEulerAngles.z = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.z, 1E-05f, ref camLocalRotVel.z, timeVal);
		}
		cameraObjTransform.localEulerAngles = localEulerAngles;
	}

	private void setCameraLocalRotTopSmooth180(float timeVal)
	{
		Vector3 localEulerAngles = cameraObjTransform.localEulerAngles;
		if (cameraObjTransform.localEulerAngles.x > 0.0001f)
		{
			localEulerAngles.x = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.x, 1E-05f, ref camLocalRotVel.x, timeVal);
		}
		if (cameraObjTransform.localEulerAngles.y > 0.0001f)
		{
			localEulerAngles.y = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.y, 1E-05f, ref camLocalRotVel.y, timeVal);
		}
		localEulerAngles.z = Mathf.SmoothDampAngle(cameraObjTransform.localEulerAngles.z, 180f, ref camLocalRotVel.z, timeVal);
		cameraObjTransform.localEulerAngles = localEulerAngles;
	}

	private void cameraMatrixInit()
	{
		perspective = cameraObjCamera.projectionMatrix;
		orthoAspect = screenWidth / screenHeight;
		ortho = Matrix4x4.Ortho(-5f * orthoAspect, 5f * orthoAspect, -5f, 5f, 5f, 1000f);
	}

	private Matrix4x4 MatrixLerp(Matrix4x4 from, Matrix4x4 to, float time)
	{
		Matrix4x4 result = default(Matrix4x4);
		for (int i = 0; i < 16; i++)
		{
			result[i] = Mathf.Lerp(from[i], to[i], time);
		}
		return result;
	}

	private IEnumerator LerpFromTo(Matrix4x4 src, Matrix4x4 dest, float duration)
	{
		float startTime = Time.time;
		while (Time.time - startTime < duration)
		{
			cameraObjCamera.projectionMatrix = MatrixLerp(src, dest, (Time.time - startTime) / duration);
			yield return 1;
		}
		cameraObjCamera.projectionMatrix = dest;
	}

	private Coroutine BlendToMatrix(Matrix4x4 targetMatrix, float duration)
	{
		StopAllCoroutines();
		return StartCoroutine(LerpFromTo(cameraObjCamera.projectionMatrix, targetMatrix, duration));
	}

	public void onClickStartGameBtn()
	{
		if (enterNamePlayerTextErrors[0].activeSelf || enterNamePlayerTextErrors[1].activeSelf)
		{
			messageBoxOk("PLEASE ENTER THE PLAYER NAME" + ((modeType != MODE_TYPE.SOLO) ? "S" : string.Empty) + ".", string.Empty);
		}
		enterNamePlayerTextErrors[0].SetActive(false);
		enterNamePlayerTextErrors[1].SetActive(false);
		if (enterNamePlayerTexts[0].text.Trim() == string.Empty || enterNamePlayerTexts[1].text.Trim() == string.Empty)
		{
			if (enterNamePlayerTexts[0].text.Trim() == string.Empty)
			{
				enterNamePlayerTextErrors[0].SetActive(true);
			}
			if (enterNamePlayerTexts[1].text.Trim() == string.Empty)
			{
				enterNamePlayerTextErrors[1].SetActive(true);
			}
		}
		else
		{
			savePlayersData();
			startNewGame();
		}
	}

	private void startNewGame(bool isContinue = false)
	{
		sgSavedGameAlreadyLoaded = true;
		setMenuMusicVol(0.6f);
		if (modeType == MODE_TYPE.SINGLE_PLAYER && !playerNames[1].Contains("[ CPU ]"))
		{
			string[] array;
			(array = playerNames)[1] = array[1] + " [ CPU ]";
		}
		Time.timeScale = 1f;
		bGamePaused = false;
		bGameOver = false;
		tossDone = false;
		undoMoveBtnObj.SetActive(false);
		turnSwitchFadeObj.SetActive(false);
		hideBlinkingText();
		notificationObj.SetActive(false);
		scheduledFunctionAfterNotif = string.Empty;
		CancelInvoke();
		blurGameView(false);
		destroyAllIndicators();
		if (showHelpScreen)
		{
			switchScreen("Help");
		}
		else
		{
			switchScreen("InGame");
			CancelInvoke("doToss");
			Invoke("doToss", 2f);
		}
		selectedPieceAt = string.Empty;
		maxUndosAllowed2PlayerMode = 0;
		lastTwoMovesCapturesOrNot = new int[2];
		bCurrentlyAnimMoving = false;
		if (isContinue)
		{
			cgManager.movesToDo = string.Empty;
			cgManager.curMovingSide = TURN.PLAYER_1;
			cgManager.humanPlayerSide = TURN.PLAYER_1;
			if (modeType == MODE_TYPE.SINGLE_PLAYER && !player1isWhite)
			{
				cgManager.humanPlayerSide = TURN.PLAYER_2;
			}
			waitingForMove = cgManager.humanPlayerSide == cgManager.curMovingSide;
		}
		else
		{
			capturedCountArray = new int[2];
			capturedPiecesWhiteArray = new string[16];
			capturedPiecesBlackArray = new string[16];
			foreach (Transform piecesParentTran in piecesParentTrans)
			{
				UnityEngine.Object.Destroy(piecesParentTran.gameObject);
			}
			foreach (Transform piecesOutParentTran in piecesOutParentTrans)
			{
				UnityEngine.Object.Destroy(piecesOutParentTran.gameObject);
			}
			cgManager.movesToDo = string.Empty;
			cgManager.startFEN = string.Empty;
			cgManager.setStartPosition(string.Empty);
			cgManager.curMovingSide = TURN.PLAYER_1;
			cgManager.humanPlayerSide = TURN.PLAYER_1;
			if (modeType == MODE_TYPE.SINGLE_PLAYER && !player1isWhite)
			{
				cgManager.humanPlayerSide = TURN.PLAYER_2;
			}
			waitingForMove = cgManager.humanPlayerSide == cgManager.curMovingSide;
			positionToBoard();
			deleteLastSavedGame();
		}
		if (!cgManager.isCheckToKing("w") && !cgManager.isCheckToKing("b"))
		{
			IndicatorCheckParentObj.SetActive(false);
		}
		determineCurTurn();
		resetCueAndCamDirection();
		rotate2dPiecesForTurnSwitch((cgManager.humanPlayerSide != TURN.PLAYER_1) ? 180 : 0);
		sgModeSavedType = modeType;
		sgPlayerSaved1isWhite = player1isWhite;
		if (adsRemoved)
		{
			return;
		}
		if (!firstEntryAdShown)
		{
			if (startupCounter > 1)
			{
				adMobComponent.ShowInterstitial();
			}
			firstEntryAdShown = true;
			Invoke("requestAdInterstitialInvoke", 1f);
		}
		else
		{
			adMobComponent.RequestInterstitial();
		}
	}

	private void requestAdInterstitialInvoke()
	{
		adMobComponent.RequestInterstitial();
	}

	public void onClickContinueBtn()
	{
		gameNameOut();
		modeType = sgModeSavedType;
		player1isWhite = sgPlayerSaved1isWhite;
		if (!sgSavedGameAlreadyLoaded)
		{
			startNewGame(true);
		}
		else
		{
			justDoOneSessionContinue();
		}
	}

	private void justDoOneSessionContinue()
	{
		if (modeType == MODE_TYPE.SINGLE_PLAYER && !playerNames[1].Contains("[ CPU ]"))
		{
			string[] array;
			(array = playerNames)[1] = array[1] + " [ CPU ]";
		}
		Time.timeScale = 1f;
		CancelInvoke();
		bGamePaused = false;
		bGameOver = false;
		tossDone = true;
		turnSwitchFadeObj.SetActive(false);
		resetCueAndCamDirection();
		switchScreen("InGame");
		if (cameraMode == CAMERA_MODE.TOP)
		{
			activate_2d_3d("2d");
		}
		CancelInvoke("showContinueNotifInvoke");
		Invoke("showContinueNotifInvoke", 2f);
	}

	private void showContinueNotifInvoke()
	{
		showNotification(playerNames[(int)currentTurn] + " to move.");
	}

	private void determineCurTurn()
	{
		if (player1isWhite)
		{
			currentTurn = cgManager.curMovingSide;
		}
		else
		{
			currentTurn = ((cgManager.curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
		}
	}

	private void doToss()
	{
		if (gameMode == GAME_MODE.CLASSIC || gameMode == GAME_MODE.CHALLENGES)
		{
			showNotification(playerNames[(int)currentTurn] + " will move first.", 5f);
		}
	}

	private void gameStartAfterToss()
	{
		tossDone = true;
		if (modeType == MODE_TYPE.SINGLE_PLAYER && !waitingForMove)
		{
			sendRequestToAI();
		}
	}

	private void chessInit()
	{
		cgManager = new ChessManager();
		if (sgSavedGameExists)
		{
			cgManager.startFEN = sgSavedFEN;
			positionToOutBoard();
			cgManager.setStartPosition(string.Empty);
		}
		else
		{
			cgManager.setStartPosition(string.Empty);
		}
		positionToBoard();
		if (cgManager.isCheckToKing("w") || cgManager.isCheckToKing("b"))
		{
			showCheckIndicator();
		}
	}

	private Vector3 getPiecePosition(string pieceAtVal)
	{
		GameObject gameObject = GameObject.Find("BoardPlaces/Place_" + pieceAtVal);
		Vector3 position = gameObject.transform.position;
		position.y = piecesYPosArray[selectedBoardBorder];
		return position;
	}

	private void createPiece(int piecetype, string pieceAtVal, bool scaleAnim = false)
	{
		GameObject original = piecePrefabsArray[selectedPieceType][piecetype];
		Vector3 piecePosition = getPiecePosition(pieceAtVal);
		GameObject gameObject = UnityEngine.Object.Instantiate(original, piecePosition, Quaternion.identity);
		gameObject.SetActive(true);
		gameObject.name = "Piece_" + pieceAtVal;
		gameObject.transform.parent = piecesParentTrans;
		if (scaleAnim)
		{
			gameObject.transform.Find("innerMesh").gameObject.AddComponent<animScaleComing>();
			if (cameraMode == CAMERA_MODE.TOP)
			{
				gameObject.transform.Find("innerMesh").gameObject.SetActive(false);
				gameObject.transform.Find("piecesShadow").gameObject.SetActive(false);
				gameObject.transform.Find("2dPiece").gameObject.SetActive(true);
			}
			else
			{
				gameObject.transform.Find("innerMesh").gameObject.SetActive(true);
				gameObject.transform.Find("piecesShadow").gameObject.SetActive(true);
				gameObject.transform.Find("2dPiece").gameObject.SetActive(false);
			}
		}
	}

	private void positionToBoard(bool should2d3d = true)
	{
		string curPositionList = cgManager.curPositionList;
		for (int i = 0; curPositionList.Length > i; i += 5)
		{
			string color = curPositionList.Substring(i, 1);
			string figure = curPositionList.Substring(i + 1, 1);
			string pieceAtVal = curPositionList.Substring(i + 2, 2);
			createPiece(pieceTypeForArray(figure, color), pieceAtVal);
		}
		if (should2d3d)
		{
			if (cameraMode == CAMERA_MODE.TOP)
			{
				activate_2d_3d("2d");
			}
			else
			{
				activate_2d_3d("3d");
			}
		}
		else
		{
			activate_2d_3d("3d");
		}
	}

	private void createOutPiece(int typeVal, Vector3 posVal, string nameVal)
	{
		GameObject original = piecePrefabsArray[selectedPieceType][typeVal];
		GameObject gameObject = UnityEngine.Object.Instantiate(original, posVal, Quaternion.identity);
		gameObject.SetActive(true);
		gameObject.name = nameVal;
		gameObject.transform.parent = piecesOutParentTrans;
	}

	private void positionToOutBoard()
	{
		for (int i = 0; i < capturedCountArray[0]; i++)
		{
			createOutPiece(pieceTypeForArray(capturedPiecesWhiteArray[i], "w"), moveOutPlacesWhiteArray[i], "w" + i);
		}
		for (int j = 0; j < capturedCountArray[1]; j++)
		{
			createOutPiece(pieceTypeForArray(capturedPiecesBlackArray[j], "b"), moveOutPlacesBlackArray[j], "b" + j);
		}
	}

	private int pieceTypeForArray(string figure1, string color1)
	{
		int result = 0;
		if (color1 == "w")
		{
			switch (figure1)
			{
			case "R":
				result = 0;
				break;
			case "N":
				result = 1;
				break;
			case "B":
				result = 2;
				break;
			case "Q":
				result = 3;
				break;
			case "K":
				result = 4;
				break;
			case "p":
				result = 5;
				break;
			}
		}
		else if (color1 == "b")
		{
			switch (figure1)
			{
			case "R":
				result = 6;
				break;
			case "N":
				result = 7;
				break;
			case "B":
				result = 8;
				break;
			case "Q":
				result = 9;
				break;
			case "K":
				result = 10;
				break;
			case "p":
				result = 11;
				break;
			}
		}
		return result;
	}

	private string pieceLongType(string figure1)
	{
		string result = string.Empty;
		switch (figure1)
		{
		case "p":
			result = "pawn";
			break;
		case "N":
			result = "knight";
			break;
		case "B":
			result = "bishop";
			break;
		case "R":
			result = "rook";
			break;
		case "Q":
			result = "queen";
			break;
		case "K":
			result = "king";
			break;
		}
		return result;
	}

	private void onMouseClick()
	{
		RaycastHit hitInfo;
		if (curScreen != "InGame" || !Physics.Raycast(cameraObjCamera.ScreenPointToRay(Input.mousePosition), out hitInfo, 1000f, placesLayerMask) || cgManager.isMoving || !waitingForMove)
		{
			return;
		}
		currentClickedAt = hitInfo.transform.name.Substring(6, 2);
		string text = cgManager.whatAt(currentClickedAt);
		if (text.Length > 0 && text.Substring(0, 1) == ((cgManager.humanPlayerSide != TURN.PLAYER_1) ? "b" : "w"))
		{
			selectedPieceAt = currentClickedAt;
			destroyAllIndicators();
			createIndicator(selectedPieceAt, "blue");
			if (!showLegalMovesEnabled)
			{
				return;
			}
			for (int i = 0; i < 64; i++)
			{
				if (cgManager.dCanBeMoved(selectedPieceAt, allMovesPlacesIDs[i]))
				{
					createIndicator(allMovesPlacesIDs[i], "green");
				}
			}
		}
		else if (waitingForMove)
		{
			if (toPromoteVal < 4)
			{
				cgManager.c0_from_engine_become = toPromoteArray[toPromoteVal];
				moveNextStep();
			}
			else
			{
				if (selectedPieceAt.Length <= 0)
				{
					return;
				}
				if (cgManager.whatAt(selectedPieceAt).Substring(1, 1) == "p")
				{
					if (cgManager.dCanBeMoved(selectedPieceAt, currentClickedAt))
					{
						if (currentClickedAt.Substring(1, 1) == "8" || currentClickedAt.Substring(1, 1) == "1")
						{
							switchScreen("PromoteAsk");
							return;
						}
						cgManager.c0_from_engine_become = toPromoteArray[0];
						moveNextStep();
					}
				}
				else
				{
					cgManager.c0_from_engine_become = toPromoteArray[0];
					moveNextStep();
				}
			}
		}
		else
		{
			cgManager.c0_from_engine_become = toPromoteArray[0];
			moveNextStep();
		}
	}

	private void moveNextStep()
	{
		if (selectedPieceAt.Length > 0 && cgManager.dCanBeMoved(selectedPieceAt, currentClickedAt))
		{
			string text = cgManager.whatAt(currentClickedAt);
			if (text.Length > 0)
			{
				capturedPieceColor = text.Substring(0, 1);
				capturedPieceType = text.Substring(1, 1);
			}
			cgManager.doMoveTo(selectedPieceAt, currentClickedAt);
			cgManager.curMovingSide = ((cgManager.curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
			if (modeType == MODE_TYPE.TWO_PLAYER)
			{
				cgManager.humanPlayerSide = cgManager.curMovingSide;
			}
			startPieceMovement();
		}
	}

	public void onPromoteAskChoosen(int val)
	{
		cgManager.c0_from_engine_become = toPromoteArray[val];
		moveNextStep();
		switchScreen("InGame");
	}

	private void createIndicator(string pos, string colorVal)
	{
		GameObject gameObject;
		switch (colorVal)
		{
		case "red":
			gameObject = UnityEngine.Object.Instantiate(indicatorRedObj);
			break;
		case "green":
			gameObject = UnityEngine.Object.Instantiate(indicatorGreenObj);
			break;
		case "blue":
			gameObject = UnityEngine.Object.Instantiate(indicatorBlueObj);
			break;
		default:
			gameObject = UnityEngine.Object.Instantiate(indicatorGreenObj);
			break;
		}
		gameObject.transform.parent = moveIndicatorsParentTrans;
		gameObject.transform.position = getPiecePosition(pos);
	}

	private void destroyAllIndicators()
	{
		foreach (Transform moveIndicatorsParentTran in moveIndicatorsParentTrans)
		{
			UnityEngine.Object.Destroy(moveIndicatorsParentTran.gameObject);
		}
	}

	private void pieceMovementUpdate()
	{
		if (cgManager.movesToDo.Length <= 0 || !bCurrentlyAnimMoving)
		{
			return;
		}
		float t = (Time.time - animStartTime) / 4f;
		moveAnimValue = Mathf.SmoothStep(moveAnimValue, 1f, t);
		if ((bool)pieceToMoveObj)
		{
			pieceToMoveObj.transform.position = moveFromPos + (moveToPos - moveFromPos) * moveAnimValue;
		}
		if (curMovingPieceType == "knight")
		{
			pieceInnerMeshTrans.SetLocalPositionY(Mathf.Sin(moveAnimValue * (float)Math.PI));
		}
		if (bc == "0" && curMovingPieceType == "rook")
		{
			pieceInnerMeshTrans.SetLocalPositionY(Mathf.Sin(moveAnimValue * (float)Math.PI));
		}
		if (pieceToGoOut != null)
		{
			Vector3 vector;
			if (capturedPieceColor == "w")
			{
				if (bWasEnPassantCapture)
				{
					if (moveAnimValue < 0.8f)
					{
						vector = new Vector3(moveOutPlacesWhiteArray[capturedCountArray[0] - 1].x, pieceToGoOut.transform.position.y, moveOutPlacesWhiteArray[capturedCountArray[0] - 1].z);
						pieceToGoOut.transform.position = moveFromEnPassantPos + (vector - moveFromEnPassantPos) * moveAnimValue;
					}
					else
					{
						pieceToGoOut.transform.position = moveFromEnPassantPos + (moveOutPlacesWhiteArray[capturedCountArray[0] - 1] - moveFromEnPassantPos) * moveAnimValue;
					}
				}
				else if (moveAnimValue < 0.8f)
				{
					vector = new Vector3(moveOutPlacesWhiteArray[capturedCountArray[0] - 1].x, pieceToGoOut.transform.position.y, moveOutPlacesWhiteArray[capturedCountArray[0] - 1].z);
					pieceToGoOut.transform.position = moveToPos + (vector - moveToPos) * moveAnimValue;
				}
				else
				{
					pieceToGoOut.transform.position = moveToPos + (moveOutPlacesWhiteArray[capturedCountArray[0] - 1] - moveToPos) * moveAnimValue;
				}
			}
			else if (capturedPieceColor == "b")
			{
				if (bWasEnPassantCapture)
				{
					if (moveAnimValue < 0.8f)
					{
						vector = new Vector3(moveOutPlacesBlackArray[capturedCountArray[1] - 1].x, pieceToGoOut.transform.position.y, moveOutPlacesBlackArray[capturedCountArray[1] - 1].z);
						pieceToGoOut.transform.position = moveFromEnPassantPos + (vector - moveFromEnPassantPos) * moveAnimValue;
					}
					else
					{
						pieceToGoOut.transform.position = moveFromEnPassantPos + (moveOutPlacesBlackArray[capturedCountArray[1] - 1] - moveFromEnPassantPos) * moveAnimValue;
					}
				}
				else if (moveAnimValue < 0.8f)
				{
					vector = new Vector3(moveOutPlacesBlackArray[capturedCountArray[1] - 1].x, pieceToGoOut.transform.position.y, moveOutPlacesBlackArray[capturedCountArray[1] - 1].z);
					pieceToGoOut.transform.position = moveToPos + (vector - moveToPos) * moveAnimValue;
				}
				else
				{
					pieceToGoOut.transform.position = moveToPos + (moveOutPlacesBlackArray[capturedCountArray[1] - 1] - moveToPos) * moveAnimValue;
				}
			}
			pieceGoingOutInnerMeshTrans.SetLocalPositionY(Mathf.Sin(moveAnimValue * (float)Math.PI) * 3f);
		}
		if (moveAnimValue >= 0.999f)
		{
			moveAnimValue = 1f;
			onMoveComplete();
		}
	}

	private void startPieceMovement()
	{
		bWasEnPassantCapture = false;
		moveFromPlace = cgManager.movesToDo.Substring(0, 2);
		moveToPlace = cgManager.movesToDo.Substring(2, 2);
		bc = ((cgManager.movesToDo.Length <= 4 || !(cgManager.movesToDo.Substring(4, 1) == "[")) ? " " : cgManager.movesToDo.Substring(5, 1));
		pieceToMoveObj = GameObject.Find("PiecesParent/Piece_" + moveFromPlace);
		pieceInnerMeshTrans = pieceToMoveObj.transform.Find("innerMesh");
		curMovingPieceVal = (("QRBN".IndexOf(bc) < 0) ? cgManager.whatAt(moveToPlace).Substring(1, 1) : "p");
		curMovingPieceColor = cgManager.whatAt(moveToPlace).Substring(0, 1);
		curMovingPieceType = pieceLongType(curMovingPieceVal);
		moveFromPos = getPiecePosition(moveFromPlace);
		moveToPos = getPiecePosition(moveToPlace);
		destroyAllIndicators();
		if (showLastMoveEnabled)
		{
			createIndicator(moveFromPlace, "red");
			createIndicator(moveToPlace, "red");
		}
		IndicatorCheckParentObj.SetActive(false);
		GameObject gameObject = GameObject.Find("PiecesParent/Piece_" + moveToPlace);
		if (cgManager.movesToDo.Length <= 7)
		{
			lastTwoMovesCapturesOrNot[1] = lastTwoMovesCapturesOrNot[0];
			lastTwoMovesCapturesOrNot[0] = 0;
			maxUndosAllowed2PlayerMode++;
			if (maxUndosAllowed2PlayerMode > 2)
			{
				maxUndosAllowed2PlayerMode = 2;
			}
		}
		if (gameObject == null)
		{
			if (curMovingPieceType == "pawn" && moveFromPlace.Substring(0, 1) != moveToPlace.Substring(0, 1))
			{
				enPassantCapturePlace = moveToPlace.Substring(0, 1) + moveFromPlace.Substring(1, 1);
				moveFromEnPassantPos = getPiecePosition(enPassantCapturePlace);
				gameObject = GameObject.Find("PiecesParent/Piece_" + enPassantCapturePlace);
				if (gameObject != null)
				{
					showNotification("EN PASSANT");
					totalEnPassant++;
					PlayerPrefs.SetInt("totalEnPassant", totalEnPassant);
					bWasEnPassantCapture = true;
					pieceToGoOut = gameObject;
					pieceGoingOutInnerMeshTrans = pieceToGoOut.transform.Find("innerMesh");
					gameObject.transform.parent = piecesOutParentTrans;
					lastTwoMovesCapturesOrNot[0] = 1;
					if (curMovingPieceColor == "b")
					{
						gameObject.name = "w" + capturedCountArray[0];
						capturedPieceColor = "w";
						capturedPiecesWhiteArray[capturedCountArray[0]] = "p";
						capturedCountArray[0]++;
					}
					else if (curMovingPieceColor == "w")
					{
						gameObject.name = "b" + capturedCountArray[1];
						capturedPieceColor = "b";
						capturedPiecesBlackArray[capturedCountArray[1]] = "p";
						capturedCountArray[1]++;
					}
				}
			}
		}
		else
		{
			pieceToGoOut = gameObject;
			pieceGoingOutInnerMeshTrans = pieceToGoOut.transform.Find("innerMesh");
			gameObject.transform.parent = piecesOutParentTrans;
			lastTwoMovesCapturesOrNot[0] = 1;
			if (capturedPieceColor == "w")
			{
				gameObject.name = "w" + capturedCountArray[0];
				capturedPiecesWhiteArray[capturedCountArray[0]] = capturedPieceType;
				capturedCountArray[0]++;
			}
			else if (capturedPieceColor == "b")
			{
				gameObject.name = "b" + capturedCountArray[1];
				capturedPiecesBlackArray[capturedCountArray[1]] = capturedPieceType;
				capturedCountArray[1]++;
			}
		}
		moveAnimValue = 0f;
		animStartTime = Time.time;
		bCurrentlyAnimMoving = true;
	}

	private void onMoveComplete()
	{
		pieceToMoveObj.name = "Piece_" + moveToPlace;
		if ("QRBN".IndexOf(bc) >= 0)
		{
			pieceToMoveObj.name = "Piece_OLD";
			animScaleComing animScaleComing2 = pieceToMoveObj.transform.Find("innerMesh").gameObject.AddComponent<animScaleComing>();
			animScaleComing2.scaleDown = true;
			UnityEngine.Object.Destroy(pieceToMoveObj, 2f);
			createPiece(pieceTypeForArray(bc, curMovingPieceColor), moveToPlace, true);
			GameObject gameObject = UnityEngine.Object.Instantiate(promotionParticleObj);
			gameObject.transform.position = getPiecePosition(moveToPlace);
			gameObject.SetActive(true);
			UnityEngine.Object.Destroy(gameObject, 3f);
			Invoke("playPromoteSoundInvoke", 0.3f);
			totalPromotion++;
			PlayerPrefs.SetInt("totalPromotion", totalPromotion);
		}
		if (modeType == MODE_TYPE.TWO_PLAYER)
		{
			if (cgManager.movesToDo.Length <= 7)
			{
				waitingForMove = true;
			}
		}
		else
		{
			waitingForMove = cgManager.curMovingSide == cgManager.humanPlayerSide;
		}
		cgManager.movesToDo = cgManager.movesToDo.Substring((!(bc == " ")) ? 7 : 4);
		pieceToGoOut = null;
		if (waitingForMove && undoOptionEnabled)
		{
			undoMoveBtnObj.SetActive(true);
		}
		if (cgManager.movesToDo.Length == 0)
		{
			cgManager.isMoving = false;
			bCurrentlyAnimMoving = false;
			selectedPieceAt = string.Empty;
			string msg = string.Empty;
			bool flag = cgManager.isCheckToKing("w");
			bool flag2 = cgManager.isCheckToKing("b");
			if (flag || flag2)
			{
				showCheckIndicator();
				playSoundFX(kingCheckSound);
				if (flag)
				{
					if (player1isWhite)
					{
						totalCheckByOpponent++;
						PlayerPrefs.SetInt("totalCheckByOpponent", totalCheckByOpponent);
					}
					else
					{
						totalCheckToOpponent++;
						PlayerPrefs.SetInt("totalCheckToOpponent", totalCheckToOpponent);
					}
				}
				else if (flag2)
				{
					if (player1isWhite)
					{
						totalCheckToOpponent++;
						PlayerPrefs.SetInt("totalCheckToOpponent", totalCheckToOpponent);
					}
					else
					{
						totalCheckByOpponent++;
						PlayerPrefs.SetInt("totalCheckByOpponent", totalCheckByOpponent);
					}
				}
				if (cgManager.isMateToKing("w"))
				{
					msg = "CHECKMATE!";
					bGameOver = true;
					gameWinner = (player1isWhite ? TURN.PLAYER_2 : TURN.PLAYER_1);
					gameWasDraw = false;
				}
				if (cgManager.isMateToKing("b"))
				{
					msg = "CHECKMATE!";
					bGameOver = true;
					gameWinner = ((!player1isWhite) ? TURN.PLAYER_2 : TURN.PLAYER_1);
					gameWasDraw = false;
				}
			}
			else if ((cgManager.curMovingSide == TURN.PLAYER_1 && cgManager.isPateToKing("w")) || (cgManager.curMovingSide == TURN.PLAYER_2 && cgManager.isPateToKing("b")))
			{
				msg = "STALEMATE, DRAW";
				bGameOver = true;
				gameWasDraw = true;
				totalDraws++;
				PlayerPrefs.SetInt("totalDraws", totalDraws);
			}
			if (bGameOver)
			{
				scheduledFunctionAfterNotif = "gameCompleteEvent";
				showNotification(msg, 4f);
				deleteLastSavedGame();
				hideBlinkingText();
				if (modeType == MODE_TYPE.TWO_PLAYER || (modeType == MODE_TYPE.SINGLE_PLAYER && gameWinner == TURN.PLAYER_1))
				{
					Invoke("playGameWinSoundInvoke", 0.2f);
				}
				if (modeType == MODE_TYPE.SINGLE_PLAYER)
				{
					totalGamesPlayedVsCPU++;
					PlayerPrefs.SetInt("totalGamesPlayedVsCPU", totalGamesPlayedVsCPU);
					if (gameWinner == TURN.PLAYER_1)
					{
						totalGamesWonVsCPU++;
						PlayerPrefs.SetInt("totalGamesWonVsCPU", totalGamesWonVsCPU);
					}
				}
				if (modeType == MODE_TYPE.TWO_PLAYER)
				{
					totalGamesPlayedVsHuman++;
					PlayerPrefs.SetInt("totalGamesPlayedVsHuman", totalGamesPlayedVsHuman);
					if (gameWinner == TURN.PLAYER_1)
					{
						totalGamesWonVsHuman++;
						PlayerPrefs.SetInt("totalGamesWonVsHuman", totalGamesWonVsHuman);
					}
				}
				egHighScoresComp.submitScore(totalGamesWonVsCPU + totalGamesWonVsHuman, playerNames[0]);
				return;
			}
			determineCurTurn();
			if (cgManager.curMovingSide == TURN.PLAYER_1)
			{
				saveCurrentGame();
			}
			if (waitingForMove)
			{
				fenBeforeAIMove = cgManager.getFEN();
				hideBlinkingText();
				if (modeType == MODE_TYPE.TWO_PLAYER)
				{
					startTurnSwitchFadeEffect();
				}
			}
			else
			{
				sendRequestToAI();
			}
		}
		else
		{
			startPieceMovement();
		}
	}

	private void showCheckIndicator()
	{
		if (cgManager.isCheckToKing("w"))
		{
			IndicatorCheckParentObj.SetActive(true);
			Vector3 position = getPiecePosition(cgManager.inCheckFromPlace) + new Vector3(0f, 0.25f, 0f);
			Vector3 position2 = getPiecePosition(cgManager.getKingPos("w")) + new Vector3(0f, 0.25f, 0f);
			indicatorCheckLineRend.SetPosition(0, position);
			indicatorCheckLineRend.SetPosition(1, position2);
			IndicatorCheckRound1.position = position;
			IndicatorCheckRound2.position = position2;
		}
		else if (cgManager.isCheckToKing("b"))
		{
			IndicatorCheckParentObj.SetActive(true);
			Vector3 position = getPiecePosition(cgManager.inCheckFromPlace) + new Vector3(0f, 0.25f, 0f);
			Vector3 position2 = getPiecePosition(cgManager.getKingPos("b")) + new Vector3(0f, 0.25f, 0f);
			indicatorCheckLineRend.SetPosition(0, position);
			indicatorCheckLineRend.SetPosition(1, position2);
			IndicatorCheckRound1.position = position;
			IndicatorCheckRound2.position = position2;
		}
	}

	private void sendRequestToAI()
	{
		showBlinkingText("Thinking...");
		requestStr = cgManager.getFEN();
		answerStr = string.Empty;
		engAnswerForCallback = string.Empty;
		if (requestStr.Length <= 0)
		{
			return;
		}
		answerStr = chessAI.GetNextMove(requestStr, null, chessDifficulty);
		if (answerStr != null)
		{
			if (answerStr.Length > 0)
			{
				engAnswerForCallback = answerStr.Substring(0, 2) + "-" + answerStr.Substring(2, 2);
			}
			if (answerStr.Length > 4)
			{
				engAnswerForCallback = engAnswerForCallback + "=" + answerStr.Substring(4, 1).ToUpper();
			}
		}
		else
		{
			Debug.Log("answerStr was null");
			Debug.Log(answerStr);
			Debug.Log("FEN:  " + fenBeforeAIMove);
		}
		requestStr = string.Empty;
		Invoke("callbackEngineAnswer", UnityEngine.Random.Range(1f, 2f));
	}

	private void callbackEngineAnswer()
	{
		if (engAnswerForCallback.Length <= 0)
		{
			return;
		}
		cgManager.c0_from_engine_become = ((engAnswerForCallback.Length <= 5) ? "Q" : engAnswerForCallback.Substring(6, 1));
		if (cgManager.dCanBeMoved(engAnswerForCallback.Substring(0, 2), engAnswerForCallback.Substring(3, 2)))
		{
			string text = cgManager.whatAt(engAnswerForCallback.Substring(3, 2));
			if (text.Length > 0)
			{
				capturedPieceColor = text.Substring(0, 1);
				capturedPieceType = text.Substring(1, 1);
			}
			cgManager.doMoveTo(engAnswerForCallback.Substring(0, 2), engAnswerForCallback.Substring(3, 2));
			cgManager.curMovingSide = ((cgManager.curMovingSide == TURN.PLAYER_1) ? TURN.PLAYER_2 : TURN.PLAYER_1);
			startPieceMovement();
		}
	}

	public void undoMove()
	{
		if (bGameOver || cgManager.isMoving || cgManager.movesToDo.Length != 0 || cgManager.curMovingSide != cgManager.humanPlayerSide || bCurrentlyAnimMoving)
		{
			return;
		}
		destroyAllIndicators();
		foreach (Transform piecesParentTran in piecesParentTrans)
		{
			UnityEngine.Object.Destroy(piecesParentTran.gameObject);
		}
		if (lastTwoMovesCapturesOrNot[0] == 1)
		{
			capturedCountArray[(int)cgManager.curMovingSide]--;
			UnityEngine.Object.Destroy(piecesOutParentTrans.Find(((cgManager.curMovingSide != TURN.PLAYER_1) ? "b" : "w") + capturedCountArray[(int)cgManager.curMovingSide]).gameObject);
			lastTwoMovesCapturesOrNot[0] = 0;
		}
		cgManager.takeBack();
		if (modeType == MODE_TYPE.SINGLE_PLAYER && cgManager.curMovingSide != cgManager.humanPlayerSide)
		{
			if (lastTwoMovesCapturesOrNot[1] == 1)
			{
				capturedCountArray[(int)cgManager.curMovingSide]--;
				UnityEngine.Object.Destroy(piecesOutParentTrans.Find(((cgManager.curMovingSide != TURN.PLAYER_1) ? "b" : "w") + capturedCountArray[(int)cgManager.curMovingSide]).gameObject);
				lastTwoMovesCapturesOrNot[1] = 0;
			}
			cgManager.takeBack();
		}
		if (modeType == MODE_TYPE.TWO_PLAYER)
		{
			maxUndosAllowed2PlayerMode--;
			cgManager.humanPlayerSide = cgManager.curMovingSide;
		}
		determineCurTurn();
		if (modeType == MODE_TYPE.TWO_PLAYER)
		{
			waitingForMove = true;
			startTurnSwitchFadeEffect();
		}
		else
		{
			waitingForMove = cgManager.curMovingSide == cgManager.humanPlayerSide;
		}
		positionToBoard();
		if (modeType == MODE_TYPE.TWO_PLAYER)
		{
			if (maxUndosAllowed2PlayerMode == 0)
			{
				undoMoveBtnObj.SetActive(false);
			}
		}
		else
		{
			undoMoveBtnObj.SetActive(false);
		}
		if (cgManager.isCheckToKing("w") || cgManager.isCheckToKing("b"))
		{
			showCheckIndicator();
		}
		else
		{
			IndicatorCheckParentObj.SetActive(false);
		}
		if (modeType == MODE_TYPE.SINGLE_PLAYER && cgManager.curMovingSide != cgManager.humanPlayerSide)
		{
			sendRequestToAI();
		}
	}

	private void gameCompleteEvent()
	{
		bGameOver = true;
		if (modeType == MODE_TYPE.SOLO)
		{
			switchScreen("GameOverSolo");
			gmOverSoloTitleText.text = "GAME OVER";
			gmOverSoloScoreText.text = string.Empty + scoreValue;
			string empty = string.Empty;
			gmOverSoloScoreBestText.text = empty;
			Invoke("playGameWinSoundInvoke", 0.3f);
		}
		else
		{
			switchScreen("GameOver");
			gmOverAvatarObjs[0].GetComponent<Image>().sprite = avatarTexArray[chosenAvatar[0]];
			gmOverAvatarObjs[1].GetComponent<Image>().sprite = avatarTexArray[chosenAvatar[1]];
			gmOverNameTexts[0].text = playerNames[0];
			gmOverNameTexts[1].text = playerNames[1];
			if (gameWasDraw)
			{
				gmOverTitleText.text = "STALEMATE";
				gmOverDrawTextObj.SetActive(true);
				gmOverWinnerParentTrans.gameObject.SetActive(false);
			}
			else
			{
				gmOverTitleText.text = "GAME COMPLETE";
				gmOverDrawTextObj.SetActive(false);
				gmOverWinnerParentTrans.gameObject.SetActive(true);
				gmOverWinnerParentTrans.SetParent(gmOverAvatarObjs[(int)gameWinner].transform, false);
			}
			gmOverBtnsText[0].text = "PLAY AGAIN";
			gmOverBtnsText[1].text = "MAIN MENU";
		}
		saveCommonStats();
		blurGameView(true);
		if (!adsRemoved)
		{
			adMobComponent.ShowInterstitial();
		}
	}

	private void quitToMainMenu()
	{
		if (!bGameOver)
		{
			saveCommonStats();
			if (!adsRemoved)
			{
				adMobComponent.ShowInterstitial();
			}
		}
		bGamePaused = false;
		bGameOver = false;
		Time.timeScale = 1f;
		playerNames[1] = PlayerPrefs.GetString("playerNames1", playerNames[1]);
		cameraSwitchMode(CAMERA_MODE.MAIN_MENU);
		activate_2d_3d("3d");
		hideBlinkingText();
		CancelInvoke("doToss");
		CancelInvoke("showContinueNotifInvoke");
		CancelInvoke("turnSwitchFadeInInvoke");
		CancelInvoke("turnSwitchFadeOutInvoke");
		setMenuMusicVol(1f);
		blurGameView(false);
		destroyAllIndicators();
		switchScreen("MainMenu");
		gameNameIn();
		if (!sgSavedGameExists)
		{
			continueGameBtnObj.SetActive(false);
		}
		else
		{
			continueGameBtnObj.SetActive(true);
		}
		rateGameMsgScriptComp.askToRate();
	}

	private void cameraSwitchMode(CAMERA_MODE val)
	{
		switch (val)
		{
		case CAMERA_MODE.MAIN_MENU:
			cameraObjTransform.parent = camParentObjMainMenuTransform;
			BlendToMatrix(perspective, 5f);
			break;
		case CAMERA_MODE.NORMAL:
			cameraObjTransform.parent = camParentObjInGameTransform;
			BlendToMatrix(perspective, 5f);
			break;
		case CAMERA_MODE.TOP:
			cameraObjTransform.parent = camParentObjTopTransform;
			BlendToMatrix(ortho, 0.5f);
			break;
		case CAMERA_MODE.CUSTOMIZE:
			cameraObjTransform.parent = camParentObjCustomizeTransform;
			BlendToMatrix(perspective, 5f);
			break;
		case CAMERA_MODE.BOARD_CUSTOMIZE:
			cameraObjTransform.parent = camParentObjBoardCustomizeTransform;
			BlendToMatrix(perspective, 5f);
			break;
		}
	}

	public void onClickCameraBtn()
	{
		if (doNormalCameraBtnAction)
		{
			if (cameraMode == CAMERA_MODE.NORMAL)
			{
				cameraMode = CAMERA_MODE.TOP;
				cameraSwitchMode(cameraMode);
				activate_2d_3d("2d");
				rotate2dPiecesForTurnSwitch((cgManager.humanPlayerSide != TURN.PLAYER_1) ? 180 : 0);
			}
			else if (cameraMode == CAMERA_MODE.TOP)
			{
				cameraMode = CAMERA_MODE.NORMAL;
				cameraSwitchMode(cameraMode);
				activate_2d_3d("3d");
			}
			cameraPrevMode = cameraMode;
			playButtonClickSound();
		}
	}

	private void activate_2d_3d(string val)
	{
		if (val == "2d")
		{
			foreach (Transform piecesParentTran in piecesParentTrans)
			{
				piecesParentTran.Find("innerMesh").gameObject.SetActive(false);
				piecesParentTran.Find("piecesShadow").gameObject.SetActive(false);
				piecesParentTran.Find("2dPiece").gameObject.SetActive(true);
			}
			{
				foreach (Transform piecesOutParentTran in piecesOutParentTrans)
				{
					piecesOutParentTran.Find("innerMesh").gameObject.SetActive(false);
					piecesOutParentTran.Find("piecesShadow").gameObject.SetActive(false);
					piecesOutParentTran.Find("2dPiece").gameObject.SetActive(true);
				}
				return;
			}
		}
		if (!(val == "3d"))
		{
			return;
		}
		foreach (Transform piecesParentTran2 in piecesParentTrans)
		{
			piecesParentTran2.Find("innerMesh").gameObject.SetActive(true);
			piecesParentTran2.Find("piecesShadow").gameObject.SetActive(true);
			piecesParentTran2.Find("2dPiece").gameObject.SetActive(false);
		}
		foreach (Transform piecesOutParentTran2 in piecesOutParentTrans)
		{
			piecesOutParentTran2.Find("innerMesh").gameObject.SetActive(true);
			piecesOutParentTran2.Find("piecesShadow").gameObject.SetActive(true);
			piecesOutParentTran2.Find("2dPiece").gameObject.SetActive(false);
		}
	}

	public void cameraBtnOnPointerDown()
	{
		doNormalCameraBtnAction = true;
		Invoke("cameraBtnHoldTimerInvoke", 1f);
	}

	public void cameraBtnOnPointerUp()
	{
		CancelInvoke("cameraBtnHoldTimerInvoke");
	}

	private void cameraBtnHoldTimerInvoke()
	{
		if (cameraMode != CAMERA_MODE.TOP)
		{
			doNormalCameraBtnAction = false;
			resetCueAndCamDirection(true, true, true);
			playButtonClickSound();
		}
	}

	private void updateScore(int val)
	{
		scoreValue = val;
		guiScoreDisplayText.text = scoreValue + string.Empty;
	}

	private void showNotification(string msg, float timeout = 3f)
	{
		notificationScript.notifText = alertOptionalTextPrefix + msg;
		notificationScript.timeout = timeout;
		notifScriptComp.showNotification();
		alertOptionalTextPrefix = string.Empty;
	}

	public void onNotificationComplete()
	{
		if (!tossDone)
		{
			gameStartAfterToss();
		}
		if (scheduledFunctionAfterNotif != string.Empty)
		{
			Invoke(scheduledFunctionAfterNotif, 0f);
			scheduledFunctionAfterNotif = string.Empty;
		}
	}

	private void showBlinkingText(string val)
	{
		blinkingTextObj.SetActive(true);
		blinkingTextText.text = val;
	}

	private void hideBlinkingText()
	{
		blinkingTextObj.SetActive(false);
	}

	private void resetCueAndCamDirection(bool withAnim = false, bool alsoResetZoom = false, bool alsoRotY = false)
	{
		if (withAnim)
		{
			cameraObjTransform.parent = null;
		}
		if (alsoResetZoom)
		{
			camDistance = 19f;
		}
		if (alsoRotY)
		{
			inputToRotValue.y = 40f;
			inputToRotTarget.y = 40f;
		}
		inputValues.x = 0f;
		inputToRotTarget.x = 180f;
		if (modeType == MODE_TYPE.SINGLE_PLAYER)
		{
			if (!player1isWhite)
			{
				inputToRotTarget.x = 0f;
			}
		}
		else if (modeType == MODE_TYPE.TWO_PLAYER && cgManager.humanPlayerSide == TURN.PLAYER_2)
		{
			inputToRotTarget.x = 0f;
		}
		inputToRotValue.x = inputToRotTarget.x;
		if (turnOrientationEnabled)
		{
			if (modeType == MODE_TYPE.TWO_PLAYER && cameraMode != CAMERA_MODE.TOP)
			{
				if (inputToRotTarget.x == 180f)
				{
					Screen.orientation = ScreenOrientation.LandscapeLeft;
				}
				else
				{
					Screen.orientation = ScreenOrientation.LandscapeRight;
				}
			}
			else
			{
				Screen.orientation = ScreenOrientation.LandscapeLeft;
			}
		}
		camParentRotation = Quaternion.Euler(camParentRotValueY, inputToRotValue.x, 0f);
		camParentObjInGameTransform.rotation = camParentRotation;
		cameraMode = cameraPrevMode;
		cameraSwitchMode(cameraMode);
	}

	private void startTurnSwitchFadeEffect()
	{
		if (cameraMode == CAMERA_MODE.TOP)
		{
			rotate2dPiecesForTurnSwitch((cgManager.humanPlayerSide != TURN.PLAYER_1) ? 180 : 0);
			resetCueAndCamDirection();
			return;
		}
		turnSwitchFadeObj.SetActive(true);
		turnSwitchFadeAlphaVal = 0f;
		turnSwitchFadeCanvasGrp.alpha = turnSwitchFadeAlphaVal;
		InvokeRepeating("turnSwitchFadeInInvoke", 0f, 0.01f);
	}

	private void turnSwitchFadeInInvoke()
	{
		turnSwitchFadeAlphaVal += 1.2f * Time.deltaTime;
		turnSwitchFadeCanvasGrp.alpha = turnSwitchFadeAlphaVal;
		if (turnSwitchFadeAlphaVal >= 1f)
		{
			resetCueAndCamDirection();
			turnSwitchFadeAlphaVal = 1f;
			CancelInvoke("turnSwitchFadeInInvoke");
			InvokeRepeating("turnSwitchFadeOutInvoke", 0.2f, 0.01f);
		}
	}

	private void turnSwitchFadeOutInvoke()
	{
		turnSwitchFadeAlphaVal -= 1.2f * Time.deltaTime;
		turnSwitchFadeCanvasGrp.alpha = turnSwitchFadeAlphaVal;
		if (turnSwitchFadeAlphaVal <= 0f)
		{
			turnSwitchFadeObj.SetActive(false);
			CancelInvoke("turnSwitchFadeOutInvoke");
		}
	}

	private void rotate2dPiecesForTurnSwitch(int rotVal)
	{
		foreach (Transform piecesParentTran in piecesParentTrans)
		{
			piecesParentTran.Find("2dPiece").eulerAngles = new Vector3(0f, rotVal, 0f);
		}
		foreach (Transform piecesOutParentTran in piecesOutParentTrans)
		{
			piecesOutParentTran.Find("2dPiece").eulerAngles = new Vector3(0f, rotVal, 0f);
		}
	}

	private void pauseGameFunction()
	{
		string empty = string.Empty;
		pauseStatsText = string.Empty;
		if (modeType != MODE_TYPE.SOLO)
		{
			pauseStatsText = pauseStatsText + "Current Turn:  " + playerNames[(int)currentTurn];
		}
		if (modeType == MODE_TYPE.SINGLE_PLAYER)
		{
			pauseStatsText = pauseStatsText + "\nDifficulty:  " + difficultyNames[chessDifficulty];
		}
		pauseStatsText += empty;
		switchScreen("Pause");
		pauseUnpauseGame();
	}

	private void pauseUnpauseGame()
	{
		bGamePaused = !bGamePaused;
		if (bGamePaused)
		{
			blurGameView(true);
			Time.timeScale = 0f;
			return;
		}
		if (cameraLockEnabled)
		{
			resetCueAndCamDirection(true, true, true);
		}
		blurGameView(false);
		Time.timeScale = 1f;
	}

	private void setupMenuSystem()
	{
		curScreen = screensNameStringsArray[0];
		prevScreen = screensNameStringsArray[0];
		screensNameArray = new Hashtable();
		screensObjArray = new GameObject[screensNameStringsArray.Length];
		for (i = 0; i < screensObjArray.Length; i++)
		{
			screensNameArray.Add(screensNameStringsArray[i], i);
			screensObjArray[i] = GameObject.Find("Canvas/AllParent/" + screensNameStringsArray[i]);
			screensObjArray[i].SetActive(false);
		}
		if (!adsRemoved && startupCounter > 1)
		{
			curScreen = "LoadingAd";
		}
		screensObjArray[(int)screensNameArray[curScreen]].SetActive(true);
	}

	private void updateMenuSystem()
	{
		dtTimeAtCurrentFrame = Time.realtimeSinceStartup;
		deltaTimeCustom = dtTimeAtCurrentFrame - dtTimeAtLastFrame;
		dtTimeAtLastFrame = dtTimeAtCurrentFrame;
		if (!(Time.timeSinceLevelLoad > 0.5f))
		{
			return;
		}
		if (curScreen != "InGame")
		{
			gameNamePos = Mathf.SmoothDamp(gameNamePos, gameNameTargetPos, ref gameNameVel, 0.15f, float.PositiveInfinity, deltaTimeCustom);
		}
		btnAnimCompleteCheckVal = ((btnAnimTarget != 1f) ? 0.003f : 0.05f);
		if (Mathf.Abs(btnAnimValue - btnAnimTarget) >= btnAnimCompleteCheckVal)
		{
			bAnimateGui = true;
			btnAnimValue = Mathf.SmoothDamp(btnAnimValue, btnAnimTarget, ref btnAnimVel, 0.15f, float.PositiveInfinity, deltaTimeCustom);
		}
		else if (Mathf.Abs(btnAnimValue - btnAnimTarget) > 0f)
		{
			bAnimateGui = false;
			btnAnimValue = btnAnimTarget;
			if (whatToDoAfterMenuAnim != string.Empty)
			{
				Invoke(whatToDoAfterMenuAnim, 0f);
			}
			if (screenToGoAfterMenuAnim != "null")
			{
				screensObjArray[(int)screensNameArray[curScreen]].SetActive(false);
				btnAnimTarget = 0f;
				curScreen = screenToGoAfterMenuAnim;
				screensObjArray[(int)screensNameArray[curScreen]].SetActive(true);
			}
			whatToDoAfterMenuAnim = string.Empty;
			screenToGoAfterMenuAnim = "null";
		}
	}

	public void switchScreen(string targetScreen)
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		prevScreen = curScreen;
		screenToGoAfterMenuAnim = targetScreen;
	}

	private void doThisAfterAnim(string action)
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		whatToDoAfterMenuAnim = action;
	}

	private void switchToPrevScreen()
	{
		if (btnAnimValue == 1f)
		{
			btnAnimValue = 0f;
		}
		btnAnimTarget = 1f;
		screenToGoAfterMenuAnim = prevScreen;
	}

	public void gameNameIn()
	{
		gameNameTargetPos = 0f;
	}

	public void gameNameOut()
	{
		gameNameTargetPos = 1f;
	}

	public void goToEivaaGamesSite()
	{
		Application.OpenURL("http://www.eivaagames.com/");
	}

	public void goToFacebook()
	{
		Application.OpenURL("fb://page/269426263878");
	}

	public void goToTwitter()
	{
		Application.OpenURL("http://twitter.com/eivaagames");
	}

	public void goToYouTube()
	{
		Application.OpenURL("http://www.youtube.com/eivaagames");
	}

	public void goToGameCenter()
	{
	}

	public void goToHighScores()
	{
		switchScreen("HighScores");
		gameNameOut();
		egHighScoresComp.getScores();
		highScoresBtnBadge.SetActive(false);
	}

	public void onClickBuyAdFreeGame()
	{
		Application.OpenURL(URL_PAID_GAME);
	}

	private void playSoundFX(AudioClip sClip, float vol = 1f)
	{
		if (soundEnabled)
		{
			thisAudioComponent.volume = vol;
			thisAudioComponent.PlayOneShot(sClip);
		}
	}

	public void playButtonClickSound()
	{
		playSoundFX(buttonClickSound);
	}

	private void playGameWinSoundInvoke()
	{
		playSoundFX(gameWinSound);
	}

	private void playPromoteSoundInvoke()
	{
		playSoundFX(promoteSound, 0.8f);
	}

	private string formatTime(int curTime)
	{
		if (curTime > 0)
		{
			int num = curTime / 3600;
			int num2 = curTime / 60 % 60;
			int num3 = curTime % 60;
			return ((num <= 0) ? string.Empty : (num + "h ")) + ((num2 <= 0) ? string.Empty : (num2 + "m ")) + ((num3 <= 0) ? string.Empty : (num3 + "s"));
		}
		return "- -";
	}

	private string formatInGameTime(int curTime)
	{
		int num = curTime / 60;
		int num2 = curTime % 60;
		return num + ":" + ((num2 >= 10) ? string.Empty : "0") + num2;
	}

	private void blurGameView(bool val)
	{
		(cameraObjTransform.gameObject.GetComponent("BlurOptimized") as MonoBehaviour).enabled = val;
	}

	public void askResetStats()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO RESET THE STATS?", string.Empty, "callbackResetStats", new string[2] { "CANCEL", "YES" });
	}

	public void askRestartGame()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO RESTART THE GAME? GAME PROGRESS WILL BE LOST.", string.Empty, "callbackRestart", new string[2] { "CANCEL", "YES" });
	}

	public void askQuitGame()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO QUIT THE GAME?", string.Empty, "callbackQuit", new string[2] { "CANCEL", "YES" });
	}

	public void askResetGame()
	{
		messageBoxCancelYes("ALL YOUR PROGRESS AND SETTINGS WILL BE RESET. ARE YOU SURE YOU WANT TO DO THIS?\n(REQUIRES RESTART)", string.Empty, "callbackResetGame", new string[2] { "CANCEL", "YES" });
	}

	private void askCloseGame()
	{
		messageBoxCancelYes("ARE YOU SURE YOU WANT TO CLOSE THE GAME?", string.Empty, "callbackCloseGame", new string[2] { "CANCEL", "YES" });
	}

	private void messageBoxOk(string msg, string callback1)
	{
		messageBoxScript.msgText = msg;
		messageBoxScript.msgConfirmCallback1 = callback1;
		messageBoxScript.messageType = MESSAGE_TYPE.OK;
		switchScreen("MessageBox");
	}

	private void messageBoxCancelYes(string msg, string callback1, string callback2, string[] btnsText)
	{
		messageBoxScript.msgText = msg;
		messageBoxScript.msgConfirmCallback1 = callback1;
		messageBoxScript.msgConfirmCallback2 = callback2;
		messageBoxScript.msgBtnsText[0] = btnsText[0];
		messageBoxScript.msgBtnsText[1] = btnsText[1];
		messageBoxScript.messageType = MESSAGE_TYPE.CANCEL_YES;
		switchScreen("MessageBox");
	}

	private void messageBoxOnCancel()
	{
		if (messageBoxScript.msgConfirmCallback1 != string.Empty)
		{
			Invoke(messageBoxScript.msgConfirmCallback1, 0f);
		}
		switchToPrevScreen();
	}

	public void messageBoxOnYes()
	{
		if (messageBoxScript.msgConfirmCallback2 != string.Empty)
		{
			Invoke(messageBoxScript.msgConfirmCallback2, 0f);
		}
		switchToPrevScreen();
	}

	private void callbackRestart()
	{
		startNewGame();
	}

	private void callbackQuit()
	{
		quitToMainMenu();
	}

	private void callbackResetGame()
	{
		PlayerPrefs.DeleteAll();
		callbackResetStats();
	}

	private void callbackCloseGame()
	{
		Application.Quit();
	}

	public void setGameMode(int val)
	{
		gameMode = (GAME_MODE)val;
	}

	public void setModeType(int val)
	{
		modeType = (MODE_TYPE)val;
		if (val == 0)
		{
			enterNameSkillGroup.SetActive(true);
		}
		else
		{
			enterNameSkillGroup.SetActive(false);
		}
		switch (modeType)
		{
		case MODE_TYPE.SINGLE_PLAYER:
			enterNameTitle2.text = "HUMAN vs CPU";
			enterNameOptionsGroupRectTr.sizeDelta = new Vector2(enterNameOptionsGroupRectTr.sizeDelta.x, 220f);
			break;
		case MODE_TYPE.TWO_PLAYER:
			enterNameTitle2.text = "HUMAN vs HUMAN";
			enterNameOptionsGroupRectTr.sizeDelta = new Vector2(enterNameOptionsGroupRectTr.sizeDelta.x, 130f);
			break;
		}
	}

	private void customizeInit()
	{
		tableExtrasParentObj = GameObject.Find("TableExtras");
		tableExtrasParentObj.SetActive(tableExtrasEnabled);
		tablesObjArray[0] = GameObject.Find("table1parent");
		tablesObjArray[1] = GameObject.Find("table2parent");
		for (int i = 0; i < 4; i++)
		{
			boardBorderObjArray[i] = GameObject.Find("boardBorder" + (i + 1) + "parent");
		}
		checkersRenderer = GameObject.Find("checkersParent/checkers").GetComponent<Renderer>();
		changeTable();
		changeBoardBorder();
		changeCheckers();
	}

	public void goToCustomize()
	{
		switchScreen("Customize");
		gameNameOut();
		cameraSwitchMode(CAMERA_MODE.CUSTOMIZE);
	}

	public void onClickTableSelection()
	{
		selectedTable++;
		if (selectedTable >= 2)
		{
			selectedTable = 0;
		}
		cameraSwitchMode(CAMERA_MODE.CUSTOMIZE);
		changeTable();
	}

	private void changeTable()
	{
		for (i = 0; i < 2; i++)
		{
			if (selectedTable == i)
			{
				tablesObjArray[i].SetActive(true);
			}
			else
			{
				tablesObjArray[i].SetActive(false);
			}
		}
	}

	public void onClickBoardBorderSelection()
	{
		selectedBoardBorder++;
		if (selectedBoardBorder >= 4)
		{
			selectedBoardBorder = 0;
		}
		cameraSwitchMode(CAMERA_MODE.BOARD_CUSTOMIZE);
		changeBoardBorder();
	}

	private void changeBoardBorder()
	{
		for (i = 0; i < 4; i++)
		{
			if (selectedBoardBorder == i)
			{
				boardBorderObjArray[i].SetActive(true);
			}
			else
			{
				boardBorderObjArray[i].SetActive(false);
			}
		}
		boardPlacesParentTrans.SetPositionY(piecesYPosArray[selectedBoardBorder]);
		checkersParentTrans.SetPositionY(piecesYPosArray[selectedBoardBorder] - 0.001f);
		textColorBoardMat.color = textColorBoardColor[selectedBoardBorder];
		foreach (Transform piecesParentTran in piecesParentTrans)
		{
			piecesParentTran.SetPositionY(piecesYPosArray[selectedBoardBorder]);
		}
	}

	public void onClickCheckersSelection()
	{
		selectedCheckers++;
		if (selectedCheckers >= 3)
		{
			selectedCheckers = 0;
		}
		cameraSwitchMode(CAMERA_MODE.BOARD_CUSTOMIZE);
		changeCheckers();
	}

	private void changeCheckers()
	{
		checkersTexture = Resources.Load<Texture>("CheckersTextures/checkers" + (selectedCheckers + 1));
		checkersRenderer.sharedMaterial.mainTexture = checkersTexture;
	}

	public void onTableExtrasEnabledToggle(bool val)
	{
		tableExtrasEnabled = val;
		if (tableExtrasParentObj != null)
		{
			tableExtrasParentObj.SetActive(tableExtrasEnabled);
		}
	}

	public void onBoardNumberingToggle(bool val)
	{
		boardNumberingEnabled = val;
		if (boardNumberingCanvasObj != null)
		{
			boardNumberingCanvasObj.SetActive(boardNumberingEnabled);
			cameraSwitchMode(CAMERA_MODE.BOARD_CUSTOMIZE);
		}
	}

	public void onClickChangePiecesTexture()
	{
		selectedPieceType++;
		if (selectedPieceType >= 3)
		{
			selectedPieceType = 0;
		}
		cameraSwitchMode(CAMERA_MODE.BOARD_CUSTOMIZE);
		changePieceType();
	}

	private void changePieceType()
	{
		foreach (Transform piecesParentTran in piecesParentTrans)
		{
			UnityEngine.Object.Destroy(piecesParentTran.gameObject);
		}
		foreach (Transform piecesOutParentTran in piecesOutParentTrans)
		{
			UnityEngine.Object.Destroy(piecesOutParentTran.gameObject);
		}
		positionToOutBoard();
		positionToBoard(false);
	}

	private void saveCustomize()
	{
		PlayerPrefs.SetInt("selectedTable", selectedTable);
		PlayerPrefs.SetInt("selectedBoardBorder", selectedBoardBorder);
		PlayerPrefs.SetInt("selectedCheckers", selectedCheckers);
		PlayerPrefs.SetInt("selectedPieceType", selectedPieceType);
		PlayerPrefs.SetInt("tableExtrasEnabled", tableExtrasEnabled ? 1 : 0);
		PlayerPrefs.SetInt("boardNumberingEnabled", boardNumberingEnabled ? 1 : 0);
	}

	private void settingsInit()
	{
		GameObject.Find("Canvas/AllParent/Settings/BG/MusicSlider").GetComponent<Slider>().value = musicVol;
		switchSettingsGroup(0);
	}

	public void goToSettings()
	{
		switchScreen("Settings");
		gameNameOut();
	}

	public void onRoomEnabledToggle(bool val)
	{
	}

	private void activateSelectedRoom()
	{
	}

	public void onSoundEnabledToggle(bool val)
	{
		soundEnabled = val;
	}

	public void onMusicSliderValueChange(float val)
	{
		musicVol = val;
		if (bGamePaused)
		{
			setMenuMusicVol(0.6f);
		}
		else
		{
			setMenuMusicVol(1f);
		}
	}

	private void setMenuMusicVol(float val)
	{
		musicAudioSource.volume = musicVol * val;
	}

	public void onTurnOrientationToggle(bool val)
	{
		turnOrientationEnabled = val;
	}

	public void onShowLegalMovesToggle(bool val)
	{
		showLegalMovesEnabled = val;
	}

	public void onShowLastMoveToggle(bool val)
	{
		showLastMoveEnabled = val;
	}

	public void onCameraLockToggle(bool val)
	{
		cameraLockEnabled = val;
	}

	private void saveSettings()
	{
		PlayerPrefs.SetFloat("musicVol", musicVol);
		PlayerPrefs.SetFloat("sensitivityValue", sensitivityValue);
		PlayerPrefs.SetInt("turnOrientationEnabled", turnOrientationEnabled ? 1 : 0);
		PlayerPrefs.SetInt("showLegalMovesEnabled", showLegalMovesEnabled ? 1 : 0);
		PlayerPrefs.SetInt("showLastMoveEnabled", showLastMoveEnabled ? 1 : 0);
		PlayerPrefs.SetInt("cameraLockEnabled", cameraLockEnabled ? 1 : 0);
		PlayerPrefs.SetInt("roomEnabled", roomEnabled ? 1 : 0);
		PlayerPrefs.SetInt("soundEnabled", soundEnabled ? 1 : 0);
	}

	public void switchSettingsGroup(int val)
	{
	}

	public void switchRulesGroup(int val)
	{
		for (i = 0; i < rulesGroupaArray.Length; i++)
		{
			if (i == val)
			{
				rulesGroupaArray[i].SetActive(true);
			}
			else
			{
				rulesGroupaArray[i].SetActive(false);
			}
		}
		rulesSelectedTabArrowTrans.SetParent(rulesTabBtnsTransArray[val], false);
		rulesSelectedTabArrowTrans.SetAsFirstSibling();
		rulesSelectedTabArrowTrans.gameObject.SetActive(false);
		rulesSelectedTabArrowTrans.gameObject.SetActive(true);
	}

	public void goToSelectAvatar(int val)
	{
		avatarPlayerToChoose = val;
		applyPlayerNamesInputData();
		selectAvatarTitleText.text = "Choose Avatar [ " + playerNames[avatarPlayerToChoose] + " ]";
		switchScreen("SelectAvatar");
	}

	public void onAvatarSelected(int val)
	{
		if (val == 10 || val != chosenAvatar[(avatarPlayerToChoose == 0) ? 1u : 0u] || modeType == MODE_TYPE.SOLO)
		{
			if (modeType == MODE_TYPE.SOLO)
			{
				if (playerNames[avatarPlayerToChoose] == avatarNames[chosenAvatar[avatarPlayerToChoose]] || playerNames[avatarPlayerToChoose] == string.Empty)
				{
					playerNames[avatarPlayerToChoose] = avatarNames[val];
					enterSoloNamePlayerText.text = playerNames[avatarPlayerToChoose];
					enterNamePlayerTexts[0].text = playerNames[avatarPlayerToChoose];
				}
				chosenAvatar[avatarPlayerToChoose] = val;
				enterSoloNameAvatarImg.sprite = avatarTexArray[chosenAvatar[avatarPlayerToChoose]];
				enterNameAvatars[0].sprite = avatarTexArray[chosenAvatar[avatarPlayerToChoose]];
				switchScreen("EnterNameSolo");
			}
			else
			{
				if (avatarPlayerToChoose == 1 && (playerNames[avatarPlayerToChoose] == avatarNames[chosenAvatar[avatarPlayerToChoose]] || playerNames[avatarPlayerToChoose] == string.Empty))
				{
					playerNames[avatarPlayerToChoose] = avatarNames[val];
					enterNamePlayerTexts[avatarPlayerToChoose].text = playerNames[avatarPlayerToChoose];
					if (avatarPlayerToChoose == 0)
					{
						enterSoloNamePlayerText.text = playerNames[avatarPlayerToChoose];
					}
				}
				chosenAvatar[avatarPlayerToChoose] = val;
				enterNameAvatars[avatarPlayerToChoose].sprite = avatarTexArray[chosenAvatar[avatarPlayerToChoose]];
				if (avatarPlayerToChoose == 0)
				{
					enterSoloNameAvatarImg.sprite = avatarTexArray[chosenAvatar[avatarPlayerToChoose]];
				}
				switchScreen("EnterName");
			}
			playButtonClickSound();
		}
		else
		{
			messageBoxOk("This Avatar is already chosen by your opponent. Please choose another one.", string.Empty);
		}
	}

	public void onToPromoteSliderValueChange(float val)
	{
		toPromoteVal = (int)val;
		toPromoteSliderComp.value = toPromoteVal;
	}

	public void onAILevelSliderValueChange(float val)
	{
		chessDifficulty = (int)val;
		aiLevelSliderComp.value = chessDifficulty;
	}

	public void onPlayerColorSelected()
	{
		player1isWhite = !player1isWhite;
		setPlayerColorInUI();
	}

	private void setPlayerColorInUI()
	{
		if (player1isWhite)
		{
			enterNamePlayerColorImg[0].sprite = playerColorImgs[0];
			enterNamePlayerColorImg[1].sprite = playerColorImgs[1];
		}
		else
		{
			enterNamePlayerColorImg[0].sprite = playerColorImgs[1];
			enterNamePlayerColorImg[1].sprite = playerColorImgs[0];
		}
	}

	public void onPlayerNameInputChange1(string val)
	{
		if (val.Trim() != string.Empty)
		{
			enterNamePlayerTextErrors[0].SetActive(false);
		}
		else
		{
			enterNamePlayerTextErrors[0].SetActive(true);
		}
	}

	public void onPlayerNameInputChange2(string val)
	{
		if (val.Trim() != string.Empty)
		{
			enterNamePlayerTextErrors[1].SetActive(false);
		}
		else
		{
			enterNamePlayerTextErrors[1].SetActive(true);
		}
	}

	public void onUndoEnabledToggle(bool val)
	{
		undoOptionEnabled = val;
	}

	public void onClickPlayAgainBtn()
	{
		if (modeType == MODE_TYPE.SOLO)
		{
			startNewGame();
		}
		else
		{
			startNewGame();
		}
	}

	private void cheatsInit()
	{
		consoleDebugDataField = GameObject.Find("Canvas/AllParent/Console/BG/Group/DebugDataField").GetComponent<InputField>();
		consoleInputCmdField = GameObject.Find("Canvas/AllParent/Console/BG/Group/InputCmdField").GetComponent<InputField>();
	}

	public void onClickConsoleBtn()
	{
		consoleTapCount++;
		if (consoleTapCount % 10 == 0)
		{
			gameNameOut();
			switchScreen("Console");
			consoleDebugDataField.text = consoleDebugText();
		}
	}

	public void onClickConsoleEnter()
	{
		switch (consoleInputCmdField.text.ToLower())
		{
		case "fps":
			GameObject.Find("Canvas/AllParent/fps").GetComponent<Text>().enabled = true;
			GameObject.Find("Canvas/AllParent/fps").GetComponent<fps>().enabled = true;
			consoleDebugDataField.text = "FPS Enabled";
			break;
		case "fps false":
			GameObject.Find("Canvas/AllParent/fps").GetComponent<Text>().enabled = false;
			GameObject.Find("Canvas/AllParent/fps").GetComponent<fps>().enabled = false;
			consoleDebugDataField.text = "FPS Disabled";
			break;
		case "cheat":
			CHEAT_ENABLED = true;
			consoleDebugDataField.text = "Cheats Enabled";
			break;
		case "debug":
			consoleDebugDataField.text = consoleDebugText();
			break;
		case "removeads":
			adsRemoved = true;
			PlayerPrefs.SetInt("adsRemoved", adsRemoved ? 1 : 0);
			consoleDebugDataField.text = "Ads Removed";
			break;
		case "removeads false":
			adsRemoved = false;
			PlayerPrefs.SetInt("adsRemoved", adsRemoved ? 1 : 0);
			consoleDebugDataField.text = "Ads Enabled";
			break;
		default:
			consoleDebugDataField.text = "Unknown Command!";
			break;
		}
	}

	private string consoleDebugText()
	{
		return sgSavedFEN;
	}

	public void onInterstitialLoaded()
	{
		if (!firstEntryAdLoaded)
		{
			switchScreen("MainMenu");
			firstEntryAdLoaded = true;
			CancelInvoke("firstEntryAdLoadTimeoutInvoke");
		}
	}

	public void onInterstitialFailedToLoad()
	{
		if (!firstEntryAdLoaded)
		{
			switchScreen("MainMenu");
			firstEntryAdLoaded = true;
			CancelInvoke("firstEntryAdLoadTimeoutInvoke");
		}
	}

	private void firstEntryAdLoadTimeoutInvoke()
	{
		switchScreen("MainMenu");
		firstEntryAdLoaded = true;
	}

	private void findMethodReferenceInScene(string methodToFind = "")
	{
		string text = string.Empty;
		Button[] array = UnityEngine.Object.FindObjectsOfType<Button>();
		Button[] array2 = array;
		foreach (Button button in array2)
		{
			if (methodToFind == string.Empty || button.onClick.GetPersistentMethodName(this.i) == methodToFind)
			{
				int persistentEventCount = button.onClick.GetPersistentEventCount();
				string text2 = text;
				text = text2 + "+ Button: " + GetGameObjectPath(button.transform) + " (" + persistentEventCount + " onClick delegates): \n";
				for (int j = 0; j < persistentEventCount; j++)
				{
					text2 = text;
					text = string.Concat(text2, "----- onClick ", j, ": ", button.onClick.GetPersistentTarget(j), ".", button.onClick.GetPersistentMethodName(j), "()\n");
				}
				text += "\n";
			}
		}
		if (text != string.Empty)
		{
			Debug.Log(text);
		}
	}

	private string GetGameObjectPath(Transform transform)
	{
		string text = transform.name;
		while (transform.parent != null)
		{
			transform = transform.parent;
			text = transform.name + "/" + text;
		}
		return text;
	}
}
