//tuple , Resize, check int  type , ConsoleColor, Console Read , Console ReadKey 

//Top: Console.WriteLine("Enter some number: ");
//string input = Console.ReadLine();
//int num;
//if (!int.TryParse(input, out num))
//{
//    Console.WriteLine("Input wrong");
//    goto Top;
//}


//Console.WriteLine("Enter somr num: ");
//int input2 = Convert.ToInt32(Console.ReadLine());

//int[] num = { 3,4,5 };

//int temp1 = num[0];
//num[0] = num[2];
//num[num.Length - 1] = temp1;

//Array.Resize(ref num, num.Length-1);

//foreach (var item in num)
//{
//    Console.WriteLine(item);
//}


//num[5] = 8;

//foreach (var item in num)
//{
//    Console.WriteLine(item);
//}


//(int[] a, double b, string g) data = ([12,13,34], 0.4, "Hi");

//Console.WriteLine(data);

//(int d, string word, double num)[] data2 = { (12,"soz",0.4),(123,"word",0.05)};

//Console.WriteLine(data2[0].num);


// UnserSystem ConsoLeApp == Login ,Regisetr ,Resset password ,Logout ,GetAll ,GetUser


//Console.BackgroundColor = ConsoleColor.White;
//Console.ForegroundColor = ConsoleColor.Cyan;
//Console.WriteLine("Enter number");
//Console.ResetColor();

// @ -- altba alt yazmq ucudnbdur



(int id, string email, string password)[] data = new (int id, string email, string password)[0];
int id = 1;

