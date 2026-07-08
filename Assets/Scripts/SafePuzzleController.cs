using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SafePuzzleController : MonoBehaviour
{
    public static SafePuzzleController Instance;


    [Header("Code Settings")]
    [SerializeField]
    private string correctCode = "758";


    [Header("UI")]
    [SerializeField]
    private GameObject safeUI;

    [SerializeField]
    private TMP_Text displayText;

    [SerializeField]
    private Image errorPanel;



    private string currentInput = "";

    private bool solved = false;


    private ParticleSystem activeParticle;



    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }



    private void Start()
    {
        if(safeUI != null)
            safeUI.SetActive(false);


        if(displayText != null)
            displayText.text = "";


        if(errorPanel != null)
            errorPanel.gameObject.SetActive(false);
    }




    public void RegisterParticle(ParticleSystem particle)
    {
        activeParticle = particle;
    }




    public void ShowSafeUI()
    {
        if(solved)
            return;


        if(safeUI != null)
            safeUI.SetActive(true);
    }




    public void HideSafeUI()
    {
        if(safeUI != null)
            safeUI.SetActive(false);
    }





    public void AddDigit(string digit)
    {
        if(solved)
            return;


        currentInput += digit;


        if(displayText != null)
            displayText.text = currentInput;
    }





    public void ClearInput()
    {
        currentInput = "";


        if(displayText != null)
            displayText.text = "";
    }






    public void CheckCode()
    {
        if(currentInput == correctCode)
        {
            SolvePuzzle();
        }
        else
        {
            StartCoroutine(WrongCode());
        }
    }





    private void SolvePuzzle()
    {
        solved = true;


        HideSafeUI();


        if(activeParticle != null)
        {
            activeParticle.Play();
        }
        else
        {
            Debug.LogWarning("No particle registered!");
        }
    }





    private IEnumerator WrongCode()
    {
        if(errorPanel != null)
            errorPanel.gameObject.SetActive(true);



        yield return new WaitForSeconds(1.5f);



        if(errorPanel != null)
            errorPanel.gameObject.SetActive(false);



        ClearInput();
    }
}