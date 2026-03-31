using Microsoft.VisualBasic;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using System.Text;

public class Dictionaries
{
    public Dictionaries()
    { 
        Menu();
    }

    public void Menu()
    {
        int choose = 0;
        Console.Write("1.Watch dictionaries list\n2.Create dictionary\n3.Add word to the dictionary\n4.Print dictionary\n5.Delete word from the dictionary\n6.Replace word in the dictionary\n7.Find word in the dictionary\n8.Export word from the dictionary\n9.Leave\nSelect action : ");
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch 
        {
            
        }
        switch(choose)
        {
            case 1:
                Console.Clear();
                DictionariesList();
                break;
            case 2:
                Console.Clear();
                CreateDictionary();
                break;
            case 3:
                Console.Clear();
                AddWordsToDictionary();
                break;
            case 4:
                Console.Clear();
                PrintDictionary();
                break;
            case 5:
                Console.Clear();
                DeleteWordFromTheDictionary();
                break;
            case 6:
                Console.Clear();
                ReplaceWordInTheDictionary();
                break;
            case 7:
                Console.Clear();
                FindWordInTheDictionary();
                break;
            case 8:
                Console.Clear();
                ExportWord();
                break;
            case 9:
                System.Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Incorrect!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
                break;
        }
    }
    public void DictionariesList()
    {
        Console.WriteLine("Dictionaries list");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.Clear();
        Menu();
    }

