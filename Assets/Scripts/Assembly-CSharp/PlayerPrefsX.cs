using System.Text;
using UnityEngine;

public class PlayerPrefsX : MonoBehaviour
{
	public static int i;

	public static bool SetIntArray(string key, int[] intArray)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (i = 0; i < intArray.Length - 1; i++)
		{
			stringBuilder.Append(intArray[i]).Append("|");
		}
		stringBuilder.Append(intArray[i]);
		try
		{
			PlayerPrefs.SetString(key, stringBuilder.ToString());
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static int[] GetIntArray(string key, int defaultValue, int defaultSize)
	{
		int[] array = new int[defaultSize];
		if (PlayerPrefs.HasKey(key))
		{
			string[] array2 = PlayerPrefs.GetString(key).Split("|"[0]);
			for (i = 0; i < array2.Length; i++)
			{
				if (i < array2.Length)
				{
					array[i] = int.Parse(array2[i]);
				}
				else
				{
					array[i] = defaultValue;
				}
			}
			return array;
		}
		for (i = 0; i < defaultSize; i++)
		{
			array[i] = defaultValue;
		}
		return array;
	}

	public static bool SetFloatArray(string key, float[] floatArray)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (i = 0; i < floatArray.Length - 1; i++)
		{
			stringBuilder.Append(floatArray[i]).Append("|");
		}
		stringBuilder.Append(floatArray[i]);
		try
		{
			PlayerPrefs.SetString(key, stringBuilder.ToString());
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static float[] GetFloatArray(string key, float defaultValue, int defaultSize)
	{
		float[] array = new float[defaultSize];
		if (PlayerPrefs.HasKey(key))
		{
			string[] array2 = PlayerPrefs.GetString(key).Split("|"[0]);
			for (i = 0; i < defaultSize; i++)
			{
				if (i < array2.Length)
				{
					array[i] = float.Parse(array2[i]);
				}
				else
				{
					array[i] = defaultValue;
				}
			}
			return array;
		}
		for (i = 0; i < defaultSize; i++)
		{
			array[i] = defaultValue;
		}
		return array;
	}

	public static bool SetStringArray(string key, string[] stringArray, char separator)
	{
		try
		{
			PlayerPrefs.SetString(key, string.Join(separator.ToString(), stringArray));
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static bool SetStringArray(string key, string[] stringArray)
	{
		if (!SetStringArray(key, stringArray, "\n"[0]))
		{
			return false;
		}
		return true;
	}

	public static string[] GetStringArray(string key, char separator)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetString(key).Split(separator);
		}
		return new string[0];
	}

	public static string[] GetStringArray(string key)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetString(key).Split("\n"[0]);
		}
		return new string[0];
	}

	public static string[] GetStringArray(string key, char separator, string defaultValue, int defaultSize)
	{
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetString(key).Split(separator);
		}
		string[] array = new string[defaultSize];
		for (i = 0; i < defaultSize; i++)
		{
			array[i] = defaultValue;
		}
		return array;
	}

	public static string[] GetStringArray(string key, string defaultValue, int defaultSize)
	{
		return GetStringArray(key, "\n"[0], defaultValue, defaultSize);
	}
}
