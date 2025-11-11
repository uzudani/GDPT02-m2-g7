using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Exercise1_1 //Testo namespace spiegato a lezione
{
    //public class player
    //{
    //    //Creo i campi nome e punteggio
    //    public string nome;
    //    public int punteggio;

    //    public void IncrementaPunteggio(int incremento)
    //    //Fase due, creo il metodo di incremento
    //    {
    //        punteggio += incremento;
    //    }
    //}
    public class player
    {
        public string nome;
        private int punteggio;

        // Leggo il punteggio attraverso il Get
        public int GetPunteggio()
        {
            return punteggio;
        }

        //Imposto il punteggio attraverso il set
        public void SetPunteggio(int valore)
        {
            if (valore < 0)
            {
                punteggio = 0;
            }
            else
            {
                punteggio = valore;
            }
        }

        // Metodo IsVincitore() richiesto con punteggio 100
        public bool IsVincitore()
        {
            return punteggio >= 100;
        }

        // Creo il metodo per attaccare il nemico
        public void AttaccaNemico(Enemy nemico, int danno)
        {
            nemico.SubisciDanno(danno);
            Debug.Log(nome + " ha attaccato " + nemico.nome + " causando " + danno + " danni.");
        }

    }
    public class Enemy
    {
        public string nome;
        public int salute;
        public int livello;

        //Creo il metodo richiesto per subire il danno
        public void SubisciDanno(int danno)
        {
            salute -= danno;
            if (salute < 0) //Condizione per non far andare in negativo i relativi hp
            {
                salute = 0;
            }
        }
    }
}