    public void ExportWord()
    {
        Console.WriteLine("Export word");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        Console.Write("Choose the dictionary : ");
        int choose = 0;
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Incorrect !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        if ((choose - 1 >= allFiles.Length) || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }
        else
        {
            StreamReader sr = new StreamReader(allFiles[choose - 1]);
            Console.Write("Enter the word you want to export : ");
            string wordToExport = Console.ReadLine();
            StreamWriter sw = new StreamWriter($"export\\{wordToExport}.txt");
            string line = sr.ReadLine();
            bool isExported = true;

            i = 0;
           
            while (line != null)
            {
                string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                if (parts[0] == wordToExport)
                {
                    sw.WriteLine(line);
                    i++;
                }
                line = sr.ReadLine();
            }
            if (i == 0)
            {
                Console.WriteLine("There is not this word in the dictionary !");
                isExported = false;

            }
            else
            {
                Console.WriteLine("Word was successfully exported !");
            }
            sw.Close();
            sr.Close();

            if (!isExported)
            {
                File.Delete($"export\\{wordToExport}.txt");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();

        }
    }
    public void ReplaceWordInTheDictionary()
    {
        Console.WriteLine("Replace word");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        int choose = 0;
        Console.Write("Choose the dictionary : ");
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Incorrect !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        if ((choose - 1 >= allFiles.Length) || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }
        else
        {
            Console.Write("1.Word\n2.Translation\nWhat do you want to replace? : ");
            int select = Convert.ToInt32(Console.ReadLine());

            if (select != 1 && select != 2)
            {
                Console.WriteLine("Out of range !");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }

            Console.Write("Enter the word to replace : ");
            string wordToReplace = Console.ReadLine();

            Console.Write("On which word do you want to replace this one : ");
            string wordForReplace = Console.ReadLine();

            string outputPath = $"dictionaries\\{Path.GetFileNameWithoutExtension(allFiles[choose - 1])}Temp.txt";

            StreamWriter sw = new StreamWriter(outputPath, true);
            StreamReader sr = new StreamReader(allFiles[choose - 1]);

            string line = sr.ReadLine();

            bool isReplace = false;

            if (select == 1)
            {
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    if (parts[0] == wordToReplace)
                    {
                        sw.WriteLine($"{wordForReplace} - {parts[1]}");
                        isReplace = true;
                    }
                    else
                    {
                        sw.WriteLine(line);
                    }

                    line = sr.ReadLine();
                }
            }
            else if (select == 2)
            {
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    if (parts[1] == wordToReplace)
                    {
                        sw.WriteLine($"{parts[0]} - {wordForReplace}");
                        isReplace = true;
                    }
                    else
                    {
                        sw.WriteLine(line);
                    }

                    line = sr.ReadLine();
                }
            }

            sr.Close();
            sw.Close();

            if (isReplace)
            {
                Console.WriteLine("Word is successfully replaced !");
            }
            else
            {
                Console.WriteLine("There is not this word in the dictionary !");  
            }

            string oldPath = allFiles[choose - 1];
            File.Delete(oldPath);
            FileSystem.Rename(outputPath, oldPath);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }


    }

    public void DeleteWordFromTheDictionary()
    {
        Console.WriteLine("Delete word");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        Console.Write("Choose the dictionary : ");
        int choose = 0;
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Incorrect !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        if (choose - 1 >= allFiles.Length || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }
        else
        {
            string outputPath = $"dictionaries\\{Path.GetFileNameWithoutExtension(allFiles[choose - 1])}Temp.txt";

            int decide = 0;
            Console.Write("1.Word\n2.Translation\nWhat do you want to delete? : ");
            try
            {
                decide = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Incorrect !");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }

            if (decide != 1 && decide != 2)
            {
                Console.WriteLine("Out of range !");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }

            Console.Write("Enter the word you want to delete : ");
            string wordToDelete = Console.ReadLine();

            if (decide == 1)
            {
                StreamWriter sw = new StreamWriter(outputPath, true);
                StreamReader sr = new StreamReader(allFiles[choose - 1]);

                string line = sr.ReadLine();
                int counter = 0;
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    if (parts[0] == wordToDelete)
                    {
                        counter++;
                        line = sr.ReadLine();
                        continue;
                    }
                    else
                    {
                        sw.WriteLine(line);
                    }
                    line = sr.ReadLine();
                }
                if (counter == 0)
                {
                    Console.WriteLine("There is not this word in the dictionary !");
                }
                else
                {
                    Console.WriteLine("Word is successfully deleted !");
                }
                sr.Close();
                sw.Close();

                string oldPath = allFiles[choose - 1];
                File.Delete(oldPath);
                FileSystem.Rename(outputPath, oldPath);

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
            else if (decide == 2)
            {
                StreamReader sr = new StreamReader(allFiles[choose - 1]);
                string line = sr.ReadLine();
                string origWord;
                int counterWordToDelete = 0, counter = 0;
                bool isDeleted = false;
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    
                    if (parts[1] == wordToDelete)
                    {
                        counterWordToDelete++;
                        origWord = parts[0];
                        
                        StreamReader sr2 = new StreamReader(allFiles[choose - 1]);
                        string line2 = sr2.ReadLine();
                        while (line2 != null)
                        {
                            string[] parts2 = line2.Split(new[] { " - " }, StringSplitOptions.None);
                            if (origWord == parts2[0])
                            {
                                counter++;
                            }
                            line2 = sr2.ReadLine();
                        }
                        if (counter > 1)
                        {
                            StreamWriter sw = new StreamWriter(outputPath, true);
                            StreamReader sr3 = new StreamReader(allFiles[choose - 1]);

                            string line3 = sr3.ReadLine();

                            while (line3 != null)
                            {
                                string[] parts3 = line3.Split(new[] { " - " }, StringSplitOptions.None);
                                if (parts3[1] == wordToDelete)
                                {
                                    line3 = sr3.ReadLine();
                                    continue;
                                }
                                else
                                {
                                    sw.WriteLine(line3);
                                }
                                line3 = sr3.ReadLine();
                            }
                            sr3.Close();
                            sw.Close();

                            isDeleted = true;
                        }
                        else if (counter == 1)
                        {
                            Console.WriteLine("Word has only 1 translation !");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey(true);
                            Console.Clear();
                            Menu();
                        }
                        sr2.Close();

                    }
                    line = sr.ReadLine();
                }
                if(counterWordToDelete == 0)
                {
                    Console.WriteLine("There is not this word in the dictionary !");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                    Menu();
                }
                sr.Close();

                if (isDeleted)
                {
                    string oldPath = allFiles[choose - 1];
                    File.Delete(oldPath);
                    FileSystem.Rename(outputPath, oldPath);
                    Console.WriteLine("Word is successfully deleted !");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                    Menu();
                }
            }
        }
    }
    public void FindWordInTheDictionary()
    {
        Console.WriteLine("Find word");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        Console.Write("Choose the dictionary : ");
        int choose = Convert.ToInt32(Console.ReadLine());

        if (choose - 1 >= allFiles.Length || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }
        else
        {
            StreamReader sr = new StreamReader(allFiles[choose - 1]);
            string line = sr.ReadLine();

            string[] languages = Path.GetFileNameWithoutExtension(allFiles[choose - 1]).Split('-');
            string firstLanguage = languages[0], secondLanguage = languages[1];

            Console.Write($"1.{firstLanguage}\n2.{secondLanguage}\nSelect language for search : ");
            int search = Convert.ToInt32(Console.ReadLine());

            if (search == 2)
            {
                Console.Write("Enter the word you want to find : ");
                string wordToFind = Console.ReadLine().ToLower();
                int counter = 0;
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    if (parts.Length == 2)
                    {
                        if (parts[0] == wordToFind)
                        {
                            Console.WriteLine($"Translation for word \"{wordToFind}\" is \"{parts[1]}\"");
                            counter++;
                        }
                    }
                    line = sr.ReadLine();
                }
                if (counter == 0)
                {
                    Console.WriteLine("There is not this word in the dictionary !");
                }
            }
            else if (search == 1) 
            {
                Console.Write("Enter the word you want to find : ");
                string wordToFind = Console.ReadLine().ToLower();
                int counter = 0;
                while (line != null)
                {
                    string[] parts = line.Split(new[] { " - " }, StringSplitOptions.None);
                    if (parts.Length == 2)
                    {
                        if (parts[1] == wordToFind)
                        {
                            Console.WriteLine($"Translation for word \"{wordToFind}\" is \"{parts[0]}\"");
                            counter++;
                        }
                    }
                    line = sr.ReadLine();
                }
                if (counter == 0)
                {
                    Console.WriteLine("There is not this word in the dictionary !");
                }
            }
            else
            {
                Console.WriteLine("Out of range !");
                return;
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }
    }

    public void PrintDictionary()
    {
        Console.WriteLine("Print dictionary");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        int choose = 0;
        Console.Write("Choose the dictionary : ");
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Incorrect !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        if (choose - 1 >= allFiles.Length || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }

        i = 0;
        StreamReader sr = new StreamReader(allFiles[choose - 1]);
        string line = sr.ReadLine();
        while (line != null)
        {
            Console.WriteLine($"{i+1}.{line}");
            i++;
            line = sr.ReadLine();
        }
        if (i == 0)
        {
            Console.WriteLine("Dictionary is empty !");
        }
        sr.Close();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.Clear();
        Menu();
    }

    public void AddWordsToDictionary()
    {
        Console.WriteLine("Add words");
        string[] allFiles = Directory.GetFiles("dictionaries");
        int i = 1;
        foreach (string fileName in allFiles)
        {
            Console.WriteLine($"{i}.{Path.GetFileNameWithoutExtension(fileName)}");
            i++;
        }

        if (i == 1 )
        {
            Console.WriteLine("There are not dictionaries !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        int choose = 0;
        Console.Write("Choose the dictionary : ");
        try
        {
            choose = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Incorrect !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        if (choose - 1 >= allFiles.Length || choose < 1)
        {
            try
            {
                throw new Exception("Out of range!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
                Menu();
            }
        }
        else
        {
            StreamWriter sw = new StreamWriter(allFiles[choose - 1], true);
            string word, translation;
            bool stop = false;
            while (true)
            {
                if (stop)
                {
                    break;
                }

                Console.Write("Enter the word : ");
                word = Console.ReadLine();
                Console.Write("Enter the translation of word : ");
                translation = Console.ReadLine();
                sw.WriteLine($"{word.ToLower()} - {translation.ToLower()}");

                string yerOrNo;
                Console.Write("Do you want to add another word ? (Yes/No) : ");
                yerOrNo = Console.ReadLine().ToLower();
                bool exit = false;
                while (!exit)
                {
                    switch (yerOrNo)
                    {
                        case "yes":
                            exit = true;
                            break;
                        case "no":
                            exit = true;
                            stop = true;
                            break;
                        default:
                            Console.WriteLine("Incorrect!");
                            Console.Write("Do you want to add another word ? (Yes/No) : ");
                            yerOrNo = Console.ReadLine().ToLower();
                            break;
                    }
                }
            }
            sw.Close();

            Console.WriteLine("Successfully added!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

    }
    public void CreateDictionary()
    {
        Console.WriteLine("Create dictionary");
        string languageFromTranslate, languageToTranslate;

        Console.Write("Enter the language from which you want to translate words : ");
        languageFromTranslate = Console.ReadLine();
        Console.Write("Enter the language to which to want to translate : ");
        languageToTranslate = Console.ReadLine();

        if (File.Exists($"dictionaries\\{languageFromTranslate}-{languageToTranslate}.txt"))
        {
            Console.WriteLine("This dictionary already exists !");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        try
        {
            using (FileStream fs = File.Create($"dictionaries\\{languageFromTranslate}-{languageToTranslate}.txt"));
            Console.WriteLine($"Dictionary {languageFromTranslate}-{languageToTranslate} successfully created !");
        }
        catch 
        {
            Console.WriteLine("Incorrect dictionary name !");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.Clear();
        Menu();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Dictionaries dictionaries = new Dictionaries();
    }
}