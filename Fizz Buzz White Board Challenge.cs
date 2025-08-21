//Hello, this code was written White Board style per the assignment's instruction - Jared 

//Write a public method that accepts a number
//When the number is divisible by 3 return the word fizz
//When the number is divisible by 5 return the word buzz
//When the number is divisible by both, return the word fizzbuzz

public string FizzBuzz(int number)
{
    var answer = "";

    if (number % 3 == 0)
    {
        answer = "Fizz";

    }

    if (number % 5 == 0) 
    {
        answer += "Buzz"; // answer = answer + "Buzz"
    }

    return answer;
}