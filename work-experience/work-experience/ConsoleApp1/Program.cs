using System.ComponentModel.Design;
using System.Globalization;
using System.Xml.Serialization;
Menu();

void Menu()
{
    bool questionsHasReturned = false;
    Console.WriteLine("~*~MENU~*~");
    Console.WriteLine("Select a number:");
    Console.WriteLine("1. Even/Odd numbers");
    Console.WriteLine("2. Questionnaire");
    Console.WriteLine("3. Coin Flip");
    Console.WriteLine("4. Words and Characters counter");
    Console.WriteLine("5. Exit");
    Console.WriteLine();
    string choice = Console.ReadLine();
    if (choice == "1")
    {
        Number();
        returning();
    }
    else if (choice == "2")
    {
        bool returnedToMenu = QuestionQuiz(questionsHasReturned);
        if (returnedToMenu == false)
        { returning(); }
    }
    else if (choice == "3")
    {
        coins();
        returning();
    }
    else if (choice == "4")
    {
        counting();
        returning();
    }
    else if (choice == "5")
    {
        Console.WriteLine();
        Console.WriteLine("Goodbye");
        //Console.WriteLine();    
    }
    else
    {
        Console.WriteLine("That is not an option, please try again");
        Console.WriteLine();
        Menu();
    }

}
void returning()
{
    Console.WriteLine("Do you want to go back to the menu? Y/N ");
    int numeric = 1;
    string menureturn = Console.ReadLine().ToLower();
    if (menureturn == "y")
    {
        Console.WriteLine();
        Menu();
    }
    else if (menureturn == "n")
    {
        Console.WriteLine();
        Console.WriteLine("Goodbye");
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("That is not an option, please try again");
        returning();
    }
}


void Number()
{

    int[] numbers = { 12, 53, 23, 65, 987, 345, 2234, 21, 3, 56, 7, 3, 224567, 2123 };
    Array.Sort(numbers);
    Console.WriteLine();
    foreach (int number in numbers)
    {
        if ((number % 2) == 0)
        {
            string evenorodd = "even";
            Console.WriteLine($"The number {number} is an {evenorodd} number");
        }
        else
        {
            string evenorodd = "odd";
            Console.WriteLine($"The number {number} is an {evenorodd} number");
        }
    }
    Console.WriteLine();
    //runNumbers = false;
}






