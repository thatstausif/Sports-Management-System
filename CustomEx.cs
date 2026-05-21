using System;
 
class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message)
    {
    }
}
 
class InvalidScoreException : Exception
{
    public InvalidScoreException(string message) : base(message)
    {
    }
}
 