using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Neuron
{
    public float activation,biais, wightedInput, pente;
    public float[] poids;
}

public class Layer
{
    public Neuron[] neurons;
}

public class Train
{
    public float[] pixels;
    public int chiffreExpected;
}

public class NeuronalNetwork : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    float Sigmoid(float x)
    {
        return 1.0f / (1 + (Mathf.Exp(-x)));
    }

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "img");
        ////////////////////////////////////////////////////////////////////////////////
        m_trains = loadImage.LoadImages(path, 10);
        Debug.Log($"image charges : {m_trains.Count}");
        //foreach (Train t in m_trains)
        //    Debug.Log($"chiffre {t.chiffreExpected}, {t.pixels.Length} pixels");
        ////////////////////////////////////////////////////////////////////////////////
        string pathTest = Path.Combine(Application.streamingAssetsPath, "tests");
        m_tests = loadImage.LoadImages(pathTest, 5);
        Debug.Log($"images de test : {m_tests.Count}");
        ////////////////////////////////////////////////////////////////////////////////

        m_nbrTotalNeurone = new int[]{ m_trains[0].pixels.Length, 16, 10 };
        m_layers = new Layer[m_nbrTotalNeurone.Length];

        createGraph();
        initLayer();

        m_outputLayer = m_layers[m_layers.Length - 1];
        m_couts = new float[m_outputLayer.neurons.Length];

        for(int i = 0; i < nombreEntrainement; i++)
        {
            float TotalCoutTouteLesImages = 0;
            foreach(Train t in m_trains)
            {
                for(int j = 0; j < t.pixels.Length; ++j)
                {
                    m_layers[0].neurons[j].activation = t.pixels[j];
                }

                float[] attendu = new float[10];
                attendu[t.chiffreExpected] = 1f;
                hiddenLayer();
                cost(m_outputLayer, attendu);
                backPropagation(m_outputLayer, attendu);
                updateGradient();
                TotalCoutTouteLesImages += m_totalCout;
            }

        }

        foreach (Train t in m_tests)
        Debug.Log($" name {t.chiffreExpected} chiffre trouve : {findNumber(t.pixels)}");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    float costDerived(float expected, float output)
    {
        return 2 * (output - expected);
    }
    float sigmoidDerived(float activation)
    {
        return activation * (1 - activation);
    }
    void createGraph()
    {
        for (int i = 0; i < m_layers.Length; ++i)
        {
            Layer layer = new Layer();
            layer.neurons = new Neuron[m_nbrTotalNeurone[i]];
            for (int j = 0; j < layer.neurons.Length; ++j)
            {
                layer.neurons[j] = new Neuron();
            }
            m_layers[i] = layer;
        }
    }
    void initLayer()
    {
        for (int i = 1; i < m_layers.Length; ++i)
        {
            m_actualLayer = m_layers[i];
            m_lastLayer = m_layers[i - 1];
            for (int j = 0; j < m_actualLayer.neurons.Length; ++j)
            {
                float[] poids = new float[m_lastLayer.neurons.Length];
                for (int p = 0; p < poids.Length; ++p)
                {
                    poids[p] = Random.Range(-0.1f, 0.1f);
                    ++m_totalPoids;
                }
                m_actualLayer.neurons[j].poids = poids;
                m_actualLayer.neurons[j].biais = Random.Range(-0.1f, 0.1f);
            }
        }
    }

    void hiddenLayer()
    {
        for (int i = 1; i < m_layers.Length; ++i)
        {
            m_actualLayer = m_layers[i];
            m_lastLayer = m_layers[i - 1];

            for (int j = 0; j < m_actualLayer.neurons.Length; ++j)
            {
                float somme = m_actualLayer.neurons[j].biais;
                for (int p = 0; p < m_lastLayer.neurons.Length; ++p)
                {
                    somme += m_lastLayer.neurons[p].activation * m_actualLayer.neurons[j].poids[p];
                }
                m_actualLayer.neurons[j].wightedInput = somme;
                m_actualLayer.neurons[j].activation = Sigmoid(somme);
            }
        }
    }
    void cost(Layer output, float[]attendu)
    {
        m_totalCout = 0;
        for (int i = 0; i < output.neurons.Length; ++i)
        {
            float resultat = attendu[i] - output.neurons[i].activation;
            m_couts[i] = resultat * resultat;
            m_totalCout += m_couts[i];
        }
    }
    void backPropagation(Layer output, float[]attendu)
    {

        for (int i = 0; i < m_outputLayer.neurons.Length; ++i)
        {
            float sDerived = sigmoidDerived(output.neurons[i].activation);
            float cDerived = costDerived(attendu[i], output.neurons[i].activation);
            output.neurons[i].pente = sDerived * cDerived;
        }

        for (int i = m_layers.Length - 2; i > 0; --i)
        {
            Layer current = m_layers[i];
            Layer next = m_layers[i + 1];

            for (int j = 0; j < current.neurons.Length; ++j)
            {
                float total = 0;
                for (int k = 0; k < next.neurons.Length; ++k)
                {
                    total += next.neurons[k].pente * next.neurons[k].poids[j];
                }
                current.neurons[j].pente = total * sigmoidDerived(current.neurons[j].activation);
            }
        }
    }
    void updateGradient()
    {
        for (int i = 1; i < m_layers.Length; ++i)
        {
            for (int j = 0; j < m_layers[i].neurons.Length; ++j)
            {
                for (int p = 0; p < m_layers[i].neurons[j].poids.Length; ++p)
                {
                    float gradient = m_layers[i - 1].neurons[p].activation * m_layers[i].neurons[j].pente;
                    m_layers[i].neurons[j].poids[p] = m_layers[i].neurons[j].poids[p] - m_learningRate * gradient;
                }
                m_layers[i].neurons[j].biais = m_layers[i].neurons[j].biais - m_learningRate * m_layers[i].neurons[j].pente;
            }

        }
    }

    int findNumber(float[] pixels)
    {
        for (int i = 0; i < pixels.Length; ++i)
        {
            m_layers[0].neurons[i].activation = pixels[i];
        }
        hiddenLayer();
        int lePlusProche = 0;
        for (int i = 0; i < m_outputLayer.neurons.Length; ++i)
        {
            if(m_outputLayer.neurons[i].activation > m_outputLayer.neurons[lePlusProche].activation)
            {
                lePlusProche = i;
            }
        }
        return lePlusProche;
    }

    Layer[] m_layers;
    Layer m_actualLayer;
    Layer m_lastLayer;
    Layer m_outputLayer;
    int m_totalPoids;
    float m_totalCout = 0;
    float[] m_couts;
    float m_learningRate = 0.1f;
    //static float[] m_pixels;
    int[] m_nbrTotalNeurone;
    int nombreEntrainement = 1000;
    int chiffreAttendu = 0;
    List<Train> m_trains;
    List<Train> m_tests;


}
