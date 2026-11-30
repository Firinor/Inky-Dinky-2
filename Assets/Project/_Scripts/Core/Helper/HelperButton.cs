using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HelperButton : MonoBehaviour
{
    public Image AwatarImage;
    public TextMeshProUGUI NameText;
    public Button Button;
    
    public MainImageManager ImageManager;
    public PlayerHand PlayerHand;
    public ColorJar jar;
    public Transform ColorJarPoint;
    public HelperAssistant HelperPen;

    public void DoEnableAssistant(Sprite penSprite)
    {
        HelperPen.Avatar.sprite = AwatarImage.sprite;
        if(penSprite is not null)
            HelperPen.Pen.sprite = penSprite;
        HelperPen.OnColorDraw += pos =>
        {
            if (jar is null)
            {
                HelperPen.StopBot();
                return;
            }
            PlayerHand.SolvePixel(pos);
            jar.Count--;
            jar.TextCount.text = jar.Count.ToString();
            jar.SliderImage.fillAmount = jar.Count/jar.StartCount;
            if(jar.Count <= 0)
                RemoveColorJar(isAuto: true);
        };
        
        GetNextColorJar();
        if (jar is null)
        {
            HelperPen.StopBot();
            return;
        }

        HelperPen.map = PlayerHand.GetPixelsMap(jar.codeColor, jar.Count);
        HelperPen.gameObject.SetActive(true);
        HelperPen.StartFindHumanaizedBot();
        enabled = true;
    }
    
    private void GetNextColorJar()
    {
        jar = ImageManager.GetAnyColorJar();
        if (jar is null)
        {
            HelperPen.gameObject.SetActive(false);
            gameObject.SetActive(false);
            return;
        }
        
        ImageManager.RemoveColorJar(jar);
        
        jar.transform.SetParent(ColorJarPoint);
        jar.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        jar.Button.onClick.RemoveAllListeners();
        jar.Button.onClick.AddListener(RemoveColorJar);

        //HelperPen.color32 = jar.codeColor;
        gameObject.SetActive(true);
    }

    public void RemoveColorJar()
    {
        RemoveColorJar(isAuto: false);
    }

    public void RemoveColorJar(bool isAuto)
    {
        jar.Button.onClick.RemoveAllListeners();
        jar.Button.onClick.AddListener(() => PlayerHand.TryAddColorToBrush(jar));
        if (jar.Count > 0)
        {
            jar.transform.SetParent(ImageManager.ColorJarParent);
            jar.transform.SetAsFirstSibling();
        }
        else
        {
            jar.transform.SetParent(null);
            GameObject jarGO = jar.gameObject;
            Destroy(jarGO);
        }

        jar = null;
        
        if (isAuto)
        {
            GetNextColorJar();
        }

        if (jar is null)
        {
            HelperPen.StopBot();
        }
    }

    public void AddJar(ColorJar colorJar)
    {
        if (jar is not null)
            throw new Exception();
        
        jar = colorJar;
        jar.transform.SetParent(ColorJarPoint);
        jar.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        jar.Button.onClick.RemoveAllListeners();
        jar.Button.onClick.AddListener(RemoveColorJar);
        ImageManager.RemoveColorJar(jar);
        HelperPen.map = PlayerHand.GetPixelsMap(jar.codeColor, jar.Count);
        HelperPen.gameObject.SetActive(true);
        HelperPen.StartFindHumanaizedBot();
    }
}