while (true)
{
Top: ResetConsole(ConsoleColor.Cyan, @"
                                     1- Regiset
                                     2-Login 
                                     3-Resset Password
                                     4-Remove User
                                     5-GetUser
                                     6-GetAll
                                     7-Logout"
                                     );
   // ResetConsole(ConsoleColor.Cyan, "Bir emeliyyati secin");
    string stringProcces = Console.ReadLine();
    int procces;
    if (!int.TryParse(stringProcces, out procces))
    {
        ResetConsole(ConsoleColor.Red, "Duzgun daxil edin");
        goto Top;
    }

    if (procces == 1)
    {
        ResetConsole(ConsoleColor.Yellow ,"Welcome tohe Regiset Page");
    GoToEmail: ResetConsole(ConsoleColor.Blue, "Enter your email: ");
        string email =Console.ReadLine();
    GoToPassword: ResetConsole(ConsoleColor.Blue, "Enter your password: ");
        string password = Console.ReadLine();
        ResetConsole(ConsoleColor.Blue, "Enter Your confirmPassword: ");
        string confirmPassword = Console.ReadLine();
        
        foreach (var item in data)
        {
            if(item.email.Trim().ToLower() == email.Trim().ToLower())
            {
                ResetConsole(ConsoleColor.Red, "This email already exists");
                goto GoToEmail;
            }


        }

        if(password != confirmPassword || password.Length < 8)
        {
            ResetConsole(ConsoleColor.Red, "Password is not valid");
            goto GoToPassword;
        }

        Array.Resize(ref data, data.Length + 1);
        data[data.Length - 1] = (id, email, password);

        id++;

        ResetConsole(ConsoleColor.Green, $"{email} successfully register");


    }
    else if(procces == 2)
    {
        ResetConsole(ConsoleColor.Yellow, "Welcome to Login Page");
        bool isFinded = true;
    GoToLogin: ResetConsole(ConsoleColor.Blue, "Enter Email: ");
        string email = Console.ReadLine();
        ResetConsole(ConsoleColor.Blue, "Enter Password: ");
        string password = Console.ReadLine();
        foreach (var item in data)
        {
            if (item.email == email)
            {
                if (item.password == password)
                {
                    ResetConsole(ConsoleColor.Green, "Login Success");
                    isFinded = true;
                    break;
                }
            }
        }
        if (isFinded == false)
        {
            ResetConsole(ConsoleColor.Red, "Email or Password is wrong");
        }

    }
    else if (procces == 3)
    {
        ResetConsole(ConsoleColor.Yellow, "Welcome to Resset Password Page");
        ResetConsole(ConsoleColor.Blue, "Enter your email: ");
        string email = Console.ReadLine();
        bool isFound = false;
        foreach (var item in data)
        {
            if (item.email == email)
            {
                ResetConsole(ConsoleColor.Green, "Email found");
                isFound = true;

            ResetConsole: ResetConsole(ConsoleColor.Blue, "Enter new Password: ");
                string newPassword = Console.ReadLine();

                ResetConsole(ConsoleColor.Blue, "Enter new ConfirmPassword: ");
                string newConfirmPassword = Console.ReadLine();

                if (newPassword != newConfirmPassword || newPassword.Length < 8)
                {
                    ResetConsole(ConsoleColor.Red, "Password is not valid");
                    goto ResetConsole;
                }

                for (int i = 0; i < data.Length; i++)
                {
                    if (data[i].email == email)
                    {
                        data[i].password = newPassword;
                        break;
                    }
                }
            }

            ResetConsole(ConsoleColor.Green, "Password successfully changed");
        }

        if (isFound == false)
        {
            ResetConsole(ConsoleColor.Red, "Email not found");
        }


    }
    else if (procces == 4)
    {
        ResetConsole(ConsoleColor.Yellow, "Welcome to Remove User Page");
    GetId: ResetConsole(ConsoleColor.Blue, "Enter your id: ");
        string idString = Console.ReadLine();
        int userId;
        if (!int.TryParse(idString, out userId))
        {
            ResetConsole(ConsoleColor.Red, "Duzgun id daxil edin");
            goto GetId;
        }

        bool isFound = false;
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i].id == userId)
            {
                var temp1 = data[i];
                data[i] = data[data.Length - 1];
                data[data.Length - 1] = temp1;

                Array.Resize(ref data, data.Length - 1);
                isFound = true;
                break;
            }
        }

        if (isFound == false)
        {
            ResetConsole(ConsoleColor.Red, "Id i tapilmadi");
        }

        ResetConsole(ConsoleColor.Green, "User successfully removed");
    }
    else if (procces == 5)
    {
        ResetConsole(ConsoleColor.Yellow, "Welcome to GetUser Page");
        ResetConsole(ConsoleColor.Blue, "Enetr your id: ");
        string idString = Console.ReadLine();
        int userId;
        if (!int.TryParse(idString, out userId))
        {
            ResetConsole(ConsoleColor.Red, "Duzgun id daxil edin");
            goto Top;
        }

        bool isFound = false;
        foreach (var item in data)
        {
            if (item.id == userId)
            {
                ResetConsole(ConsoleColor.Red, "<==============>");
                ResetConsole(ConsoleColor.Yellow, $"Id: {item.id},\nEmail: {item.email},\nPassword:{item.password}\n");
                ResetConsole(ConsoleColor.Red, "<==============>");
                isFound = true;
            }
        }

        if (isFound == false)
        {
            ResetConsole(ConsoleColor.Red, "Id ye gore tapilmadi");
        }

    }
    else if (procces == 6)
    {
        ResetConsole(ConsoleColor.Blue, "Welcome to GetAll Page");

        foreach (var item in data)
        {
            ResetConsole(ConsoleColor.Red, "<==============>");
            ResetConsole(ConsoleColor.Yellow, $"Id: {item.id},\nEmail: {item.email},\nPassword:{item.password}\n");
            ResetConsole(ConsoleColor.Red, "<==============>");
        }
    }
    else if (procces == 7)
    {
        ResetConsole(ConsoleColor.Yellow, "Logout successfully");
        break;
    }
    else
    {
        ResetConsole(ConsoleColor.Red, "Duzgun daxil edin");
        goto Top;
    }



}


void ResetConsole(ConsoleColor color, string message)
{
    Console.ForegroundColor = color;
    Console.WriteLine(message);
    Console.ResetColor();
}