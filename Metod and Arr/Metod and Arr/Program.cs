// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//1. E-mail ünvanının yoxlanılması---------------------------------------

//string email = Console.ReadLine();

//if (email.Contains("@") && email.EndsWith(".com"))
//{
//    Console.WriteLine("Valid email address.");
//}
//else
//{
//    Console.WriteLine("Invalid email address.");
//}


//2. Cümlədə müəyyən sözün dəyişdirilməsi---------------------------------------  

//Console.Write("Cumle daxil edin: ");
//string sentence = Console.ReadLine();

//Console.Write("Deyisdirmek istediyiniz sozu daxil edin: ");
//string oldWord = Console.ReadLine();

//Console.Write("Yeni sozu daxil edin: ");
//string newWord = Console.ReadLine();

//sentence = sentence.Replace(oldWord, newWord);
//Console.WriteLine("Yeni cumle: " + sentence);   


//3. İstifadəçi adının yaradılması---------------------------------------

//Console.Write("Adinizi daxil edin: ");
//string ad = Console.ReadLine(); 

//Console.Write("Soyadinizi daxil edin: ");
//string soyad = Console.ReadLine();

//if (ad.Length >= 3 && soyad.Length >= 3)
//{
//    string IstifadeciAdi = ad.Substring(0, 3) + soyad.Substring(0, 3);
//    Console.WriteLine("Istifadeci adi: " + IstifadeciAdi);
//}
//else
//{
//    Console.WriteLine("Ad ve soyad en az 3 herfden ibaret olmalidir.");
//}  

//4. Massivdə təkrarlanan ədədləri müəyyən edin---------------------------------------


//int[] arr = { 3, 7, 3, 9, 7, 5, 3 };

//Console.Write("Təkrarlanan ədədlər: ");

//for (int i = 0; i < arr.Length; i++)
//{
//    int ilk = Array.IndexOf(arr, arr[i]);     
//    int son = Array.LastIndexOf(arr, arr[i]);   

//    if (ilk != son && ilk == i)
//        Console.Write(arr[i] + " ");
//}

//Console.WriteLine();


//5. Massivdə mənfi ədədləri sıfırlayın--------------------------------------- 

//int [] arr = { 5, -3, 8, -1, 12, -7 };
//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] < 0)
//    {
//        arr[i] = 0;
//    }
//}
//Console.WriteLine("Mənfi ədədlər sıfırlandı: " + string.Join(", ", arr));


// 6. Mətnin palindrom olub-olmadığını yoxlayın---------------------------------------

//Console.Write("Mətn daxil edin: ");
//string metn = Console.ReadLine().ToLower();

//char[] herfler = metn.ToCharArray();
//Array.Reverse(herfler);
//string tersi = new string(herfler);

//if (metn == tersi)
//    Console.WriteLine("Bu mətn palindromdur.");
//else
//    Console.WriteLine("Bu mətn palindrom deyil.");


//7. İki massivin eyni olub-olmadığını yoxlayın---------------------------------------

//int[] arr1 = { 2, 4, 6, 8 };
//int[] arr2 = { 2, 4, 6, 8 };

//if (arr1.Length != arr2.Length)
//{
//    Console.WriteLine("Massivlər eyni deyil.");
//}
//else
//{
//    bool eyni = true;
//    for (int i = 0; i < arr1.Length; i++)
//    {
//        if (arr1[i] != arr2[i])
//        {
//            eyni = false;
//            break;
//        }
//    }
//    if (eyni)
//        Console.WriteLine("Massivlər eynidir.");
//    else
//        Console.WriteLine("Massivlər eyni deyil.");
//}


//8. Massivdəki müsbət və mənfi ədədləri ayırın---------------------------------------

//int[] arr = { -4, 8, -2, 15, 0, -7, 3 };

//int[] musbetler = Array.FindAll(arr, x => x > 0);
//int[] menfiler = Array.FindAll(arr, x => x < 0);
//int[] sifirlar = Array.FindAll(arr, x => x == 0);

//Console.Write("Müsbət ədədlər: ");
//Array.ForEach(musbetler, x => Console.Write(x + " "));
//Console.WriteLine();

//Console.Write("Mənfi ədədlər: ");
//Array.ForEach(menfiler, x => Console.Write(x + " "));
//Console.WriteLine();

//Console.WriteLine("Sıfır sayı: " + sifirlar.Length);


//9. Massivdə bütün elementlərin şərtə uyğunluğunu yoxlayın

//int[] arr = { 3, 7, 12, 5, 9 };

//int[] musbetler = Array.FindAll(arr, x => x > 0);
//bool hamisiMusbet = musbetler.Length == arr.Length;
//Console.WriteLine("Bütün elementlər müsbətdir: " + hamisiMusbet);

//bool cutVar = Array.Exists(arr, x => x % 2 == 0);
//Console.WriteLine("Massivdə ən azı bir cüt ədəd var: " + cutVar);