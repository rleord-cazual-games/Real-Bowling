using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class adMobScript : MonoBehaviour
{
	private bool ADMOB_DEBUG;

	private bool interstitialRequested;

	private float adDisplayedTime = -60f;

	private float minDelayBetweenAds = 60f;

	private BannerView bannerView;

	private InterstitialAd interstitial;

	private mainScript mainScriptComp;

	private void Start()
	{
		mainScriptComp = GameObject.Find("mainScriptObj").GetComponent<mainScript>();
		string appId = mainScript.p0 + "-" + mainScript.p3 + "-" + mainScript.p6 + "-" + mainScript.i1 + "~" + mainScript.appIDAnd;
		MobileAds.SetiOSAppPauseOnBackground(true);
		MobileAds.Initialize(appId);
	}

	private AdRequest createAdRequest()
	{
		return new AdRequest.Builder().AddKeyword("game").TagForChildDirectedTreatment(false).Build();
	}

	public void RequestBanner()
	{
		string adUnitId = mainScript.p0 + "-" + mainScript.p3 + "-" + mainScript.p6 + "-" + mainScript.i1 + "/" + mainScript.adIDBannerAnd;
		if (bannerView != null)
		{
			bannerView.Destroy();
		}
		bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Bottom);
		bannerView.OnAdLoaded += HandleAdLoaded;
		bannerView.OnAdFailedToLoad += HandleAdFailedToLoad;
		bannerView.OnAdOpening += HandleAdOpened;
		bannerView.OnAdClosed += HandleAdClosed;
		bannerView.OnAdLeavingApplication += HandleAdLeftApplication;
		bannerView.LoadAd(createAdRequest());
	}

	public void DestroyBanner()
	{
		if (bannerView != null)
		{
			bannerView.Destroy();
		}
	}

	public void HandleAdLoaded(object sender, EventArgs args)
	{
		admobPrint("HandleAdLoaded event received.");
	}

	public void HandleAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		admobPrint("HandleFailedToReceiveAd event received with message: " + args.Message);
	}

	public void HandleAdOpened(object sender, EventArgs args)
	{
		admobPrint("HandleAdOpened event received");
	}

	public void HandleAdClosed(object sender, EventArgs args)
	{
		admobPrint("HandleAdClosed event received");
	}

	public void HandleAdLeftApplication(object sender, EventArgs args)
	{
		admobPrint("HandleAdLeftApplication event received");
	}

	public void RequestInterstitial()
	{
		if (!interstitialRequested)
		{
			string adUnitId = mainScript.p0 + "-" + mainScript.p3 + "-" + mainScript.p6 + "-" + mainScript.i1 + "/" + mainScript.adIDInterstAnd;
			if (interstitial != null)
			{
				interstitial.Destroy();
			}
			interstitial = new InterstitialAd(adUnitId);
			interstitial.OnAdLoaded += HandleInterstitialLoaded;
			interstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
			interstitial.OnAdOpening += HandleInterstitialOpened;
			interstitial.OnAdClosed += HandleInterstitialClosed;
			interstitial.OnAdLeavingApplication += HandleInterstitialLeftApplication;
			interstitial.LoadAd(createAdRequest());
			interstitialRequested = true;
		}
	}

	public void ShowInterstitial()
	{
		if (Time.time - adDisplayedTime > minDelayBetweenAds)
		{
			if (interstitial.IsLoaded())
			{
				interstitial.Show();
				adDisplayedTime = Time.time;
			}
			else
			{
				admobPrint("Interstitial is not ready yet.");
			}
		}
	}

	public void HandleInterstitialLoaded(object sender, EventArgs args)
	{
		admobPrint("HandleInterstitialLoaded event received.");
		mainScriptComp.onInterstitialLoaded();
	}

	public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		admobPrint("HandleInterstitialFailedToLoad event received with message: " + args.Message);
		interstitialRequested = false;
		mainScriptComp.onInterstitialFailedToLoad();
	}

	public void HandleInterstitialOpened(object sender, EventArgs args)
	{
		admobPrint("HandleInterstitialOpened event received");
		interstitialRequested = false;
	}

	public void HandleInterstitialClosed(object sender, EventArgs args)
	{
		admobPrint("HandleInterstitialClosed event received");
		interstitialRequested = false;
	}

	public void HandleInterstitialLeftApplication(object sender, EventArgs args)
	{
		admobPrint("HandleInterstitialLeftApplication event received");
	}

	private void admobPrint(string msg)
	{
		if (ADMOB_DEBUG)
		{
			MonoBehaviour.print(msg);
		}
	}
}
