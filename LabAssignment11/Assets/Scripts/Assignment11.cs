using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Assignment11 : MonoBehaviour
{

    // name library (for task 1 and 2)

    // first names
    static string[] firstNames =
    {
        "Liam", "Olivia", "Noah", "Emma", "Oliver",
        "Theodore", "Charlotte", "James", "Mia", "Henry",
        "Sophia", "Mateo", "Isabella", "Elijah", "Evelyn",
        "Lucas", "Ava", "William", "Sofia", "Daniel",
        "Jack", "Lucy", "Ella", "Michael", "Ethan",
        "Amelia", "Asher", "Leo", "Elizabeth", "Maya"
    };

    // last name initials
    static string[] lastInitials =
    {
        "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
        "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"
    };

    // helper method that picks random first name and random last initial
    string GetRandomPlayerName()
    {
        int nameIndex = Random.Range(0, firstNames.Length);
        int initialIndex = Random.Range(0, lastInitials.Length);
        return firstNames[nameIndex] + " " + lastInitials[initialIndex] + ".";
    }

    // TASK 1

    Queue<string> loginQueue;

    void Task1()
    {
        loginQueue = new Queue<string>();

        // players already waiting
        loginQueue.Enqueue(GetRandomPlayerName());
        loginQueue.Enqueue(GetRandomPlayerName());
        loginQueue.Enqueue(GetRandomPlayerName());
        loginQueue.Enqueue(GetRandomPlayerName());
        loginQueue.Enqueue(GetRandomPlayerName());
        loginQueue.Enqueue(GetRandomPlayerName());

        string playerList = string.Join(", ", loginQueue.ToList());
        Debug.Log("Initial login queue created. There are " + loginQueue.Count + " players in the queue: " + playerList);
        
        InvokeRepeating("AddPlayerToQueue", 2f, 3f);
        InvokeRepeating("LoginNextPlayer", 3f, 4f);
    }

    //adds new player to the queue every 3 seconds
    void AddPlayerToQueue()
    {
        string newPlayer = GetRandomPlayerName();
        loginQueue.Enqueue(newPlayer);
        Debug.Log(newPlayer + " is trying to login and added to the login queue.");
    }

    // logs in next player every 4 seconds
    void LoginNextPlayer()
    {
        if (loginQueue.Count > 0)
        {
            string nextPlayer = loginQueue.Dequeue();
            Debug.Log(nextPlayer + " is now inside the game.");
        }
        else
        {
            Debug.Log("Login server is idle. No players are waiting.");
        }
    }

    //TASK 2

    void Task2()
    {
        //randomly picks 15 first names
        string[] nameArray = new string[15];
        for (int i = 0; i < nameArray.Length; i++)
        {
            int randomIndex = Random.Range(0, firstNames.Length);
            nameArray[i] = firstNames[randomIndex];
        }

        //log full array of names
        Debug.Log("Created the name array: " + string.Join(", ", nameArray));

        // use HashSet to find duplicates
        HashSet<string> seen = new HashSet<string>();
        HashSet<string> duplicates = new HashSet<string>();

        foreach (string name in nameArray)
        {
            // returns false if already in the set
            if(!seen.Add(name))
            {
                duplicates.Add(name);
            }
        }

        if (duplicates.Count > 0)
        {
            //formats duplicate names in one line
            Debug.Log("The array has duplicate names: " + string.Join(", ", duplicates));
        }
        else
        {
            Debug.Log("The array has no duplicate names.");
        }
    }

    // TASK 3

    void Task3()
    {
        string[] suits = {"\u2660", "\u2663", "\u2665", "\u2666"};
        string[] ranks = {"K", "Q", "J", "A"};

        // building the deck, 4 ranks x 4 suits
        List<string> deck = new List<string>();
        foreach (string rank in ranks)
        {
            foreach(string suit in suits)
            {
                deck.Add(rank + suit);
            }
        }

        // shuffle deck using LINQ
        deck = deck.OrderBy(card=>Random.value).ToList();

        // deals opening hand of 4 cards
        List<string> hand = new List<string>();
        for (int i = 0; i < 4; i++)
        {
            hand.Add(deck[0]);
            deck.RemoveAt(0);
        }

        Debug.Log("I made the initial deck and draw. My hand is: " + string.Join(", ", hand));

        while(true)
        {
            // check winning condition
            bool isWinningHand = suits.Any(suit => hand.Count(card => card.EndsWith(suit)) >= 3);

            if(isWinningHand)
            {
                Debug.Log("My hand is: " + string.Join(", ", hand) + ". The game is WON.");
                break;
            }
            if (deck.Count == 0)
            {
                Debug.Log("The deck is empty. The game is LOST.");
                break;
            }

            int discardIndex = Random.Range(0, hand.Count);
            string discardedCard = hand[discardIndex];
            hand.RemoveAt(discardIndex);

            string drawnCard = deck[0];
            deck.RemoveAt(0);
            hand.Add(drawnCard);

            Debug.Log("I discarded " + discardedCard + " and drew " + drawnCard + 
            ". My hand is: " + string.Join(", ", hand) + 
            ". This is not a winning hand. I will attempt to play another round.");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Task1();

        Task2();

        Task3();
    }
}
