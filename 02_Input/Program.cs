// 2단원: 사용자 입력
Console.WriteLine("What is your favorite color? ");
string favoriteColor = Console.ReadLine();
Console.WriteLine("Oh, I love " + favoriteColor + " too!");

Console.WriteLine("How old are you?");
string age = Console.ReadLine();
Console.WriteLine(age + 1);
//ReadLine은 항상 문자열 반환
//age + 1 -> 문자열이기 때문에 251 
