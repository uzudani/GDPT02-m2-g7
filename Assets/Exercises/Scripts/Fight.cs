using Exercise1_1;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Fight : MonoBehaviour
{
    // Start is called before the first frame update.
    //void Start()
    //{
    //    //Creo gli oggetti player grazie al costruttore del precetente script.
    //    player Player1 = new player();
    //    Player1.nome = "Estefaldo";
    //    Player1.punteggio = 100;

    //    player Player2 = new player();
    //    Player2.nome = "Giosefildo";
    //    Player2.punteggio = 999;

    //    //Stampo le info dei miei players in console
    //    Debug.Log($"Hero A : {Player1.nome} ; Power : {Player1.punteggio} !");
    //    Debug.Log($"Hero B : {Player2.nome} ; Power : {Player2.punteggio} !");

    //    //Fase due, stampo anche dopo l'incremento del precedente script.
    //    Player1.IncrementaPunteggio(1000);
    //    Player2.IncrementaPunteggio(1000);
    //    Debug.Log("Valori dopo incremento:");
    //    Debug.Log($"Hero A : {Player1.nome} ; Power : {Player1.punteggio} !");
    //    Debug.Log($"Hero B : {Player2.nome} ; Power : {Player2.punteggio} !");
    //}
    void Start()
    {
        player Player1 = new player();
        Player1.nome = "Estefaldo";

        player Player2 = new player();
        Player2.nome = "Giosefildo";

        // Test nuovo punteggio negativo
        Player1.SetPunteggio(-80);
        Debug.Log($"Punteggio Estefaldo: {Player1.GetPunteggio()}" );

        // Test nuovo punteggio vincente
        Player2.SetPunteggio(100);
        Debug.Log($"Punteggio Giosefildo: {Player2.GetPunteggio()}" );

        //Creo il nemico
        Enemy enemy1 = new Enemy();
        enemy1.nome = "Termosifone Illuminato";
        enemy1.salute = 120;
        enemy1.livello = 3;

        // Attacco
        Player1.AttaccaNemico(enemy1, 50);

        // Messaggio salute rimanente del nemico
        Debug.Log($"Il nemico ''{enemy1.nome}'' ha {enemy1.salute} HP");


        // Verifica vincitore
        if (Player1.IsVincitore())
        {
            Debug.Log(Player1.nome + " è il vincitore!");
        }
        else if (Player2.IsVincitore())
        {
            Debug.Log(Player2.nome + " è il vincitore!");
        }
    }
}