//while (runQuestionnaire == true)
bool QuestionQuiz(bool questionsHasReturned)
{
    Console.WriteLine("Please answer 5 if you wish to exit the questionnaire");
    Console.WriteLine();

    string[,] questionnaire =
    {
    {"1) What colour is the sky?", "A. Blue", "B. Green", "C. Purple", "D. Yellow" },
    { "2) What noise does a dog make?","A. Meow","B. Moo","C. Woof","D. Baa"},
    { "3) How many seconds are in a minute?","A. 100","B. 30","C. 600","D. 60" },
    { "4) Which shape has three sides?","A. Square","B. Pentagon","C. Triangle","D. Dodecahedron"},
    { "5) What is 234 + 567 ?","A. 793","B. 301","C. 893","D. 801"},
    { "6) What is the third colour of the rainbow?","A. Yellow","B. Green","C. Orange","D. Blue"},
    { "7) What is the 5th letter of the alphabet?","A. D","B. G","C. F","D. E"},
    { "8) What is the most common wood type in Minecraft","A. Spruce","B. Oak","C. Pale Oak","D. Birch"},
    { "9) Which set of letters are next to each other on a qwerty keyboard","A. ghk","B. sof","C. bnm","D. lkp"},
    { "10) What is the shorthand for the currency Malaysian Ringgit?","A. MAR","B. RMA","C. MYR","D. RMY"},
    { "11) How many GCSE does the average year 11 student take?","A. 10","B. 11","C. 7","D. 9"},
    { "12) How many days are in the standard year?","A. 2","B. 365","C. 364","D. 354"},
    { "13) Which common sports ball has an average circumference of 68-70cm?","A. Football","B. Basketball","C. Pickelball","D. Tennis ball"},
    { "14) Which red flower represents christmastime?","A. Rose","B. Poinsettia","C. Poppy","D. Tulip"},
    { "15) What is the second weather season in the academic year?","A. Summer","B. Autumn","C. Winter","D. Spring"},
    { "16) What does CPU stand for?","A. Computer Processing Unit","B. Central Processing Unit","C. Coding Programs Unified","D. Contains Programs Under"},
    { "17) Who dies second in Harry Potter out of these people?","A. Severus Snape","B. Sirius Black","C. James Potter","D. Cedric Diggory"},
    { "18) What is the approximate population of Earth?","A. 7.0 billion","B. 7.9 billion","C. 7.4 billion","D. 8.3 billion"},
    { "19) What is your favourite colour?","A. Chartreuse","B. Melon","C. You don't know that, you're a computer","D. Razzmatazz"},
    { "20) How many hearts does an octopus have?","A. Three","B. Two","C. One","D. Eight"}
};

    string[] questionnaireAnswers =
        ["A", "C", "D", "C", "D", "A", "D", "B", "C", "C", "D", "B", "A", "B", "C", "B", "D", "D", "C", "A"];

    int score = 0;

    for (int questionplace = 0; questionplace < questionnaire.GetLength(0); questionplace++)
    {
        // Print question + answers
        for (int answerplace = 0; answerplace < questionnaire.GetLength(1); answerplace++)
        {
            Console.WriteLine(" ");
            Console.WriteLine(questionnaire[questionplace, answerplace]);
        }
        Console.WriteLine();

        bool validchar = false;
        bool corrected = false;

        while (!validchar)
        {
            Console.Write("Answer here: ");
            string? answer = Console.ReadLine();
            Console.WriteLine();
            if (answer == "5")
            {
                Console.WriteLine();
                Console.WriteLine("Exiting questions...");
                Console.WriteLine();
                Console.WriteLine($"Your score up to this point was {score}/20!");
                Console.WriteLine();
                questionsHasReturned = true;
                returning();
                return questionsHasReturned;
            }
            string answerverified = (answer ?? "").Trim().ToUpper();

            if (answerverified != "A" && answerverified != "B" && answerverified != "C" && answerverified != "D")
            {
                Console.WriteLine("That is not an option");
                Console.WriteLine("Please enter either A, B, C, or D");
                Console.WriteLine();
                corrected = true;
                continue;
            }

            validchar = true;

            if (corrected)
            {
                Console.WriteLine("Thank you for inputting a character in the parameters");
                Console.WriteLine();
            }

            if (answerverified == questionnaireAnswers[questionplace])
            {
                Console.WriteLine("Correct!");
                Console.WriteLine();
                score++;
            }
            else
            {
                int correctIndex = 0;
                if (questionnaireAnswers[questionplace] == "A")
                {
                    correctIndex = 1;
                }
                else if (questionnaireAnswers[questionplace] == "B")
                {
                    correctIndex = 2;
                }
                else if (questionnaireAnswers[questionplace] == "C")
                {
                    correctIndex = 3;
                }
                else if (questionnaireAnswers[questionplace] == "D")
                {
                    correctIndex = 4;
                }








                /*Map correct answer letter to the matching text in questionnaire
                int correctIndex = questionnaireAnswers[questionplace] switch
                {
                    "A" => 1,
                    "B" => 2,
                    "C" => 3,
                    "D" => 4,
                    _ => 1
                };*/

                string correctText = questionnaire[questionplace, correctIndex];

                Console.WriteLine($"Incorrect, the answer was {correctText}");
                Console.WriteLine();
            }
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Your score is {score}/20!");
    Console.WriteLine();
    return questionsHasReturned = false;
}



//while (runCoinflip == true)
void coins()
{
    string coinSide = "Void";
    Console.WriteLine();
    Console.WriteLine("Flipping coin...");
    Random random = new Random();
    int num = random.Next();
    if ((num % 2) == 0)
    {
        coinSide = "Heads";
    }
    else if ((num % 2) == 1)
    {
        coinSide = "Tails";
    }
    Console.WriteLine();
    Console.WriteLine((coinSide));
    Console.WriteLine();

}




//while (runCounter == true)
void counting()
{
    int spacecount = 0;
    int wordcount = 0;
    bool outofwords = false;
    //string word1 = "Void";
    Console.WriteLine();
    Console.WriteLine("Enter input: ");
    string phrase = Console.ReadLine();
    if (phrase == "")
    {
        Console.WriteLine("Invalid, try again");
        Console.WriteLine();
        counting();
        return;
    }
    string section = phrase;
    List<string> words2 = new List<string>();

    while (outofwords == false)
    {
        if (section.Contains(" "))
        {
            spacecount += 1;
            int index1 = section.IndexOf(" ");
            if (index1 == 0)
            {
                section = section.Remove(index1, 1);
            }
            else
            {
                section = section.Substring(index1);
                section = section.Remove(0, 1);
                wordcount += 1;
            }
        }
        else if (section != "")
        {
            wordcount += 1;
            outofwords = true;
        }
        else if (section == "")
        {
            outofwords = true;
        }

    }
    char firstChar = phrase[0];
    char lastChar = phrase[phrase.Length - 1];
    //firstChar.ToString();
    //lastChar.ToString();
    //bool space1 = firstChar = " ";



    /*if (firstChar.Equals(" ") || lastChar.Equals(" "))
    {
        Console.WriteLine("Please do not start or end your input with a space");
        counting();
        return;
    }*/
    string arevalue = "are";
    string pluralwords = "words";
    string pluralcharacters = "characters";
    string spacevalue = "spaces";
    int charactercount = phrase.Length - spacecount;
    Console.WriteLine(" ");
    if (wordcount == 1)
    {
        arevalue = "is";
        pluralwords = "word";
    }
    if (charactercount == 1)
    {
        pluralcharacters = "character";
    }
    if (spacecount == 1)
    {
        spacevalue = "space";
    }
    Console.WriteLine($"There {arevalue} {wordcount} {pluralwords}, {charactercount} {pluralcharacters} and {spacecount} {spacevalue} in your given phrase.");
    Console.WriteLine();
}