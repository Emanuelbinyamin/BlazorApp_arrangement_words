using Microsoft.AspNetCore.Cors.Infrastructure;
namespace BlazorApp_arrangement_words.Data
{
    public class WordsService  //מחלקת השירות
    {
        public int MAX_WORDS2 = 6;
        //  מאפיין המציין איזו מילה היא הנבחרת ---כרגע ערך התחלתי מינוס 1
        public int SelectedWordIndex { get; set; } = -1;//גם מגדיר וגם יכול להחזיר

        public bool CanMoveDown { get => (SelectedWordIndex != -1 && SelectedWordIndex < Words.Length - 1); }
        public bool CanMoveup { get => (SelectedWordIndex > 0); }

        public void SetScrambledWord()
        {
            for (int i = 0; i < CorrectOrder.Length; i++)
            {
                ScrambledWords[i] = CorrectOrder[i];
            }
            Random rnd = new Random();
            for (int i = 0; i < ScrambledWords.Length; i++)//shaffels the words
            {
                Swap(i, rnd.Next(ScrambledWords.Length));
            }
        }

        public bool IsFirstPlayer { get; private set; } = true;
        public void MoveToSecondPlayer()
        {
            IsFirstPlayer = false;//changes to show thatbi am in the seconed player.
            SelectedWordIndex = -1;
            SetScrambledWord();
        }

        //מאפיין מערך מחרוזות של מילים - עם מילים

        public string[] CorrectOrder { get; set; } = new string[6];//רק מחזיר
        public string[] ScrambledWords { get; set; } = new string[6];//רק מחזיר
        public string[] Words { get => IsFirstPlayer ? CorrectOrder : ScrambledWords; }//אם הביטוי הבוליאני נכון עושה את הפעולה אחרי, ואם לא נכון יעשה את הפעולה שאחרי המרכאות

        public void SelectWord(int index)
        {
            //פעולה המעדכנת את המילה הנבחרת
            SelectedWordIndex = index;
        }
        public void Swap(int i, int j)
        //  -- **פעולה המחליפה בין הערכים בין שני מקומות-- **במערך
        {

            string i_before = Words[i];
            Words[i] = Words[j];
            Words[j] = i_before;
        }

        public bool IsOrderCorrect()//returns if the order of the input* words{CorrectOrder} equal to the words that the 2 player moved* {ScrambledWords} 
        {
            for (int i = 0; i < ScrambledWords.Length; i++)
            {
                if (ScrambledWords[i] != CorrectOrder[i])
                {
                    return false;
                }
            }
            return true;
        }

        public bool CanAddWord { get => SelectedWordIndex < Words.Length - 1; }//to check if there is still place to add
        public bool CanRemoveWord { get => SelectedWordIndex > -1; }//to check if there is somthing to remove
        public bool CanMoveToSeconedPlayer { get => SelectedWordIndex == MAX_WORDS2 - 1; } //to check if all the words are seted(*all)

        public void Add_Word2(string word)
        {
            if (SelectedWordIndex < CorrectOrder.Length - 1)
            {
                SelectedWordIndex += 1; // Move to the next position for the next word
                Words[SelectedWordIndex] = word;
            }
        }
        public void RemoveLastWord()
        {
            if (SelectedWordIndex >= 0)//1 because we wanne remove, from the end of the array to the start.
            {
                CorrectOrder[SelectedWordIndex] = "";
                SelectedWordIndex--;//it goes with [add_word], function- up by one, so i olace this in the place that have been deleted
            }
        }

        public void Reset()
        {
            SelectedWordIndex = -1;
            IsFirstPlayer  = true;
            MAX_WORDS2 = 6;
            CorrectOrder = new string[6];//רק מחזיר
            ScrambledWords = new string[6];//רק מחזיר

            for (int i = 0; i < Words.Length; i++)
            {
                Words[i] = "";
            }
        }
    }
}

