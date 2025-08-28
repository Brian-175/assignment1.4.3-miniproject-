using System.Runtime.CompilerServices;

class CharacterInfo
{
    private string? Name
    {
        get
        {
            return Name;
        }

        set
        {
            if (value == null)
            {
                Name = "Bob";
                Console.WriteLine("Your name will default to Bob");
                return;
            }
        }
    }

    private int Age { get; set; }
    private int Height {  get; set; }
    private string? Job
    {
        get
        {
            return Job;
        }

        set
        {
            if (value == null)
            {
                Name = "None";
                return;
            }
        }
    }
    private string FavoriteActivities
    {
        get
        {
            return FavoriteActivities;
        }

        set
        {
            if (value == null)
            {
                Name = "None";
                return;
            }
        }
    }

    public string? name;
    public int age;
    public int height;
    public string? job;
    public string favoriteActivities;

    public CharacterInfo()
    {
        name = Name;
        age = Age;
        height = Height;
        job = Job;
        favoriteActivities = FavoriteActivities;

    }

    public void Menu()
    {
        Console.WriteLine("1. Enter Name");
        Console.WriteLine("2. Enter Age");
        Console.WriteLine("3. Enter Height");
        Console.WriteLine("4. Enter Job");
        Console.WriteLine("5. Enter Favorite Activities");

        int menuInput = Convert.ToInt32(Console.ReadLine());

        switch (menuInput)
        {
            case 1:
                Console.WriteLine("Input name:");
                string name = Console.ReadLine();
                break;
            case 2:
                Console.WriteLine("Input age:");
                int age = Convert.ToInt32(Console.ReadLine());
                break;
            case 3:
                Console.WriteLine("Input height:");
                int height = Convert.ToInt32(Console.ReadLine());
                break;
            case 4:
                Console.WriteLine("Input job:");
                string job = Console.ReadLine();
                break;
            case 5:
                Console.WriteLine("Input favorite activities(Up to 5):");
                string[] favoriteActivities = new string[5];
                for (int i = 0; i <= 4; i++)
                {
                    favoriteActivities[i] = Console.ReadLine();
                    if(favoriteActivities[i] == null)
                    {
                        
                    }
                 

                }
        }   






}
