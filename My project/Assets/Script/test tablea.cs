using Unity.VisualScripting;
using UnityEngine;

public class testtablea : MonoBehaviour
{
    /*1
    public int[] score = new int[5];
    public string [] nom_joueur  = new string[5];
    public string [] joueur_bannis  = new string[5];

    */
    //public GameObject game;
    /*2
    public GameObject prefab;
    public GameObject[] cube = new GameObject[1337];
    public string[] nom_joueur = new string[5];
    */

    void Start()
    {
        /*1
        nom_joueur[0] = "toto";
        nom_joueur[1] = "titi";
        nom_joueur[2] = "tata";
        nom_joueur[3] = "tutu";
        nom_joueur[4] = "tete";
        nom_joueur[5] = "vincent";

        joueur_bannis[0] = "thors";
        joueur_bannis[1] = "tutu";
        joueur_bannis[2] = "fred";
        joueur_bannis[3] = "bone";
        joueur_bannis[4] = "vincent";
        joueur_bannis[5] = "tata";


        int nombre_player = Random.Range(0,5);
        int nombre_bannis = Random.Range(0,5);
        
        print ("le joueur " + nom_joueur[nombre_player] + " est présent");
        
        foreach (joueur_bannis )
        {
            foreach (nom_joueur)
            {
                if (joueur_bannis[nombre_bannis] == nom_joueur[nombre_player])
                {
                    print("le joueur " + nom_joueur[nombre_player] + " est banni");
                }
            }
        }


        for (int i = 0; i < score.Length; i++)
        {
            score[i] += i;
        }

        score[0] = 10;
        score[1] = 50;

        print("score 0 = " + score[0] + " , score 1 = " + score[1]); //devrait faire 10 et 50
        score[0] = score[0] + score[1]; score[1] = 200;
        print("score 0 = " + score[0] + " , score 1 = " + score[1]); //devrait faire 60 et 200
        */

        /*2
        for (int i = 0; i < cube.Length; i++)
        {
            int haut = Random.Range(0, 3);
            cube[i] = Instantiate(prefab, new Vector3(i , haut, 0), Quaternion.identity);
            cube[i].name = "cube" + (i +1);
        }
        for (int i = 0; i < cube.Length; i++)
        {
            i += 1;
            cube[i] = null;
            //cube[i].name = "cube" + (i + 1);
        }
        */


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
