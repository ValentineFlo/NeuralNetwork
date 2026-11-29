using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class loadImage : MonoBehaviour
{
    void Start()
    {


        //LoadImg("C:/Users/valen/Downloads/img/img1.jpg");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static float[] LImg(string img)
    {
        byte[] data = File.ReadAllBytes(img);
        Texture2D image = new Texture2D(2,2);
        image.LoadImage(data);
        Color32[] pixels = image.GetPixels32();
        float[] resultat = new float[pixels.Length];


        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 p = pixels[i];
            resultat[i] = (p.r + p.g + p.b)/3f /255f;
        }
        Destroy(image);

        return resultat;
    }

    public static List<Train> LoadImages(string name, int nbrImgParchiffre)
    {
        List<Train> images = new List<Train>();
        int[] compte = new int[10];
        foreach (string f in Directory.GetFiles(name, "*.png"))
        {
            int chiffre = Path.GetFileName(f)[0] - '0';
            if (compte[chiffre] >= nbrImgParchiffre) continue;

            Train t = new Train();
            t.pixels = LImg(f);
            t.chiffreExpected = chiffre;
            images.Add(t);
            ++compte[chiffre];
        }

        return images;
    }


}
