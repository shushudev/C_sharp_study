// See https://aka.ms/new-console-template for more information
string first = "Hello";
string last = "world";
string message = first + ", " + last + "!";
Console.WriteLine(message);

//문자열 보간 $ 따옴표 전에 입력 {}
string name = "Alex";
Console.WriteLine($"Hello, {name}!");

string name_input = Console.ReadLine();
Console.WriteLine($"Hello, {name_input}! Nice to meet you.");

//문자열 메서드
//.ToUpper() : 텍스트를 대문자로 변환
//.ToLower() : 텍스트를 소문자로 변환
//.Replace(old, new) 특정 문자를 바꿈
//.Length : 길이
string name_method = "Alex";
Console.WriteLine(name_method.Length);

//예시
Console.Write("What's your name? ");
string name2 = Console.ReadLine();
string greeting = $"Welcome, {name2.ToUpper()}!";
Console.WriteLine(greeting);
