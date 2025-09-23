using UnityEngine;
using UnityEngine.Assertions;
using System.Collections;

public class ArabicSupportTester : MonoBehaviour {

	public ExpectedFixedText[] ExpectedTexts;

	void Start()
	{
        ExpectedTexts = Object.FindObjectsByType<ExpectedFixedText>(FindObjectsSortMode.None);

        foreach (var expectedText in ExpectedTexts)
		{
			expectedText.Fix();
			Assert.AreEqual(expectedText.Expected, expectedText.Fixed);
		}
	}
}
