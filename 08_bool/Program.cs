// See https://aka.ms/new-console-template for more information
bool isGameOver = true;
bool isWinner = false;


int total = 17;
if(total >= 16){
    Console.WriteLine("You win a new car!");
}
else if (total >= 10){
    Console.WriteLine("You win a new laptop!");
}
else if (total == 7){
    Console.WriteLine("You win a trip for two!");
}
else{
    Console.WriteLine("You win a kitten!");
}